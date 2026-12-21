using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using TrainerMod.Content.Cards;
using TrainerMod.Content.Monsters;
using TrainerMod.Content.Piles;
using TrainerMod.Content.Powers;
using TrainerMod.Localization;
using TrainerMod.UI;

namespace TrainerMod.Systems;

/// <summary>
/// 野兽与指令的全部游戏逻辑入口（唤醒 / 归属查询 / 交付 / 执行 / 回手）。
///
/// ## 联机纪律（改这里之前先读）
///  · 所有会改变状态的调用**只能**来自确定性逻辑：`OnPlay`、`MonsterModel` 的回合钩子、
///    以及 `CardSelectCmd` 这类走 `PlayerChoiceSynchronizer` 的同步选择。
///  · 搬牌一律 `await CardPileCmd.Add(...)`；**禁止**用 Godot 补间/计时器驱动搬牌
///    （补间按本机帧时间推进，两端会分叉 —— 旧实现就是这样）。
///  · **禁止** `ApplyInternal` 之类只在本机生效的写入。
/// </summary>
public static class BeastCommands
{
    private sealed class DeliveryLedger { public int Round = -1; }
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, DeliveryLedger> Deliveries = new();

    /// <summary>取野兽身上的指令栏载体（没有就是 null）。</summary>
    public static BeastCommandPower? GetCommandPower(Creature? beast)
    {
        return beast?.Powers.OfType<BeastCommandPower>().FirstOrDefault();
    }

    /// <summary>把生物解析成野兽模型。**所有地方都走这个入口**，将来角色自己也有指令栏时只改这里。</summary>
    public static BeastModel? AsBeast(Creature? creature)
    {
        return creature?.Monster as BeastModel;
    }

    public static bool IsOwnedBeast(Creature? creature, Player? owner)
    {
        return creature != null && owner != null && creature.IsAlive
            && AsBeast(creature) != null && creature.PetOwner == owner;
    }

    /// <summary>某位玩家场上所有活着的野兽（按 Allies 顺序，确定性）。</summary>
    public static IReadOnlyList<Creature> GetBeasts(Player owner)
    {
        var combatState = owner?.Creature?.CombatState;
        if (combatState == null) return Array.Empty<Creature>();
        return combatState.Allies
            .Where(c => c != null && c.IsAlive && AsBeast(c) != null && c.PetOwner == owner)
            .ToList();
    }

    /// <summary>
    /// 唤醒：**没有同种野兽时**召唤一只（设计稿）。已存在同种且活着则直接返回它。
    /// 召唤后立刻挂上指令栏 power（栏位状态就存在这个 power 里）。
    /// </summary>
    public static async Task<Creature?> Awaken<T>(PlayerChoiceContext choiceContext, Player owner) where T : BeastModel
    {
        var combatState = owner?.Creature?.CombatState;
        if (owner == null || combatState == null) return null;

        var existing = combatState.Allies.FirstOrDefault(c => c != null && c.IsAlive && c.Monster is T && c.PetOwner == owner);
        if (existing != null) return existing;

        try
        {
            //纯表现；战斗刚开始时角色节点可能还没建好，失败不该影响召唤。
            await CreatureCmd.TriggerAnim(owner.Creature, "Cast", owner.Character?.CastAnimDelay ?? 0.4f);
        }
        catch
        {
            // 忽略。
        }

        Creature pet = await PlayerCmd.AddPet<T>(owner);
        if (pet.Monster is BeastModel beast)
        {
            //挂该野兽**自己的**状态 power（狼/鹰/熊各一种，描述取自设计稿）。
            await PowerCmd.Apply(choiceContext, beast.CreateCommandPower(), pet, 1m, null, null, silent: true);
        }
        CommandSlotBar.Refresh(pet);
        return pet;
    }

    /// <summary>最低位的空栏位；全满返回 -1。</summary>
    private static int FindFreeSlot(BeastCommandPower power)
    {
        int n = power.SlotCount;
        for (int i = 0; i < n; i++)
        {
            var slot = power.Peek(i);
            if (slot == null || slot.IsEmpty) return i;
        }
        return -1;
    }

