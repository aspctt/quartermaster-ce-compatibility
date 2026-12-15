// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>Sorts the penetration column by sharp and then blunt, the order it shows them in.</summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "WeaponSortValue")]
public static class Patch_BestArmor_WeaponSortValue
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnSort(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.ReplaceField(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Order)), 1);
		return code;
	}
}
