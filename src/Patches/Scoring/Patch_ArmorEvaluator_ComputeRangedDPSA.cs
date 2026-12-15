// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// The damage per second Quartermaster shows for guns outside its weapon table, such as in the
/// list of hidden items: what they do on average over the ranges they reach.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), "ComputeRangedDPSA")]
public static class Patch_ArmorEvaluator_ComputeRangedDPSA
{
	//// Event Wiring
	
	[HarmonyPrefix]
	public static bool OnCompute(ThingDef def, ThingDef? stuff, ref float __result)
	{
		// A weapon from another mod that cannot be read is left to Quartermaster, which guards
		// against that itself
		try
		{
			Gear gun = new(def, stuff);
			float chance = RangedMath.HitChances(gun).Where(chance => chance > 0f).DefaultIfEmpty(0f).Average();
			__result = MathF.Round(RangedMath.SustainedDps(gun) * chance, 2);
			return false;
		}
		catch (Exception exception)
		{
			Log.WarningOnce($"[Quartermaster-CE] Could not rate {def.defName} with Combat Extended's numbers: {exception}", def.shortHash ^ 0x5CE);
			return true;
		}
	}
}