    /// <summary>
    /// 交付（把指令牌拖给野兽）。手动施加时在扣费后、出牌结算前调用，全程 await、无补间。
    ///
    /// 栏位选择：先填空位；**全满时让玩家选要替换哪一条**（`CardSelectCmd` 走同步选择通道）。
    /// 不能用鼠标落点决定格位 —— `PlayCardAction` 只同步 `(卡, 目标生物)`，落点不传，
    /// 用落点会让另一台机器算出不同结果。
    /// </summary>
    public static async Task Deliver(PlayerChoiceContext choiceContext, Player owner, Creature beast, TrainerCommandCard card)
    {
        var power = GetCommandPower(beast);
        if (power == null || power.SlotCount <= 0)
        {
            Log.Warn($"[TrainerMod] deliver failed: no command power on {beast.LogName}", 2);
            return;
        }

        // 一张牌的交付只发生一次，重放留给野兽执行。
        if (card.Pile?.Type == CommandPile.CommandPileType) return;
        int index = FindFreeSlot(power);

        if (index < 0)
        {
            //只有**多栏位**（熊）才需要玩家挑一条替换；单栏位直接顶掉第 0 格。
            if (power.SlotCount <= 1)
            {
                index = 0;
            }
            else
            {
                var options = new List<CardModel>();
                for (int i = 0; i < power.SlotCount; i++)
                {
                    var s = power.Peek(i);
                    if (s?.LiveCard != null) options.Add(s.LiveCard);
                }

                if (options.Count == 0) return;

                //选牌走同步通道（`PlayerChoiceSynchronizer`），两端结果一致。
                var prefs = new CardSelectorPrefs(
                    new LocString("cards", TrainerStrings.Prefix + "DELIVER_REPLACE.prompt"), 1);

                var chosen = await CardSelectCmd.FromSimpleGrid(choiceContext, options, owner, prefs);
                CardModel? picked = chosen?.FirstOrDefault();
                index = picked == null ? 0 : Math.Max(0, options.IndexOf(picked));
            }
        }

        // 旧指令回手（await，不用补间驱动逻辑）
        var old = power.Take(index);
        if (old?.LiveCard != null)
        {
            await CardPileCmd.Add(old.LiveCard, PileType.Hand, CardPilePosition.Top, null, false);
            PlayReturnToHandAnim(old.LiveCard);
        }

        //⚠️ **先写槽，再搬牌**：牌飞向哪一格是由 `CommandPile.GetTargetPosition` 按
        //   "这张牌现在躺在谁的格子里"算出来的。先搬牌的话槽里还没有它，
        //   就只能退回"第一只野兽"，表现为**鹰/熊的牌全飞向狼的格子**（实机踩过）。
        power.Set(index, new BeastCommandPower.Slot
        {
            LiveCard = card,
            CardId = card.Id,
        });

        // 新指令进指令堆（此时 GetTargetPosition 已经能查到正确的格子）
        var result = await CardPileCmd.Add(card, CommandPile.CommandPileType, CardPilePosition.Top, null, false);
        if (!result.success)
        {
            // 兜底：没能放进指令堆就别留在虚空里。
            Log.Warn($"[TrainerMod] failed to move {card.Id.Entry} into CommandPile", 2);
            // 旧牌已经回手，不能再把同一实例挂回指令栏。
            power.Set(index, null);
            CommandSlotBar.Refresh(beast);
            await CardCmd.Exhaust(choiceContext, card, false, false);
            return;
        }

        //照搬原实现：牌先飞 0.85 秒，槽内容再切换（纯 UI 计时）。
        CommandSlotBar.DelayRefresh(beast, 0.85f);
        var turn = owner.Creature.CombatState!.RoundNumber;
        var ledger = Deliveries.GetOrCreateValue(owner.PlayerCombatState!);
        if (ledger.Round == turn) return;
        ledger.Round = turn;
        if (owner.Creature.Powers.OfType<SwiftOrdersPower>().FirstOrDefault() is { } swift)
            await ExecuteSlot(choiceContext, owner, beast, index, 0, swift.Amount);
    }

    /// <summary>
    /// 执行某个栏位的指令。返回是否真的执行了东西（栏位空则 false）。
    ///
    /// 按执行次数和重放次数结算，狐每战首次额外执行一次。执行的是**临时副本**，槽里的实体牌不动。
    /// 执行完按规则收尾：能力牌清槽且不进任何牌堆；带「消耗」的牌进消耗堆并清槽。
    /// </summary>
    public static async Task<bool> ExecuteSlot(PlayerChoiceContext choiceContext, Player owner, Creature beast, int index, int depth, int executions = 1)
    {
        var power = GetCommandPower(beast);
        var combatState = owner?.Creature?.CombatState;
        if (owner == null || power == null || combatState == null) return false;

        var slot = power.Get(index);
        if (slot == null || slot.IsEmpty) return false;

        if (!IsOwnedBeast(beast, owner) || slot.LiveCard is not TrainerCommandCard live
            || live.Pile?.Type != CommandPile.CommandPileType) return false;

        int repeats = executions * (1 + live.GetEnchantedReplayCount());
        if (power is FoxCommandPower { HasRepeated: false } fox)
        {
            fox.HasRepeated = true;
            repeats++;
        }
        bool isPowerCard = live.Type == CardType.Power;
        bool exhausts = live.Keywords.Contains(CardKeyword.Exhaust) || live.ExhaustOnNextPlay;

        await CreatureCmd.TriggerAnim(beast, "Attack", 0.2f);
        for (int r = 0; r < repeats; r++)
        {
            // 期间触发牌可能离槽，或野兽死亡。不能执行或移走后来替换的新指令。
            if (!beast.IsAlive || !ReferenceEquals(power.Peek(index), slot)
                || live.Pile?.Type != CommandPile.CommandPileType) return false;

            try
            {
                if (combatState.CloneCard(live) is not TrainerCommandCard command) return false;
                if (!await command.ExecuteAsBeast(choiceContext, beast, depth)) return false;
            }
            catch (Exception e)
            {
                Log.Error($"[TrainerMod] ExecuteAsBeast failed for {slot.CardId.Entry}: {e}", 2);
                return false;
            }
        }

        if (!ReferenceEquals(power.Peek(index), slot) || live.Pile?.Type != CommandPile.CommandPileType)
            return false;

        if (isPowerCard)
        {
            // 能力指令：如同打出能力一样，牌不进入任何牌堆，栏位回归空。
            await RemovePowerCard(power, index);
        }
        else if (exhausts)
        {
            await ConsumeSlot(choiceContext, beast, index);
        }

        CommandSlotBar.Refresh(beast);
        return true;
    }

