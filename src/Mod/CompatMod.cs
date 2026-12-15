// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using UnityEngine;
using Verse;

namespace QuartermasterCECompat;

/// <summary>Mod entry point, which owns the settings and their window.</summary>
public class CompatMod : Verse.Mod
{
	//// References and State
	
	private readonly CompatSettings settings;
	
	/// <summary>The mod's settings, or null before RimWorld has created the mod.</summary>
	public static CompatSettings? Settings { get; private set; }
	
	//// Private Functions
	
	private static float RoundToHalf(float value) => Mathf.Round(value * 2f) / 2f;
	
	// Draws a slider with its value in the label above it and an explanation on hover
	private static float DrawSlider(Listing_Standard listing, string key, float value, float minimum, float maximum)
	{
		listing.Label(key.Translate(value.ToString("F1")), tooltip: (key + "Tip").Translate());
		return RoundToHalf(listing.Slider(value, minimum, maximum));
	}
	
	//// Public API
	
	public CompatMod(ModContentPack content) : base(content)
	{
		settings = GetSettings<CompatSettings>();
		Settings = settings;
	}
	
	//// Event Wiring
	
	public override string SettingsCategory() => "Quartermaster-CE Compatibility";
	
	public override void DoSettingsWindowContents(Rect inRect)
	{
		Listing_Standard listing = new();
		listing.Begin(inRect);
		
		// Draw the bulk budget
		listing.CheckboxLabeled("QuartermasterCE_LimitBulk".Translate(), ref settings.isBulkLimited, "QuartermasterCE_LimitBulkTip".Translate());
		if (settings.isBulkLimited)
		{
			settings.wornBulkBudget = DrawSlider(listing, "QuartermasterCE_BulkBudget", settings.wornBulkBudget, CompatSettings.MINIMUM_WORN_BULK_BUDGET, CompatSettings.MAXIMUM_WORN_BULK_BUDGET);
		}
		
		// Draw the threat that gear is scored against
		listing.GapLine();
		settings.referenceSharp = DrawSlider(listing, "QuartermasterCE_ReferenceSharp", settings.referenceSharp, CompatSettings.MINIMUM_REFERENCE_SHARP, CompatSettings.MAXIMUM_REFERENCE_SHARP);
		settings.referenceBlunt = DrawSlider(listing, "QuartermasterCE_ReferenceBlunt", settings.referenceBlunt, CompatSettings.MINIMUM_REFERENCE_BLUNT, CompatSettings.MAXIMUM_REFERENCE_BLUNT);
		listing.End();
	}
	
	public override void WriteSettings()
	{
		base.WriteSettings();
		if (Bootstrap.IsActive)
		{
			QuartermasterTab.Refresh();
		}
	}
}
