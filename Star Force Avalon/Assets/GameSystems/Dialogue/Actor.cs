using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using KAR.Utility;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
#endif
namespace StarForce.Dialogue
{
	public class Actor : SerializedScriptableObject
	{
		public Sprite sprite;
		public string actorDisplayName;
		public SpritePosition spritePosition;

		public enum SpritePosition
		{
			Right, Left
		}

		#region Editing
#if UNITY_EDITOR
		private static List<Actor> _actors;
		public static List<Actor> actors
		{
			get
			{
				if (_actors == null) _actors = ScriptableObjectUtility.FindAll<Actor>();
				return _actors;
			}
		}

		[Button]
		public void RefreshActors()
		{
			_actors = null;
		}
		public static Actor DrawPopup(string label, Actor selected)
		{
			if (actors.Count == 0)
			{
				EditorGUILayout.LabelField("Please create new actors to edit and use them");
				return null;
			}

			string[] names = actors.Select(x => x.name).ToArray();

			return actors[EditorGUILayout.Popup(label, selected != null ? actors.IndexOf(selected) : 0, names)];
		}

		public static Actor Create()
		{
			Actor actor = ScriptableObjectUtility.Create<Actor>();
			actors.Add(actor);
			return actor;
		}
#endif
		#endregion
	}
}