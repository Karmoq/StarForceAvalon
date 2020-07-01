using System.Collections.Generic;
using System.Linq;
using KAR.ECS.Physics;
using KAR.Systems;
using StarForce.Weapons;
using Unity.Entities;
using UnityEngine;
using UnityEngine.Serialization;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Ships.Player
{
	[System.Serializable]
	public struct PlayerData : IComponentData
	{
		public Entity tractor;
		#region Weapons
		public int selectedWeapon;
		public int weaponLevel;
		public int weapon1Index;
		public int weapon2Index;
		public int weapon3Index;
		#endregion

		#region Drones
		/// <summary> The maximum number of drones </summary>
		public int maxDroneCount;
		/// <summary> The speed of the drones </summary>
		public float droneSpeed;

		/// <summary> The current drone Formation </summary>
		public DroneFormation droneFormation;

		/// <summary> The timer used to animate the drones </summary>
		public float droneTimer;
		#endregion
	}

	[RequireComponent(typeof(ShipComponent), typeof(HealthComponent), typeof(InputComponent))]
	[RequireComponent(typeof(VelocityComponent))]
	public class PlayerComponent : ComponentDataProxy<PlayerData>
		{
#if UNITY_EDITOR
			[HideInInspector] public bool weaponSection = false;
			[HideInInspector] public bool droneSection = false;
#endif
		}

#if UNITY_EDITOR
	[CustomEditor(typeof(PlayerComponent))]
	public class PlayerComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			PlayerComponent instance = target as PlayerComponent;
			if (instance == null) return;

			PlayerData data = instance.Value;

			bool changed = false;

			instance.weaponSection = EditorGUILayout.Foldout(instance.weaponSection, "Weapons");
			if (instance.weaponSection)
			{
				using(var change = new EditorGUI.ChangeCheckScope())
				{
					Dictionary<int, Weapon> weapons = Config.GetIndexSettings<Weapon>();

					string[] names = weapons.Select(x => x.Value.name).ToArray();
					int[] indices = weapons.Select(x => x.Key).ToArray();

					data.selectedWeapon = EditorGUILayout.IntPopup("Selected Weapon", data.selectedWeapon,
						new string[]
						{
							"Weapon 1: " + (names.Length > 0 ? names[0] : " No weapon"),
							"Weapon 2: " + (names.Length > 1 ? names[1] : " No weapon"),
							"Weapon 3: " + (names.Length > 2 ? names[2] : " No weapon")
						},
						new int[] { 1, 2, 3 });

					data.weaponLevel = EditorGUILayout.IntField("Weapon Level", data.weaponLevel);

					data.weapon1Index = EditorGUILayout.IntPopup("Weapon 1", data.weapon1Index, names, indices);

					data.weapon2Index = EditorGUILayout.IntPopup("Weapon 2", data.weapon2Index, names, indices);

					data.weapon3Index = EditorGUILayout.IntPopup("Weapon 3", data.weapon3Index, names, indices);

					if (change.changed) changed = true;
				}
			}
			GUILayout.Space(5);

			instance.droneSection = EditorGUILayout.Foldout(instance.droneSection, "Drones");
			if (instance.droneSection)
			{
				using(var change = new EditorGUI.ChangeCheckScope())
				{
					data.maxDroneCount = EditorGUILayout.IntField("Maximum Drone Count", data.maxDroneCount);

					data.droneFormation = (DroneFormation) EditorGUILayout.EnumPopup("Drone formation", data.droneFormation);
					data.droneSpeed = EditorGUILayout.FloatField("Drone Speed", data.droneSpeed);
					if (change.changed) changed = true;
				}
			}

			if (changed)
			{
				instance.Value = data;
				EditorUtility.SetDirty(instance);
				Undo.RegisterCompleteObjectUndo(instance, "Data change");
			}
		}
	}
#endif
}