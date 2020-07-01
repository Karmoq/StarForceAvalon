using System;
using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;
#if UNITY_EDITOR
using TriggerActionSystem.Editor;
using UnityEditor;
#endif

namespace TriggerActionSystem
{
	public class Sequence : ScriptableObject
	{
		public static bool enableHighlight = false;
		public TASDatabase database;
		public bool debug = false;
		[SerializeField] private List<Action> actions = new List<Action>();
		public List<Action> GetActions() => actions;

		[SerializeField] protected List<Trigger> triggers = new List<Trigger>();
		public List<Trigger> GetTriggers() => triggers;

		[SerializeField] protected List<Condition> mandatoryConditions = new List<Condition>();
		[SerializeField] protected List<Condition> optionalConditions = new List<Condition>();

		public List<Condition> GetMandatoryConditions() => mandatoryConditions;
		public List<Condition> GetOptionalConditions() => optionalConditions;
		private Coroutine currentExecution = null;

		public bool isImmediate
		{
			get
			{
				foreach (Action action in actions)
				{
					if (!action.isImmediate) return false;
				}
				return true;
			}
		}

		/// <summary> Execute this ActionSequence </summary>
		[ContextMenu("Execute")]
		public virtual IEnumerator Execute()
		{
			if (CheckMandatoryConditions())
			{
				yield return ExecuteActionCoroutine();
			}
			if (false) yield return null; // this is veeery weird
		}

		/// <summary> The Coroutine describing the execution of all actions after another </summary>
		private IEnumerator ExecuteActionCoroutine()
		{
			foreach (Action action in actions)
			{
#if UNITY_EDITOR
				if (enableHighlight) HighlightInEditor(action);
#endif
				action.Execute();

				// check if the action needs to hold the execution
				if (!action.isImmediate)
				{
					yield return action.ExecuteCoroutine();
				}
			}
			if (debug) Debug.Log("Finished Sequence");
		}

		protected virtual bool CheckMandatoryConditions()
		{
			foreach (Condition condition in mandatoryConditions)
			{
				if (condition.GetResult() == false) return false;
			}
			return true;
		}

#if UNITY_EDITOR
		#region Data
		#region Actions
		/// <summary> Add an action to this sequence. Returns false if the action is already in the sequence </summary>
		public bool AddAction(Action action)
		{
			if (!actions.Contains(action))
			{
				actions.Add(action);
				AssetDatabase.AddObjectToAsset(action, this);
				return true;
			}
			else
			{
				Debug.LogWarning("Action already in actionSequence", action);
				return false;
			}
		}

		/// <summary> Add an action to this sequence at a specified position. Returns false if the action is already in the sequence </summary>
		public bool InsertAction(Action action, int position)
		{
			if (!actions.Contains(action))
			{
				actions.Insert(position, action);
				AssetDatabase.AddObjectToAsset(action, this);
				return true;
			}
			else
			{
				Debug.LogWarning("Action already in actionSequence", action);
				return false;
			}
		}

		/// <summary> Moves an action in the sequence to a specified position </summary>
		public void MoveAction(Action action, int position)
		{
			if (actions.Contains(action))
			{
				actions.Remove(action);
			}
			else
			{
				AssetDatabase.AddObjectToAsset(action, this);
			}
			actions.Insert(position, action);
		}

		/// <summary> Removes an action from the sequence </summary>
		public void RemoveAction(Action action)
		{
			if (actions.Contains(action))
			{
				actions.Remove(action);
				AssetDatabase.RemoveObjectFromAsset(action);
			}
		}
		#endregion

		#region Trigger
		// Call this if the connection is intitiated from the sequence
		public void ConnectToTrigger(Trigger trigger)
		{
			if (trigger == null) return;
			trigger.AddSequence(this);
			AddTrigger(trigger);
		}
		// Call this if the connection is destroyed from the sequence
		public void DisconnectFromTrigger(Trigger trigger)
		{
			trigger.RemoveSequence(this);
			RemoveTrigger(trigger);
		}

		public void AddTrigger(Trigger trigger)
		{
			if (!triggers.Contains(trigger))
			{
				triggers.Add(trigger);
				EditorUtility.SetDirty(this);
			}
		}

