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
/// Reads the armor cap box as mm RHA. It holds a percentage in Quartermaster, which divides it
/// by 100. The set builders work with what comes out, so this goes with the scoring patches.
/// </summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "ApplyArmorCapInput")]
public static class Patch_BestArmor_ArmorCapInput
{
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnApply(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeInstruction divisor = code.Single(instruction => instruction.Is(OpCodes.Ldc_R4, 100f));
		divisor.operand = 1f;
		return code;
	}
}
