// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using Quartermaster;
using RimWorld;
using Verse;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// The room apparel takes up under Combat Extended, which Quartermaster knows nothing about. A
/// pawn's bulk is shared between what they wear and what is in their inventory.
/// </summary>
public static class ApparelBulk
{
	//// Public API
	
	/// <summary>
	/// Worn bulk of a piece, read from the real item where there is one. Its material matters:
	/// devilstrand and hyperweave are bulkier than cloth.
	/// </summary>
	public static float Worn(ArmorRecommendation piece)
	{
		if (piece.ExistingThing != null)
		{
			return piece.ExistingThing.GetStatValue(CE_StatDefOf.WornBulk);
		}
		
		// The material Quartermaster reads the piece's armor for, so both come from the same one
		ThingDef? material = ArmorEvaluator.BestPossibleStats ? piece.BestPossibleStuffDef ?? piece.StuffDef : piece.StuffDef ?? piece.BestPossibleStuffDef;
		return piece.ArmorDef.GetStatValueAbstract(CE_StatDefOf.WornBulk, material);
	}
	
	/// <summary>Bulk a pawn can carry on top of their own while wearing a piece.</summary>
	public static float Added(ArmorRecommendation piece) => piece.ArmorDef.equippedStatOffsets.GetStatOffsetFromList(CE_StatDefOf.CarryBulk);
	
	/// <summary>
	/// What a piece leaves less of for everything else, the way CE works out whether it can be
	/// put on at all. Power armor is the bulkiest there is, but carries most of that itself,
	/// and a backpack gives more than it takes.
	/// </summary>
	public static float Cost(ArmorRecommendation piece) => Worn(piece) - Added(piece);
	
	public static float Cost(IEnumerable<ArmorRecommendation> set) => set.Sum(Cost);
}
