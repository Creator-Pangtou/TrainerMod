using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;

namespace TrainerMod.Patches;

[HarmonyPatch(typeof(LocManager), "SetLanguage")]
internal static class LocSetLanguagePatch
{
	private static void Postfix()
	{
		TrainerLocInjector.Inject();
	}
}
