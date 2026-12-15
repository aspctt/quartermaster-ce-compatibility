// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Quartermaster;
using QuartermasterCECompat.Scoring;
using UnityEngine;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// The body diagram in Combat Extended's units, with the room the set takes up below it. That line
/// shows when a set stopped growing because it ran out of bulk rather than out of slots.
/// </summary>
[HarmonyPatch(typeof(MainTabWindow_BestArmor), "DrawBodyDiagram")]
public static class Patch_BestArmor_DrawBodyDiagram
{
	//// Constants
	
	// The lowest box of the diagram ends 154 pixels below its top
	private const float BULK_TOP = 156f;
	private const float BULK_HEIGHT = 16f;
	
	private static readonly Color WITHIN_BUDGET = new(0.7f, 0.7f, 0.75f);
	private static readonly Color OVER_BUDGET = new(0.85f, 0.45f, 0.4f);
	
	//// Private Functions
	
	// The tooltip reads a region's totals from a tuple of sharp, blunt and heat
	private static bool IsHeatTotal(CodeInstruction value) => value.operand is FieldInfo { Name: "Item3" };
	
	//// Event Wiring
	
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> OnDraw(IEnumerable<CodeInstruction> instructions)
	{
		// A region's sharp total is printed in a tall or a short box, then the cap, sharp and
		// blunt in its tooltip. Heat, the last of them, stays a percentage.
		List<CodeInstruction> code = instructions.ToList();
		CodeEdits.SwapPercent(code, value => !IsHeatTotal(value), CodeEdits.Ours(typeof(ArmorText), nameof(ArmorText.Number)), expected: 5);
		CodeEdits.SwapText(code, "QM_AtCap", "QuartermasterCE_AtCap");
		CodeEdits.SwapText(code, "QM_Tip_BodyPartArmor", "QuartermasterCE_BodyPartArmorTip");
		return code;
	}
	
	[HarmonyPostfix]
	public static void OnDrawn(Rect rect, List<ArmorRecommendation>? set)
	{
		if (set == null || rect.height < BULK_TOP + BULK_HEIGHT)
		{
			return;
		}
		
		// Work out the line
		// With a limit, the share of the budget the set takes. Without one, how much less the
		// pawn can carry, which a heavy bandolier can make negative.
		bool isLimited = CompatMod.Settings is { isBulkLimited: true };
		float total = isLimited ? ApparelBulk.BudgetCost(set) : ApparelBulk.Cost(set);
		float budget = CompatMod.Settings?.wornBulkBudget ?? CompatSettings.DEFAULT_WORN_BULK_BUDGET;
		string text = isLimited
			? "QuartermasterCE_SetBulkOfBudget".Translate(total.ToString("F1"), budget.ToString("F1"))
			: "QuartermasterCE_SetBulk".Translate(total.ToString("F1"));
		
		// Draw it, and leave the interface's font, anchor and color as they were
		GameFont font = Text.Font;
		TextAnchor anchor = Text.Anchor;
		Color color = GUI.color;
		Text.Font = GameFont.Tiny;
		Text.Anchor = TextAnchor.MiddleCenter;
		GUI.color = isLimited && total > budget ? OVER_BUDGET : WITHIN_BUDGET;
		Rect row = new(rect.x, rect.y + BULK_TOP, rect.width, BULK_HEIGHT);
		Widgets.Label(row, text);
		TooltipHandler.TipRegionByKey(row, isLimited ? "QuartermasterCE_SetBulkLimitedTip" : "QuartermasterCE_SetBulkUnlimitedTip");
		GUI.color = color;
		Text.Anchor = anchor;
		Text.Font = font;
	}
}
