// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Scores penetration as the share of a typical enemy's armor it gets through. Quartermaster
/// multiplies damage by it and expects a fraction, so a rifle's 6 mm RHA would count for more
/// than five times its damage.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), nameof(ArmorEvaluator.ApplyScoreBands))]
public static class Patch_ArmorEvaluator_ApplyScoreBands
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnScore(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.ReplaceField(code, QuartermasterFields.ARMOR_PENETRATION, CodeEdits.Ours(typeof(WeaponPenetration), nameof(WeaponPenetration.Share)), 1);
		return code;
	}
}
