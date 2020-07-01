using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TriggerActionSystem.Memory
{
	public class GlobalMemory
	{

		#region Int
		private static Dictionary<string, int> integerValues = new Dictionary<string, int>();
		public static void SetInt(string ID, int value)
		{
			integerValues[ID] = value;
		}
		public static int GetInt(string ID)
		{
			foreach (var entry in integerValues)
			{
				if (entry.Key == ID) return entry.Value;
			}
			return 0;
		}
		#endregion

		#region Float
		private static Dictionary<string, float> floatValues = new Dictionary<string, float>();
		public static void SetFloat(string ID, float value)
		{
			floatValues[ID] = value;
		}
		public static float GetFloat(string ID)
		{
			foreach (var entry in floatValues)
			{
				if (entry.Key == ID) return entry.Value;
			}
			return 0;
		}
		#endregion

		#region Bool
		private static Dictionary<string, bool> boolValues = new Dictionary<string, bool>();
		public static void SetBool(string ID, bool value)
		{
			boolValues[ID] = value;
		}
		public static bool GetBool(string ID)
		{
			foreach (var entry in boolValues)
			{
				if (entry.Key == ID) return entry.Value;
			}
			return false;
		}
		#endregion

		#region String
		private static Dictionary<string, string> stringValues = new Dictionary<string, string>();
		public static void SetString(string ID, string value)
		{
			stringValues[ID] = value;
		}
		public static string GetString(string ID)
		{
			foreach (var entry in stringValues)
			{
				if (entry.Key == ID) return entry.Value;
			}
			return "";
		}
		#endregion

		#region Generic
		/// <summary> A very dynamic dictionary </summary>
		public static Dictionary<Type, Dictionary<string, object>> memory = new Dictionary<Type, Dictionary<string, object>>();

		/// <summary> Sets a value of type t </summary>
		public static void SetValue<T>(string ID, T data) where T : class
		{
			Type type = typeof(T);

			Dictionary<string, object> dictionary = null;
			foreach (var dict in memory)
			{
				if (dict.Key == type)
				{
					dictionary = dict.Value;
				}
			}

			if (dictionary == null)
			{
				Debug.Log("Creating new dictionary");
				dictionary = new Dictionary<string, object>();
				memory.Add(type, dictionary);
			}

			dictionary[ID] = data;
		}

		/// <summary> Returns a value of type T from the memory </summary>
		public static T GetValue<T>(string ID) where T : class
		{
			T result = null;
			Type type = typeof(T);

			Dictionary<string, object> dictionary = null;
			memory.TryGetValue(type, out dictionary);

			if (dictionary == null)
			{
				Debug.LogWarning("No entries of type " + type + " found in memory");
				return null;
			}

			foreach (var entry in dictionary)
			{
				if (entry.Key == ID)
				{
					result = (T)entry.Value;
					return result;
				}
			}
			return null;
		}
		#endregion
	}
}