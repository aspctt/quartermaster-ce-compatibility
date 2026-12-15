// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using HarmonyLib;
using Quartermaster;
using UnityEngine;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Fills the armor cap box with the cap in use. Quartermaster starts it at "200", its own
/// default in percent.
/// </summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), MethodType.Constructor)]
public static class Patch_BestArmor_Constructor
{
	//// References and State
	
	private static readonly AccessTools.FieldRef<MainTabWindow_BestArmor, string> capInput =
		AccessTools.FieldRefAccess<MainTabWindow_BestArmor, string>("_armorCapInput");
	
	//// Event Wiring
	
	[HarmonyPostfix]
	public static void OnCreated(MainTabWindow_BestArmor __instance)
	{
		capInput(__instance) = Mathf.RoundToInt(ArmorEvaluator.ArmorCap).ToString();
	}
}
