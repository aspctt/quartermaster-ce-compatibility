// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Counts penetration when Quartermaster picks the best material for a melee weapon. It reads
/// that from a stat Combat Extended leaves at zero, so the score it comes up with is the
/// damage alone.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), "WeaponStuffScore")]
public static class Patch_ArmorEvaluator_WeaponStuffScore
{
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnScored(ThingDef def, ThingDef stuff, ref float __result)
	{
		if (!def.IsRangedWeapon)
		{
			__result *= 1f + ArmorEvaluator.WeaponApWeight * MeleeMath.PenetrationOf(new Gear(def, stuff)).Share;
		}
	}
}
