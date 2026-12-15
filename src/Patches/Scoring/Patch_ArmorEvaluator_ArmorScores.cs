// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Puts Combat Extended's armor ratings on Quartermaster's scale where it adds up a piece's
/// armor score. The weights it adds them up with stay its own.
/// </summary>
[HarmonyPatch]
public static class Patch_ArmorEvaluator_ArmorScores
{
	//// Event Wiring
	
	[HarmonyTargetMethods]
	public static IEnumerable<MethodBase> TargetMethods()
	{
		yield return AccessTools.Method(typeof(ArmorEvaluator), nameof(ArmorEvaluator.ComputeScore));
		yield return AccessTools.Method(typeof(ArmorEvaluator), "RawArmorScore");
	}
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnAddUpArmor(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.ConvertField(code, QuartermasterFields.SHARP_RATING, CodeEdits.Ours(typeof(ArmorScale), nameof(ArmorScale.SharpShare)), 1);
		CodeEdits.ConvertField(code, QuartermasterFields.BLUNT_RATING, CodeEdits.Ours(typeof(ArmorScale), nameof(ArmorScale.BluntShare)), 1);
		return code;
	}
}
