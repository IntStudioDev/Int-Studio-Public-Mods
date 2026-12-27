using System;
using System.Reflection;

namespace MPW
{
	internal static class ReflectionExtensions
	{
		#region Instance
		//* Property
		public static T GetPropertyValue<T>(this Type type, string name, object obj)
		{
			PropertyInfo propertyInfo = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
			if (propertyInfo == null)
			{
				throw new MissingMemberException(type.FullName, name);
			}
			object value;
			try
			{
				value = propertyInfo.GetValue(obj);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get property \'{name}\' value: {ex}");
			}

			try
			{
				return (T) value;
			}
			catch (Exception ex)
			{
				throw new InvalidCastException($"Failed to cast property \'{name}\' value to {typeof(T)}: {ex}");
			}
		}
		public static void SetPropertyValue(this Type type, string name, object obj, object value)
		{
			PropertyInfo propertyInfo = type.GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
			if (propertyInfo == null)
			{
				throw new MissingMemberException(type.FullName, name);
			}

			try
			{
				propertyInfo.SetValue(obj, value);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to set property \'{name}\' value ({value})", ex);
			}
		}

		//* Field
		public static T GetFieldValue<T>(this Type type, string name, object obj)
		{
			FieldInfo fieldInfo = type.GetField(name, BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null)
			{
				throw new MissingFieldException(type.FullName, name);
			}

			object value;
			try
			{
				value = fieldInfo.GetValue(obj);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to get field \'{name}\' value: {ex}");
			}

			try
			{
				return (T)value;
			}
			catch (Exception ex)
			{
				throw new InvalidCastException($"Failed to cast field \'{name}\' value to {typeof(T)}: {ex}");
			}
		}
		public static void SetFieldValue(this Type type, string name, object obj, object value)
		{
			FieldInfo fieldInfo = type.GetField(name, BindingFlags.Instance | BindingFlags.Public);
			if (fieldInfo == null)
			{
				throw new MissingFieldException(type.FullName, name);
			}
			try
			{
				fieldInfo.SetValue(obj, value);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to set field \'{name}\' value ({value})", ex);
			}
		}

		//* Method
		public static void InvokeMethod(this Type type, string name, object obj, params object[] args)
		{
			MethodInfo methodInfo = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public);
			if (methodInfo == null)
			{
				throw new MissingMethodException(type.FullName, name);
			}
			try
			{
				methodInfo.Invoke(obj, args);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to invoke method \'{name}\': {ex}");
			}
		}
		public static T InvokeMethod<T>(this Type type, string name, object obj, params object[] args)
		{
			MethodInfo methodInfo = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public);
			if (methodInfo == null)
			{
				throw new MissingMethodException(type.FullName, name);
			}

			object value;
			try
			{
				value = methodInfo.Invoke(obj, args);
			}
			catch (Exception ex)
			{
				throw new Exception($"Failed to invoke method \'{name}\': {ex}");
			}

			try
			{
				return (T)value;
			}
			catch (Exception ex)
			{
				throw new InvalidCastException($"Failed to cast method \'{name}\' result to {typeof(T)}: {ex}");
			}
		}
		#endregion

		#region Static
		/*
		//* Property
		internal static T GetStaticPropertyValue<T>(this Type type, string name)
		{
			PropertyInfo propertyInfo = type.GetProperty(name, BindingFlags.Static | BindingFlags.Public);
			return (T)propertyInfo.GetValue(null);
		}
		internal static void SetStaticPropertyValue(this Type type, string name, object value)
		{
			PropertyInfo propertyInfo = type.GetProperty(name, BindingFlags.Static | BindingFlags.Public);
			propertyInfo.SetValue(null, value);
		}

		//* Field
		internal static T GetStaticFieldValue<T>(this Type type, string name)
		{
			FieldInfo fieldInfo = type.GetField(name, BindingFlags.Static | BindingFlags.Public);
			return (T)fieldInfo.GetValue(null);
		}
		internal static void SetStaticFieldValue(this Type type, string name, object value)
		{
			FieldInfo fieldInfo = type.GetField(name, BindingFlags.Static | BindingFlags.Public);
			fieldInfo.SetValue(null, value);
		}

		//* Method
		internal static void InvokeStaticMethod(this Type type, string name, params object[] args)
		{
			MethodInfo methodInfo = type.GetMethod(name, BindingFlags.Static | BindingFlags.Public);
			if (methodInfo == null)
			{
				return;
			}
			methodInfo.Invoke(null, args);

		}
		internal static T InvokeStaticMethod<T>(this Type type, string name, params object[] args)
		{
			MethodInfo methodInfo = type.GetMethod(name, BindingFlags.Static | BindingFlags.Public);
			if (methodInfo == null)
			{
				return default(T);
			}

			return (T)methodInfo.Invoke(null, args);
		}
		internal static T InvokeStaticMethod<T>(this Type type, string name, Type[] types, params object[] args)
		{
			MethodInfo methodInfo = type.GetMethod(name, BindingFlags.Static | BindingFlags.Public, null, types, null);
			if (methodInfo == null)
			{
				return default(T);
			}

			return (T)methodInfo.Invoke(null, args);
		}
		*/
		#endregion
	}
}
