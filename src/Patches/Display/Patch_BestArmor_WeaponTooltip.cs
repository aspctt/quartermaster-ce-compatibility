// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>The same two values in a weapon's tooltip, along with what the other lines mean now.</summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "BuildWeaponTableTooltip")]
public static class Patch_BestArmor_WeaponTooltip
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnBuild(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapFieldPercent(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Print)));
		CodeEdits.ReplaceField(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Largest)), 1);
		CodeEdits.SwapText(code, "QM_TT_ArmorPen", "QuartermasterCE_ArmorPenetration");
		CodeEdits.SwapText(code, "QM_TT_Score", "QuartermasterCE_Score");
		CodeEdits.SwapText(code, "QM_TT_Accuracy", "QuartermasterCE_HitChances");
		return code;
	}
}
