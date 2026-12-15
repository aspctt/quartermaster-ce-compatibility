// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Linq;
using Quartermaster;
using RimWorld;
using Verse;

namespace QuartermasterCECompat;

/// <summary>
/// Quartermaster's window, for which the game keeps one instance per session. It holds on to
/// its lists while closed, so changed settings would not show until something else made it
/// look again.
/// </summary>
public static class QuartermasterTab
{
	//// Public API
	
	/// <summary>Scores everything again if a game is being played.</summary>
	public static void Refresh()
	{
		if (Current.ProgramState != ProgramState.Playing)
		{
			return;
		}
		
		MainButtonDef? button = DefDatabase<MainButtonDef>.AllDefs.FirstOrDefault(def => def.tabWindowClass == typeof(MainTabWindow_BestArmor));
		(button?.TabWindow as MainTabWindow_BestArmor)?.ExternalRefresh();
	}
}
