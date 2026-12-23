using MegaCrit.Sts2.Core.HoverTips;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using TrainerMod.Content.Monsters;
using TrainerMod.Content.Powers;
using TrainerMod.Systems;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace TrainerMod.Content.Cards;

public abstract class IntentTrap(int cost, CardRarity rarity, TargetType target)
    : TriggerCard(cost, CardType.Skill, rarity, target)
{
    internal virtual bool Matches(MonsterModel monster) => !monster.IntendsToAttack;
    internal Task React(PlayerChoiceContext context, Creature enemy) =>
        TriggerAsync(context, TargetType == TargetType.AnyEnemy ? enemy : null);

    protected async Task ApplyVulnerable(PlayerChoiceContext ctx, Creature enemy, int amount)
    {
        // 敌方回合首次挂上易伤时，保留到下个玩家回合。已有层数仍应正常消耗一层。
        bool deferTick = enemy.CombatState?.CurrentSide == CombatSide.Enemy
            && enemy.GetPower<VulnerablePower>() == null;
        var power = await PowerCmd.Apply<VulnerablePower>(ctx, enemy, amount, Owner.Creature, this);
        if (deferTick && power is { Amount: > 0 } && enemy.GetPower<VulnerablePower>() == power)
            power.SkipNextDurationTick = true;
    }
}

public sealed class SnareTrap() : IntentTrap(1, CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>()];

    public override TargetType TargetType => IsUpgraded ? TargetType.AllEnemies : TargetType.AnyEnemy;
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState == null) return;
        foreach (var enemy in CombatState.HittableEnemies.ToList())
            if (IsUpgraded || enemy == play.Target)
                await ApplyVulnerable(ctx, enemy, 1);
    }
}

public sealed class DeathTrap() : IntentTrap(1, CardRarity.Ancient, TargetType.AllEnemies)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState == null) return;
        int amount = IsUpgraded ? 2 : 1;
        foreach (var enemy in CombatState.HittableEnemies.ToList())
        {
            await ApplyVulnerable(ctx, enemy, amount);
            await PowerCmd.Apply<WeakPower>(ctx, enemy, amount, Owner.Creature, this);
            await LegionEffects.Lose(ctx, enemy, enemy.CurrentHp / 10, this);
        }
    }
}

// 让牙齿识别初始陷阱，魔典会自动排除这张专属升级牌。
[HarmonyPatch(typeof(ArchaicTooth), "get_TranscendenceUpgrades")]
internal static class TrapUpgradePatch
{
    private static void Postfix(Dictionary<ModelId, CardModel> __result) =>
        __result[ModelDb.Card<SnareTrap>().Id] = ModelDb.Card<DeathTrap>();
}

public sealed class IceTrap() : IntentTrap(2, CardRarity.Uncommon, TargetType.AllEnemies)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<StrengthPower>()];

    protected override IEnumerable<CardKeyword> OtherKeywords => [CardKeyword.Exhaust];
    internal override bool Matches(MonsterModel monster) =>
        monster.NextMove.Intents.OfType<AttackIntent>().Any(i => i.Repeats > 1);
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState == null) return;
        foreach (var enemy in CombatState.HittableEnemies.ToList())
            await PowerCmd.Apply<IceTrapStrengthPower>(ctx, enemy, IsUpgraded ? 4 : 3, Owner.Creature, this);
    }
}

[HarmonyPatch(typeof(MonsterModel), nameof(MonsterModel.PerformMove))]
internal static class IntentTrapPatch
{
    [ThreadStatic] private static MonsterModel? resuming;
    private static bool Prefix(MonsterModel __instance, ref Task __result)
    {
        if (resuming == __instance || __instance.Creature is not { IsAlive:true, Side:CombatSide.Enemy } enemy
            || enemy.CombatState is not { } state) return true;
        var traps = state.Players.SelectMany(p => p.PlayerCombatState?.AllCards ?? []).OfType<IntentTrap>()
            .Where(c => c.Pile?.Type is PileType.Hand or PileType.Draw or PileType.Discard)
            .Where(c => c.Matches(__instance)).ToArray();
        if (traps.Length == 0) return true;
        __result = Resolve(__instance, traps);
        return false;
    }

    private static async Task Resolve(MonsterModel monster, IntentTrap[] traps)
    {
        var ctx = new BlockingPlayerChoiceContext();
        foreach (var trap in traps)
        {
            if (!monster.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding) return;
            await trap.React(ctx, monster.Creature);
        }
        if (!monster.Creature.IsAlive || CombatManager.Instance.IsOverOrEnding) return;
        // 仅在同步进入原方法时跳过本前缀，不能跨 await 留下全局标志。
        Task move;
        resuming = monster;
        try { move = monster.PerformMove(); }
        finally { resuming = null; }
        await move;
    }
}

public sealed class BlastTrap() : TriggerCard(2, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
{
    private int hits;
    // 前排分摊时，部分格挡和野兽承伤可能是两个结果，不把格挡部分重复计数。
    internal bool CountHit(DamageResult result)
    {
        if (result.UnblockedDamage <= 0 && !(result.WasFullyBlocked && result.BlockedDamage > 0)) return false;
        // 前排死亡后的溢出伤害还会在原目标结算一次。
        if (result.OriginalTarget != result.Receiver && result.OverkillDamage > 0) return false;
        hits = (hits + 1) % 2;
        return hits == 0;
    }
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6, ValueProp.Move)];
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
    public override Task AfterDamageGiven(PlayerChoiceContext ctx, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer?.Side != CombatSide.Enemy || target.Side != CombatSide.Player ||
            !props.IsPoweredAttack() || !CountHit(result)) return Task.CompletedTask;
        return TriggerAsync(ctx);
    }
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState != null)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).TargetingAllOpponents(CombatState).Execute(ctx);
    }
}

public sealed class ReserveFood() : TriggerCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<CardKeyword> OtherKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(2)];
    protected override void OnUpgrade() => DynamicVars["Energy"].UpgradeValueBy(1);
    public override Task AfterEnergySpent(CardModel card, int amount) =>
        card != this && card.Owner == Owner && amount > 0 && Owner.PlayerCombatState?.Energy == 0
            ? TriggerAsync(new BlockingPlayerChoiceContext()) : Task.CompletedTask;
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play) =>
        await PlayerCmd.GainEnergy(DynamicVars["Energy"].BaseValue, Owner);
}

public sealed class ChainTrap() : TriggerCard(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
{
    private int count;
    public override void ModifyShuffleOrder(Player player, List<CardModel> cards, bool isInitialShuffle)
    {
        if (!isInitialShuffle && player == Owner && Pile?.Type == PileType.Discard)
            cards.Remove(this);
    }

    internal Task CountTrigger(PlayerChoiceContext ctx) => ++count % 2 == 0 ? TriggerAsync(ctx) : Task.CompletedTask;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(4, ValueProp.Move), new BlockVar(4, ValueProp.Move)];
    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars.Block.UpgradeValueBy(2);
    }
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target != null)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).Execute(ctx);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
}
