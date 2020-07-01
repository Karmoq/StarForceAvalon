using KAR.ECS;
using StarForce.Movement;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Ships.Enemies
{
	[System.Serializable]
	public struct StomperData : IComponentData
	{
		public bool disabled;
		public int damage;

		public float openedPosition;
		public float closedPosition; // The target position to move to
		[FormerlySerializedAs("speed")] public float currentSpeed; // The current speed
		public float acceleration; // The acceleration of the stomper
		public float closeTimer; // closing timer
		public float closeDelay; // The time it takes the stomper to close
		public float openTimer; // opening Timer
		public float openDelay; // The time it takes the stomper to open up again
		public float openSpeed;

		public bool waitForSingleton;

		public float2 triggerSize;
		public float2 triggerPosition;

		public StomperMode triggerMode;
		public StomperState state;
	}

	[RequireComponent(typeof(HookToLevelComponent))]
	public class StomperComponent : ComponentDataProxy<StomperData>
	{
#if UNITY_EDITOR
		public void DrawInGUI()
		{
			using (var check = new EditorGUI.ChangeCheckScope())
			{
				var data = Value;

				data.damage = EditorGUILayout.IntField("Damage", data.damage);

				data.closedPosition = EditorGUILayout.FloatField("Target Position", data.closedPosition);
				data.openedPosition = EditorGUILayout.FloatField("Original Position", data.openedPosition);
				// data.currentSpeed = EditorGUILayout.FloatField("Speed", data.currentSpeed);
				data.acceleration = EditorGUILayout.FloatField("Acceleration", data.acceleration);

				data.triggerSize = EditorGUILayout.Vector2Field("Trigger size", data.triggerSize);
				data.triggerPosition = EditorGUILayout.Vector2Field("Trigger Position", data.triggerPosition);

				data.triggerMode = (StomperMode)EditorGUILayout.EnumPopup("Trigger Mode", data.triggerMode);
				data.state = (StomperState)EditorGUILayout.EnumPopup("State", data.state);

				data.closeDelay = EditorGUILayout.FloatField("Close Delay", data.closeDelay);
				data.closeTimer = data.closeDelay;

				data.openDelay = EditorGUILayout.FloatField("Open Delay", data.openDelay);
				data.openTimer = data.openDelay;
				data.openSpeed = EditorGUILayout.FloatField("Open Speed", data.openSpeed);

				data.waitForSingleton = EditorGUILayout.Toggle("Wait for singleton", data.waitForSingleton);

				if (check.changed)
				{
					Value = data;
					EditorUtility.SetDirty(this);
					Undo.RegisterCompleteObjectUndo(this, "Data change");
				}
			}
		}

		public void OnDrawGizmos()
		{
			Vector3 position;
			var translation = GetComponent<TranslationComponent>();
			if (translation != null)
			{
				position = translation.Value.Value;
			}
			else
			{
				position = transform.position;
			}
			Gizmos.color = Color.blue;

			Gizmos.DrawWireMesh(RenderUtility.Quad, position, Quaternion.identity, (Vector2)Value.triggerSize);
		}
#endif

	}

	public enum StomperMode
	{
		Screen, // Triggers when its comes on screen
		Player, // Triggers when player is in triggerzone
		Timer // Trigger after x seconds
	}

	public enum StomperState
	{
		Opening,
		Opened,
		Closing,
		Closed,
	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(StomperComponent))]
	public class StomperComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as StomperComponent;
			instance.DrawInGUI();
		}

		public void OnSceneGUI() { }
	}
#endif
}