using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;

namespace TrainerMod.Patches;

[HarmonyPatch(typeof(LocManager), "GetTable")]
internal static class LocGetTablePatch
{
	private static void Postfix(LocManager __instance, string name, LocTable __result)
	{
		TrainerLocInjector.Ensure(__instance, name, __result);
	}
}
