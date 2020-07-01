using KAR.Utility;
using Sirenix.OdinInspector;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif
namespace StarForce.Dialogue
{
	public class DialogueLine : SerializedScriptableObject
	{
		public Actor actor = null;
		public string text = "";
		public string musicEventName = "";

		public AnimationClip cutsceneAnimation;

		public Animation actorAnimation = null;

		public float time = -1; // If -1, the line is user controlled (default). Otherwise,  the line will automatically continue after given time

		//TODO: Add event trigger capability

		#region Editing
#if UNITY_EDITOR

		public void DrawInGUI()
		{
			using(new EditorGUILayout.VerticalScope())
			{
				actor = Actor.DrawPopup("Actor", actor);

				EditorGUILayout.LabelField("Text");

				text = EditorGUILayout.TextArea(text, GUILib.Style("DialogueEditor/TextArea"));

				string actorname = actor.name;
				if (text.Length > 0)
				{
					actorname += " - ";
					actorname += text.Substring(0, Mathf.Clamp(20, 0, text.Length - 1));
					actorname += "...";
				}
				name = actorname;

				DrawCutsceneInGUI();
			}
		}

		public void DrawCutsceneInGUI()
		{
			using(new EditorGUILayout.HorizontalScope())
			{

				cutsceneAnimation = (AnimationClip) EditorGUILayout.ObjectField("Cutscene Clip", cutsceneAnimation, typeof(AnimationClip), false);

				// if (GUILayout.Button("+"))
				// {
				// 	AnimationClip animationClip = new AnimationClip();
				// }
			}
		}
#endif
		#endregion
	}
}