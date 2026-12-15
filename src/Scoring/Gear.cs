// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Linq;
using RimWorld;
using Verse;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// What to read a weapon's stats from: the real item when there is one, so its quality and
/// attachments count, and otherwise its def with the material it would be made from.
/// </summary>
public readonly struct Gear
{
	//// References and State
	
	private readonly Thing? item;
	private readonly ThingDef? material;
	
	public readonly ThingDef Def;
	
	/// <summary>The verb the weapon attacks with, or null when it has none of its own.</summary>
	public VerbProperties? PrimaryVerb => Def.Verbs.FirstOrDefault(verb => verb.isPrimary);
	
	//// Public API
	
	public Gear(Thing item)
	{
		this.item = item;
		material = item.Stuff;
		Def = item.def;
	}
	
	public Gear(ThingDef def, ThingDef? material)
	{
		item = null;
		this.material = material;
		Def = def;
	}
	
	/// <summary>Whether the weapon attacks the way the given verb does.</summary>
	public bool AttacksWith<T>() where T : Verb => typeof(T).IsAssignableFrom(PrimaryVerb?.verbClass);
	
	public float Stat(StatDef stat) => item != null ? item.GetStatValue(stat) : Def.GetStatValueAbstract(stat, material);
	
	/// <summary>Damage of one hit with a part of a melee weapon, its material and quality included.</summary>
	public float DamageOf(Tool tool)
	{
		// Materials weigh in by the kind of damage, and heat and a few others have no stat to
		// weigh them by
		DamageDef? damage = tool.VerbsProperties.FirstOrDefault()?.meleeDamageDef;
		if (damage?.armorCategory?.multStat == null)
		{
			damage = null;
		}
		return item != null ? tool.AdjustedBaseMeleeDamageAmount(item, damage) : tool.AdjustedBaseMeleeDamageAmount(Def, material, damage);
	}
	
	/// <summary>Seconds between hits with a part of a melee weapon.</summary>
	public float CooldownOf(Tool tool) => item != null ? tool.AdjustedCooldown(item) : tool.AdjustedCooldown(Def, material);
}
