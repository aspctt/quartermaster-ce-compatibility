// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Prints the numbers Combat Extended gives a new unit. The functions that stand in for the
/// game's own percentages take the same arguments, so a call can be swapped without touching
/// anything around it.
/// </summary>
public static class ArmorText
{
	//// References and State
	
	private static bool isRatingAnnounced;
	
	//// Public API
	
	/// <summary>A rating without its unit, which the column header or tooltip around it names.</summary>
	public static string Number(float rating, string format) => rating.ToString("F1");
	
	/// <summary>
	/// Says that the next value <see cref="PrintAnnounced"/> gets is an armor rating. The pin
	/// picker prints ratings and heat through one shared function, which cannot tell them apart.
	/// </summary>
	public static float Announce(float rating)
	{
		isRatingAnnounced = true;
		return rating;
	}
	
	/// <summary>An announced rating as a number, and anything else as the percentage it was.</summary>
	public static string PrintAnnounced(float value, string format)
	{
		bool isRating = isRatingAnnounced;
		isRatingAnnounced = false;
		return isRating ? Number(value, format) : value.ToStringPercent(format);
	}
}
