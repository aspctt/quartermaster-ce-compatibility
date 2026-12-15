// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Leaves Combat Extended's artillery spotters out of the craftable weapons. Quartermaster
/// takes anything with a ranged attack for a gun, and the binoculars would sit at the bottom of
/// the table with no damage but perfect hit chances.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), nameof(ArmorEvaluator.GetAllWeaponRecommendations))]
public static class Patch_ArmorEvaluator_GetAllWeaponRecommendations
{
	//// Private Functions
	
	private static bool IsSpotter(WeaponRecommendation weapon) => WeaponKind.IsSpotter(weapon.WeaponDef);
	
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnListed(List<WeaponRecommendation> __result)
	{
		__result.RemoveAll(IsSpotter);
	}
}
