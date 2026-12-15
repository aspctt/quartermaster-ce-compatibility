// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Labels the armor cap box in mm RHA. The unit goes into the label in front, which the row
/// makes room for, since the spot behind the box only fits the percent sign it is cleared of.
/// </summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "DrawModernTitleRow")]
public static class Patch_BestArmor_DrawTitleRow
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnDraw(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapText(code, "QM_MaxArmor", "QuartermasterCE_MaxArmor");
		CodeEdits.SwapText(code, "QM_Tip_MaxArmorModern", "QuartermasterCE_MaxArmorTip");
		CodeEdits.SwapText(code, "%", "");
		return code;
	}
}
