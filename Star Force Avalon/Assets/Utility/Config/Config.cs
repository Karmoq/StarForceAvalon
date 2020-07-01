using System;
using System.Collections.Generic;
using System.Linq;
using KAR.Utility;
using Sirenix.OdinInspector;
using UnityEngine;

namespace KAR.Systems
{
	public class Config : SerializedScriptableObject
	{

		#region Singleton
		private static Config _singleton;
		public static Config singleton
		{
			get
			{
				if (_singleton == null) _singleton = ScriptableObjectUtility.Find<Config>();
				if (_singleton == null) _singleton = ScriptableObjectUtility.Create<Config>();
				return _singleton;
			}
		}
		#endregion

		public Dictionary<Type, Dictionary<string, object>> keyDatabase = new Dictionary<Type, Dictionary<string, object>>();

		public Dictionary<Type, Dictionary<int, object>> indexDatabase = new Dictionary<Type, Dictionary<int, object>>();

		#region KeyDatabase
		public static T GetSetting<T>(string key)
		{
			T result = default(T);
			Type type = typeof(T);

			// Check if the database contains any settings of type
			if (singleton.keyDatabase.ContainsKey(type))
			{
				// Check if the settinglist of the type already contains a setting with the key
				if (singleton.keyDatabase[type].ContainsKey(key))
				{
					object data = singleton.keyDatabase[type][key];
					if (data != null) result = (T)data; // we have to do a null check, because we cant cast T to null. And in case of a value, we have to return the default(T) value
				}
				else
				{
					Debug.LogWarning("There is no setting with the key " + key + " in the config database", singleton);
				}
			}
			else
			{
				Debug.LogWarning("There are no settings of type " + typeof(T) + " in the config database", singleton);
			}
			return result;
		}

		/// <summary> Sets a setting of type "T" to the value "settingValue" with the key "key" </summary>
		public static void SetSetting<T>(string key, object settingValue)
		{
			Type type = typeof(T);
			// Validate the type of the given object
			if (settingValue != null && !settingValue.GetType().IsAssignableFrom(type))
			{
				Debug.LogWarning("The given value " + settingValue + " does not reflect the given type " + type);
				return;
			}

			// Check if the database already contains a list with the type
			if (singleton.keyDatabase.ContainsKey(type))
			{
				Dictionary<string, object> settingsList = singleton.keyDatabase[type]; // get the list for the type
				if (settingsList.ContainsKey(key))
				{
					settingsList[key] = settingValue; // overwrite the existing setting
				}
				else
				{
					settingsList.Add(key, settingValue); // add a new setting
				}
			}
			else
			{
				Dictionary<string, object> settingsList = new Dictionary<string, object>(); // create a new List
				singleton.keyDatabase.Add(type, settingsList); // add the list to the database
				settingsList.Add(key, settingValue); // add the new setting
			}
			singleton.Save();
		}

		public static void RemoveSetting<T>(string key)
		{
			Type type = typeof(T);

			if (singleton.keyDatabase.ContainsKey(type))
			{
				Dictionary<string, object> settingList = singleton.keyDatabase[type];
				if (settingList.ContainsKey(key))
				{
					settingList.Remove(key);
				}
				else
				{
					Debug.LogWarning("Setting of type " + type + " with key " + key + " was not found");
				}
			}
			else
			{
				Debug.LogWarning("There are no settings of type " + type + " in the key Config");
			}
		}
		#endregion

		#region IndexDatabase
		public static T GetSetting<T>(int index)
		{
			T result = default(T);
			Type type = typeof(T);

			// Check if the database contains any settings of type
			if (singleton.indexDatabase.ContainsKey(type))
			{
				// Check if the settinglist of the type already contains a setting with the key
				if (singleton.indexDatabase[type].ContainsKey(index))
				{
					object data = singleton.indexDatabase[type][index];
					if (data != null) result = (T)data; // we have to do a null check, because we cant cast T to null. And in case of a value, we have to return the default(T) value
				}
				else
				{
					Debug.LogWarning("There is no setting with the index " + index + " in the indexed config database", singleton);
				}
			}
			else
			{
				Debug.LogWarning("There are no settings of type " + typeof(T) + " in the indexed config database", singleton);
			}
			return result;
		}

