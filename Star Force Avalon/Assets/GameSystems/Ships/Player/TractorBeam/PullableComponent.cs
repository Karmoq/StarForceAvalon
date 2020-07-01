using System.Collections;
using System.Collections.Generic;
using KAR.ECS.Rendering.Animation;
using Unity.Entities;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Ships
{
	public enum UpgradeType
	{
		Health,
		Weapon,
		Drone,
		None
	}

	[System.Serializable]
	public struct PullableData : IComponentData
	{
		public UpgradeType type;
		public float absorbTime;
		public float absorbTimer;
		public int absorbAnimationID;
	}
	public class PullableComponent : ComponentDataProxy<PullableData>
	{

		public static Color GetColorFromType(UpgradeType type)
		{
			switch (type)
			{
				case UpgradeType.Drone:
					return Color.red;
				case UpgradeType.Health:
					return Color.green;
				case UpgradeType.Weapon:
					return new Color(1, 1, 0, 1);
				default:
					return Color.white;
			}
		}
#if UNITY_EDITOR
		public void DrawInGUI()
		{
			var data = Value;

			data.type = (UpgradeType)EditorGUILayout.EnumPopup("Upgrade Type", data.type);
			data.absorbTime = EditorGUILayout.FloatField("Absorb Time", data.absorbTime);
			data.absorbAnimationID = SpriteAnimation.IndexPopup(data.absorbAnimationID, "Absorb Animation");

			Value = data;
		}
#endif
	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(PullableComponent))]
	public class PullableComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as PullableComponent;

			using (var check = new EditorGUI.ChangeCheckScope())
			{

				instance.DrawInGUI();

				if (check.changed)
				{
					Undo.RegisterCompleteObjectUndo(instance, "Change");
					EditorUtility.SetDirty(instance);
				}
			}
		}

		public void OnSceneGUI() { }
	}
#endif
}