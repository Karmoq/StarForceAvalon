using System.Collections;
using System.Collections.Generic;
using KAR.ECS.Rendering.Animation;
using Unity.Entities;

#if UNITY_EDITOR
using UnityEditor;
#endif

using UnityEngine;

namespace StarForce.Projectiles.Lasers
{
	[System.Serializable]
	public struct LaserData : IComponentData
	{
		public int initialized;
		public Entity laserAnimationEntity;
		public int laserAnimationID;
		public bool shooting;
		public float width;
		public float shootingTime;
		public float shootingTimer;
		public float cooldown;
		public float cooldownTimer;
	}

	public class LaserComponent : ComponentDataProxy<LaserData>
	{

#if UNITY_EDITOR
		public void DrawInGUI()
		{
			LaserData data = Value;

			data.laserAnimationID = SpriteAnimation.IndexPopup(data.laserAnimationID, "Laser Animation");
			data.cooldown = EditorGUILayout.FloatField("Cooldown", data.cooldown);
			data.shooting = EditorGUILayout.Toggle("Shooting", data.shooting);
			data.shootingTime = EditorGUILayout.FloatField("Shooting Time", data.shootingTime);

			data.width = EditorGUILayout.FloatField("Width", data.width);

			Value = data;
		}
#endif

	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(LaserComponent))]
	public class LaserComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as LaserComponent;
			using (var check = new EditorGUI.ChangeCheckScope())
			{
				instance.DrawInGUI();
				if (check.changed)
				{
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