using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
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
internal static class CommandSlotDropPatch
{
    private static bool Prefix(CardModel __instance, ref Creature? target, ref bool __result)
    {
        if (!TrainerCommandCard.UsesSlotDrop(__instance) || target != null) return true;
        target = CommandTargeting.DropTarget(__instance);
        if (target == null || BeastCommands.IsOwnedBeast(target, __instance.Owner)) return true;
        __result = false;
        return false;
    }
}

// PlayCardAction 已扣费。交付只需同步移牌，不进入出牌历史、重放或出牌钩子。
[HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
internal static class CommandDeliveryPatch
{
    private static bool Prefix(CardModel __instance, PlayerChoiceContext choiceContext,
        Creature? target, bool isAutoPlay, ResourceInfo resources, ref Task __result)
    {
        if (isAutoPlay || __instance is not TrainerCommandCard { CanTargetOwnBeast: true } card ||
            !BeastCommands.IsOwnedBeast(target, card.Owner)) return true;

        __result = DeliverAsync(choiceContext, card, target!,resources);
        return false;
    }

    private static async Task DeliverAsync(PlayerChoiceContext context, TrainerCommandCard card, Creature beast, ResourceInfo resources)
    {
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
