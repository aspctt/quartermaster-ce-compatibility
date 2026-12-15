// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>Adds a piece's worn bulk, and what it lets its wearer carry, to its tooltip.</summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "BuildTooltip")]
public static class Patch_BestArmor_BuildTooltip
{
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnBuilt(ArmorRecommendation rec, ref string __result)
	{
		float worn = ApparelBulk.Worn(rec);
		float added = ApparelBulk.Added(rec);
		if (worn <= 0f && added <= 0f)
		{
			return;
		}
		
		__result += "\n\n" + "QuartermasterCE_PieceBulk".Translate(worn.ToString("F1"));
		if (added > 0f)
		{
			__result += "\n" + "QuartermasterCE_PieceCarries".Translate(added.ToString("F1"));
		}
	}
}
