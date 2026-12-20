using System;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using TrainerMod.Keywords;

namespace TrainerMod.Patches;

/// <summary>
/// `AnyAlly` 的指令牌（护主/兽性/全体进攻/推进）允许**空放**：松开鼠标时如果没有悬停在任何目标上，
/// 就把目标强制设成自己，然后照常结束选目标。
///
/// 为什么必须补：`PlayCardAction` 对 `AnyAlly` 要求必须有 targetId，没有就直接取消出牌；
/// 而单机下"点自己"并不是一个可拖拽的目标（`AnyAlly` 排除自身）。
///
/// ⚠️ 用的是私有成员 `HoveredNode` + `FinishTargeting`，两个版本都实测存在；
/// 补丁自身包在 try/catch 里，解析失败只会退化成"必须拖到自己身上"，不会崩。
/// </summary>
[HarmonyPatch(typeof(NTargetManager), "_Input")]
internal static class CommandSelfTargetReleasePatch
{
    private static readonly PropertyInfo? HoveredNodeProperty = AccessTools.Property(typeof(NTargetManager), "HoveredNode");
    private static readonly MethodInfo? FinishTargetingMethod = AccessTools.Method(typeof(NTargetManager), "FinishTargeting");

    private static bool Prefix(NTargetManager __instance, InputEvent inputEvent)
    {
        try
        {
            if (inputEvent is not InputEventMouseButton mouse) return true;
            if (mouse.ButtonIndex != MouseButton.Left || !mouse.IsReleased()) return true;

            CardModel? card = CommandTargeting.DraggedCard;
            if (!TrainerKeywords.IsCommand(card)) return true;
            if (card.TargetType != TargetType.AnyAlly) return true;

            if (!__instance.IsInSelection || HoveredNodeProperty == null || FinishTargetingMethod == null) return true;
            if (HoveredNodeProperty.GetValue(__instance) != null) return true;

            var room = NCombatRoom.Instance;
            var selfNode = room?.GetCreatureNode(card.Owner.Creature);
            if (selfNode == null) return true;

            HoveredNodeProperty.SetValue(__instance, selfNode);
            FinishTargetingMethod.Invoke(__instance, [false]);
            return false;
        }
        catch
        {
            // 任何反射失败都退回原版行为。
            return true;
        }
    }
}
