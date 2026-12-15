// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Reflection;
using HarmonyLib;
using Quartermaster;

namespace QuartermasterCECompat.Patches;

/// <summary>The fields of Quartermaster's recommendations whose meaning Combat Extended changes.</summary>
public static class QuartermasterFields
{
	//// Constants
	
	public static readonly FieldInfo SHARP_RATING = AccessTools.Field(typeof(ArmorRecommendation), nameof(ArmorRecommendation.SharpRating));
	public static readonly FieldInfo BLUNT_RATING = AccessTools.Field(typeof(ArmorRecommendation), nameof(ArmorRecommendation.BluntRating));
	public static readonly FieldInfo ARMOR_PENETRATION = AccessTools.Field(typeof(WeaponRecommendation), nameof(WeaponRecommendation.ArmorPenetration));
}
