using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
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

    // Native targeting completes after LerpToMouse. Keep even a miss, so moving
    // across a slot after confirmation cannot redirect a normal play either.
    private static readonly ConditionalWeakTable<NMouseCardPlay, DropChoice> Choices = new();

    internal sealed class DropChoice(TargetMode mode)
    {
        internal bool Confirmed { get; private set; }
        internal Creature? Target { get; private set; }

        internal void Record(bool pressed, Creature? target)
        {
            Confirmed = mode == (pressed ? TargetMode.ClickMouseToTarget : TargetMode.ReleaseMouseToTarget);
            Target = Confirmed ? target : null;
        }
    }

    internal static void Begin(NMouseCardPlay play, TargetMode mode) =>
        Choices.AddOrUpdate(play, new DropChoice(mode));

    internal static void Record(NMouseCardPlay play, InputEventMouseButton button)
    {
        if (Choices.TryGetValue(play, out var choice) && play.Holder?.CardModel is { } card)
            choice.Record(button.Pressed, UI.CommandSlotBar.CommandDrop(card.Owner, button.Position));
    }

    internal static Creature? DropTarget(CardModel card)
    {
        if (NPlayerHand.Instance is not { InCardPlay: true } hand ||
            CurrentPlay?.GetValue(hand) is not NMouseCardPlay play || play.Holder?.CardModel != card) return null;
        return Choices.TryGetValue(play, out var choice) && choice.Confirmed
            ? choice.Target : UI.CommandSlotBar.CommandDrop(card.Owner);
    }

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
