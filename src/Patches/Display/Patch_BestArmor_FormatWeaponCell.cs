// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>Both penetration values in the weapon table, where there is one to show.</summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "FormatWeaponCell")]
public static class Patch_BestArmor_FormatWeaponCell
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnFormat(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapFieldPercent(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Print)));
		CodeEdits.ReplaceField(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Largest)), 1);
		return code;
	}
}
