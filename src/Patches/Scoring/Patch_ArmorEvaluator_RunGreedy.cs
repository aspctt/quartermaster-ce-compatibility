// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Keeps Quartermaster's ordinary set builder to suitable pieces and the bulk budget, and
/// converts the blunt armor it lets raise a body region's sharp cap.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), "RunGreedy")]
public static class Patch_ArmorEvaluator_RunGreedy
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
		// The material budget decides what a piece is made of, which its bulk depends on
		Type materialBudget = AccessTools.Inner(typeof(ArmorEvaluator), "SetBudget");
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.FilterResult(code, AccessTools.Method(materialBudget, "Resolve"), CodeEdits.Ours(typeof(SetFilter), nameof(SetFilter.OnlyIfSuitable)), 1);
		CodeEdits.ShareLastArgument(code, CodeEdits.LocalFunction(typeof(ArmorEvaluator), "RunGreedy", "Commit"), CodeEdits.Ours(typeof(BulkAllowance), nameof(BulkAllowance.Spend)), 2);
		CodeEdits.ConvertField(code, QuartermasterFields.BLUNT_RATING, CodeEdits.Ours(typeof(ArmorScale), nameof(ArmorScale.BluntAsSharp)), 1);
		return code;
	}
}
