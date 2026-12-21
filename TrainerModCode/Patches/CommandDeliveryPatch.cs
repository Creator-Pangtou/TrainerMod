using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content.Cards;
using TrainerMod.Systems;

namespace TrainerMod.Patches;

// PlayCardAction 已扣费。交付只需同步移牌，不进入出牌历史、重放或出牌钩子。
[HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
internal static class CommandDeliveryPatch
{
    private static bool Prefix(CardModel __instance, PlayerChoiceContext choiceContext,
        Creature? target, bool isAutoPlay, ref Task __result)
    {
        if (isAutoPlay || __instance is not TrainerCommandCard card ||
            !BeastCommands.IsOwnedBeast(target, card.Owner)) return true;

        __result = DeliverAsync(choiceContext, card, target!);
        return false;
    }

    private static async Task DeliverAsync(PlayerChoiceContext context, TrainerCommandCard card, Creature beast)
    {
        context.PushModel(card);
        try
        {
            await CombatManager.Instance.WaitForUnpause();
            if (CombatManager.Instance.IsOverOrEnding) return;
            // 先移出手牌并清理拖牌队列，满手替换时旧指令才有空间回手。
            await CardPileCmd.AddDuringManualCardPlay(card);
            await BeastCommands.Deliver(context, card.Owner, beast, card);
        }
        finally
        {
            context.PopModel(card);
        }
    }
}
