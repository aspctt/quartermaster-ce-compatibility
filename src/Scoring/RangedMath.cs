// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Collections.Generic;
using System.Linq;
using CombatExtended;
using Quartermaster;
using RimWorld;
using UnityEngine;
using Verse;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// What a gun does under Combat Extended, from the same stats and formulas CE fires it with.
/// Quartermaster reads the vanilla ones, which CE either leaves unset or gives a new meaning.
/// Recoil is left out, as it is in CE's own hit chance readout.
/// </summary>
public static class RangedMath
{
	//// Constants
	
	// Combat Extended's time to take aim, in seconds, at no distance and at the distance it
	// stops growing at
	private const float SHORTEST_AIM = 0.5f;
	private const float LONGEST_AIM = 4f;
	private const float LONGEST_AIM_DISTANCE = 100f;
	
	// How much of that time, and of the warmup, CE leaves when a pawn keeps firing at the same
	// target, and how much of the aiming even for the first burst
	private const float REPEATED_SHARE = 0.25f;
	private const float REPEATED_SUPPRESSING_SHARE = 0.1f;
	private const float FIRST_AIM_SHARE = 0.5f;
	
	// How much CE weighs darkness when it works out the error in judging the distance, and the
	// distance it counts the error against
	private const float DARKNESS_WEIGHT = 7f;
	private const float SIGHTING_DISTANCE = 50f;
	private const float WORST_SIGHTS = 0.02f;
	
	//// References and State
	
	/// <summary>The distances Quartermaster rates weapons at, in cells.</summary>
	public static readonly IReadOnlyList<float> RATED_RANGES = new[] { ArmorEvaluator.BandTouch, ArmorEvaluator.BandShort, ArmorEvaluator.BandMedium, ArmorEvaluator.BandLong };
	
	//// Private Functions
	
	// Whether something does damage that hurts. Smoke, firefoam and EMP do not, but come with
	// a number all the same: firefoam has one of 999999, to put out any fire.
	private static bool IsHarmful(DamageDef? damage) => damage is { harmsHealth: true };
	
	// Extra damage some rounds do on a hit, such as charged ones. CE rolls for each in turn and
	// stops at the first that fails, so a later one needs all before it to have come through.
	private static float SecondaryDamage(ProjectilePropertiesCE projectile)
	{
		float total = 0f;
		float chance = 1f;
		foreach (SecondaryDamage extra in projectile.secondaryDamage ?? Enumerable.Empty<SecondaryDamage>())
		{
			chance *= Mathf.Clamp01(extra.chance);
			if (IsHarmful(extra.def))
			{
				total += extra.amount * chance;
			}
		}
		return total;
	}
	
	// How pawns fire this gun unless told otherwise: aimed, from the hip or to keep heads down
	private static AimMode AimModeOf(Gear gun) => gun.Def.GetCompProperties<CompProperties_FireModes>()?.aiAimMode ?? AimMode.Snapshot;
	
	// Seconds from an empty magazine to a full one. Guns loaded a round at a time go through
	// CE's reload once for each round.
	private static float ReloadSeconds(Gear gun)
	{
		CompProperties_AmmoUser magazine = gun.Def.GetCompProperties<CompProperties_AmmoUser>();
		float step = gun.Stat(CE_StatDefOf.ReloadTime) * gun.Stat(CE_StatDefOf.CE_RangedWeapon_ReloadFactor);
		if (!magazine.reloadOneAtATime)
		{
			return step;
		}
		
		int roundsPerStep = Math.Max(1, magazine.ammoSet?.ammoTypes?.FirstOrDefault()?.ammo?.ammoCount ?? 1);
		return step * Mathf.Ceil(gun.Stat(CE_StatDefOf.MagazineCapacity) / roundsPerStep);
	}
	
	private static int ShotsPerBurst(Gear gun) => Math.Max(1, gun.PrimaryVerb?.burstShotCount ?? 1);
	
	// Shots until the gun has to be reloaded, or zero for one without a magazine
	private static float ShotsPerMagazine(Gear gun)
	{
		int roundsPerShot = Math.Max(1, (gun.PrimaryVerb as VerbPropertiesCE)?.ammoConsumedPerShotCount ?? 1);
		return gun.Def.HasComp<CompAmmoUser>() ? Mathf.Ceil(Mathf.Floor(gun.Stat(CE_StatDefOf.MagazineCapacity)) / roundsPerShot) : 0f;
	}
	
