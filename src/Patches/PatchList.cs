// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// Every patch this mod applies, in the order it applies them.
///
/// Where one patched function calls another, the called one comes first. Patching a function
/// compiles it, and the runtime copies short functions into the ones that call them as it does.
/// The Harmony mod updates those copies by default, but not when a player makes it fall back
/// to its older way of patching.
/// </summary>
public static class PatchList
{
	//// Constants
	
	/// <summary>The patches that change what Quartermaster recommends. All of them or none.</summary>
	public static readonly Type[] SCORING =
	{
		typeof(Patch_ArmorEvaluator_ArmorScores),
		typeof(Patch_ArmorEvaluator_ArmorStuffScore),
		typeof(Patch_ArmorEvaluator_HasUncappedRegion),
		typeof(Patch_BestArmor_ArmorCapInput),
		typeof(Patch_ArmorEvaluator_RunGreedy),
		typeof(Patch_ArmorEvaluator_RunPresetGreedy),
		typeof(Patch_ArmorEvaluator_ComputeMeleeDPS),
		typeof(Patch_ArmorEvaluator_WeaponStuffScore),
		typeof(Patch_ArmorEvaluator_ComputeRangedDPSA),
		typeof(Patch_ArmorEvaluator_IsThrownWeapon),
		typeof(Patch_ArmorEvaluator_GetWeaponTypeCategory),
		typeof(Patch_ArmorEvaluator_ApplyScoreBands),
		typeof(Patch_ArmorEvaluator_FillWeaponStats),
		typeof(Patch_ArmorEvaluator_BuildWeaponThingRec),
		typeof(Patch_ArmorEvaluator_GetAllWeaponRecommendations),
	};
	
	/// <summary>The patches that change how it is shown. Each stands on its own.</summary>
	public static readonly Type[] DISPLAY =
	{
		typeof(Patch_BestArmor_Constructor),
		typeof(Patch_BestArmor_DrawTitleRow),
		typeof(Patch_BestArmor_DrawColumnHeaders),
		typeof(Patch_BestArmor_DrawArmorRow),
		typeof(Patch_BestArmor_DrawBodyDiagram),
		typeof(Patch_BestArmor_BuildTooltip),
		typeof(Patch_BestArmor_WeaponColumns),
		typeof(Patch_BestArmor_DoWindowContents),
		typeof(Patch_BestArmor_FormatWeaponCell),
		typeof(Patch_BestArmor_WeaponSortValue),
		typeof(Patch_BestArmor_WeaponTooltip),
		typeof(Patch_BestArmor_WeaponBuffStats),
		typeof(Patch_SetItemPicker_PrintStat),
		typeof(Patch_SetItemPicker_DrawItemRow),
		typeof(Patch_ExclusionDetectors_Build),
	};
}
