using System.Linq;
using KAR.ECS;
using KAR.ECS.Rendering.Animation;
using KAR.Systems;
using Unity.Entities;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Ships.Player
{
	[System.Serializable]
	public struct TractorData : IComponentData
	{
		public bool initialized;
		public Entity player;
		public Entity currentEntity;

		#region Areas
		public Vector2 pullAreaSize;
		public Vector2 pullAreaPosition;
		public Vector2 absorbAreaPosition;
		public Vector2 absorbAreaSize;
		#endregion

		#region State
		public bool active;
		public float pullSpeed;
		public float strength; // The current strength of the tractor. The tractor will pull only when this is at max
		public float maxStrength; // The strength required to pull enemies
		public float energy; // This gets used while the tractor is active. When it hits zero, it will turn off.
		public float maxEnergy; // The maximum energy the tractor can hold
		public float dechargeSpeed; // The speed at which the tractor decharges
		public float rechargeSpeed; // The speed at which the tractor recharges

		#endregion
		public int loopAnimationID; // The looping animation when the tractor is at full strength
		public int buildUpAnimationID; // The build up animation. Is played in reverse when deactivating
	}
	public class TractorComponent : ComponentDataProxy<TractorData>
	{

		public void OnDrawGizmos()
		{
			foreach (Rect rect in TractorSystem.GenerateRects(Value, (Vector2)transform.position))
			{
				Gizmos.color = Color.green;
				Gizmos.DrawWireMesh(RenderUtility.Quad, 0, rect.center, Quaternion.identity, rect.size);
			}
			Rect absorbRect = new Rect();
			absorbRect.size = Value.absorbAreaSize;
			absorbRect.center = (Vector2)transform.position + Value.absorbAreaPosition;

			Gizmos.color = Color.blue;
			Gizmos.DrawWireMesh(RenderUtility.Quad, 0, absorbRect.center, Quaternion.identity, absorbRect.size);
		}
	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(TractorComponent))]
	public class TractorComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as TractorComponent;
			var data = instance.Value;

			var animations = Config.GetIndexSettings<SpriteAnimation>();
			string[] names = animations.Select(x => x.Value.name).ToArray();
			int[] indices = animations.Select(x => x.Key).ToArray();

			EditorGUI.BeginChangeCheck();

			data.buildUpAnimationID = EditorGUILayout.IntPopup("Charge Animation", data.buildUpAnimationID, names, indices);
			data.loopAnimationID = EditorGUILayout.IntPopup("Loop Animation", data.loopAnimationID, names, indices);

			data.pullAreaPosition = EditorGUILayout.Vector2Field("Pull area position", data.pullAreaPosition);
			data.pullAreaSize = EditorGUILayout.Vector2Field("Pull area size", data.pullAreaSize);

			data.pullSpeed = EditorGUILayout.FloatField("Pull speed", data.pullSpeed);

			data.absorbAreaPosition = EditorGUILayout.Vector2Field("Absorb area position", data.absorbAreaPosition);
			data.absorbAreaSize = EditorGUILayout.Vector2Field("Absorb area size", data.absorbAreaSize);

			data.strength = EditorGUILayout.FloatField("Strength", data.strength);
			data.maxStrength = EditorGUILayout.FloatField("Max Strength", data.maxStrength);

			data.energy = EditorGUILayout.FloatField("Energy", data.energy);
			data.maxEnergy = EditorGUILayout.FloatField("Max Energy", data.maxEnergy);

			data.rechargeSpeed = EditorGUILayout.FloatField("Recharge Speed", data.rechargeSpeed);
			data.dechargeSpeed = EditorGUILayout.FloatField("Decharge Speed", data.dechargeSpeed);

			instance.Value = data;

			if (EditorGUI.EndChangeCheck())
			{
				instance.Value = data;
				EditorUtility.SetDirty(instance);
				Undo.RegisterCompleteObjectUndo(instance, "Data change");
			}
		}

		public void OnSceneGUI() { }
	}
#endif
}