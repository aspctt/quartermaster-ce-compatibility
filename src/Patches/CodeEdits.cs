// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace QuartermasterCECompat.Patches;

/// <summary>
/// The few edits this mod makes inside Quartermaster's methods. Each finds its spot by the
/// field, text or call involved rather than by position, and throws when it does not find
/// exactly what it expects. A Quartermaster update that moves things around then turns into
/// one clear log line, instead of a number with the wrong unit next to it.
/// </summary>
public static class CodeEdits
{
	//// References and State
	
	private static readonly MethodInfo TO_STRING_PERCENT =
		AccessTools.Method(typeof(GenText), nameof(GenText.ToStringPercent), new[] { typeof(float), typeof(string) });
	
	//// Private Functions
	
	private static void Expect(int found, int expected, string what)
	{
		if (found != expected)
		{
			throw new InvalidOperationException($"expected {expected} of {what}, found {found}. Quartermaster has probably changed.");
		}
	}
	
	// Whether the value printed by the percentage call at this index was read by the given kind
	// of instruction. The compiler leaves "value, format text, call" next to each other.
	private static bool IsPercentOf(List<CodeInstruction> code, int index, Predicate<CodeInstruction> isValue)
	{
		return index >= 2
			&& code[index].Calls(TO_STRING_PERCENT)
			&& code[index - 1].opcode == OpCodes.Ldstr
			&& isValue(code[index - 2]);
	}
	
	//// Public API
	
	/// <summary>A static method of ours, for splicing in.</summary>
	public static MethodInfo Ours(Type type, string name)
	{
		return AccessTools.Method(type, name) ?? throw new MissingMethodException(type.FullName, name);
	}
	
	/// <summary>
	/// A local function of one of Quartermaster's methods. The compiler turns those into methods
	/// with a number in their name that can change with every build, so Harmony looks for the
	/// one the outer method uses.
	/// </summary>
	public static MethodInfo LocalFunction(Type type, string method, string function)
	{
		return AccessTools.LocalFunction(AccessTools.Method(type, method), function);
	}
	
	/// <summary>Replaces a text the method loads in one place.</summary>
	public static void SwapText(List<CodeInstruction> code, string original, string replacement)
	{
		List<CodeInstruction> loads = code.Where(instruction => instruction.Is(OpCodes.Ldstr, original)).ToList();
		Expect(loads.Count, 1, $"text \"{original}\"");
		loads[0].operand = replacement;
	}
	
	/// <summary>
	/// Passes the rectangle a text is drawn in through a function first. The compiler makes the
	/// rectangle right before it loads the text.
	/// </summary>
	public static void ConvertRectangleOf(List<CodeInstruction> code, string text, MethodInfo conversion)
	{
		int load = code.FindIndex(instruction => instruction.Is(OpCodes.Ldstr, text));
		bool isFound = load > 0 && code[load - 1].opcode == OpCodes.Newobj && code[load - 1].operand is ConstructorInfo { DeclaringType: var made } && made == typeof(Rect);
		Expect(isFound ? 1 : 0, 1, $"rectangles for \"{text}\"");
		code.Insert(load, new CodeInstruction(OpCodes.Call, conversion));
	}
	
	/// <summary>Passes every read of a field through a function that returns the value to use instead.</summary>
	public static void ConvertField(List<CodeInstruction> code, FieldInfo field, MethodInfo conversion, int expected)
	{
		int found = 0;
		for (int index = code.Count - 1; index >= 0; index--)
		{
			if (code[index].LoadsField(field))
			{
				code.Insert(index + 1, new CodeInstruction(OpCodes.Call, conversion));
				found++;
			}
		}
		Expect(found, expected, $"reads of {field.Name}");
	}
	
	/// <summary>
	/// Replaces every read of a field with a function that takes the object the field would
	/// have been read from.
	/// </summary>
	public static void ReplaceField(List<CodeInstruction> code, FieldInfo field, MethodInfo reader, int expected)
	{
		int found = 0;
		foreach (CodeInstruction instruction in code.Where(instruction => instruction.LoadsField(field)))
		{
			instruction.opcode = OpCodes.Call;
			instruction.operand = reader;
			found++;
		}
		Expect(found, expected, $"reads of {field.Name}");
	}
	
	/// <summary>
	/// Prints a value with one of our functions where Quartermaster prints it as a percentage.
	/// The function takes the same value and format text.
	/// </summary>
	public static void SwapPercent(List<CodeInstruction> code, Predicate<CodeInstruction> isValue, MethodInfo formatter, int expected)
	{
		int found = 0;
		for (int index = 0; index < code.Count; index++)
		{
			if (IsPercentOf(code, index, isValue))
			{
				code[index].operand = formatter;
				found++;
			}
		}
		Expect(found, expected, "percentages to replace");
	}
	
	/// <summary>
	/// Prints something about the whole object where Quartermaster prints one of its fields as
	/// a percentage. The function takes the object the field would have been read from.
	/// </summary>
	public static void SwapFieldPercent(List<CodeInstruction> code, FieldInfo field, MethodInfo formatter)
	{
		int found = 0;
		for (int index = code.Count - 1; index >= 0; index--)
		{
			if (!IsPercentOf(code, index, value => value.LoadsField(field)))
			{
				continue;
			}
			
			// The object is on the stack where the field was about to be read from it, so the
			// function can take its place and the format text is not needed any more.
			code[index - 2].opcode = OpCodes.Call;
			code[index - 2].operand = formatter;
			code.RemoveRange(index - 1, 2);
			found++;
		}
		Expect(found, 1, $"percentages of {field.Name}");
	}
	
	/// <summary>
	/// Passes what a call returned through a function before the method stores it. The call may
	/// sit in one branch of a condition, so the function goes in front of the store, where the
	/// branches have come together again.
	/// </summary>
	public static void FilterResult(List<CodeInstruction> code, MethodInfo call, MethodInfo filter, int expected)
	{
		int found = 0;
		for (int index = code.Count - 1; index >= 0; index--)
		{
			if (!code[index].Calls(call))
			{
				continue;
			}
			
			// Branches that jump to the store have to arrive at the function instead
			int store = code.FindIndex(index, instruction => instruction.IsStloc());
			Expect(store < 0 ? 0 : 1, 1, $"stored results of {call.Name}");
			code.Insert(store, new CodeInstruction(OpCodes.Call, filter).MoveLabelsFrom(code[store]));
			found++;
		}
		Expect(found, expected, $"calls to {call.Name}");
	}
	
	/// <summary>Hands the last argument of a call to a function as well, just before the call.</summary>
	public static void ShareLastArgument(List<CodeInstruction> code, MethodInfo call, MethodInfo listener, int expected)
	{
		int found = 0;
		for (int index = code.Count - 1; index >= 0; index--)
		{
			if (code[index].Calls(call))
			{
				code.Insert(index, new CodeInstruction(OpCodes.Dup).MoveLabelsFrom(code[index]));
				code.Insert(index + 1, new CodeInstruction(OpCodes.Call, listener));
				found++;
			}
		}
		Expect(found, expected, $"calls to {call.Name}");
	}
}
