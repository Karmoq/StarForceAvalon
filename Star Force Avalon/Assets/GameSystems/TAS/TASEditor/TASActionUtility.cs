#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.Utility;
using TriggerActionSystem.Editor;
using UnityEditor;
using UnityEngine;

namespace TriggerActionSystem {
	public class TASActionUtility {
		public static List<Type> typeList;

		private static TASDatabase database {
			get {
				return TASEditor.editor?.currentDatabase;
			}
		}

		public static Type SelectFromAll(string buttonName) {
			Type result = null;
			if (typeList == null) {
				typeList = new List<Type>();

				typeList = AppDomain.CurrentDomain.GetAssemblies().SelectMany(x => x.GetTypes()).Where(x => x.IsSubclassOf(typeof(Action))).ToList();
			}

			using(var button = new EditorGUILayout.VerticalScope(GUILib.Style("Action/SelectionPopupGroup"))) {
				List<string> names = typeList.Select(x => x.Name).ToList();
				names.Insert(0, buttonName);
				int index = EditorGUILayout.Popup(0, names.ToArray(), GUILib.Style("Action/SelectionPopup"));
				if (index != 0) {
					result = typeList[index - 1];
				}
			}
			return result;
		}

	}
}
#endif