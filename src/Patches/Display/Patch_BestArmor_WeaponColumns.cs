// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// The weapon table's column tooltips, reworded for what the columns hold now, and a wider
/// penetration column with room for both values. <see cref="Patch_BestArmor_DoWindowContents"/>
/// makes the window wider to match.
/// </summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "WeaponColumns", MethodType.Getter)]
public static class Patch_BestArmor_WeaponColumns
{
	//// Constants
	
	// Fits "300.0 / 31.6" in the table's small font, where Quartermaster's 42 fits "100%"
	private const float PENETRATION_WIDTH = 66f;
	
	/// <summary>How much wider the table gets, which the window makes room for.</summary>
	public const float ADDED_WIDTH = PENETRATION_WIDTH - 42f;
	
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnMakeColumns(IEnumerable<CodeInstruction> instructions)
	{
		// Each column is put together from its label, width and tooltip in that order, so the
		// first number after the label is its width
		List<CodeInstruction> code = instructions.ToList();
		CodeInstruction? width = code
			.SkipWhile(instruction => !instruction.Is(OpCodes.Ldstr, "QM_WCol_Ap"))
			.FirstOrDefault(instruction => instruction.opcode == OpCodes.Ldc_R4);
		if (width == null)
		{
			throw new InvalidOperationException("found no penetration column. Quartermaster has probably changed.");
		}
		width.operand = PENETRATION_WIDTH;
		
		foreach (string column in new[] { "Score", "Dps", "Ap", "AccT", "AccS", "AccM", "AccL", "Time" })
		{
			CodeEdits.SwapText(code, "QM_WTip_" + column, "QuartermasterCE_WeaponTip" + column);
		}
		return code;
	}
}
