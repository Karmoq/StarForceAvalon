using System;
using KAR.ECS.Physics;
using StarForce.Weapons;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships.Player
{
	[UpdateInGroup(typeof(PlayerUpdateGroup))]
	[UpdateAfter(typeof(PlayerUpdateSystem))]
	public class DroneSystem : ComponentSystem
	{
		public EntityQuery droneQuery;
		public EntityQuery dronePositionQuery;

		protected override void OnCreate()
		{
			droneQuery = GetEntityQuery(typeof(DroneData), typeof(Translation), typeof(VelocityData), typeof(WeaponData), typeof(ShipData));
			dronePositionQuery = GetEntityQuery(typeof(PlayerData), typeof(DronePosition), typeof(InputData));
		}

		protected override void OnUpdate()
		{
			UpdateDrones();
			UpdateDronePositions();
		}

		#region Drones
		private void UpdateDrones()
		{
			NativeArray<Entity> droneArray = droneQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<DroneData> droneDataArray = droneQuery.ToComponentDataArray<DroneData>(Allocator.TempJob);
			NativeArray<Translation> translationArray = droneQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<VelocityData> velocityArray = droneQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<WeaponData> weaponArray = droneQuery.ToComponentDataArray<WeaponData>(Allocator.TempJob);
			NativeArray<ShipData> shipDataArray = droneQuery.ToComponentDataArray<ShipData>(Allocator.TempJob);

			for (int i = 0; i < droneArray.Length; i++)
			{
				var drone = droneArray[i];
				var droneData = droneDataArray[i];
				var velocity = velocityArray[i];
				var translation = translationArray[i];
				var weapon = weaponArray[i];
				var droneShipData = shipDataArray[i];

				var player = droneData.player;
				var playerData = EntityManager.GetComponentData<PlayerData>(player);
				var playerTranslation = EntityManager.GetComponentData<Translation>(player);
				var playerWeapon = EntityManager.GetComponentData<WeaponData>(player);

				if (droneData.transformTimer > 0)
				{
					droneData.transformTimer -= Time.deltaTime;
					droneShipData.disabled = true;
				}
				else
				{
					droneShipData.disabled = false;
					#region Drone Position
					var positions = EntityManager.GetBuffer<DronePosition>(player);
					for (int pos = 0; pos < positions.Length; pos++)
					{
						if (positions[pos].drone == drone)
						{
							float3 diff = (playerTranslation.Value + positions[pos].position) - translation.Value;

							if (math.length(diff) > playerData.droneSpeed * Time.deltaTime)
							{
								velocity.Value = math.normalize(diff) * playerData.droneSpeed;
							}
							else
							{
								velocity.Value = Vector3.zero;
							}
							EntityManager.SetComponentData(drone, velocity);
							break;
						}
					}
					#endregion

					#region Weapon
					weapon.weaponIndex = playerWeapon.weaponIndex;
					weapon.weaponLevel = playerWeapon.weaponLevel;
				}
				EntityManager.SetComponentData(drone, weapon);
				EntityManager.SetComponentData(drone, droneData);
				EntityManager.SetComponentData(drone, droneShipData);

				#endregion
			}

			droneArray.Dispose();
			droneDataArray.Dispose();
			translationArray.Dispose();
			velocityArray.Dispose();
			weaponArray.Dispose();
			shipDataArray.Dispose();
		}
		#endregion

		#region DronePositions
		// TODO: Jobify this
		private void UpdateDronePositions()
		{
			NativeArray<Entity> playerArray = dronePositionQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<PlayerData> playerDataArray = dronePositionQuery.ToComponentDataArray<PlayerData>(Allocator.TempJob);
			NativeArray<InputData> inputDataArray = dronePositionQuery.ToComponentDataArray<InputData>(Allocator.TempJob);

			for (int i = 0; i < playerArray.Length; i++)
			{
				var player = playerArray[i];
				var playerData = playerDataArray[i];
				var inputData = inputDataArray[i];
				var dronePositions = EntityManager.GetBuffer<DronePosition>(player);

				if (inputData.switchFormationAxis != 0)
				{
					int formationIndex = (int)playerData.droneFormation;
					formationIndex += inputData.switchFormationAxis;

					if (formationIndex >= Enum.GetValues(typeof(DroneFormation)).Length)
					{
						formationIndex = 0;
					}
					if (formationIndex < 0)
					{
						formationIndex = Enum.GetValues(typeof(DroneFormation)).Length;
					}
					playerData.droneFormation = (DroneFormation)formationIndex;
				}

				playerData.droneTimer += Time.deltaTime;
				switch (playerData.droneFormation)
				{
					case DroneFormation.Backline:
						UpdateBacklineFormation(dronePositions);
						break;
					case DroneFormation.Circle:
						UpdateCircleFormation(dronePositions, playerData.droneTimer * playerData.droneSpeed * 0.01f);
						break;
					case DroneFormation.Geese:
						UpdateGeeseFormation(dronePositions);
						break;
				}
				EntityManager.SetComponentData(player, playerData);
			}

			playerArray.Dispose();
			playerDataArray.Dispose();
			inputDataArray.Dispose();
		}

		public float spacing = 30;
		private void UpdateBacklineFormation(DynamicBuffer<DronePosition> positions)
		{
			for (int i = 0; i < positions.Length; ++i)
			{
				var position = positions[i];
				position.position = Vector3.left * (i + 1.5f) * spacing;
				positions[i] = position;
			}
		}
		private void UpdateCircleFormation(DynamicBuffer<DronePosition> positions, float timeOffset)
		{
			float circumference = math.PI * spacing;
			for (int i = 0; i < positions.Length; ++i)
			{
				var position = positions[i];
				float offset = circumference * ((float)i / positions.Length);
				Vector3 pos = new Vector3();
				pos.x = spacing * 2 * math.cos(offset + timeOffset);
				pos.y = spacing * 2 * math.sin(offset + timeOffset);
				position.position = pos;
				positions[i] = position;
			}
		}
		private void UpdateGeeseFormation(DynamicBuffer<DronePosition> positions)
		{
			int half = (int)(positions.Length * 0.5f);
			for (int i = 0; i < positions.Length; ++i)
			{
				var position = positions[i];
				float x = ((i - half) + 0.5f) * spacing;
				float y = ((i - half) + 0.5f) * spacing;

				x = -Mathf.Abs(x);
				position.position = new Vector3(x, y);

				positions[i] = position;
			}
		}

		#endregion
	}
}