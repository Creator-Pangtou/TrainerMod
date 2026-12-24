using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using TrainerMod.Content.Cards;
using TrainerMod.Content.Monsters;
using TrainerMod.UI;

namespace TrainerMod.Patches;

[HarmonyPatch(typeof(NTargetManager), "_Input")]
internal static class BloodRiteBodyTarget
{
    private static readonly PropertyInfo Hovered = AccessTools.Property(typeof(NTargetManager), "HoveredNode");

    // A quick release can arrive before the next hover poll.
    private static void Prefix(NTargetManager __instance, InputEvent __0)
    {
        if (__0 is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: false })
            Update(__instance);
    }

    internal static float Distance(Rect2 rect, Vector2 mouse)
    {
        rect = rect.Abs();
        return rect.HasPoint(mouse) ? rect.GetCenter().DistanceSquaredTo(mouse) : float.PositiveInfinity;
    }

    internal static void Update(NTargetManager manager)
    {
        if (!manager.IsInSelection || CommandTargeting.DraggedCard is not BloodRite card ||
            !CommandTargeting.IsMousePlay(card) || card.Owner.Creature.CombatState is not { } combat ||
            NCombatRoom.Instance is not { } room || CommandSlotBar.CommandDrop(card.Owner) != null) return;

        NCreature? closest = null;
        float best = float.PositiveInfinity;
        foreach (var beast in combat.Allies)
        {
            if (beast.Monster is not BeastModel || !card.CanSelect(beast) ||
                room.GetCreatureNode(beast) is not { } node || !node.IsVisibleInTree()) continue;
            var bounds = node.Visuals?.Bounds;
            if (bounds == null || bounds.Size.X < 1 || bounds.Size.Y < 1) bounds = node.Hitbox;
            if (bounds == null) continue;
            float distance = Distance(bounds.GetGlobalRect(), bounds.GetGlobalMousePosition());
            if (distance >= best) continue;
            closest = node;
            best = distance;
        }

        var current = Hovered.GetValue(manager) as Node;
        if (current == closest) return;
        if (current is NCreature prior && (closest != null || prior.Entity.Monster is BeastModel))
            manager.OnNodeUnhovered(prior);
        if (closest != null) manager.OnNodeHovered(closest);
    }
}
