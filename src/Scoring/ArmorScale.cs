// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using UnityEngine;

namespace QuartermasterCECompat.Scoring;

/// <summary>
/// Translates Combat Extended's absolute armor and penetration numbers back onto the scale
/// Quartermaster's weights expect.
///
/// CE states sharp armor in mm RHA and blunt armor in MPa, where vanilla uses fractions of
/// incoming damage. Dividing by what a typical enemy brings gives the share of an attack a
/// piece stops, or of their armor a weapon gets through. That is what vanilla's numbers say
/// too, so Quartermaster's own weights keep their meaning. Heat armor is still a fraction
/// under CE and needs nothing.
/// </summary>
public static class ArmorScale
{
	//// Constants
	
	/// <summary>
	/// Sharp armor a body region needs, in mm RHA. Past roughly this much it stops common
	/// industrial rounds, and more of it there buys little. It takes the place of
	/// Quartermaster's 200%, which read as 2 mm RHA would be a quarter of what a steel flak vest has.
	/// </summary>
	public const float DEFAULT_REGION_CAP = 20f;
	
	//// Private Functions
	
	private static float ReferenceSharp => CompatMod.Settings?.referenceSharp ?? CompatSettings.DEFAULT_REFERENCE_SHARP;
	
	private static float ReferenceBlunt => CompatMod.Settings?.referenceBlunt ?? CompatSettings.DEFAULT_REFERENCE_BLUNT;
	
	//// Public API
	
	/// <summary>Sharp armor or penetration as a share of the typical enemy's.</summary>
	public static float SharpShare(float millimeters) => millimeters / Mathf.Max(0.01f, ReferenceSharp);
	
	/// <summary>Blunt armor or penetration as a share of the typical enemy's.</summary>
	public static float BluntShare(float megapascals) => megapascals / Mathf.Max(0.01f, ReferenceBlunt);
	
	/// <summary>
	/// Blunt armor as the sharp armor that stops the same share of an attack. Quartermaster
	/// lets blunt armor raise a region's sharp cap, and MPa cannot be added to mm RHA.
	/// </summary>
	public static float BluntAsSharp(float megapascals) => BluntShare(megapascals) * ReferenceSharp;
}
