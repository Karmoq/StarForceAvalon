using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;
using TriggerActionSystem.Events;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TriggerActionSystem
{
	public class Trigger :
		ScriptableObject,
		IGameEventListener<TASGameEvent>
	{
		public TASDatabase database;
		public List<string> gameEventNames = new List<string>();
		[SerializeField] private List<Condition> conditions = new List<Condition>();
		public List<Condition> GetConditions() => conditions;
		[SerializeField] private List<Sequence> sequences = new List<Sequence>();
		public List<Sequence> GetSequences() => sequences;

		private void OnEnable()
		{
			GameEventManager.RegisterListener<TASGameEvent>(this);
		}

		private void OnDisable()
		{
			GameEventManager.UnregisterListener<TASGameEvent>(this);
		}

		private void ExecuteActionSequences()
		{
			foreach (Sequence sequence in sequences)
			{
				CoroutineHandler.StartNew(sequence.Execute());
			}
		}

		/// <summary> Check if the Trigger applies (interface IGameEventListener<TASGameEvent>) </summary>
		public void OnGameEvent(TASGameEvent gameEvent)
		{
			if (gameEventNames.Contains(gameEvent.name))
			{
				OnGameEventTrigger();
			}
		}

		private void OnGameEventTrigger()
		{
			foreach (Condition condition in conditions)
			{
				if (condition.GetResult() == false) return;
			}
			ExecuteActionSequences();
		}

		#region Editor
#if UNITY_EDITOR
		#region Data
		// Call this if the connection is initiated from the trigger
		public void ConnectToSequence(Sequence sequence)
		{
			if (sequence == null) return;
			sequence.AddTrigger(this);
			AddSequence(sequence);
		}
		// Call this if the connection is destroyed from the trigger
		public void DisconnectFromSequence(Sequence sequence)
		{
			sequence.RemoveTrigger(this);
			RemoveSequence(sequence);
		}

		public void AddSequence(Sequence sequence)
		{
			if (!sequences.Contains(sequence))
			{
				sequences.Add(sequence);
				EditorUtility.SetDirty(this);
			}
		}

		public void RemoveSequence(Sequence sequence)
		{
			if (sequences.Contains(sequence))
			{
				sequences.Remove(sequence);
				EditorUtility.SetDirty(this);
			}
		}

		public void AddCondition(Condition condition)
		{
			conditions.Add(condition);
			EditorUtility.SetDirty(this);
		}

		public void RemoveCondition(Condition condition)
		{
			if (conditions.Contains(condition))
			{
				conditions.Remove(condition);
				EditorUtility.SetDirty(this);
			}
		}
		#endregion

		#region Visuals
		/// <summary> Used in the editor for drawing connections </summary>
		[HideInInspector] public Vector2 sequenceConnectorPosition;
		public static Trigger selected;
		public static Trigger connecting;
		public static EditorGUILayout.ScrollViewScope scrollView;
		public void DrawInGUI()
		{
			using (var background = new EditorGUILayout.VerticalScope())
			{
				if (this == selected)
				{
					GUI.backgroundColor = new Color(0.8f, 0.8f, 0.8f, 1);
				}
				GUI.backgroundColor = Color.white;
				ProcessEvents(background.rect);
				DrawFields();
			}
		}

		private void ProcessEvents(Rect rect)
		{
			if (Event.current.type == EventType.MouseDown)
			{
				if (rect.Contains(Event.current.mousePosition))
				{
					Selection.activeObject = this;
					selected = this;
				}
			}
			else if (Event.current.type == EventType.KeyDown)
			{
				if (Event.current.keyCode == KeyCode.Escape)
				{
					connecting = null;
				}
			}
		}
		#region Fields
		[HideInInspector] public bool foldout = false;
		private void DrawFields()
		{
			using (new EditorGUILayout.VerticalScope(GUILib.Style("Trigger/Background")))
			{
				using (new EditorGUILayout.HorizontalScope(GUILib.Style("Trigger/Header")))
				{
					GUI.SetNextControlName("TextField");
					if (GUILayout.Button("", GUILib.Style("Trigger/Foldout"))) foldout = !foldout;

					string triggername = EditorGUILayout.TextField(name, GUILib.Style("Trigger/Name"));
					if (triggername != name)
					{
						EditorUtility.SetDirty(this);
						name = triggername;
					}
					if (Event.current.control && GUI.GetNameOfFocusedControl() != "TextField")
					{
						if (GUILayout.Button("Delete", GUILib.Style("Trigger/AddOrRemoveButton")))
						{
							database.DeleteTrigger(this);
							return;
						}
					}

					DrawConnector();
				}

				if (foldout)
				{
					DrawGameEvents();

					DrawConditions();
				}
			}
		}

		private void DrawGameEvents()
		{
			using (var gameEvent = new EditorGUILayout.VerticalScope(GUILib.Style("GameEvent/Background")))
			{
				using (new EditorGUILayout.HorizontalScope(GUILib.Style("GameEvent/HeaderGroup")))
				{
					GUILayout.Box("Game Events", GUILib.Style("GameEvent/Header"));
					if (GUILayout.Button("+", GUILib.Style("GameEvent/AddOrRemoveButton")))
					{
						gameEventNames.Add("");
					}
				}

				for (int i = 0; i < gameEventNames.Count; ++i)
				{
					using (new EditorGUILayout.HorizontalScope(GUILib.Style("GameEvent/NameGroup")))
					{
						GUI.SetNextControlName("TextField");
						string name = EditorGUILayout.TextField(gameEventNames[i], GUILib.Style("GameEvent/Name"));
						if (name != gameEventNames[i])
						{
							gameEventNames[i] = name;
							EditorUtility.SetDirty(this);
						}
						if (Event.current.control && GUI.GetNameOfFocusedControl() != "TextField")
						{
							if (GUILayout.Button("-", GUILib.Style("GameEvent/AddOrRemoveButton")))
							{
								gameEventNames.RemoveAt(i);
								EditorUtility.SetDirty(this);
							}
						}
					}
				}
			}
		}

		private void DrawConditions()
		{
			using (new EditorGUILayout.VerticalScope(GUILib.Style("Condition/Background")))
			{
				using (new EditorGUILayout.HorizontalScope(GUILib.Style("Condition/MenuHeader")))
				{
					GUILayout.Box("Conditions", GUILib.Style("Condition/MenuHeader"));
					if (GUILayout.Button("+", GUILib.Style("Condition/AddOrRemoveButton")))
					{
						// TODO: Here we need the dropdown menu
						AddCondition(new Condition());
					}
				}

				foreach (Condition condition in conditions)
				{
					using (new EditorGUILayout.HorizontalScope())
					{
						condition.DrawInGUI();
						if (GUILayout.Button("-", GUILib.Style("Condition/AddOrRemoveButton")))
						{
							RemoveCondition(condition);
							break;
						}
					}
				}
			}
		}
		#endregion

		#region Connections
		public void DrawConnector()
		{
			using (var connector = new EditorGUILayout.VerticalScope(GUILib.Style("Trigger/ConnectorGroup")))
			{
				if (scrollView != null)
					sequenceConnectorPosition = connector.rect.center - scrollView.scrollPosition;
				if (Event.current.alt)
				{
					GUI.backgroundColor = this != connecting ? Color.white : Color.gray;
					if (GUILayout.Button("*", GUILib.Style("Trigger/ConnectorButton")))
					{
						if (Sequence.connecting != null)
						{
							if (sequences.Contains(Sequence.connecting))
							{
								Debug.Log("Disconnecting " + this + " from " + Sequence.connecting.name);
								DisconnectFromSequence(Sequence.connecting);
							}
							else
							{
								Debug.Log("Connecting " + this + " to " + Sequence.connecting.name);
								ConnectToSequence(Sequence.connecting);
							}
							connecting = null;
							Sequence.connecting = null;
						}
						else if (connecting == null)
						{
							connecting = this;
						}
					}
				}
			}
			GUI.backgroundColor = Color.white;
		}
		#endregion
		#endregion
#endif
		#endregion
	}
}