// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Keeps Quartermaster's window wide enough for the wider penetration column. At its own
/// smallest width the craft buttons would cover the last column of the weapon table.
/// </summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), nameof(MainTabWindow_BestArmor.DoWindowContents))]
public static class Patch_BestArmor_DoWindowContents
{
	//// Constants
	
	private const float QUARTERMASTER_SMALLEST_WIDTH = 930f;
	
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnDraw(IEnumerable<CodeInstruction> instructions)
	{
		// The width is checked and then set, so it is loaded twice
		List<CodeInstruction> code = instructions.ToList();
		List<CodeInstruction> widths = code.Where(instruction => instruction.Is(OpCodes.Ldc_R4, QUARTERMASTER_SMALLEST_WIDTH)).ToList();
		if (widths.Count != 2)
		{
			throw new System.InvalidOperationException($"expected 2 of the smallest window width, found {widths.Count}. Quartermaster has probably changed.");
		}
		widths.ForEach(width => width.operand = QUARTERMASTER_SMALLEST_WIDTH + Patch_BestArmor_WeaponColumns.ADDED_WIDTH);
		return code;
	}
}
