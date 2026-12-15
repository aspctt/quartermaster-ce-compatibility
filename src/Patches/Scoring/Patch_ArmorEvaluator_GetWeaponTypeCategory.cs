// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Puts Combat Extended's weapons under the right heading of the weapon table. Weapons without
/// a CE patch stay where Quartermaster puts them.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), nameof(ArmorEvaluator.GetWeaponTypeCategory))]
public static class Patch_ArmorEvaluator_GetWeaponTypeCategory
{
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnSorted(ThingDef def, ref WeaponTypeCategory __result)
	{
		__result = WeaponKind.Of(def) ?? __result;
	}
}
