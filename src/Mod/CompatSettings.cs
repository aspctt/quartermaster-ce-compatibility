// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using Verse;

namespace QuartermasterCECompat;

/// <summary>Persistent mod settings: the bulk budget and the threat armor is scored against.</summary>
public class CompatSettings : ModSettings
{
	//// Constants
	
	/// <summary>
	/// Out of a baseline human's 20 bulk, which the weapon in their hands and their inventory
	/// share. A rifle takes about another 10 in Combat Extended, which leaves 3 for ammo, some
	/// 150 rounds of 5.56. At 10 there was no room for any, and at 5 marine armor with its
	/// helmet no longer fit. Plate armor (10) and a hyperweave parka (8) need more, which the
	/// setting's tooltip says.
	/// </summary>
	public const float DEFAULT_WORN_BULK_BUDGET = 7f;
	
	// The enemy gear is scored against, as one value for what their attacks get through and for
	// what their armor stops. Armor-piercing rifle rounds and charge rifles get through about
	// 15 mm RHA, which is also about what recon armor stops. Rifle rounds hit with 34 MPa
	// behind them, and recon armor stops as much.
	public const float DEFAULT_REFERENCE_SHARP = 15f;
	public const float DEFAULT_REFERENCE_BLUNT = 34f;
	
	// Limits on the sliders. The references are divided by, so neither may reach zero.
	public const float MINIMUM_WORN_BULK_BUDGET = 1f;
	public const float MAXIMUM_WORN_BULK_BUDGET = 20f;
	public const float MINIMUM_REFERENCE_SHARP = 3f;
	public const float MAXIMUM_REFERENCE_SHARP = 40f;
	public const float MINIMUM_REFERENCE_BLUNT = 5f;
	public const float MAXIMUM_REFERENCE_BLUNT = 100f;
	
	//// References and State
	
	/// <summary>When set, recommended sets take up no more room than <see cref="wornBulkBudget"/>.</summary>
	public bool isBulkLimited = true;
	
	/// <summary>Bulk a recommended set may take away from what its wearer can carry.</summary>
	public float wornBulkBudget = DEFAULT_WORN_BULK_BUDGET;
	
	/// <summary>Sharp penetration and armor of the enemy gear is scored against, in mm RHA.</summary>
	public float referenceSharp = DEFAULT_REFERENCE_SHARP;
	
	/// <summary>The same for blunt, in MPa.</summary>
	public float referenceBlunt = DEFAULT_REFERENCE_BLUNT;
	
	//// Event Wiring
	
	public override void ExposeData()
	{
		// The labels are the ones the 1.6 version writes, so its settings still load.
		base.ExposeData();
		Scribe_Values.Look(ref isBulkLimited, "limitWornBulk", defaultValue: true);
		Scribe_Values.Look(ref wornBulkBudget, "wornBulkBudget", DEFAULT_WORN_BULK_BUDGET);
		Scribe_Values.Look(ref referenceSharp, "refSharpPen", DEFAULT_REFERENCE_SHARP);
		Scribe_Values.Look(ref referenceBlunt, "refBluntPen", DEFAULT_REFERENCE_BLUNT);
	}
}
