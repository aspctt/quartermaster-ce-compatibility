// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using Quartermaster;
using Verse;

namespace QuartermasterCECompat.Scoring;

/// <summary>Rates Quartermaster's weapons with what they do under Combat Extended.</summary>
public static class WeaponScores
{
	//// Private Functions
	
	private static void FillRanged(WeaponRecommendation weapon, Gear gear)
	{
		weapon.Damage = RangedMath.DamagePerShot(gear);
		weapon.BaseDps = RangedMath.SustainedDps(gear);
		weapon.Warmup = RangedMath.WarmupSeconds(gear);
		
		float[] chances = RangedMath.HitChances(gear);
		weapon.AccTouch = chances[0];
		weapon.AccShort = chances[1];
		weapon.AccMedium = chances[2];
		weapon.AccLong = chances[3];
		if (RangedMath.IsBetweenRatedRanges(gear, out int closest))
		{
			// Quartermaster only counts a distance the weapon's shortest range lets it fire at
			weapon.MinRange = RangedMath.RATED_RANGES[closest];
		}
	}
	
	//// Public API
	
	/// <summary>
	/// Replaces the numbers Combat Extended works out differently and scores the weapon again.
	/// A weapon from another mod that cannot be read keeps Quartermaster's numbers, since one
	/// odd weapon should not take the whole list down.
	/// </summary>
	public static void Apply(WeaponRecommendation weapon, Gear gear)
	{
		try
		{
			if (weapon.IsRanged)
			{
				WeaponPenetration.Set(weapon, RangedMath.PenetrationOf(gear));
				FillRanged(weapon, gear);
			}
			else
			{
				WeaponPenetration.Set(weapon, MeleeMath.PenetrationOf(gear));
				weapon.Score = MeleeMath.Dps(gear);
			}
			
			// Puts the numbers together into the scores Quartermaster ranks by
			ArmorEvaluator.ApplyScoreBands(weapon);
		}
		catch (Exception exception)
		{
			Log.WarningOnce($"[Quartermaster-CE] Could not rate {gear.Def.defName} with Combat Extended's numbers: {exception}", gear.Def.shortHash ^ 0x5CE);
		}
	}
}
