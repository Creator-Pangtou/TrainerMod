using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Localization;
using TrainerMod.Localization;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content.Cards;
using TrainerMod.Systems;

namespace TrainerMod.Patches;

// Resolve the optional slot before the game validates and synchronizes the manual play.
// Keyboard, controller and automated plays never use the mouse position.
[HarmonyPatch(typeof(CardModel), nameof(CardModel.TryManualPlay))]
internal static class AllOutAttackDropPatch
{
    private static void Prefix(CardModel __instance, ref Creature? target)
    {
        if (__instance is AllOutAttack && target == null && CommandTargeting.IsMousePlay(__instance))
            target = UI.CommandSlotBar.CommandDrop(__instance.Owner);
    }
}

// PlayCardAction 已扣费。交付只需同步移牌，不进入出牌历史、重放或出牌钩子。
[HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
internal static class CommandDeliveryPatch
{
    private static bool Prefix(CardModel __instance, PlayerChoiceContext choiceContext,
        Creature? target, bool isAutoPlay, ResourceInfo resources, ref Task __result)
    {
        if (isAutoPlay || __instance is not TrainerCommandCard card ||
            !BeastCommands.IsOwnedBeast(target, card.Owner)) return true;

        __result = DeliverAsync(choiceContext, card, target!,resources);
        return false;
    }

    private static async Task DeliverAsync(PlayerChoiceContext context, TrainerCommandCard card, Creature beast, ResourceInfo resources)
    {
        // 空放与指定自己都同步为同一目标，使用同步选择区分这两种用法。
        // 禁牌时只能交付给兽化的自己，不能通过取消选择转为普通出牌。
        if (beast == card.Owner.Creature && card.TargetType == TargetType.AnyAlly &&
            beast.CombatState is { } combat && Hook.ShouldPlay(combat, card, out _, AutoPlayType.None))
        {
            var prefs = new CardSelectorPrefs(new LocString("cards",TrainerStrings.Prefix+"SELF_ORDER.prompt"),1)
                { RequireManualConfirmation=true, Cancelable=true };
            var pick = await CardSelectCmd.FromSimpleGrid(context,[card],card.Owner,prefs);
            if (!pick.Any())
            {
                await card.OnPlayWrapper(context,null,false,resources);
                return;
            }
        }
        context.PushModel(card);
        try
        {
            await CombatManager.Instance.WaitForUnpause();
            if (CombatManager.Instance.IsOverOrEnding) return;
            // 先移出手牌并清理拖牌队列，满手替换时旧指令才有空间回手。
            await CardPileCmd.AddDuringManualCardPlay(card);
            await BeastCommands.Deliver(context, card.Owner, beast, card, resources.EnergySpent);
        }
        finally
        {
            context.PopModel(card);
        }
    }
}
