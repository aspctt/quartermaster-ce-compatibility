// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using UnityEngine;

namespace QuartermasterCECompat.Scoring;

/// <summary>Armor penetration of an attack: sharp in mm RHA and blunt in MPa.</summary>
public readonly record struct Penetration(float Sharp, float Blunt)
{
	//// Public API
	
	public bool IsAny => Sharp > 0f || Blunt > 0f;
	
	/// <summary>
	/// How much of a typical enemy's armor the attack gets through, from 0 to 1, for ranking.
	/// It stands in for vanilla's penetration, which is a fraction as well.
	///
	/// An attack with sharp penetration is judged by that alone. Its blunt penetration only
	/// matters once armor has stopped it, and is so high on large calibers that it would
	/// outweigh everything else about the weapon. Getting through more than all of the armor
	/// gains nothing, so the share ends there.
	/// </summary>
	public float Share => Mathf.Clamp01(Sharp > 0f ? ArmorScale.SharpShare(Sharp) : ArmorScale.BluntShare(Blunt));
	
	/// <summary>Both values side by side, sharp first, as the weapon table shows them.</summary>
	public override string ToString() => IsAny ? $"{Sharp:F1} / {Blunt:F1}" : "-";
	
	public static Penetration operator *(Penetration penetration, float factor) => new(penetration.Sharp * factor, penetration.Blunt * factor);
	
	public static Penetration operator +(Penetration first, Penetration second) => new(first.Sharp + second.Sharp, first.Blunt + second.Blunt);
}
