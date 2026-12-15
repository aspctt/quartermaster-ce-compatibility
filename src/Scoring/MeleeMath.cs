// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Linq;
using CombatExtended;
using RimWorld;
using Verse;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// Damage and penetration of melee weapons under Combat Extended. Both are averaged over the
/// parts of a weapon by how often each is used, the way CE's info card does it. CE gives every
/// part its own sharp and blunt penetration.
/// </summary>
public static class MeleeMath
{
	//// Private Functions
	
	private static float Average(Gear weapon, Func<Tool, float> value)
	{
		float chances = weapon.Def.tools?.Sum(tool => tool.chanceFactor) ?? 0f;
		return chances > 0f ? weapon.Def.tools!.Sum(tool => value(tool) * tool.chanceFactor) / chances : 0f;
	}
	
	//// Public API
	
	/// <summary>
	/// Damage per second for a wielder of average skill.
	///
	/// CE has a stat for this, but it leaves the material out unless there is a real item, and
	/// adds the wielder's skill if someone holds it. Weapons the colony could make, has in
	/// storage and carries would not be comparable, and no material would beat another.
	/// </summary>
	public static float Dps(Gear weapon) => Average(weapon, tool =>
	{
		float cooldown = weapon.CooldownOf(tool);
		return cooldown > 0f ? weapon.DamageOf(tool) / cooldown : 0f;
	});
	
	/// <summary>
	/// Penetration, which CE only puts on the info card and leaves at zero in the stat behind
	/// it. A weapon nobody made a CE patch for has none to speak of.
	/// </summary>
	public static Penetration PenetrationOf(Gear weapon)
	{
		float factor = weapon.Stat(CE_StatDefOf.MeleePenetrationFactor);
		return new Penetration(
			factor * Average(weapon, tool => (tool as ToolCE)?.armorPenetrationSharp ?? 0f),
			factor * Average(weapon, tool => (tool as ToolCE)?.armorPenetrationBlunt ?? 0f)
		);
	}
}