		public void RemoveTrigger(Trigger trigger)
		{
			if (triggers.Contains(trigger))
			{
				triggers.Remove(trigger);
				EditorUtility.SetDirty(this);
			}
		}
		/// <summary> Used in the editor for drawing connections </summary>
		#endregion

		#region Conditions
		public void AddMandatoryCondition(Condition condition)
		{
			mandatoryConditions.Add(condition);
		}
		public void AddOptionalCondition(Condition condition)
		{
			optionalConditions.Add(condition);
		}

		public void RemoveMandatoryCondition(Condition condition)
		{
			if (mandatoryConditions.Contains(condition))
			{
				mandatoryConditions.Remove(condition);
			}
			else
			{
				Debug.LogWarning("Condition " + condition + " not found");
			}
		}

		public void RemoveOptionalCondition(Condition condition)
		{
			if (optionalConditions.Contains(condition))
			{
				optionalConditions.Remove(condition);
			}
			else
			{
				Debug.LogWarning("Condition " + condition + " not found");
			}
		}
		#endregion
		#endregion

		#region Visuals
		[HideInInspector] public Vector2 triggerConnectorPosition;
		public static Sequence connecting;
		public static Sequence selected;
		public static EditorGUILayout.ScrollViewScope scrollView;
		public static Rect menuRect = new Rect();

		public virtual void DrawInGUI()
		{
			if (this == Sequence.selected)
			{
				GUI.backgroundColor = new Color(0.8f, 0.8f, 0.8f, 1);
			}

			using(var background = new EditorGUILayout.VerticalScope(GUILib.Style("Sequence/Background")))
			{
				GUI.backgroundColor = Color.white;
				ProcessEvents(background.rect);

				DrawFields();

				if (foldout)
				{
					DrawConditions();
					DrawActions();
				}
			}
		}
		protected void ProcessEvents(Rect rect)
		{
			if (Event.current.type == EventType.MouseDown)
			{
				if (rect.Contains(Event.current.mousePosition))
				{
					Selection.activeObject = this;
					Sequence.selected = this;
				}
			}
			else if (Event.current.type == EventType.KeyDown)
			{
				if (Event.current.keyCode == KeyCode.Escape)
				{
					Sequence.connecting = null;
				}
			}
		}

		protected virtual void HighlightInEditor(Action highlight)
		{
			if (TASEditor.editor != null && TASEditor.editor.currentDatabase != null)
			{
				foreach (var sequence in TASEditor.editor.currentDatabase.sequences)
				{
					if (sequence == this)
					{
						foreach (var action in sequence.actions)
						{
							action.highlight = action == highlight;
						}
					}
				}
			}
			TASEditor.editor.Repaint();
		}

		#region Connections
		public void DrawConnector()
		{
			using(var connector = new EditorGUILayout.VerticalScope(GUILib.Style("Sequence/ConnectorGroup")))
			{
				if (Event.current.alt)
				{
					GUI.backgroundColor = this != connecting ? Color.white : Color.gray;
					if (GUILayout.Button("*", GUILib.Style("Trigger/ConnectorButton")))
					{
						if (Trigger.connecting != null)
						{
							if (triggers.Contains(Trigger.connecting))
							{
								Debug.Log("Disconnecting " + this + " from " + Trigger.connecting.name);
								DisconnectFromTrigger(Trigger.connecting);
							}
							else
							{
								Debug.Log("Connecting " + this + " to " + Trigger.connecting.name);
								ConnectToTrigger(Trigger.connecting);
							}
							connecting = null;
							Trigger.connecting = null;
						}
						else if (connecting == null)
						{
							connecting = this;
						}
					}
					GUI.backgroundColor = Color.white;
				}
				if (scrollView != null)
					triggerConnectorPosition = menuRect.position + connector.rect.center - scrollView.scrollPosition;
			}
		}

