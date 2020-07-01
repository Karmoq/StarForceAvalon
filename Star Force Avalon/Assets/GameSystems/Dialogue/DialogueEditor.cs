using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.Utility;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

namespace StarForce.Dialogue.Editor
{
	public class DialogueEditor : EditorWindow
	{

		#region Singleton
		private static DialogueEditor _singleton;
		public static DialogueEditor singleton
		{
			get
			{
				if (_singleton == null) _singleton = DialogueEditor.GetWindow<DialogueEditor>();
				return _singleton;
			}
		}
		#endregion

		[MenuItem("Editors/Dialogue")]
		public static void Open()
		{
			singleton.Show();
			singleton.name = "Dialogue Editor";
		}

		public Dialogue selected = null;
		public void OnGUI()
		{
			using(new EditorGUILayout.VerticalScope())
			{
				using(new EditorGUILayout.HorizontalScope())
				{
					selected = DrawDialoguePopup("Selected Dialogue", selected);
					selected = AddDialogueButton("+");
					GUILayout.FlexibleSpace();

					if (GUILayout.Button("Create Actor"))
					{
						Actor.Create();
					}
				}
				GUILayout.Space(30);
				if (selected != null)
				{
					selected.DrawInGUI();
				}
			}
			Repaint();
		}

		public static List<Dialogue> allDialogues;
		private Dialogue DrawDialoguePopup(string label, Dialogue selected)
		{
			if (allDialogues == null)
			{
				allDialogues = ScriptableObjectUtility.FindAll<Dialogue>();
			}
			if (allDialogues.Count == 0)
			{
				EditorGUILayout.LabelField("Please Create a new Dialogue file to start editing dialogue");
				return null;
			}

			string[] names = allDialogues.Select(x => x.name).ToArray();
			return allDialogues[EditorGUILayout.Popup(label, selected != null ? allDialogues.IndexOf(selected) : 0, names)];
		}

		private Dialogue AddDialogueButton(string label)
		{
			if (GUILayout.Button(label))
			{
				Dialogue dialogue = Dialogue.CreateDialogue();
				allDialogues.Add(dialogue);
				return dialogue;
			}
			else return selected;
		}
	}
}
#endif