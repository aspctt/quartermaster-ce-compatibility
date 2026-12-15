// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// The same for the score Quartermaster ranks materials by. It reads the ratings straight
/// from the stats here, as StatAbstract(def, Sharp, stuff), so the stat named last before
/// each of those calls says which rating comes out of it.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), "ArmorStuffScore")]
public static class Patch_ArmorEvaluator_ArmorStuffScore
{
	//// Constants
	
	private static readonly MethodInfo READ_STAT = AccessTools.Method(typeof(ArmorEvaluator), "StatAbstract");
	private static readonly MethodInfo SHARP_STAT = AccessTools.PropertyGetter(typeof(ArmorEvaluator), "Sharp");
	private static readonly MethodInfo BLUNT_STAT = AccessTools.PropertyGetter(typeof(ArmorEvaluator), "Blunt");
	
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnAddUpArmor(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = new();
		string? conversion = null;
		int converted = 0;
		foreach (CodeInstruction instruction in instructions)
		{
			code.Add(instruction);
			if (instruction.Calls(SHARP_STAT))
			{
				conversion = nameof(ArmorScale.SharpShare);
			}
			else if (instruction.Calls(BLUNT_STAT))
			{
				conversion = nameof(ArmorScale.BluntShare);
			}
			else if (conversion != null && instruction.Calls(READ_STAT))
			{
				code.Add(new CodeInstruction(OpCodes.Call, CodeEdits.Ours(typeof(ArmorScale), conversion)));
				conversion = null;
				converted++;
			}
		}
		
		if (converted != 2)
		{
			throw new InvalidOperationException($"expected 2 armor ratings, found {converted}. Quartermaster has probably changed.");
		}
		return code;
	}
}
