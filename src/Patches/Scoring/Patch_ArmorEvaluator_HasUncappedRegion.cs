// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Converts blunt armor where the builder behind the presets lets it raise a body region's
/// sharp cap. It would otherwise add MPa to mm RHA.
/// </summary>
[HarmonyPatch]
public static class Patch_ArmorEvaluator_HasUncappedRegion
{
	//// Event Wiring
	
	[HarmonyTargetMethod]
	public static MethodBase TargetMethod() => CodeEdits.LocalFunction(typeof(ArmorEvaluator), "RunPresetGreedy", "HasUncappedRegion");
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnRaiseCap(IEnumerable<CodeInstruction> instructions)
	{
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.ConvertField(code, QuartermasterFields.BLUNT_RATING, CodeEdits.Ours(typeof(ArmorScale), nameof(ArmorScale.BluntAsSharp)), 1);
		return code;
	}
}
