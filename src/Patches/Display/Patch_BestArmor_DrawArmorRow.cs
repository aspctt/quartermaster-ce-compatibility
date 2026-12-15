// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Sharp and blunt as numbers in the armor table. Heat stays a percentage, which is still
/// what it is under Combat Extended.
/// </summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "DrawArmorRow")]
public static class Patch_BestArmor_DrawArmorRow
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnDraw(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapPercent(
			code,
			value => value.LoadsField(QuartermasterFields.SHARP_RATING) || value.LoadsField(QuartermasterFields.BLUNT_RATING),
			CodeEdits.Ours(typeof(ArmorText), nameof(ArmorText.Number)),
			expected: 2
		);
		return code;
	}
}