	// Whether CE lets pawns keep this gun up between bursts. Bows are drawn anew for every arrow.
	private static bool IsFasterRepeated(Gear gun)
	{
		return Controller.settings.FasterRepeatShots
			&& gun.AttacksWith<Verb_ShootCE>()
			&& (!gun.Def.HasComp<CompAmmoUser>() || ShotsPerMagazine(gun) > 0f);
	}
	
	// Bursts until the pawn has to start over with a full warmup, which is after a reload. The
	// next grenade is another weapon, so every one is the first.
	private static float BurstsInARow(Gear gun)
	{
		if (gun.AttacksWith<Verb_ShootCEOneUse>())
		{
			return 1f;
		}
		return gun.Def.HasComp<CompAmmoUser>() ? Mathf.Max(1f, ShotsPerMagazine(gun) / ShotsPerBurst(gun)) : float.PositiveInfinity;
	}
	
	// The share of a reload each shot has to carry, in seconds
	private static float ReloadSecondsPerShot(Gear gun)
	{
		float shots = ShotsPerMagazine(gun);
		return shots > 0f ? ReloadSeconds(gun) / shots : 0f;
	}
	
	//// Public API
	
	/// <summary>
	/// The projectile a gun is scored with. CE guns fire what they are loaded with, so this is
	/// the first round of their ammo set, the one CE loads by default. With CE's ammo system
	/// switched off, or no ammo set, they fire the projectile of their verb as in vanilla.
	/// </summary>
	public static ThingDef? ProjectileOf(Gear gun)
	{
		AmmoSetDef? ammoSet = gun.Def.GetCompProperties<CompProperties_AmmoUser>()?.ammoSet;
		ThingDef? round = ammoSet?.ammoTypes?.FirstOrDefault(link => link.projectile != null)?.projectile;
		ThingDef? unloaded = gun.PrimaryVerb?.defaultProjectile;
		return AmmoUtility.IsAmmoSystemActive(ammoSet) ? round ?? unloaded : unloaded ?? round;
	}
	
	/// <summary>
	/// Whether a round only does damage by exploding. Others hit what they were aimed at first,
	/// even if they explode after that.
	/// </summary>
	public static bool IsAllBlast(ThingDef round) => typeof(ProjectileCE_Explosive).IsAssignableFrom(round.thingClass);
	
	/// <summary>Damage of one shot that hits, with all of its pellets.</summary>
	public static float DamagePerShot(Gear gun)
	{
		ThingDef? round = ProjectileOf(gun);
		if (round?.projectile is not { } projectile)
		{
			return 0f;
		}
		
		float damage = IsHarmful(projectile.damageDef) ? projectile.GetDamageAmount(gun.Stat(StatDefOf.RangedWeapon_DamageMultiplier), null) : 0f;
		if (round.GetCompProperties<CompProperties_ExplosiveCE>() is { } blast && IsHarmful(blast.explosiveDamageType))
		{
			damage += blast.damageAmountBase;
		}
		if (projectile is not ProjectilePropertiesCE extended)
		{
			return damage;
		}
		return (damage + (IsAllBlast(round) ? 0f : SecondaryDamage(extended))) * Math.Max(1, extended.pelletCount);
	}
	
	/// <summary>Penetration of the round the gun is scored with.</summary>
	public static Penetration PenetrationOf(Gear gun)
	{
		ThingDef? round = ProjectileOf(gun);
		if (round?.projectile is not { } projectile)
		{
			return default;
		}
		
		// Blasts have no sharp penetration, and the gun they came from does not add to them
		if (IsAllBlast(round))
		{
			return new Penetration(0f, Mathf.Max(0f, projectile.GetExplosionArmorPenetration()));
		}
		
		// A gun nobody made a Combat Extended patch for only has a vanilla fraction, which gets
		// through next to nothing of CE's armor
		return projectile is ProjectilePropertiesCE extended
			? new Penetration(extended.armorPenetrationSharp, extended.armorPenetrationBlunt) * gun.Stat(StatDefOf.RangedWeapon_ArmorPenetrationMultiplier)
			: default;
	}
	
