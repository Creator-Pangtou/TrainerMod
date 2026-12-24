using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models.Powers;

namespace TrainerMod.Patches;

[HarmonyPatch(typeof(TangledPower), nameof(TangledPower.AfterSideTurnEnd))]
internal static class TangledDuration
{
    private static bool Prefix(TangledPower __instance, IEnumerable<Creature> __2, ref Task __result)
    {
        // Vanilla removes the last stack and clears Entangled from all attack cards.
        if (__instance.Amount <= 1 || !__2.Contains(__instance.Owner)) return true;
        __result = PowerCmd.Decrement(__instance);
        return false;
    }
}