		/// <summary> Sets a setting of type "T" to the value "settingValue" with the key "key" </summary>
		public static void SetSetting<T>(int index, object settingValue)
		{
			Type type = typeof(T);
			// Validate the type of the given object
			if (settingValue != null && !settingValue.GetType().IsAssignableFrom(type))
			{
				Debug.LogWarning("The given value " + settingValue + " does not reflect the given type " + type);
				return;
			}

			// Check if the database already contains a list with the type
			if (singleton.indexDatabase.ContainsKey(type))
			{
				Dictionary<int, object> settingsList = singleton.indexDatabase[type]; // get the list for the type
				if (settingsList.ContainsKey(index))
				{
					settingsList[index] = settingValue; // overwrite the existing setting
				}
				else
				{
					settingsList.Add(index, settingValue); // add a new setting
				}
			}
			else
			{
				Dictionary<int, object> settingsList = new Dictionary<int, object>(); // create a new List
				singleton.indexDatabase.Add(type, settingsList); // add the list to the database
				settingsList.Add(index, settingValue); // add the new setting
			}
			singleton.Save();
		}

		public static int SetNextSetting<T>(object settingValue)
		{
			Type type = typeof(T);
			// Validate the type of the given object
			if (settingValue != null && !settingValue.GetType().IsAssignableFrom(type))
			{
				Debug.LogWarning("The given value " + settingValue + " does not reflect the given type " + type);
				return -2;
			}

			// Check if the database already contains a list with the type

			if (singleton.indexDatabase.ContainsKey(type))
			{
				Dictionary<int, object> settingList = singleton.indexDatabase[type];

				if (!settingList.ContainsValue(settingValue))
				{
					int nextFreeIndex = 0;
					while (settingList.ContainsKey(nextFreeIndex))
					{
						nextFreeIndex++;
					}
					settingList.Add(nextFreeIndex, settingValue);
					singleton.Save();
					return nextFreeIndex;
				}
				else
				{
					return settingList.FirstOrDefault(x => x.Value == settingValue).Key;
				}
			}
			else
			{
				Dictionary<int, object> settingsList = new Dictionary<int, object>(); // create a new List
				singleton.indexDatabase.Add(type, settingsList); // add the list to the database
				settingsList.Add(0, settingValue); // add the new setting
			}
			singleton.Save();
			return -1;
		}

		public static void RemoveSetting<T>(int index)
		{
			Type type = typeof(T);

			if (singleton.indexDatabase.ContainsKey(type))
			{
				Dictionary<int, object> settingList = singleton.indexDatabase[type];
				if (settingList.ContainsKey(index))
				{
					settingList.Remove(index);
				}
				else
				{
					Debug.LogWarning("Setting of type " + type + " at index " + index + " was not found");
				}
			}
			else
			{
				Debug.LogWarning("There are no settings of type " + type + " in the indexed Config");
			}
		}
		#endregion

		public static void RemoveSetting<T>(object value)
		{
			Type type = typeof(T);

			if (singleton.indexDatabase.ContainsKey(type))
			{
				Dictionary<int, object> settingList = singleton.indexDatabase[type];
				foreach (var entry in settingList)
				{
					if (entry.Value == value)
					{
						settingList.Remove(entry.Key);
						break;
					}
				}
			}
			if (singleton.keyDatabase.ContainsKey(type))
			{
				Dictionary<string, object> settingList = singleton.keyDatabase[type];
				foreach (var entry in settingList)
				{
					if (entry.Value == value)
					{
						settingList.Remove(entry.Key);
						break;
					}
				}
			}
			singleton.Save();
		}

		#region SettingLists
		public static Dictionary<string, object> GetKeySettings<T>()
		{
			Type type = typeof(T);
			if (singleton.keyDatabase.ContainsKey(type))
			{
				return singleton.keyDatabase[type];
			}
			else
			{
				Debug.LogWarning("There are no settings of type " + type + " in the database");
				return null;
			}
		}

		public static Dictionary<int, T> GetIndexSettings<T>()
		{
			Type type = typeof(T);
			if (singleton.indexDatabase.ContainsKey(type))
			{
				Dictionary<int, T> result = new Dictionary<int, T>();
				foreach (var entry in singleton.indexDatabase[type])
				{
					if (entry.Value != null)
					{
						result.Add(entry.Key, (T)entry.Value);
					}
					else
					{
						result.Add(entry.Key, default(T));
					}
				}
				return result;
			}
			else
			{
				Debug.LogWarning("There are no settings of type " + type + " in the database");
				return null;
			}
		}

		#endregion
		public static void AddSettingsType<T>(bool key = true, bool index = true)
		{
			if (key) singleton.keyDatabase.Add(typeof(T), new Dictionary<string, object>());
			if (index) singleton.indexDatabase.Add(typeof(T), new Dictionary<int, object>());
		}

		public void Save()
		{
#if UNITY_EDITOR
			UnityEditor.EditorUtility.SetDirty(singleton);
			UnityEditor.AssetDatabase.SaveAssets();
#endif
		}

	}
}