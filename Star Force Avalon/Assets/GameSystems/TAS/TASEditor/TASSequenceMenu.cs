#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEditor;
using UnityEngine;

namespace TriggerActionSystem.Editor
{
	public class TASSequenceMenu
	{
		private static TASDatabase database
		{
			get { return TASEditor.editor?.currentDatabase; }
		}

		private static Vector2 scrollPosition = Vector2.zero;
		public static Rect contentRect;
		public static Sequence connectingSequence = null;
		public static Sequence selectedSequence = null;
		public static void Draw()
		{
			using(var background = new EditorGUILayout.VerticalScope(GUILib.Style("Sequence/MenuBackground")))
			{
				using(new EditorGUILayout.HorizontalScope(GUILib.Style("Sequence/MenuHeaderGroup")))
				{
					GUILayout.Box("Sequences", GUILib.Style("Sequence/MenuHeader"));
				}

				using(var content = new EditorGUILayout.VerticalScope())
				{
					contentRect = content.rect;
					contentRect.position += Vector2.down * 20; // HACK: This is a hot fix for the connection offset bug

					using(var scrollGroup = new EditorGUILayout.ScrollViewScope(scrollPosition))
					{
						foreach (Sequence sequence in database.rootSequences)
						{
							sequence.DrawInGUI();
						}
						scrollPosition = scrollGroup.scrollPosition;
						Sequence.scrollView = scrollGroup;
						Sequence.menuRect = content.rect;
					}
					DrawAddSequenceButtons();
				}
			}
		}

		private static void DrawConnector(Sequence sequence)
		{
			Rect rect = EditorGUILayout.BeginVertical(GUILib.Style("Sequence/Connector"));
			GUI.Box(rect, "", GUILib.Style("Sequence/Connector"));

			GUI.backgroundColor = sequence == connectingSequence ? Color.green : Color.white;

			sequence.triggerConnectorPosition = rect.center + contentRect.position - scrollPosition;

			if (GUILayout.Button("*", GUILib.Style("Sequence/Connector")))
			{
				if (TASTriggerMenu.connectingTrigger != null)
				{
					if (sequence.GetTriggers().Contains(TASTriggerMenu.connectingTrigger))
					{
						Debug.Log("Disconnecting " + sequence + " from " + TASTriggerMenu.connectingTrigger);
						sequence.DisconnectFromTrigger(TASTriggerMenu.connectingTrigger);
					}
					else
					{
						Debug.Log("Connecting to trigger " + TASTriggerMenu.connectingTrigger);
						sequence.ConnectToTrigger(TASTriggerMenu.connectingTrigger);
					}
					connectingSequence = null;
					TASTriggerMenu.connectingTrigger = null;
				}
				else if (connectingSequence == null)
				{
					connectingSequence = sequence;
				}
			}
			GUI.backgroundColor = Color.white;

			EditorGUILayout.EndVertical();
		}

		private static void DrawAddSequenceButtons()
		{
			using(new EditorGUILayout.HorizontalScope(GUILib.Style("Sequence/AddButton")))
			{
				if (GUILayout.Button("Add new Sequence", GUILib.Style("Sequence/AddButton")))
				{
					database.rootSequences.Add(database.CreateSequence());
				}
				if (GUILayout.Button("Add new Sequence Group", GUILib.Style("Sequence/AddButton")))
				{
					database.rootSequences.Add(database.CreateSequenceGroup());
				}
			}
		}

	}
}
#endif