using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace KAR.Utility {
	public class ScriptableObjectUtility : MonoBehaviour {

		#region Editor and Runtime
		/// <summary> Creates a ScriptableObject of type T and opens a file panel </summary>
		public static T Create<T>(string path = "Assets") where T : ScriptableObject {
			T result = ScriptableObject.CreateInstance<T>();
#if UNITY_EDITOR
			if (Application.isEditor) {
				path = EditorUtility.SaveFilePanel(
					"Save " + typeof(T).ToString(),
					path, "New " + typeof(T).ToString(),
					"asset"
				);
				AssetDatabase.CreateAsset(result, path.Substring(path.IndexOf("Assets")));
				UnityEditor.AssetDatabase.SaveAssets();
			}
#endif
			return result;
		}

		/// <summary> Returns the first ScriptableObject of type T in folder </summary>
		public static T Find<T>(string folder = "Assets") where T : ScriptableObject {
			T result = null;
#if UNITY_EDITOR
			string[] GUIDs = AssetDatabase.FindAssets("t:" + typeof(T).ToString(), new string[] { folder });
			if (GUIDs.Length == 0) return null;
			string assetPath = AssetDatabase.GUIDToAssetPath(GUIDs[0]);
			result = AssetDatabase.LoadAssetAtPath<T>(assetPath);
#else
			T[] results = Resources.FindObjectsOfTypeAll<T>();
			if (results.Length != 0) {
				result = results[0];
			}
#endif
			return result;
		}

		/// <summary> Returns a list of all ScriptableObjects of type T in the project </summary>
		public static List<T> FindAll<T>() where T : ScriptableObject {
			List<T> result = new List<T>();
#if UNITY_EDITOR
			string[] GUIDs = AssetDatabase.FindAssets("t:" + typeof(T).ToString());
			foreach (string GUID in GUIDs) {
				string assetPath = AssetDatabase.GUIDToAssetPath(GUID);
				result.Add(AssetDatabase.LoadAssetAtPath<T>(assetPath));
			}
#else
			result.AddRange(Resources.FindObjectsOfTypeAll<T>());
#endif
			return result;
		}

		/// <summary> Creates a copy of the original Instance </summary>
		public static T CreateCopy<T>(T original) where T : ScriptableObject {
			T result = null;
#if UNITY_EDITOR
			string copyPath = "Assets/" + original.name + " - Copy.asset";
			if (AssetDatabase.IsSubAsset(original)) {
				result = ScriptableObject.CreateInstance<T>();
				AssetDatabase.CreateAsset(result, copyPath);
				EditorUtility.CopySerialized(original, result);
				AssetDatabase.SaveAssets();
			} else if (AssetDatabase.IsMainAsset(original)) {
				AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(original), copyPath);
				AssetDatabase.SaveAssets();
			}
#endif
			return result;
		}

		#endregion

		#region Editor Only
#if UNITY_EDITOR
		[MenuItem("Utility/ScriptableObjects/Delete Selected Asset")]
		public static void DeleteSelected() {
			foreach (Object selected in Selection.objects) {
				ScriptableObject scriptableObject = selected as ScriptableObject;
				if (scriptableObject != null) {
					if (AssetDatabase.IsSubAsset(scriptableObject)) {
						AssetDatabase.RemoveObjectFromAsset(scriptableObject);
					} else {
						AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(scriptableObject));
					}
				}
			}
			AssetDatabase.SaveAssets();
		}
		public static void DeleteAsset(ScriptableObject asset) {
			if (asset != null) {
				if (AssetDatabase.IsSubAsset(asset)) {
					AssetDatabase.RemoveObjectFromAsset(asset);
				} else {
					AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(asset));
				}
			}
		}
		#region SubAssets
		public static T CreateSubasset<T>(ScriptableObject superAsset) where T : ScriptableObject {
			T result = ScriptableObject.CreateInstance<T>();
			AssetDatabase.AddObjectToAsset(result, superAsset);
			AssetDatabase.SaveAssets();
			return result;
		}

		[MenuItem("Utility/ScriptableObjects/Show Subassets")]
		public static void ShowSubAssets() {
			foreach (ScriptableObject scriptable in Selection.objects) {
				foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(scriptable))) {
					obj.hideFlags = HideFlags.None;
				}
			}
			AssetDatabase.SaveAssets();
		}

		[MenuItem("Utility/ScriptableObjects/Hide Subassets")]
		public static void HideSubAssets() {
			foreach (ScriptableObject scriptable in Selection.objects) {
				foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(scriptable))) {
					if (AssetDatabase.IsSubAsset(obj))
						obj.hideFlags = HideFlags.HideInHierarchy | HideFlags.HideInInspector;
				}
			}
			AssetDatabase.SaveAssets();
		}

		[MenuItem("Utility/ScriptableObjects/Delete All Subassets")]
		public static void DeleteSubAssets() {
			foreach (ScriptableObject scriptable in Selection.objects) {
				foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(scriptable))) {
					if (AssetDatabase.IsSubAsset(obj)) {
						AssetDatabase.RemoveObjectFromAsset(obj);
					}
				}
			}
			AssetDatabase.SaveAssets();
		}

		public static void DeleteSubAsset(ScriptableObject subAsset) {
			if (AssetDatabase.IsSubAsset(subAsset)) {
				AssetDatabase.RemoveObjectFromAsset(subAsset);
			}
		}
		#endregion
#endif
		#endregion
	}
}