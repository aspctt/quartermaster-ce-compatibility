// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// The same for the places that only ask whether a weapon is thrown, which are its tooltip and
/// the list of hidden items. Grenades count.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), nameof(ArmorEvaluator.IsThrownWeapon))]
public static class Patch_ArmorEvaluator_IsThrownWeapon
{
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnChecked(ThingDef? def, ref bool __result)
	{
		if (def != null && WeaponKind.Of(def) is { } kind)
		{
			__result = kind is WeaponTypeCategory.Thrown or WeaponTypeCategory.Grenade;
		}
	}
}
