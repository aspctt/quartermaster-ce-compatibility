// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Patches;
using QuartermasterCECompat.Scoring;
using Verse;

namespace QuartermasterCECompat;

/// <summary>
/// Applies the patches once RimWorld has loaded.
///
/// The scoring patches go in together or not at all: with half of them, Quartermaster would
/// add mm RHA to percentages and recommend gear on the result. The display patches stand on
/// their own, so one that no longer fits a newer Quartermaster costs a label and no more.
/// </summary>
[StaticConstructorOnStartup]
public static class Bootstrap
{
	//// Constants
	
	private const string SCORING_PATCHES_ID = "aspctt.quartermastercecompatibility";
	private const string DISPLAY_PATCHES_ID = SCORING_PATCHES_ID + ".display";
	private const string QUARTERMASTER_ID = "slim.quartermaster";
	private const string COMBAT_EXTENDED_ID = "CETeam.CombatExtended";
	private const string LOG_PREFIX = "[Quartermaster-CE] ";
	
	//// References and State
	
	/// <summary>Whether Quartermaster is scoring with Combat Extended's numbers.</summary>
	public static bool IsActive { get; private set; }
	
	//// Private Functions
	
	// The postfix the game adds to the ids of Workshop copies is ignored, so those count too
	private static bool IsModActive(string packageId) => ModLister.GetActiveModWithIdentifier(packageId, ignorePostfix: true) != null;
	
	// Kept apart so that nothing of Quartermaster or Combat Extended is loaded before both are
	// known to be there
	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void Apply()
	{
		Harmony scoring = new(SCORING_PATCHES_ID);
		try
		{
			foreach (Type patch in PatchList.SCORING)
			{
				scoring.CreateClassProcessor(patch).Patch();
			}
		}
		catch (Exception exception)
		{
			scoring.UnpatchAll(SCORING_PATCHES_ID);
			Log.Error(LOG_PREFIX + "This version of Quartermaster or Combat Extended is not supported. Quartermaster now reads Combat Extended's numbers as vanilla ones, so do not trust its scores. " + exception);
			return;
		}
		
		ArmorEvaluator.ArmorCap = ArmorScale.DEFAULT_REGION_CAP;
		IsActive = true;
		
		Harmony display = new(DISPLAY_PATCHES_ID);
		foreach (Type patch in PatchList.DISPLAY)
		{
			try
			{
				display.CreateClassProcessor(patch).Patch();
			}
			catch (Exception exception)
			{
				Log.Warning(LOG_PREFIX + patch.Name + " does not fit this version of Quartermaster, so some numbers keep their old label. " + exception);
			}
		}
		// Quartermaster has no version number, so its build is named by the id of its assembly
		Log.Message(LOG_PREFIX + $"Combat Extended scoring active, for Quartermaster build {typeof(ArmorEvaluator).Module.ModuleVersionId}.");
	}
	
	//// Event Wiring
	
	static Bootstrap()
	{
		if (!IsModActive(QUARTERMASTER_ID) || !IsModActive(COMBAT_EXTENDED_ID))
		{
			Log.Message(LOG_PREFIX + "Inactive: needs both Quartermaster and Combat Extended.");
			return;
		}
		
		Apply();
	}
}
