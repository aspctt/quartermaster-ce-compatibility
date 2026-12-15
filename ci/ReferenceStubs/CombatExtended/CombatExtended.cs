// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using RimWorld;
using Verse;

// The members of Combat Extended the mod uses, for compiling it on GitHub. See the project file.
namespace CombatExtended;

public enum AimMode : byte
{
	AimedShot,
	SuppressFire,
	Snapshot,
}

public class AmmoDef : ThingDef
{
	public int ammoCount = 1;
}

public class AmmoLink
{
	public AmmoDef ammo;
	public ThingDef projectile;
}

public class AmmoSetDef : Def
{
	public List<AmmoLink> ammoTypes;
}

public static class AmmoUtility
{
	public static bool IsAmmoSystemActive(AmmoSetDef ammoSet) => throw null;
	public static float GetExplosionArmorPenetration(this ProjectileProperties projectile) => throw null;
}

public class Apparel_Shield : Apparel
{
}

public class BipodComp : ThingComp
{
	public bool IsSetUpRn;
	public CompProperties_BipodComp Props => throw null;
}

public static class CE_Math
{
	public static float CalculateHitPercent(float dist, float w, float h, float offset, float shotSpeed, float shotAngle, float swayDegrees, float spreadDegrees, float visibilityShift, float gravity) => throw null;
}

public static class CE_StatDefOf
{
	public static StatDef CarryBulk;
	public static StatDef CE_RangedWeapon_ReloadFactor;
	public static StatDef MagazineCapacity;
	public static StatDef MeleePenetrationFactor;
	public static StatDef ReloadTime;
	public static StatDef ShotSpread;
	public static StatDef SightsEfficiency;
	public static StatDef SwayFactor;
	public static StatDef WornBulk;
}

public static class CE_Utility
{
	public static float LightingRangeMultiplier(float range) => throw null;
}

public class CompAmmoUser : ThingComp
{
}

public class CompProperties_AmmoUser : CompProperties
{
	public AmmoSetDef ammoSet;
	public bool reloadOneAtATime;
}

public class CompProperties_BipodComp : CompProperties
{
	public float swayMult = 1f;
	public float swayPenalty = 1f;
}

public class CompProperties_ExplosiveCE : CompProperties
{
	public float damageAmountBase;
	public DamageDef explosiveDamageType;
}

public class CompProperties_FireModes : CompProperties
{
	public AimMode aiAimMode;
}

public class Controller : Mod
{
	public static Settings settings;
	
	public Controller(ModContentPack content) : base(content)
	{
	}
}

public class ProjectileCE : ThingWithComps
{
}

public class ProjectileCE_Explosive : ProjectileCE
{
}

public class ProjectilePropertiesCE : ProjectileProperties
{
	public float armorPenetrationSharp;
	public float armorPenetrationBlunt;
	public int pelletCount = 1;
	public float spreadMult = 1f;
	public List<SecondaryDamage> secondaryDamage;
}

public class SecondaryDamage
{
	public DamageDef def;
	public int amount;
	public float chance = 1f;
}

public class Settings : ModSettings
{
	public bool BipodMechanics => throw null;
	public bool FasterRepeatShots => throw null;
}

public class ToolCE : Tool
{
	public float armorPenetrationSharp;
	public float armorPenetrationBlunt;
}

public abstract class Verb_LaunchProjectileCE : Verb
{
}

public abstract class Verb_ShootCE : Verb_LaunchProjectileCE
{
}

public abstract class Verb_ShootCEOneUse : Verb_ShootCE
{
}

public abstract class Verb_MarkForArtillery : Verb_LaunchProjectileCE
{
}

public class VerbPropertiesCE : VerbProperties
{
	public int ammoConsumedPerShotCount = 1;
}
