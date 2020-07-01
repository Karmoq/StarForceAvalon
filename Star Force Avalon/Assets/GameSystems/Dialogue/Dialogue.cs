using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

#if UNITY_EDITOR
using UnityEditor;
#endif
namespace StarForce.Dialogue
{
	public class Dialogue : SerializedScriptableObject
	{
		public List<DialogueLine> lines = new List<DialogueLine>();
		public List<Actor> actors = new List<Actor>();

		public string soundEventName = "";
		#region Editing
#if UNITY_EDITOR

		private Vector2 scrollPosition;
		public void DrawInGUI()
		{

			using(new EditorGUILayout.VerticalScope())
			{
				using(var scrollView = new EditorGUILayout.ScrollViewScope(scrollPosition))
				{

					GUILayout.Label(name, GUILib.Style("DialogueEditor/Header"));
					GUILayout.Space(10);

					soundEventName = EditorGUILayout.TextField("Sound Event Name", soundEventName);
					GUILayout.Space(10);

					using(new EditorGUILayout.VerticalScope(GUILib.Style("DialogueEditor/LineList")))
					{

						for (int i = 0; i < lines.Count; i++)
						{
							DialogueLine dialogueLine = lines[i];
							using(new EditorGUILayout.HorizontalScope(GUILib.Style("DialogueEditor/LineBackground")))
							{
								dialogueLine.DrawInGUI();

								if (Event.current.control && GUILayout.Button("Delete"))
								{
									DeleteDialogueLine(dialogueLine);
								}
							}
							GUILayout.Space(5);
							if (i < lines.Count - 1)
							{
								if (GUILayout.Button("Insert Line"))
								{
									CreateDialogueLine(i);
								}
							}
							GUILayout.Space(5);
						}
					}
					scrollPosition = scrollView.scrollPosition;
				}
				if (GUILayout.Button("Add Line"))
				{
					CreateDialogueLine();
				}
			}
		}

		#region Adding/Removing
		public static Dialogue CreateDialogue()
		{
			return ScriptableObjectUtility.Create<Dialogue>();
		}

		public DialogueLine CreateDialogueLine(int index = -1)
		{
			var line = ScriptableObjectUtility.CreateSubasset<DialogueLine>(this);
			if (index == -1)
			{
				lines.Add(line);
			}
			else
			{
				lines.Insert(index, line);
			}
			return line;
		}

		public void DeleteDialogueLine(DialogueLine line)
		{
			lines.Remove(line);
			ScriptableObjectUtility.DeleteSubAsset(line);
		}

		#endregion
#endif
		#endregion
	}
}