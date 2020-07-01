using System.Collections.Generic;
using KAR.ECS;
using KAR.Systems;
using StarForce.Enemies;
using StarForce.Ships;
using StarForce.Ships.Player;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using static KAR.ECS.RenderUtility;

namespace StarForce.Weapons
{
	/// This System is responsible for: 
	/// - Spawning bullets
	/// - Managing cooldown
	[UpdateInGroup(typeof(ShipUpdateGroup))]
	[UpdateAfter(typeof(PlayerUpdateGroup))]
	[UpdateAfter(typeof(EnemyUpdateGroup))]
	public class WeaponSystem : ComponentSystem
	{
		public EntityQuery weaponQueryT; // Translation
		public EntityQuery weaponQueryLtW; // Local To World
		private Dictionary<int, Weapon> weapons;
		protected override void OnCreate()
		{
			var weaponQueryDesc = new EntityQueryDesc()
			{
				All = new ComponentType[] { typeof(WeaponData), typeof(Translation), typeof(FactionData), typeof(Rotation) },
				None = new ComponentType[] { typeof(LocalToWorld) }
			};
			weaponQueryT = GetEntityQuery(weaponQueryDesc);

			weaponQueryLtW = GetEntityQuery(typeof(WeaponData), typeof(LocalToWorld), typeof(FactionData));

			weapons = Config.GetIndexSettings<Weapon>();
		}

		protected override void OnUpdate()
		{
			UpdateT();
			UpdateLtW();
		}

		private void UpdateT()
		{
			NativeArray<Entity> entityArray = weaponQueryT.ToEntityArray(Allocator.TempJob);
			NativeArray<WeaponData> weaponDataArray = weaponQueryT.ToComponentDataArray<WeaponData>(Allocator.TempJob);
			NativeArray<Translation> translationDataArray = weaponQueryT.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<Rotation> rotationDataArray = weaponQueryT.ToComponentDataArray<Rotation>(Allocator.TempJob);
			NativeArray<FactionData> factionDataArray = weaponQueryT.ToComponentDataArray<FactionData>(Allocator.TempJob);

			for (int i = 0; i < weaponDataArray.Length; ++i)
			{
				Entity entity = entityArray[i];
				// If the weapon is on a ship and the ship is disabled, skip it
				if (EntityManager.HasComponent<ShipData>(entityArray[i])
					&& EntityManager.GetComponentData<ShipData>(entityArray[i]).disabled)
				{
					continue;
				}

				WeaponData weaponData = weaponDataArray[i];
				weaponData.timer -= Time.deltaTime;

				if (weaponData.disabled)
				{
					continue;
				}

				if (weaponData.shooting && weaponData.timer < 0 && !weaponData.disabled)
				{
					bool playSound = !EntityManager.HasComponent<DroneData>(entity);
					Weapon weapon;
					if (weapons.TryGetValue(weaponData.weaponIndex, out weapon))
					{
						float cooldown = weapon.Shoot(
							weaponData.weaponLevel,
							translationDataArray[i].Value + weaponData.position,
							rotationDataArray[i].Value,
							factionDataArray[i].faction, playSound);

						weaponData.timer = cooldown;
					}
					else
					{
						Debug.LogWarning("Weapon at index " + weaponData.weaponIndex + " not found");
					}
				}
				EntityManager.SetComponentData(entityArray[i], weaponData);
			}
			entityArray.Dispose();
			weaponDataArray.Dispose();
			translationDataArray.Dispose();
			rotationDataArray.Dispose();
			factionDataArray.Dispose();
		}

		private void UpdateLtW()
		{
			NativeArray<Entity> entityArray = weaponQueryLtW.ToEntityArray(Allocator.TempJob);
			NativeArray<WeaponData> weaponDataArray = weaponQueryLtW.ToComponentDataArray<WeaponData>(Allocator.TempJob);
			NativeArray<LocalToWorld> localToWorldDataArray = weaponQueryLtW.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);
			NativeArray<FactionData> factionDataArray = weaponQueryLtW.ToComponentDataArray<FactionData>(Allocator.TempJob);

			for (int i = 0; i < weaponDataArray.Length; ++i)
			{
				WeaponData weaponData = weaponDataArray[i];
				weaponData.timer -= Time.deltaTime;

				if (weaponData.disabled) continue;

				if (weaponData.shooting && weaponData.timer < 0)
				{
					Weapon weapon;
					if (weapons.TryGetValue(weaponData.weaponIndex, out weapon))
					{
						DecomposedMatrix decMatrix = RenderUtility.DecomposeMatrix(localToWorldDataArray[i].Value);
						float cooldown = weapon.Shoot(
							weaponData.weaponLevel,
							decMatrix.position + weaponData.position,
							decMatrix.rotation,
							factionDataArray[i].faction);

						weaponData.timer = cooldown;
					}
					else
					{
						Debug.LogWarning("Weapon at index " + weaponData.weaponIndex + " not found");
					}
				}
				EntityManager.SetComponentData(entityArray[i], weaponData);
			}
			entityArray.Dispose();
			weaponDataArray.Dispose();
			localToWorldDataArray.Dispose();
			factionDataArray.Dispose();
		}
	}
}