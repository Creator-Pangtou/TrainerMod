using System;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;

namespace TrainerMod;

internal static class PatchBootstrap
{
	public static void Apply()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		Harmony val = new Harmony("TrainerMod.patches");
		int num = 0;
		int num2 = 0;
		Type[] types = Assembly.GetExecutingAssembly().GetTypes();
		foreach (Type type in types)
		{
			if (((MemberInfo)type).GetCustomAttribute<HarmonyPatch>() != null)
			{
				try
				{
					val.CreateClassProcessor(type).Patch();
					num++;
				}
				catch (Exception value)
				{
					num2++;
					Log.Error($"[TrainerMod] patch class {type.Name} failed to apply: {value}", 2);
				}
			}
		}
		Log.Info($"[TrainerMod] Harmony patch classes applied: {num}, failed: {num2}.", 2);
	}
}