		#endregion
		#region Fields
		[HideInInspector] public bool foldout;
		private void DrawFields()
		{
			using(new EditorGUILayout.VerticalScope())
			{
				using(new EditorGUILayout.HorizontalScope(GUILib.Style("Sequence/Header")))
				{
					DrawConnector();
					if (GUILayout.Button("", GUILib.Style("Sequence/Foldout"))) foldout = !foldout;
					GUI.SetNextControlName("TextField");
					string _name = EditorGUILayout.TextField(name, GUILib.Style("Sequence/Name"));
					if (_name != name)
					{
						name = _name;
						EditorUtility.SetDirty(this);
					}
					if (Event.current.control && GUI.GetNameOfFocusedControl() != "TextField")
					{
						if (GUILayout.Button("Delete", GUILib.Style("Sequence/AddOrRemoveButton")))
						{
							database.DeleteSequence(this);
							return;
						}
					}
				}

			}
		}
		#region Conditions

		protected void DrawConditions()
		{
			using(new EditorGUILayout.HorizontalScope(GUILib.Style("Sequence/ConditionGroup")))
			{
				DrawMandatoryConditions();
				DrawOptionalConditions();
			}
		}
		protected void DrawMandatoryConditions()
		{
			using(var mandatory = new EditorGUILayout.VerticalScope(GUILib.Style("Condition/Background")))
			{
				// Header
				using(new EditorGUILayout.HorizontalScope(GUILib.Style("Condition/MenuHeader")))
				{
					GUILayout.Label("Mandatory Conditions", GUILib.Style("Condition/MenuHeader"));
					if (GUILayout.Button("+", GUILib.Style("Condition/AddOrRemoveButton")))
					{
						AddMandatoryCondition(new Condition());
					}
				}
				// Conditions
				using(new EditorGUILayout.HorizontalScope())
				{
					foreach (Condition condition in GetMandatoryConditions())
					{
						using(new EditorGUILayout.HorizontalScope())
						{
							condition.DrawInGUI();
							if (GUILayout.Button("-", GUILib.Style("Condition/AddOrRemoveButton")))
							{
								RemoveMandatoryCondition(condition);
								break;
							}
						}
					}
				}
			}
		}

		protected void DrawOptionalConditions()
		{
			using(var mandatory = new EditorGUILayout.VerticalScope(GUILib.Style("Condition/Background")))
			{
				// Header
				using(new EditorGUILayout.HorizontalScope(GUILib.Style("Condition/MenuHeader")))
				{
					GUILayout.Label("Optional Conditions", GUILib.Style("Condition/MenuHeader"));
					if (GUILayout.Button("+", GUILib.Style("Condition/AddOrRemoveButton")))
					{
						AddOptionalCondition(new Condition());
					}
				}

				// Content
				using(new EditorGUILayout.HorizontalScope())
				{
					foreach (Condition condition in GetOptionalConditions())
					{
						using(new EditorGUILayout.HorizontalScope())
						{
							condition.DrawInGUI();
							if (GUILayout.Button("-", GUILib.Style("Condition/AddOrRemoveButton")))
							{
								RemoveOptionalCondition(condition);
								break;
							}
						}
					}
				}
			}
		}
		#endregion

		#region Actions
		[HideInInspector] private Vector2 actionScrollPosition;
		private void DrawActions()
		{
			using(new EditorGUILayout.VerticalScope(GUILib.Style("Action/MenuBackground")))
			{
				GUILayout.Label("Actions", GUILib.Style("Action/MenuName"));
				using(var actionScope = new EditorGUILayout.HorizontalScope(GUILib.Style("Action/ScrollView")))
				{
					using(var scrollView = new EditorGUILayout.ScrollViewScope(actionScrollPosition, false, false))
					{
						actionScrollPosition = scrollView.scrollPosition;
						using(new EditorGUILayout.HorizontalScope())
						{
							for (int i = 0; i < actions.Count; ++i)
							{
								DrawInsertAction(i);
								actions[i].DrawInTAS();
							}

							DrawInsertAction(-1);
						}
					}
				}
			}
		}

		/// <summary> Draws a popup menu and inserts the action at the given index. If index is -1, it adds it at the end </summary>
		private void DrawInsertAction(int index)
		{
			Type newActionType = TASActionUtility.SelectFromAll("+");
			if (newActionType != null)
			{
				TASEditor.editor?.currentDatabase?.CreateAction(this, newActionType, index);
			}
		}
		#endregion
		#endregion

		#endregion
#endif
	}
}