using System;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using TrainerMod.Content.Cards;

namespace TrainerMod.Patches;

/// <summary>
/// 单机下 `TargetType.AnyAlly` 的牌会被判 `NoLivingAllies`（存活玩家只有自己）→ 永远打不出去。
/// 指令牌里的护主/兽性/全体进攻/推进都是 `AnyAlly`（这样才拖得到野兽身上），
/// 所以要替它们把这一个理由位清掉。
///
/// ⚠️ 只清 `NoLivingAllies` 这一位，其余不可打出的理由（没能量、被钩子禁、Unplayable）原样保留。
/// 原版签名：`CanPlay(out UnplayableReason reason, out AbstractModel? preventer)`。
/// </summary>
[HarmonyPatch]
internal static class CommandCanPlayPatch
{
    private static MethodBase? TargetMethod()
    {
        return AccessTools.Method(typeof(CardModel), "CanPlay",
            [typeof(UnplayableReason).MakeByRefType(), typeof(AbstractModel).MakeByRefType()]);
    }

    private static void Postfix(CardModel __instance, ref UnplayableReason reason, ref bool __result)
    {
        if (!TrainerCard.CanTargetBeasts(__instance)) return;
        if (!reason.HasFlag(UnplayableReason.NoLivingAllies)) return;

        reason &= ~UnplayableReason.NoLivingAllies;
        __result = reason == UnplayableReason.None;
    }
}
