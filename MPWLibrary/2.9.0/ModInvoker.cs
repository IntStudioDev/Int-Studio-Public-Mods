using System;
using System.IO;
using System.Collections.Generic;

using UnityEngine;

namespace MPW
{
	internal static class ModInvoker
	{
		private static Type _EntryPointType;
		private const System.Reflection.BindingFlags _INVOKE_METHOD_FLAG = System.Reflection.BindingFlags.InvokeMethod;

		public static void OnLoad()
		{
			const string buildDirName = "build";
			const string modDllName = "MPW Library.dll";
			const string entryPoint = "MPW.Mod";


			ModMetaData meta = ModAPI.Metadata;
			string modAssemblyPath = Path.Combine(meta.MetaLocation, buildDirName, modDllName);

			Type assemblyType = Type.GetType("System.Reflection.Assembly");
			Type fileType = Type.GetType("System.IO.File");

			object assembly;
			try
			{
				assembly = loadAssemblyFromFile(modAssemblyPath);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to load \"{meta.Name}\" mod assembly: {ex}");
			}
			_EntryPointType = (Type)assemblyType.InvokeMember("GetType", _INVOKE_METHOD_FLAG, null, assembly, new object[]
			{
				entryPoint,
				true
			});

			_EntryPointType.InvokeMember("OnLoad", _INVOKE_METHOD_FLAG, null, null, null);

			ObsoleteAPIBridge.Initialize(assemblyType, assembly);
			return;

			object loadAssemblyFromFile(string path)
			{
			 	return assemblyType.InvokeMember("LoadFrom", _INVOKE_METHOD_FLAG, null, null, new object[]
				{
					path
				});
			}
		}

		public static void Main() => _EntryPointType.InvokeMember("Main", _INVOKE_METHOD_FLAG, null, null, null);
	}
}