	/// <summary>
	/// Seconds before a burst, with the time to take aim, on average while a pawn keeps firing.
	/// CE makes them take the full time once and then shortens it until the next reload, unless
	/// that is switched off in its settings.
	/// </summary>
	public static float WarmupSeconds(Gear gun)
	{
		AimMode mode = AimModeOf(gun);
		float warmup = (gun.PrimaryVerb?.warmupTime ?? 0f) * gun.Stat(StatDefOf.RangedWeapon_WarmupMultiplier);
		float aim = mode == AimMode.AimedShot ? Mathf.Lerp(SHORTEST_AIM, LONGEST_AIM, ReferenceShooter.AIMING_DISTANCE / LONGEST_AIM_DISTANCE) : 0f;
		if (!IsFasterRepeated(gun))
		{
			return warmup + aim;
		}
		
		float first = warmup + aim * FIRST_AIM_SHARE;
		float repeated = (warmup + aim) * (mode == AimMode.SuppressFire ? REPEATED_SUPPRESSING_SHARE : REPEATED_SHARE);
		return repeated + (first - repeated) / BurstsInARow(gun);
	}
	
	/// <summary>
	/// Damage per second if every shot hits, kept up long enough for reloads to count. Without
	/// those, a single-shot rifle and a belt-fed gun cannot be compared.
	/// </summary>
	public static float SustainedDps(Gear gun)
	{
		if (gun.PrimaryVerb is not { } verb)
		{
			return 0f;
		}
		
		int shots = ShotsPerBurst(gun);
		float seconds = WarmupSeconds(gun)
			+ gun.Stat(StatDefOf.RangedWeapon_Cooldown)
			+ ((shots - 1) * verb.ticksBetweenBurstShots).TicksToSeconds()
			+ shots * ReloadSecondsPerShot(gun);
		return seconds > 0f ? DamagePerShot(gun) * shots / seconds : 0f;
	}
	
	/// <summary>
	/// Whether a weapon's whole reach lies between two of the distances Quartermaster rates
	/// weapons at, and the one just short of it if so. CE's frag grenades are thrown 4 to 10
	/// cells, and rated at 3 and 12 they would not reach anything.
	/// </summary>
	public static bool IsBetweenRatedRanges(Gear gun, out int closest)
	{
		closest = -1;
		if (gun.PrimaryVerb is not { } verb || RATED_RANGES.Any(range => range >= verb.minRange && range <= verb.range))
		{
			return false;
		}
		
		closest = RATED_RANGES.Count(range => range < verb.minRange) - 1;
		return closest >= 0;
	}
	
	/// <summary>
	/// Hit chances at the rated distances, with zero for those out of reach. A weapon between two
	/// of them is rated at its shortest range, in place of the one just short of that.
	/// </summary>
	public static float[] HitChances(Gear gun)
	{
		float[] chances = RATED_RANGES.Select(range => HitChance(gun, range)).ToArray();
		if (IsBetweenRatedRanges(gun, out int closest))
		{
			chances[closest] = HitChance(gun, gun.PrimaryVerb!.minRange);
		}
		return chances;
	}
	
	/// <summary>Chance that the reference shooter hits a standing human this many cells away.</summary>
	public static float HitChance(Gear gun, float distance)
	{
		if (gun.PrimaryVerb is not { } verb || distance < verb.minRange || distance > verb.range)
		{
			return 0f;
		}
		if (ProjectileOf(gun)?.projectile is not { speed: > 0f } projectile)
		{
			return 0f;
		}
		
		// Work out how far the weapon wanders, in degrees
		float sights = gun.Stat(CE_StatDefOf.SightsEfficiency);
		float sway = (ReferenceShooter.STEADY_HANDLING - ReferenceShooter.WEAPON_HANDLING) * gun.Stat(CE_StatDefOf.SwayFactor);
		if (AimModeOf(gun) == AimMode.AimedShot)
		{
			sway *= (1f - ReferenceShooter.AIMING_ACCURACY) / Mathf.Max(1f, sights);
		}
		float spread = gun.Stat(CE_StatDefOf.ShotSpread) * ((projectile as ProjectilePropertiesCE)?.spreadMult ?? 1f);
		
		// Work out the error in judging the distance, in cells
		float darkness = ReferenceShooter.DARKNESS * DARKNESS_WEIGHT * CE_Utility.LightingRangeMultiplier(distance);
		float distanceError = darkness * (distance / SIGHTING_DISTANCE / Mathf.Max(WORST_SIGHTS, sights)) * (2f - ReferenceShooter.AIMING_ACCURACY);
		
		// The shot angle is left at level, as CE's own readout leaves it
		return Mathf.Clamp01(CE_Math.CalculateHitPercent(
			distance,
			ReferenceShooter.TARGET_WIDTH,
			ReferenceShooter.TARGET_HEIGHT,
			ReferenceShooter.TARGET_HEIGHT / 2f,
			projectile.speed,
			0f,
			sway,
			spread,
			distanceError,
			ReferenceShooter.GRAVITY
		));
	}
}
