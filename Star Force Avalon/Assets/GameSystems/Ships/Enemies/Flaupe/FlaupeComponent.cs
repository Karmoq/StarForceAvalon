using KAR.ECS;
using KAR.ECS.Rendering.Animation;
using Unity.Entities;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Ships.Enemies
{
	[System.Serializable]
	public struct FlaupeData : IComponentData
	{
		public Vector2 triggerPosition;
		public Vector2 triggerSize;

		public bool stretch;

		public int baseAnimationID;
		public int stretchAnimationID;
	}
	public class FlaupeComponent : ComponentDataProxy<FlaupeData>
		{
			public void OnDrawGizmos()
			{
				Gizmos.color = Color.blue;
				Gizmos.DrawWireMesh(RenderUtility.Quad, 0, Value.triggerPosition, Quaternion.identity, Value.triggerSize);
			}
		}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(FlaupeComponent))]
	public class FlaupeComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as FlaupeComponent;

			FlaupeData data = instance.Value;

			using(var check = new EditorGUI.ChangeCheckScope())
			{
				data.baseAnimationID = SpriteAnimation.IndexPopup(data.baseAnimationID, "Base Animation");
				data.stretchAnimationID = SpriteAnimation.IndexPopup(data.stretchAnimationID, "Stretch Animation");
				data.triggerPosition = EditorGUILayout.Vector2Field("Trigger Position", data.triggerPosition);
				data.triggerSize = EditorGUILayout.Vector2Field("Trigger Size", data.triggerSize);

				if (check.changed)
				{
					instance.Value = data;
					EditorUtility.SetDirty(instance);
					Undo.RegisterCompleteObjectUndo(instance, "Data change");
				}
			}
		}

		public void OnSceneGUI() { }
	}
#endif
}