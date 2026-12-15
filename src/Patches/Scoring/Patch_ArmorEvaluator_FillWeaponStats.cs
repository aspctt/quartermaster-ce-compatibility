// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>Rates every weapon the colony could craft, by its def and the best material for it.</summary>
[HarmonyPatch(typeof(ArmorEvaluator), "FillWeaponStats")]
public static class Patch_ArmorEvaluator_FillWeaponStats
{
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnFilled(WeaponRecommendation rec, ThingDef def, ThingDef? stuff)
	{
		WeaponScores.Apply(rec, new Gear(def, stuff));
	}
}
