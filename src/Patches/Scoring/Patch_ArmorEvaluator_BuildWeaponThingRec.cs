// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Rates the weapons the colony already has by the real item. Its quality and attachments
/// change the spread, sway and penetration.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), "BuildWeaponThingRec")]
public static class Patch_ArmorEvaluator_BuildWeaponThingRec
{
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnBuilt(Thing thing, WeaponRecommendation? __result)
	{
		if (__result != null)
		{
			WeaponScores.Apply(__result, new Gear(thing));
		}
	}
}
