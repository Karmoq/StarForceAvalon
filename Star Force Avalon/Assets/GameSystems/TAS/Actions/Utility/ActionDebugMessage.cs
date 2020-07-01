
using UnityEngine;

namespace TriggerActionSystem
{
	public class ActionDebugMessage : Action
	{
		public string message = "";
		public override void Execute()
		{
			Debug.Log(message);
		}

		public override string displayName { get { return "Debug Message: " + message; } }

#if UNITY_EDITOR
		public override void DrawInTAS()
		{
			base.DrawInTAS();
			// message = UnityEditor.EditorGUILayout.TextField(message, GUILib.Style("ActionDebugMessage/Message"));
		}
#endif
	}
}