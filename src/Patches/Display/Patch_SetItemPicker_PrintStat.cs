// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>Prints the ratings announced by the pin picker's rows as numbers.</summary>
[HarmonyPatch]
public static class Patch_SetItemPicker_PrintStat
{
	//// Event Wiring
	
	[HarmonyTargetMethod]
	public static MethodBase TargetMethod() => CodeEdits.LocalFunction(typeof(Dialog_SetItemPicker), "DrawItemRow", "Stat");
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnPrint(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapPercent(code, value => true, CodeEdits.Ours(typeof(ArmorText), nameof(ArmorText.PrintAnnounced)), expected: 1);
		return code;
	}
}
