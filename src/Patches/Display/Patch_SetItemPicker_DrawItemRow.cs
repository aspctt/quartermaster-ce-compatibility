// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Announces the sharp and blunt ratings the pin picker prints, which
/// <see cref="Patch_SetItemPicker_PrintStat"/> then prints as numbers.
/// </summary>
[HarmonyPatch(typeof(Dialog_SetItemPicker), "DrawItemRow")]
public static class Patch_SetItemPicker_DrawItemRow
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnDraw(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.ConvertField(code, QuartermasterFields.SHARP_RATING, CodeEdits.Ours(typeof(ArmorText), nameof(ArmorText.Announce)), 1);
		CodeEdits.ConvertField(code, QuartermasterFields.BLUNT_RATING, CodeEdits.Ours(typeof(ArmorText), nameof(ArmorText.Announce)), 1);
		return code;
	}
}
