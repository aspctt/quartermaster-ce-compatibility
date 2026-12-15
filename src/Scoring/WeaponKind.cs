// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using CombatExtended;
using Quartermaster;
using Verse;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// Sorts weapons that fire the Combat Extended way into Quartermaster's kinds. Quartermaster
/// goes by the vanilla class each kind attacks with, none of which CE's are related to, so it
/// takes every grenade for a launcher and some launchers for guns.
/// </summary>
public static class WeaponKind
{
	//// Constants
	
	// One-use weapons with at least this range are fired rather than thrown. CE throws grenades
	// and javelins about 10 cells, and its shortest rocket launcher reaches 31.
	private const float SHORTEST_LAUNCHER_RANGE = 30f;
	
	//// Private Functions
	
	// Shaped charges do not explode by themselves in CE. Their blast is a part added to them.
	private static bool IsExplosive(Gear weapon)
	{
		ThingDef? round = RangedMath.ProjectileOf(weapon);
		return round != null && (RangedMath.IsAllBlast(round) || round.GetCompProperties<CompProperties_ExplosiveCE>() != null);
	}
	
	//// Public API
	
	/// <summary>The kind of a Combat Extended weapon, or null for one that does not fire the CE way.</summary>
	public static WeaponTypeCategory? Of(ThingDef def)
	{
		Gear weapon = new(def, null);
		if (!weapon.AttacksWith<Verb_LaunchProjectileCE>())
		{
			return null;
		}
		
		bool isOneUse = weapon.AttacksWith<Verb_ShootCEOneUse>();
		if (isOneUse && weapon.PrimaryVerb!.range < SHORTEST_LAUNCHER_RANGE)
		{
			return IsExplosive(weapon) ? WeaponTypeCategory.Grenade : WeaponTypeCategory.Thrown;
		}
		return isOneUse || IsExplosive(weapon) ? WeaponTypeCategory.Launcher : WeaponTypeCategory.Ranged;
	}
	
	/// <summary>
	/// Whether a "weapon" only marks targets for artillery, like Combat Extended's binoculars.
	/// It fires a dummy bullet without damage, so Quartermaster would list it as a gun that
	/// always hits. A rule for anything without damage would drop smoke grenades as well.
	/// </summary>
	public static bool IsSpotter(ThingDef def) => new Gear(def, null).AttacksWith<Verb_MarkForArtillery>();
}
