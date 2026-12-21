using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using TrainerMod.Content.Monsters;

namespace TrainerMod.Systems;

/// <summary>
/// 野兽的**固定站位**。
///
/// ## 为什么不用原版那套自动摆位
/// 原版所有宠物都按奥斯提的偏移摆在主人右侧，三只兽会完全重叠。
/// 作者要求固定站位：**狼在角色身后、熊在身前、鹰在左上方**。
///
/// ## 为"角色自己也有指令栏"预留
/// 锚点表里有 <see cref="BeastAnchor.Overhead"/>（正上方）。将来角色自己也有指令槽时，
/// 鹰的「左上方」会按"头顶槽是否存在"自动再抬高一段，不用改鹰的代码。
///
/// ⚠️ 这里**不缓存坐标**：每次都按主人节点当前 `Position` 重算。
/// </summary>
public static class BeastLayout
{
    /// <summary>离主人多远（像素）。X 负 = 身后/左侧，Y 负 = 上方。</summary>
    private static readonly Dictionary<BeastAnchor, Vector2> BaseOffsets = new()
    {
        [BeastAnchor.Behind] = new Vector2(-220f, 10f),
        [BeastAnchor.Front] = new Vector2(230f, 10f),
        [BeastAnchor.UpperLeft] = new Vector2(-170f, -170f),
        [BeastAnchor.Overhead] = new Vector2(0f, -200f),
    };

    /// <summary>头顶已经挂了角色级指令槽时，鹰再往上抬这么多。</summary>
    private const float OverheadSlotClearance = 96f;

    /// <summary>角色头顶指令槽的节点名（本轮还没有使用者，先约定好）。</summary>
    public const string PlayerSlotBarNodeName = "TrainerPlayerCommandSlots";

    public static Vector2 OffsetFor(BeastAnchor anchor, bool overheadSlotExists)
    {
        Vector2 offset = BaseOffsets.TryGetValue(anchor, out var v) ? v : Vector2.Zero;
        if (anchor == BeastAnchor.UpperLeft && overheadSlotExists)
        {
            offset.Y -= OverheadSlotClearance;
        }
        return offset;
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
            // 按召唤顺序占用最近的空锚点，避免不同种类共享站位。
            var free = new List<BeastAnchor> { BeastAnchor.Behind, BeastAnchor.Front, BeastAnchor.UpperLeft, BeastAnchor.Overhead };
            var anchor = model.Anchor;
            foreach (var pet in BeastCommands.GetBeasts(owner!))
            {
                var preferred = BeastCommands.AsBeast(pet)!.Anchor;
                anchor = free.Contains(preferred) || free.Count == 0 ? preferred : free[0];
                if (pet == beast) break;
                free.Remove(anchor);
            }
            Vector2 offset = OffsetFor(anchor, overheadSlot);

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
