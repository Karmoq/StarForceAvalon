#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEditor;
using UnityEngine;

namespace TriggerActionSystem.Editor {
	public class TASTriggerMenu : MonoBehaviour {
		private static TASDatabase database {
			get { return TASEditor.editor?.currentDatabase; }
		}

		private static Vector2 scrollPosition = Vector2.zero;
		private static Rect window;
		public static Rect contentRect;
		public static Trigger connectingTrigger = null;
		public static Trigger selectedTrigger = null;
		public static void Draw() {
			using(var background = new EditorGUILayout.VerticalScope(GUILib.Style("Trigger/MenuBackground"))) {
				using(new EditorGUILayout.HorizontalScope(GUILib.Style("Trigger/MenuHeaderGroup"))) {
					GUILayout.Box("Triggers", GUILib.Style("Trigger/MenuHeader"));
				}
				using(new EditorGUILayout.HorizontalScope(GUILib.Style("Trigger/MenuBackground"))) {
					using(var content = new EditorGUILayout.VerticalScope()) {
						contentRect = content.rect;
						using(var scrollGroup = new EditorGUILayout.ScrollViewScope(scrollPosition, GUILib.Style("Trigger/ScrollGroup"))) {
							foreach (Trigger trigger in database.triggers) {
								trigger.DrawInGUI();
							}
							scrollPosition = scrollGroup.scrollPosition;
							Trigger.scrollView = scrollGroup;
						}
					}

				}
				if (GUILayout.Button("Add Trigger", GUILib.Style("Trigger/AddButton"))) {
					database.CreateTrigger();
				}
			}
		}
	}
}
#endif