    /// <summary>所有己方野兽各执行一次指令（推进）。<paramref name="depth"/> 用于防递归。</summary>
    public static async Task ExecuteAll(PlayerChoiceContext choiceContext, Player owner, int depth)
    {
        if (owner == null) return;
        foreach (var beast in GetBeasts(owner).ToList())
        {
            await Act(choiceContext, owner, beast, depth);
        }
    }

    public static async Task Act(PlayerChoiceContext context, Player owner, Creature beast, int depth = 0)
    {
        var power = GetCommandPower(beast);
        if (power == null) return;
        int slots = power.SlotCount;
        for (int i = 0; i < slots && beast.IsAlive; i++)
        {
            // 推进跳过整张牌，不能消耗鹰栏中被跳过的推进。
            if (depth > 0 && power.Peek(i)?.LiveCard is Advance) continue;
            await ExecuteSlot(context, owner, beast, i, depth);
        }
        if (beast.Monster is not LionModel)
            foreach (var lion in GetBeasts(owner).Where(c => c.Monster is LionModel))
                await Act(context, owner, lion, depth);
    }

    /// <summary>把某格的指令牌送进消耗堆并清空该格（鹰执行完、带消耗的指令执行完）。</summary>
    public static async Task ConsumeSlot(PlayerChoiceContext choiceContext, Creature beast, int index)
    {
        var power = GetCommandPower(beast);
        if (power == null) return;

        var slot = power.Take(index);
        if (slot?.LiveCard != null)
        {
            await CardCmd.Exhaust(choiceContext, slot.LiveCard, false, false);
        }
        CommandSlotBar.Refresh(beast);
    }

    /// <summary>
    /// 「旧指令回到手牌」的表现：卡先缩小到 55%、半透明，再弹回原尺寸并恢复不透明。
    /// 照搬原实现（Back/Out 0.22s + modulate 0.18s）。
    ///
    /// ⚠️ 这**只是视觉**，不驱动任何游戏状态 —— 牌已经在 `CardPileCmd.Add` 里搬完了。
    /// </summary>
    private static void PlayReturnToHandAnim(CardModel card)
    {
        try
        {
            var nCard = NCard.FindOnTable(card, null);
            if (nCard == null || !GodotObject.IsInstanceValid(nCard)) return;

            var control = (Control)nCard;
            Vector2 target = control.Scale;
            control.Modulate = new Color(1f, 1f, 1f, 0.35f);
            control.Scale = target * 0.55f;

            Tween tween = nCard.CreateTween();
            tween.SetParallel(true);
            tween.TweenProperty(nCard, "scale", target, 0.22)
                .SetTrans(Tween.TransitionType.Back)
                .SetEase(Tween.EaseType.Out);
            tween.TweenProperty(nCard, "modulate", Colors.White, 0.18);
        }
        catch (Exception e)
        {
            Log.Warn($"[TrainerMod] failed to play return-to-hand animation: {e.Message}", 2);
        }
    }

    /// <summary>把某格的实体牌移出战斗（不进入任何牌堆）并清空该格。</summary>
    private static async Task RemovePowerCard(BeastCommandPower power, int index)
    {
        var slot = power.Take(index);
        if (slot?.LiveCard != null && slot.LiveCard.Pile?.Type == CommandPile.CommandPileType)
        {
            await CardPileCmd.RemoveFromCombat(slot.LiveCard, true);
        }
    }

    /// <summary>野兽死亡 / 被移出战斗：栏位里的指令牌全部回手。</summary>
    public static async Task ReturnAllCommands(PlayerChoiceContext choiceContext, BeastCommandPower power)
    {
        if (power == null) return;

        int n = power.PeekCount();
        for (int i = 0; i < n; i++)
        {
            var slot = power.Peek(i);
            if (slot?.LiveCard == null) { power.Take(i); continue; }

            power.Take(i);
            try
            {
                await CardPileCmd.Add(slot.LiveCard, PileType.Hand, CardPilePosition.Top, null, false);
            }
            catch (Exception e)
            {
                Log.Warn($"[TrainerMod] failed to return command card on death: {e.Message}", 2);
                await CardCmd.Exhaust(choiceContext, slot.LiveCard, false, false);
            }
        }
    }
}
