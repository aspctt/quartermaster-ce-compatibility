// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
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
	/// How much less a pawn can carry while wearing a piece: its worn bulk less what it lets its
	/// wearer carry, the way CE works out whether it can be put on at all. Power armor is the
	/// bulkiest there is, but carries most of that itself, and a heavy bandolier or cataphract
	/// armor gives more than it takes.
	/// </summary>
	public static float Cost(ArmorRecommendation piece) => Worn(piece) - Added(piece);
	
	public static float Cost(IEnumerable<ArmorRecommendation> set) => set.Sum(Cost);
	
	/// <summary>
	/// What a piece takes out of the bulk budget: its cost, but never less than nothing. The
	/// room a heavy bandolier adds is kept for ammo rather than spent on more clothes.
	///
	/// Counted below zero, it also depended on when a preset reached the piece. The builder
	/// behind presets goes through the candidates in a fixed order, once for bonuses and once
	/// for armor, and in neither pass does it go back to a piece it turned down for lack of room
	/// once a bandolier makes some. A cold set came out with neither a parka nor an armor vest,
	/// and 9 bulk to spare.
	/// </summary>
	public static float BudgetCost(ArmorRecommendation piece) => Math.Max(0f, Cost(piece));
	
	public static float BudgetCost(IEnumerable<ArmorRecommendation> set) => set.Sum(BudgetCost);
}
