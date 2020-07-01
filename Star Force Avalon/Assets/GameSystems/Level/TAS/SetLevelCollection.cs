using System.Collections;
using System.Collections.Generic;
using TriggerActionSystem;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Level.TAS
{
	public class SetLevelCollection : Action
	{
		[System.Serializable]
		public struct Transition
		{
			public int layer;
			public ChunkCollection collection;
		}

		public List<Transition> transitions = new List<Transition>();
		public bool waitForTransition = false;
		public override bool isImmediate { get { return true; } }

		public override string displayName { get { return "Trigger Transition"; } }
		public override void Execute()
		{
			foreach (var transition in transitions)
			{
				ParallaxLayerTiled parallaxLayer = ParallaxController.singleton.GetTiledLayer(transition.layer);
				if (parallaxLayer != null)
				{
					parallaxLayer.nextCollection = transition.collection;
				}
				else
				{
					Debug.LogWarning("Parallax layer at index " + transition.layer + " not found!", this);
				}
			}
		}

		public override IEnumerator ExecuteCoroutine()
		{
			Execute();
			bool allTransitioned = false;
			while (!allTransitioned)
			{
				yield return null;
				foreach (var transition in transitions)
				{
					ParallaxLayerTiled parallaxLayer = ParallaxController.singleton.GetTiledLayer(transition.layer);
					if (parallaxLayer != null)
					{
						if (parallaxLayer.currentCollection != transition.collection) allTransitioned = false;
						break;
					}
					else
					{
						Debug.LogWarning("Parallax layer at index " + transition.layer + " not found!", this);
					}
				}
			}
		}

#if UNITY_EDITOR
		public void DrawInGUI()
		{
			using (var check = new EditorGUI.ChangeCheckScope())
			{
				// waitForTransition = EditorGUILayout.Toggle("Wait for Transition", waitForTransition);
				EditorGUILayout.LabelField("Transitions");
				for (int i = 0; i < transitions.Count; i++)
				{
					using (new EditorGUILayout.HorizontalScope())
					{
						GUILayout.Space(10);
						using (new EditorGUILayout.VerticalScope())
						{
							var layer = transitions[i];
							layer.layer = EditorGUILayout.IntField("Layer", layer.layer);
							layer.collection = ChunkCollection.Popup("Next Collection", layer.collection);
							transitions[i] = layer;
						}
						if (Event.current.control && GUILayout.Button("Delete"))
						{
							transitions.RemoveAt(i);
							continue;
						}
					}
					GUILayout.Space(10);
				}

				if (GUILayout.Button("Add transition"))
				{
					transitions.Add(new Transition());
				}

				if (check.changed)
				{
					EditorUtility.SetDirty(this);
					Undo.RegisterFullObjectHierarchyUndo(this, "Data");
				}
			}
		}
#endif
	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(SetLevelCollection))]
	public class SetLevelCollectionEditor : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as SetLevelCollection;
			instance.DrawInGUI();
		}

		public void OnSceneGUI() { }
	}
#endif
}