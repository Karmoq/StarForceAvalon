using System;
using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.Utility {
	public class GUILib : ScriptableObject {
		#region Singleton 
		private static GUILib _singleton;
		public static GUILib singleton {
			get {
#if UNITY_EDITOR
				if (_singleton == null) {
					_singleton = ScriptableObjectUtility.Find<GUILib>();
				}
				if (_singleton == null) {
					_singleton = ScriptableObjectUtility.Create<GUILib>();
				}
#endif
				return _singleton;
			}
		}
		#endregion

		[SerializeField] private List<GUIStyle> styles = new List<GUIStyle>();

		public static GUIStyle Style(string name) {
			GUIStyle result = null;

			foreach (GUIStyle style in singleton.styles) {
				if (style.name == name) {
					result = style;
				}
			}

			if (result == null) {
				result = new GUIStyle();
				result.name = name;
				result.normal.background = GUI.skin.box.normal.background;
				result.border = new RectOffset(1, 1, 1, 1);
				result.stretchWidth = result.stretchHeight = false;
				result.alignment = TextAnchor.MiddleCenter;
				singleton.styles.Add(result);
#if UNITY_EDITOR
				EditorUtility.SetDirty(singleton);
				UnityEditor.AssetDatabase.SaveAssets();
#endif
			}
			return result;
		}

		public List<GUIStyle> GetStyles() => styles;
	}

#if UNITY_EDITOR
	[CustomEditor(typeof(GUILib))]
	public class GUILibEditor : Editor {
		public override void OnInspectorGUI() {
			GUILib instance = target as GUILib;

			Dictionary<string, List<GUIStyle>> groups = new Dictionary<string, List<GUIStyle>>();
			List<GUIStyle> singles = new List<GUIStyle>();

			#region Sort
			foreach (GUIStyle style in instance.GetStyles()) {
				if (style.name.Contains("/")) {
					int index = style.name.IndexOf('/');
					string groupName = style.name.Substring(0, index);

					// Get Group from list
					List<GUIStyle> groupToAddTo = null;
					foreach (var group in groups) {
						if (group.Key == groupName) {
							groupToAddTo = group.Value;
						}
					}
					if (groupToAddTo == null) {
						groupToAddTo = new List<GUIStyle>();
						groups[groupName] = groupToAddTo;
					}

					groupToAddTo.Add(style);
				} else {
					singles.Add(style);
				}
			}
			#endregion
			foreach (var entry in groups) {
				EditorGUI.indentLevel = 0;
				GUILayout.Label(entry.Key);
				EditorGUI.indentLevel = 1;
				foreach (var style in entry.Value) {
					DrawStyle(style);
				}
			}
		}

		private Dictionary<string, bool> foldoutStates = new Dictionary<string, bool>();
		public void DrawStyle(GUIStyle style) {
			EditorGUI.BeginChangeCheck();
			using(new EditorGUI.IndentLevelScope()) {
				if (GetFoldoutState(style.name, ref foldoutStates, '/')) {
					using(new EditorGUI.IndentLevelScope()) {
						if (GetFoldoutState(style.name + "/Margin", ref foldoutStates, '/')) {
							using(new EditorGUI.IndentLevelScope()) {
								style.margin.top = EditorGUILayout.IntSlider("Top", style.margin.top, 0, 10);
								style.margin.bottom = EditorGUILayout.IntSlider("Bottom", style.margin.bottom, 0, 10);
								style.margin.right = EditorGUILayout.IntSlider("Right", style.margin.right, 0, 10);
								style.margin.left = EditorGUILayout.IntSlider("Left", style.margin.left, 0, 10);
							}
						}
						if (GetFoldoutState(style.name + "/Padding", ref foldoutStates, '/')) {
							using(new EditorGUI.IndentLevelScope()) {
								style.padding.top = EditorGUILayout.IntSlider("Top", style.padding.top, 0, 10);
								style.padding.bottom = EditorGUILayout.IntSlider("Bottom", style.padding.bottom, 0, 10);
								style.padding.right = EditorGUILayout.IntSlider("Right", style.padding.right, 0, 10);
								style.padding.left = EditorGUILayout.IntSlider("Left", style.padding.left, 0, 10);
							}
						}
						if (GetFoldoutState(style.name + "/Size", ref foldoutStates, '/')) {
							using(new EditorGUI.IndentLevelScope()) {
								style.stretchHeight = EditorGUILayout.ToggleLeft("Expand height", style.stretchHeight);
								style.stretchWidth = EditorGUILayout.ToggleLeft("Expand width", style.stretchWidth);
								style.fixedHeight = EditorGUILayout.FloatField("Fixed height", style.fixedHeight);
								style.fixedWidth = EditorGUILayout.FloatField("Fixed width", style.fixedWidth);
							}
						}
						if (GetFoldoutState(style.name + "/Text", ref foldoutStates, '/')) {
							using(new EditorGUI.IndentLevelScope()) {
								style.fontSize = EditorGUILayout.IntField("Font size", style.fontSize);

								bool bold = (style.fontStyle == FontStyle.Bold || style.fontStyle == FontStyle.BoldAndItalic);
								bool italic = (style.fontStyle == FontStyle.Italic || style.fontStyle == FontStyle.BoldAndItalic);
								bold = EditorGUILayout.ToggleLeft("Bold", bold);
								italic = EditorGUILayout.ToggleLeft("Italic", italic);

								if (bold && italic) style.fontStyle = FontStyle.BoldAndItalic;
								else if (bold) style.fontStyle = FontStyle.Bold;
								else if (italic) style.fontStyle = FontStyle.Italic;
								else style.fontStyle = FontStyle.Normal;

								style.alignment = (TextAnchor) EditorGUILayout.Popup("Alignment", (int) style.alignment, Enum.GetNames(typeof(TextAnchor)));
								style.normal.textColor = EditorGUILayout.ColorField("Color", style.normal.textColor);
							}
						}
						if (GetFoldoutState(style.name + "/Texture", ref foldoutStates, '/')) {
							using(new EditorGUI.IndentLevelScope()) {
								style.normal.background = EditorGUILayout.ObjectField("Background", style.normal.background, typeof(Texture2D), false) as Texture2D;
							}
						}
					}
				}
			}
			if (EditorGUI.EndChangeCheck()) {
				EditorUtility.SetDirty(target);
			}
		}

		private static bool GetFoldoutState(string name, ref Dictionary<string, bool> states, char splitChar = '@') {
			bool result = false;
			states.TryGetValue(name, out result);

			result = EditorGUILayout.Foldout(result, splitChar != '@' ? name.Substring(name.LastIndexOf(splitChar) + 1) : name);
			states[name] = result;
			return result;
		}
	}
#endif
}