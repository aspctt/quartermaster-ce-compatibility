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
/// change the spread, sway and penetration. Artillery spotters are dropped here as they are
/// from the craftable weapons, which both of Quartermaster's callers already allow for, since
/// it returns nothing for things that are not weapons.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), "BuildWeaponThingRec")]
public static class Patch_ArmorEvaluator_BuildWeaponThingRec
{
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnBuilt(Thing thing, ref WeaponRecommendation? __result)
	{
		if (__result == null)
		{
			return;
		}
		
		if (WeaponKind.IsSpotter(thing.def))
		{
			__result = null;
			return;
		}
		WeaponScores.Apply(__result, new Gear(thing));
	}
}
