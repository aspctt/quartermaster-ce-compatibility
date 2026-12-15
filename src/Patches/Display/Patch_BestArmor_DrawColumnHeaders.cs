// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;
using UnityEngine;

namespace QuartermasterCECompat.Patches;

/// <summary>Names the units in the armor table's headers, so its narrow cells can stay plain numbers.</summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "DrawColumnHeaders")]
public static class Patch_BestArmor_DrawColumnHeaders
{
	//// Constants
	
	// The gap Quartermaster leaves between two columns
	private const float COLUMN_GAP = 8f;
	
	//// Public API
	
	/// <summary>
	/// Lets a header reach into the empty gap to its left. "BLUNT MPa" is a little too long for
	/// its column and would break into two lines.
	/// </summary>
	public static Rect WidenLeft(Rect header) => new(header.x - COLUMN_GAP, header.y, header.width + COLUMN_GAP, header.height);
	
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnDraw(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.ConvertRectangleOf(code, "QM_Col_Blunt", CodeEdits.Ours(typeof(Patch_BestArmor_DrawColumnHeaders), nameof(WidenLeft)));
		CodeEdits.SwapText(code, "QM_Col_Sharp", "QuartermasterCE_ColumnSharp");
		CodeEdits.SwapText(code, "QM_Col_Blunt", "QuartermasterCE_ColumnBlunt");
		return code;
	}
}
