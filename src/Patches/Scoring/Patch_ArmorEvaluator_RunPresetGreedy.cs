// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>Keeps the set builder behind Quartermaster's presets to suitable pieces and the bulk budget too.</summary>
[HarmonyPatch(typeof(ArmorEvaluator), "RunPresetGreedy")]
public static class Patch_ArmorEvaluator_RunPresetGreedy
{
	//// Event Wiring
	
	[HarmonyPrefix]
	public static void OnBuildStart()
	{
		BulkAllowance.Begin();
	}
	
	[HarmonyFinalizer]
	public static void OnBuildEnd()
	{
		BulkAllowance.End();
	}
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnBuild(IEnumerable<CodeInstruction> instructions)
	{
		// It goes through the candidates twice, for bonuses and then for armor, and has pinned
		// pieces before that. The last of those go in whatever their bulk.
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.FilterResult(code, CodeEdits.LocalFunction(typeof(ArmorEvaluator), "RunPresetGreedy", "Resolve"), CodeEdits.Ours(typeof(SetFilter), nameof(SetFilter.OnlyIfSuitable)), 2);
		CodeEdits.ShareLastArgument(code, CodeEdits.LocalFunction(typeof(ArmorEvaluator), "RunPresetGreedy", "Commit"), CodeEdits.Ours(typeof(BulkAllowance), nameof(BulkAllowance.Spend)), 3);
		return code;
	}
}
