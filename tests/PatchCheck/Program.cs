// SPDX-License-Identifier: MIT
// Copyright (c) 2026 aspctt

//// Dependencies

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using HarmonyLib;

namespace QuartermasterCECompat.PatchCheck;

/// <summary>
/// Applies every patch to the installed Quartermaster, outside the game. Harmony compiles each
/// patched method as it does in the game, so a Quartermaster update that moved something, a
/// misspelled name and a transpiler that leaves broken code behind all fail here.
/// </summary>
public static class Program
{
	//// Constants
	
	private static readonly string[] SEARCH_PATHS = typeof(Program).Assembly
		.GetCustomAttributes<AssemblyMetadataAttribute>()
		.Where(metadata => metadata.Key == "SearchPath")
		.Select(metadata => metadata.Value!)
		.ToArray();
	
	//// Private Functions
	
	private static Assembly? FindAssembly(AssemblyLoadContext context, AssemblyName name)
	{
		string? path = SEARCH_PATHS.Select(folder => Path.Combine(folder, name.Name + ".dll")).FirstOrDefault(File.Exists);
		return path == null ? null : context.LoadFromAssemblyPath(Path.GetFullPath(path));
	}
	
	private static Exception Innermost(Exception exception) => exception.InnerException == null ? exception : Innermost(exception.InnerException);
	
	private static bool TryApply(Harmony harmony, Type patch)
	{
		try
		{
			List<MethodInfo>? patched = harmony.CreateClassProcessor(patch).Patch();
			if (patched is not { Count: > 0 })
			{
				Console.WriteLine($"FAIL  {patch.Name}: patched nothing");
				return false;
			}
			Console.WriteLine($"ok    {patch.Name} ({patched.Count})");
			return true;
		}
		catch (Exception exception)
		{
			Console.WriteLine($"FAIL  {patch.Name}: {Innermost(exception)}");
			return false;
		}
	}
	
	//// Public API
	
	public static int Main()
	{
		AssemblyLoadContext.Default.Resolving += FindAssembly;
		Assembly mod = AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName("QuartermasterCECompat"));
		Type list = mod.GetType("QuartermasterCECompat.Patches.PatchList", throwOnError: true)!;
		Type[] patches = new[] { "SCORING", "DISPLAY" }.SelectMany(name => (Type[])list.GetField(name)!.GetValue(null)!).ToArray();
		
		// Apply them in the order the mod does
		Harmony harmony = new("aspctt.quartermastercecompatibility.patchcheck");
		int failures = patches.Count(patch => !TryApply(harmony, patch));
		
		// A patch class nobody listed would never be applied in the game either
		foreach (Type type in mod.GetTypes().Where(type => type.IsDefined(typeof(HarmonyPatch))).Except(patches))
		{
			Console.WriteLine($"FAIL  {type.Name} is not in the patch list");
			failures++;
		}
		
		Console.WriteLine(failures == 0 ? "All patches apply." : $"{failures} failed.");
		return failures == 0 ? 0 : 1;
	}
}
