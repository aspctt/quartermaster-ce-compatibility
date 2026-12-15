// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using RimWorld;
using Verse;

// The members of Quartermaster the mod uses, for compiling it on GitHub. See the project file.
// Members the mod reaches only by name, private ones included, need not be here.
namespace Quartermaster;

public enum WeaponTypeCategory
{
	Melee,
	Ranged,
	Thrown,
	Grenade,
	Launcher,
}

public class ArmorRecommendation
{
	public ThingDef ArmorDef;
	public ThingDef StuffDef;
	public ThingDef BestPossibleStuffDef;
	public float SharpRating;
	public float BluntRating;
	public Thing ExistingThing;
}

public class WeaponRecommendation
{
	public ThingDef WeaponDef;
	public float Score;
	public bool IsRanged;
	public float Damage;
	public float ArmorPenetration;
	public float AccTouch;
	public float AccShort;
	public float AccMedium;
	public float AccLong;
	public float BaseDps;
	public float MinRange;
	public float Warmup;
}

public static class ArmorEvaluator
{
	public const float WeaponApWeight = 0.75f;
	public const float BandTouch = 3f;
	public const float BandShort = 12f;
	public const float BandMedium = 25f;
	public const float BandLong = 40f;
	
	public static float ArmorCap;
	public static bool BestPossibleStats;
	
	public static float ComputeScore(ArmorRecommendation rec) => throw null;
	public static void ApplyScoreBands(WeaponRecommendation rec) => throw null;
	public static WeaponTypeCategory GetWeaponTypeCategory(ThingDef def) => throw null;
	public static bool IsThrownWeapon(ThingDef def) => throw null;
	public static List<WeaponRecommendation> GetAllWeaponRecommendations(Map map) => throw null;
}

public static class EnforcementManager
{
	public static bool IsEnforced(ThingDef def) => throw null;
}

public static class ExclusionDetectors
{
}

public abstract class Dialog_SetItemPicker : Window
{
}

public abstract class MainTabWindow_BestArmor : MainTabWindow
{
	public void ExternalRefresh() => throw null;
}
