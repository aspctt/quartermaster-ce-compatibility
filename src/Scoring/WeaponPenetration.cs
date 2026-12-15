// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Runtime.CompilerServices;
using Quartermaster;
using UnityEngine;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// The full penetration of the weapons Quartermaster lists. Its own field has room for one
/// number, which holds the sharp one, so both are kept here beside it. The entries go away
/// together with the weapons they belong to each time the list is made anew.
/// </summary>
public static class WeaponPenetration
{
	//// References and State
	
	private static readonly ConditionalWeakTable<WeaponRecommendation, StrongBox<Penetration>> penetrations = new();
	
	//// Public API
	
	public static void Set(WeaponRecommendation weapon, Penetration penetration)
	{
		penetrations.AddOrUpdate(weapon, new StrongBox<Penetration>(penetration));
		weapon.ArmorPenetration = penetration.Sharp;
	}
	
	/// <summary>The penetration set for a weapon, or Quartermaster's own number as sharp if none was.</summary>
	public static Penetration Of(WeaponRecommendation weapon)
	{
		return penetrations.TryGetValue(weapon, out StrongBox<Penetration>? penetration)
			? penetration.Value
			: new Penetration(weapon.ArmorPenetration, 0f);
	}
	
	// The readers below stand in for Quartermaster's reads of its own field
	
	/// <summary>The share of armor a weapon gets through, for scoring.</summary>
	public static float Share(WeaponRecommendation weapon) => Of(weapon).Share;
	
	/// <summary>
	/// What the penetration column sorts by: sharp, and blunt between weapons that are equal
	/// in that. No blunt penetration is high enough to count for a tenth of a millimeter here.
	/// </summary>
	public static float Order(WeaponRecommendation weapon) => Of(weapon).Sharp + Of(weapon).Blunt / 10000f;
	
	/// <summary>
	/// The larger of the two, where Quartermaster asks whether there is anything to show. Clubs
	/// and explosives have no sharp penetration at all.
	/// </summary>
	public static float Largest(WeaponRecommendation weapon) => Mathf.Max(Of(weapon).Sharp, Of(weapon).Blunt);
	
	/// <summary>Both values as text, for the places that name the units themselves.</summary>
	public static string Print(WeaponRecommendation weapon) => Of(weapon).ToString();
}
