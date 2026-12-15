// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// The damage per second of a melee weapon that does not exist yet. Quartermaster reads a stat
/// that comes out the same for every material under Combat Extended, which left it to pick
/// materials by how long they last.
/// </summary>
[HarmonyPatch(typeof(ArmorEvaluator), "ComputeMeleeDPS")]
public static class Patch_ArmorEvaluator_ComputeMeleeDPS
{
	//// Event Wiring
	
	[HarmonyPrefix]
	public static bool OnCompute(ThingDef def, ThingDef? stuff, ref float __result)
	{
		// A weapon from another mod that cannot be read is left to Quartermaster, which guards
		// against that itself
		try
		{
			__result = MeleeMath.Dps(new Gear(def, stuff));
			return false;
		}
		catch (Exception exception)
		{
			Log.WarningOnce($"[Quartermaster-CE] Could not rate {def.defName} with Combat Extended's numbers: {exception}", def.shortHash ^ 0x5CE);
			return true;
		}
	}
}
