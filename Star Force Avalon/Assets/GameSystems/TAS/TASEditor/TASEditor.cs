#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.Utility;
using UnityEditor;
using UnityEngine;

namespace TriggerActionSystem.Editor
{
	public class TASEditor : EditorWindow
	{

		//TODO: Fix connection offset
		#region Editor singleton
		private static TASEditor _editor;
		public static TASEditor editor
		{
			get
			{
				if (_editor == null) _editor = GetWindow<TASEditor>();
				return _editor;
			}
		}

		[MenuItem("Editors/TAS")]
		public static void Open()
		{
			editor.currentDatabase = null;
			editor.Show();
			editor.name = "TAS";
		}
		#endregion

		public TASDatabase currentDatabase = null;
		public static bool refresh = false;
		#region Windows
		private static float triggerMenuWidth = 300;
		#endregion

		public List<TASDatabase> databases = null;
		public void OnGUI()
		{
			using(new EditorGUILayout.HorizontalScope())
			{

				if (databases == null || GUILayout.Button("Refresh"))
				{
					databases = ScriptableObjectUtility.FindAll<TASDatabase>();
				}

				string[] names = databases.Select(x => x.name).ToArray();
				int index = 0;
				if (currentDatabase != null && databases.Contains(currentDatabase))
				{
					index = databases.IndexOf(currentDatabase);
				}
				currentDatabase = databases[EditorGUILayout.Popup("Database", index, names)];
				if (GUILayout.Button("Add new Database"))
				{
					currentDatabase = ScriptableObjectUtility.Create<TASDatabase>();
				}
			}

			using(new EditorGUILayout.HorizontalScope(GUILib.Style("Menu/Main")))
			{
				if (Selection.activeObject != null)
				{
					if (Selection.activeContext is TASDatabase)
					{
						currentDatabase = Selection.activeContext as TASDatabase;
					}
				}
				if (currentDatabase != null)
				{
					// Triggers
					using(var triggerMenu = new EditorGUILayout.HorizontalScope(GUILib.Style("Menu/TriggerMenu")))
					{
						TASTriggerMenu.Draw();
					}

					GUILayout.Space(20);
					// Sequences
					using(var sequenceMenu = new EditorGUILayout.HorizontalScope(GUILib.Style("Menu/SequenceMenu")))
					{
						Sequence.menuRect = sequenceMenu.rect;
						TASSequenceMenu.Draw();
					}

					// Handles
					Handles.BeginGUI();
					DrawConnectionsInHandles();
					Handles.EndGUI();
				}
				else
				{
					using(new EditorGUILayout.VerticalScope())
					{
						GUIStyle center = new GUIStyle() { alignment = TextAnchor.MiddleCenter };
						EditorGUILayout.LabelField("Select a database to edit", center);
					}
				}
			}
			if (!Application.isPlaying)
			{
				if (Event.current.type == EventType.KeyDown
					|| Event.current.type == EventType.KeyUp
					|| Event.current.type == EventType.MouseDown
					|| Event.current.type == EventType.MouseUp)
				{
					refresh = true;
				}

				if (refresh) Repaint();
			}
			refresh = false;
		}

		/// <summary> Adds an action to a sequence </summary>
		public static void AddActionToSequence(Action action, Sequence sequence)
		{
			sequence.AddAction(action);
			action.sequence = sequence;
		}

		public static void DrawConnectionsInHandles()
		{
			foreach (Trigger trigger in editor.currentDatabase.triggers)
			{
				foreach (Sequence sequence in trigger.GetSequences())
				{
					if (!sequence.GetTriggers().Contains(trigger))
					{
						Debug.LogWarning("Mismatching Connection at ", trigger);
					}
					if (!trigger.GetSequences().Contains(sequence))
					{
						Debug.LogWarning("Mismatching Connection at ", sequence);
					}

					float altAdd = Event.current.alt ? 0 : 10;
					Vector2 start = trigger.sequenceConnectorPosition;
					start.y += TASTriggerMenu.contentRect.y + altAdd;
					start.y = Mathf.Clamp(start.y, TASTriggerMenu.contentRect.y, TASTriggerMenu.contentRect.yMax);

					Vector2 end = sequence.triggerConnectorPosition;
					end.y += TASSequenceMenu.contentRect.y + altAdd;
					end.y = Mathf.Clamp(end.y, TASSequenceMenu.contentRect.y, TASSequenceMenu.contentRect.yMax);

					Handles.color = new Color(0, 0, 0, 1f);
					Handles.DrawAAPolyLine(3, start, start + Vector2.right * 5, end + Vector2.left * 5, end);
				}
			}
		}

	}
}
#endif