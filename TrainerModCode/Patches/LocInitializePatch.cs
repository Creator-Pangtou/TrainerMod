using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;

namespace TrainerMod.Patches;

[HarmonyPatch(typeof(LocManager), "Initialize")]
internal static class LocInitializePatch
{
	private static void Postfix()
	{
		TrainerLocInjector.Inject();
	}
}
