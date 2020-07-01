using Sirenix.OdinInspector;
using Unity.Entities;
using KAR.ECS;
using UnityEngine;
using KAR.ECS.Rendering.Animation;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Ships.Enemies
{
    [System.Serializable]
    public struct FlaserData : IComponentData
    {
        public Vector2 triggerPosition;
        public Vector2 triggerSize;
        public float timer;
        public bool fire;
        public int baseAnimationID;
        public int stretchAnimationID;
        [LabelText("Time to wait to start the animation")]
        public float animationTime;
        [LabelText("Time to wait to start shooting")]
        public float shootingTime;
    }
    public class FlaserComponent : ComponentDataProxy<FlaserData> { }
#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(FlaserComponent))]
	public class FlaserComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as FlaserComponent;

			FlaserData data = instance.Value;

			using (var check = new EditorGUI.ChangeCheckScope())
			{
				data.baseAnimationID = SpriteAnimation.IndexPopup(data.baseAnimationID, "Base Animation");
				data.stretchAnimationID = SpriteAnimation.IndexPopup(data.stretchAnimationID, "Stretch Animation");
				data.triggerPosition = EditorGUILayout.Vector2Field("Trigger Position", data.triggerPosition);
				data.triggerSize = EditorGUILayout.Vector2Field("Trigger Size", data.triggerSize);
    		    data.animationTime= EditorGUILayout.FloatField("Ani Time", data.animationTime);
				data.shootingTime = EditorGUILayout.FloatField("Pew Time", data.shootingTime);

				if (check.changed)
				{
					instance.Value = data;
					EditorUtility.SetDirty(instance);
					Undo.RegisterCompleteObjectUndo(instance, "Data change");
				}
			}
		}

		public void OnSceneGUI()
		{
		}
	}
#endif
}

