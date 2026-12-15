// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using Quartermaster;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// What is left of the worn bulk budget while Quartermaster puts one set together.
///
/// Quartermaster fills every slot it can. Under Combat Extended that leaves a pawn no room for
/// ammo, and costs them melee hit chance, dodging and work speed. Its two set builders are
/// patched to run every piece past this once they know what it would be made of, and to report
/// each one they settle on.
/// </summary>
public sealed class BulkAllowance
{
	//// References and State
	
	// The builders weigh every candidate again for each piece they add, and a stat lookup is
	// too slow for that.
	private readonly Dictionary<ArmorRecommendation, float> costByPiece = new();
	private float remaining;
	
	// The allowance of the set being built, or null between sets and when bulk is not limited
	private static BulkAllowance? current;
	
	//// Private Functions
	
	private BulkAllowance(float budget)
	{
		remaining = budget;
	}
	
	private float CostOf(ArmorRecommendation piece)
	{
		if (!costByPiece.TryGetValue(piece, out float cost))
		{
			cost = ApparelBulk.BudgetCost(piece);
			costByPiece[piece] = cost;
		}
		return cost;
	}
	
	// Whether a piece can still be added. One that takes up no room always can, even after
	// pinned pieces, which go in regardless, have used up more than the whole budget.
	private bool HasRoomFor(ArmorRecommendation piece)
	{
		float cost = CostOf(piece);
		return cost <= 0f || cost <= remaining;
	}
	
	//// Public API
	
	/// <summary>Starts a fresh allowance for the set about to be built.</summary>
	public static void Begin()
	{
		CompatSettings? settings = CompatMod.Settings;
		current = settings is { isBulkLimited: true } ? new BulkAllowance(settings.wornBulkBudget) : null;
	}
	
	public static void End()
	{
		current = null;
	}
	
	/// <summary>Whether the set being built has room for a piece, which it always has without a limit.</summary>
	public static bool IsRoomFor(ArmorRecommendation piece) => current == null || current.HasRoomFor(piece);
	
	/// <summary>
	/// Takes a chosen piece off what is left. No piece adds to it, so a piece turned down for
	/// lack of room would still be turned down later.
	/// </summary>
	public static void Spend(ArmorRecommendation piece)
	{
		if (current != null)
		{
			current.remaining -= current.CostOf(piece);
		}
	}
}
