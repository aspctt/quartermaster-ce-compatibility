// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// Who every gun is scored for, and what they shoot at. Combat Extended works hit chances out
/// from the shooter, the weapon and the conditions together, so a gun has none of its own.
/// </summary>
public static class ReferenceShooter
{
	//// Constants
	
	/// <summary>Weapon handling, which CE takes from the shooting accuracy stat, at Shooting 10.</summary>
	public const float WEAPON_HANDLING = 2.5f;
	
	/// <summary>Aiming accuracy at Shooting 10.</summary>
	public const float AIMING_ACCURACY = 0.8f;
	
	/// <summary>Handling at which a weapon stops swaying, which is also CE's limit for the stat.</summary>
	public const float STEADY_HANDLING = 4.5f;
	
	/// <summary>
	/// How wide a standing human is to a shot, in cells. CE gives them a box of half a cell by
	/// half a cell and measures it corner to corner.
	/// </summary>
	public const float TARGET_WIDTH = 0.7071068f;
	
	/// <summary>How tall a standing human is, in cells.</summary>
	public const float TARGET_HEIGHT = 1f;
	
	/// <summary>
	/// How much darker than full daylight it is, from 0 to 1. In perfect light CE has no error
	/// in judging the distance at all, which would leave good sights worth little.
	/// </summary>
	public const float DARKNESS = 0.2f;
	
	/// <summary>
	/// Distance the time to take aim is counted for, in cells. It grows with the distance, and
	/// this is the average of the four ranges Quartermaster rates weapons at.
	/// </summary>
	public const float AIMING_DISTANCE = 20f;
	
	/// <summary>Gravity CE's own hit chance readout works with.</summary>
	public const float GRAVITY = 9.8f;
}
