// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using CombatExtended;
using Quartermaster;
using Verse;

namespace QuartermasterCECompat.Scoring;

/// <summary>Decides which pieces Quartermaster may put into a set by itself. Pinned ones go in regardless.</summary>
public static class SetFilter
{
	//// Private Functions
	
	// CE's shields have the best armor for their size, but leave no hand for anything larger
	// than a pistol or a sword. A set is put together without knowing the weapon, so whether a
	// shield goes with it is left to the player, who pins one to have it. A pinned one can still
	// be picked from what the colony owns.
	private static bool IsLeftToPlayer(ThingDef def) => typeof(Apparel_Shield).IsAssignableFrom(def.thingClass) && !EnforcementManager.IsEnforced(def);
	
	//// Public API
	
	/// <summary>
	/// The piece itself, or null to leave it out. Null is what the set builders already get for
	/// a piece there are no materials for, and they pass over it.
	/// </summary>
	public static ArmorRecommendation? OnlyIfSuitable(ArmorRecommendation? piece)
	{
		return piece != null && !IsLeftToPlayer(piece.ArmorDef) && BulkAllowance.IsRoomFor(piece) ? piece : null;
	}
}
