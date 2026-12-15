// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>And in the short summary of the weapons in the list of buffs.</summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "WeaponBuffStats")]
public static class Patch_BestArmor_WeaponBuffStats
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnSummarize(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapFieldPercent(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Print)));
		CodeEdits.ReplaceField(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Largest)), 1);
		return code;
	}
}
