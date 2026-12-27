using System;
using System.Reflection;

using UnityEngine;

namespace MPW
{
	internal static partial class ObsoleteAPIBridge
	{
		public static void Initialize(Type assemblyType, object mpwAssembly)
		{
			if (assemblyType == null)
			{
				Debug.LogError($"{_TAG}: Argument {nameof(assemblyType)} must be not null.");
				return;
			}
			if (mpwAssembly == null)
			{
				Debug.LogError($"{_TAG}: Argument {nameof(mpwAssembly)} must be not null.");
				return;
			}

			MethodInfo getTypeMethod = assemblyType.GetMethod("GetType", BindingFlags.Public | BindingFlags.Instance, null, new Type[1]
			{
				typeof(string),
			}, null);
			if (getTypeMethod == null)
			{
				Debug.LogError($"{_TAG}: Method GetType(string) in assemble type ({assemblyType}) not found.");
				return;
			}

			const string typeName = "MPW.ObsoleteAPI.ObsoleteAPIBridge";
			_BridgeType = (Type)getTypeMethod.Invoke(mpwAssembly, new object[1] { typeName });
			if (_BridgeType == null)
			{
				Debug.LogError($"{_TAG}: Type {typeName} not found in mpw assembly.");
				return;
			}

			try
			{
				Resources.Initialize();
			}
			catch (Exception ex)
			{
				Debug.LogError($"{_TAG}: Failed to initialize obsolete MPW.{nameof(Resources)}: {ex}");
			}

			try
			{
				WindowManagerBehaviour.Initialize();
			}
			catch (Exception ex)
			{
				Debug.LogError($"{_TAG}: Failed to initialize obsolete MPW.{nameof(WindowManagerBehaviour)}: {ex}");
			}
		}

		public static Type GetType(string fullTypeName)
		{
			if (fullTypeName.StartsWith(_BridgeType.FullName, StringComparison.OrdinalIgnoreCase))
			{
				return GetBridgeTypeInternal(fullTypeName.Remove(0, _BridgeType.FullName.Length + 1));
			}

			Type type = _BridgeType.Assembly.GetType(fullTypeName);
			if (type == null)
			{
				throw new TypeLoadException($"Type {fullTypeName} not found in mpw assembly.");
			}
			return type;
		}
		public static Type GetBridgeType(string typeName)
		{
			return GetBridgeTypeInternal(typeName);
		}

		/// <summary> Get static property value. </summary>
		public static object GetStaticProperty(string typeName, string propName)
		{
			Type type = GetBridgeTypeInternal(typeName);
			PropertyInfo prop = GetPropertyInternal(type, propName);

			return prop.GetValue(null);
		}
		/// <summary> Get static field value. </summary>
		public static object GetStaticField(string typeName, string fieldName)
		{
			Type type = GetBridgeTypeInternal(typeName);
			FieldInfo field = GetFieldInternal(type, fieldName);

			return field.GetValue(null);
		}
		/// <summary> Get static field value. </summary>
		public static object GetStaticField(Type type, string fieldName)
		{
			FieldInfo field = GetFieldInternal(type, fieldName);
			return field.GetValue(null);
		}

		/// <summary> Invoke static method. </summary>
		public static object InvokeStaticMethod(string typeName, string methodName, Type[] argTypes, params object[] args)
		{
			Type type = GetBridgeTypeInternal(typeName);
			MethodInfo method = GetMethodInternal(type, methodName, argTypes);

			return method.Invoke(null, args);
		}


		private const string _TAG = "[" + nameof(ObsoleteAPIBridge) +"]";
		private static Type _BridgeType;
		private const BindingFlags _TYPE_FLAGS = BindingFlags.Static | BindingFlags.NonPublic;
		private const BindingFlags _MEMBER_FLAGS = BindingFlags.Static | BindingFlags.Public;

		private static Type GetBridgeTypeInternal(string typeName)
		{
			if (typeName == null)
			{
				throw new ArgumentNullException(nameof(typeName));
			}
			if (_BridgeType == null)
			{
				throw new InvalidOperationException($"Bridge type is not found.");
			}

			Type type;
			try
			{
				type = _BridgeType.GetNestedType(typeName, _TYPE_FLAGS);
			}
			catch (Exception ex)
			{
				throw new ArgumentException($"Failed to get obsolete api type MPW.{typeName}: {ex}");
			}
			if (type == null)
			{
				throw new TypeLoadException($"Type {typeName} not found in {_BridgeType} type.");
			}
			return type;
		}

		private static PropertyInfo GetPropertyInternal(Type type, string propName)
		{
			if (type == null)
			{
				throw new ArgumentNullException(nameof(type));
			}
			if (propName == null)
			{
				throw new ArgumentNullException(nameof(propName));
			}

			PropertyInfo prop = type.GetProperty(propName, _MEMBER_FLAGS);
			if (prop == null)
			{
				throw new MissingMemberException(type.FullName, propName);
			}
			return prop;
		}
		private static FieldInfo GetFieldInternal(Type type, string fieldName)
		{
			FieldInfo field = type.GetField(fieldName, _MEMBER_FLAGS);
			if (field == null)
			{
				throw new MissingMemberException(type.FullName, fieldName);
			}
			return field;
		}

		private static MethodInfo GetMethodInternal(Type type, string methodName, Type[] argTypes)
		{
			MethodInfo method = type.GetMethod(methodName, _MEMBER_FLAGS, null, argTypes, null);
			if (method == null)
			{
				throw new MissingMethodException(type.FullName, methodName);
			}
			return method;
		}
	}
}
