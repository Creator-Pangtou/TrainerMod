using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace TrainerMod.Patches;

internal static class CommandTargeting
{
    private static readonly FieldInfo? CurrentPlay = AccessTools.Field(typeof(NPlayerHand), "_currentCardPlay");

    internal static bool IsMousePlay(CardModel card) =>
        NPlayerHand.Instance is { InCardPlay: true } hand &&
        CurrentPlay?.GetValue(hand) is NMouseCardPlay play && play.Holder?.CardModel == card;

    public static CardModel? DraggedCard
    {
        get
        {
            try
            {
                var hand = NPlayerHand.Instance;
                if (hand == null || !hand.InCardPlay) return null;
                return (CurrentPlay?.GetValue(hand) as NCardPlay)?.Holder?.CardModel;
            }
            catch
            {
                return null;
            }
        }
    }
}
