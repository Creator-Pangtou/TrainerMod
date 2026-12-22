using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using TrainerMod.Content.Monsters;

namespace TrainerMod.Systems;

/// <summary>飞行野兽共用独立的上方站位，地面野兽仍按召唤顺序分配。</summary>
public static class BeastLayout
{
    // Scaled Spine death tracks end this far below the flying anchor.
    internal const float FlightHeight = 380f;

    internal static Vector2 FlyingOffset(bool hawk, bool paired, bool hasPlayerSlot)
    {
        // Keep the central lane clear for the helm, whip windup and primal command slot.
        float side = hasPlayerSlot ? 192f : paired ? 174f : 152f;
        return new Vector2(hawk ? -side : side, -FlightHeight);
    }

    public const string PlayerSlotBarNodeName = "TrainerPlayerCommandSlots";

    // Keep the original row occupied when another beast leaves. Each player owns a separate row.
    private static readonly ConditionalWeakTable<Creature, Creature?[]> GroundRows = new();
    private static readonly Vector2[] GroundOffsets =
    {
        new(-318f, 10f), new(348f, 10f), new(622f, 10f)
    };

    internal static Vector2? GroundOffset<T>(T?[] row, IReadOnlyList<T> live, T target) where T : class
    {
        for (int i = 0; i < row.Length; ++i)
            if (row[i] is { } occupant && !live.Contains(occupant)) row[i] = null;

        // Allies order is deterministic even when Godot positions the nodes in reverse order.
        foreach (var pet in live)
        {
            if (Array.IndexOf(row, pet) >= 0) continue;
            int empty = Array.IndexOf(row, null);
            if (empty < 0) break;
            row[empty] = pet;
        }
        int index = Array.IndexOf(row, target);
        return index < 0 ? null : GroundOffsets[index];
    }

    // Increase only the gaps bordering the elephant, preserving summon order.
    internal static Vector2 ElephantSpacing(Vector2 position, int elephant)
    {
        if (elephant == 0 && position == GroundOffsets[0]) position.X -= 82f;
        if (elephant == 1 && position.X > 0) position.X += 40f;
        if ((elephant == 1 || elephant == 2) && position.X >= GroundOffsets[2].X) position.X += elephant == 1 ? 92f : 64f;
        return position;
    }

    public static NCreature? GetBeastNode(Creature? creature)
    {
        if (creature == null) return null;
        var room = NCombatRoom.Instance;
        return room?.GetCreatureNode(creature);
    }

    /// <summary>把一批生物节点里的野兽按固定锚点摆好。</summary>
    public static void ArrangeAll(IEnumerable<NCreature>? nodes)
    {
        try
        {
            if (nodes == null) return;
            foreach (var node in nodes.ToList())
            {
                ArrangeOne(node?.Entity);
            }
        }
        catch (Exception e)
        {
            Log.Warn($"[TrainerMod] beast layout failed: {e.Message}", 2);
        }
    }

    public static void ArrangeOne(Creature? beast)
    {
        try
        {
            if (beast == null) return;
            if (BeastCommands.AsBeast(beast) is not { } model) return;

            var room = NCombatRoom.Instance;
            if (room == null) return;

            var beastNode = room.GetCreatureNode(beast);
            if (beastNode == null || !GodotObject.IsInstanceValid(beastNode)) return;

            //位置要跟着重排走：先作废旧坐标，再重建挂件（原实现的 Refresh 会重算位置）。
            UI.CommandSlotBar.ForgetPosition(beast);

            var owner = beast.PetOwner;
            var ownerNode = owner == null ? null : room.GetCreatureNode(owner.Creature);
            if (ownerNode == null || !GodotObject.IsInstanceValid(ownerNode)) return;

            bool overheadSlot = ownerNode.GetNodeOrNull<Control>(PlayerSlotBarNodeName) != null;
            if (beast.IsDead || beastNode.IsPlayingDeathAnimation) return;
            var pets = BeastCommands.GetBeasts(owner!);
            var ground = pets.Where(p => p.Monster is BeastModel { Anchor: not BeastAnchor.Overhead }).ToArray();
            var row = GroundRows.GetValue(owner!.Creature, _ => new Creature?[GroundOffsets.Length]);
            var groundPosition = GroundOffset(row, ground, beast);
            int elephant = Array.FindIndex(row, c => c?.Monster is ElephantModel);
            // A leftmost elephant needs 400 + 183 units before the player. Move the
            // formation only by the missing margin, once even if called for each pet.
            if (elephant == 0 && ownerNode.IsInsideTree())
            {
                var canvas = ownerNode.GetGlobalTransformWithCanvas();
                float unit = canvas.X.Length();
                if (unit > 0 && canvas.Origin.X > 0 && canvas.Origin.X < 600f * unit)
                    ownerNode.Position += new Vector2(600f - canvas.Origin.X / unit, 0);
            }
            Vector2 offset;
            if (model.Anchor == BeastAnchor.Overhead)
            {
                bool paired = pets.Any(p => p != beast && p.Monster is BeastModel { Anchor: BeastAnchor.Overhead });
                offset = FlyingOffset(model is HawkModel, paired, overheadSlot);
            }
            else
            {
                if (groundPosition is not { } position) return;
                offset = ElephantSpacing(position, elephant);
            }

            beastNode.Position = ownerNode.Position + offset;

            //缩放只作用在**视觉子节点**上：`NCreature.Scale` 会连同挂在它上面的头顶指令栏一起缩放，
            //那样槽会被拉变形、位置也跑偏。X 取负 = 水平镜像（敌人模型朝左，玩家侧的野兽要朝右）。
            if (beastNode.Visuals is { } visuals)
            {
                float sx = model.VisualScale * (model.FlipHorizontally ? -1f : 1f);
                visuals.Scale = new Vector2(sx, model.VisualScale);
            }

            // 血条：`NCreature._Ready` 里已经 AnimateIn 过一次，但宠物被重新摆位/缩放后
            // 偶尔会停在隐藏态。这里显式点亮（只影响本机显示）。
            var healthBar = beastNode.GetNodeOrNull<Control>("%HealthBar");
            if (healthBar != null && GodotObject.IsInstanceValid(healthBar))
            {
                healthBar.Visible = true;
                healthBar.Modulate = Colors.White;
            }

#if !TRAINER_115
            beastNode.AnimEnableUi();
#endif

            //摆完位再建/挪槽，位置才对。
            UI.CommandSlotBar.Refresh(beast);
        }
        catch (Exception e)
        {
            Log.Warn($"[TrainerMod] beast placement failed: {e.Message}", 2);
        }
    }
}
