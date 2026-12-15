// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>The sharp rating next to every apparel in the list of hidden items, in mm RHA.</summary>
[HarmonyPatch(typeof(ExclusionDetectors), "Build")]
public static class Patch_ExclusionDetectors_Build
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnBuild(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapPercent(code, value => true, CodeEdits.Ours(typeof(ArmorText), nameof(ArmorText.Number)), expected: 1);
		CodeEdits.SwapText(code, "QM_Stat_Sharp", "QuartermasterCE_SharpOfItem");
		return code;
	}
}
