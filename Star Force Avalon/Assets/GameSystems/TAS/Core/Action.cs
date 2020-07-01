using System.Collections;
using KAR.Utility;
using UnityEngine;
using Sirenix.OdinInspector;
#if UNITY_EDITOR
using TriggerActionSystem.Editor;
using UnityEditor;
#endif

namespace TriggerActionSystem
{
	public abstract class Action : SerializedScriptableObject
	{
		public static bool debug = false;
		public Sequence sequence;

		/// <summary> This is called once at the beginning </summary>
		public virtual void Execute() { }
		/// <summary> Returns true if this action is immediate </summary>
		public virtual bool isImmediate { get { return true; } }

		/// <summary> This is called when the action is not immediate and the Execution needs to hold </summary>
		public virtual IEnumerator ExecuteCoroutine()
		{
			yield return null;
		}

		// The display name for this action
		public abstract string displayName { get; }

#if UNITY_EDITOR
		public static Action selected;
		[HideInInspector] public bool highlight;

		public virtual void DrawInTAS()
		{
			if (Application.isPlaying)
			{
				GUI.backgroundColor = highlight ? Color.green : Color.white;
			}
			else
			{
				GUI.backgroundColor = selected == this ? Color.gray : Color.white;
			}

			using (var main = new EditorGUILayout.VerticalScope(GUILib.Style("Action/Background")))
			{
				using (var header = new EditorGUILayout.HorizontalScope(GUILib.Style("Action/Header")))
				{
					GUILayout.Label(displayName, GUILib.Style("Action/Name"));

					ProcessEvents(main.rect);
				}
				if (Event.current.control && GUI.GetNameOfFocusedControl() != "TextField")
				{
					if (GUILayout.Button("Delete", GUILib.Style("Action/DeleteButton")))
					{
						sequence.RemoveAction(this);
					}
				}
			}
			GUI.backgroundColor = Color.white;
		}

		protected virtual void ProcessEvents(Rect rect)
		{
			if (Event.current.type == EventType.MouseDown)
			{
				if (rect.Contains(Event.current.mousePosition))
				{
					Selection.activeObject = this;
					selected = this;
					TASEditor.refresh = true;
				}
			}
		}
#endif
	}
}