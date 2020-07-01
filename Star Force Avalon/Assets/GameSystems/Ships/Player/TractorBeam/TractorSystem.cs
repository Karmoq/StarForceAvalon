using System.Collections.Generic;
using KAR.ECS;
using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using KAR.ECS.Rendering;
using KAR.ECS.Rendering.Animation;
using KAR.Systems;
using StarForce.Projectiles;
using StarForce.Ships.Status;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships.Player
{
	[UpdateInGroup(typeof(PlayerUpdateGroup))]
	[UpdateAfter(typeof(PlayerUpdateSystem))]
	public class TractorSystem : ComponentSystem
	{
		// TODO: Split PullableData into Pullable and upgraderData
		public static bool debug = false;
		public EntityQuery initializationQuery;
		public EntityQuery updateQuery;
		public EntityQuery pullQuery;
		public EntityQuery pullableQuery;
		protected override void OnCreate()
		{
			initializationQuery = GetEntityQuery(typeof(TractorData), typeof(PreviousParent));
			updateQuery = GetEntityQuery(typeof(TractorData), typeof(InputData), typeof(SpriteAnimationData), typeof(SoundData));
			pullQuery = GetEntityQuery(typeof(TractorData), typeof(LocalToWorld));
			pullableQuery = GetEntityQuery(typeof(Ships.PullableData), typeof(Translation), typeof(RectColliderData), typeof(FactionData));
		}

		protected override void OnUpdate()
		{
			Initialize();
			UpdateTractor(); // Update the tractor itself
			Pull(); // Pull and absorb enemies
		}

		#region Initialize
		private void Initialize()
		{
			NativeArray<Entity> entityArray = initializationQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TractorData> tractorDataArray = initializationQuery.ToComponentDataArray<TractorData>(Allocator.TempJob);
			NativeArray<PreviousParent> parentDataArray = initializationQuery.ToComponentDataArray<PreviousParent>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				TractorData tractor = tractorDataArray[i];
				if (tractor.initialized == false)
				{
					Entity parent = parentDataArray[i].Value;
					if (EntityManager.HasComponent<PlayerData>(parent))
					{
						PlayerData playerData = EntityManager.GetComponentData<PlayerData>(parent);
						playerData.tractor = entity;
						EntityManager.SetComponentData(parent, playerData);

						tractor.player = parent;
						tractor.initialized = true;
					}
					else
					{
						Debug.LogError("Parent entity is not a player! This should not happen!");
					}
				}

				EntityManager.SetComponentData(entity, tractor);
			}

			parentDataArray.Dispose();
			tractorDataArray.Dispose();
			entityArray.Dispose();
		}
		#endregion

		#region Update
		private void UpdateTractor()
		{
			NativeArray<Entity> entityArray = updateQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TractorData> tractorArray = updateQuery.ToComponentDataArray<TractorData>(Allocator.TempJob);
			NativeArray<InputData> inputArray = updateQuery.ToComponentDataArray<InputData>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> spriteAnimationArray = updateQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<SoundData> soundDataArray = updateQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				TractorData tractorData = tractorArray[i];
				InputData inputData = inputArray[i];
				SpriteAnimationData animationData = spriteAnimationArray[i];
				SoundData soundData = soundDataArray[i];

				tractorData = UpdateState(tractorData, inputData.tractorButton);

				animationData = UpdateAnimation(animationData, tractorData);

				soundData = UpdateSound(soundData, tractorData); // Sound Triggers and RTPC

				HUDController.SetTractorEnergy((tractorData.energy / tractorData.maxEnergy));

				EntityManager.SetComponentData(entity, tractorData);
				EntityManager.SetComponentData(entity, animationData);
				EntityManager.SetComponentData(entity, soundData);
			}

			entityArray.Dispose();
			tractorArray.Dispose();
			inputArray.Dispose();
			spriteAnimationArray.Dispose();
			soundDataArray.Dispose();
		}

		private TractorData UpdateState(TractorData tractorData, bool buttonPressed)
		{
			if (buttonPressed)
			{
				if (tractorData.energy > 0) // Tractor has energy
				{
					tractorData.energy -= Time.deltaTime * tractorData.dechargeSpeed; // Reduce energy
					tractorData.strength += Time.deltaTime; // Increase Strength
				}
				else // Tractor has no energy
				{
					tractorData.strength -= Time.deltaTime; // Decrease Strength
				}
			}
			else // Button not pressed
			{
				tractorData.strength -= Time.deltaTime; // Decrease Strength
				if (tractorData.strength <= 0) // Recharge the tractor only when its completely off
				{
					tractorData.energy += Time.deltaTime * tractorData.rechargeSpeed;
				}
			}
			tractorData.energy = Mathf.Clamp(tractorData.energy, 0, tractorData.maxEnergy);
			tractorData.strength = Mathf.Clamp(tractorData.strength, 0, tractorData.maxStrength);

			tractorData.active = tractorData.strength == tractorData.maxStrength;

			return tractorData;
		}

		private SpriteAnimationData UpdateAnimation(SpriteAnimationData animationData, TractorData tractorData)
		{
			if (tractorData.active)
			{
				animationData.animationID = tractorData.loopAnimationID;
				animationData.play = true;
			}
			else
			{
				animationData.animationID = tractorData.buildUpAnimationID;
				animationData.play = false; // Stop the automatic playing
				float chargePerc = tractorData.strength / tractorData.maxStrength; // Calculate the percentage of the charge
				SpriteAnimation animation = SpriteAnimationSystem.GetAnimation(animationData.animationID); // Get the animation
				animationData.currentTime = chargePerc * animation.length; // Set the normalized time
			}
			return animationData;
		}

		private SoundData UpdateSound(SoundData soundData, TractorData tractorData)
		{
			GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);

			// Activation Trigger
			if (tractorData.strength > 0 && !soundData.isPlaying)
			{
				AkSoundEngine.PostEvent("Chiyori_Weapon_Tractorbeam_Activate", soundObject);
				soundData.isPlaying = true;
				if (debug) Debug.Log("Activated");
			}
			else if (tractorData.strength == 0 && soundData.isPlaying) // Deactivation Trigger
			{
				AkSoundEngine.PostEvent("Chiyori_Weapon_Tractorbeam_Deactivate", soundObject);
				soundData.isPlaying = false;
			}
			AkSoundEngine.SetRTPCValue("Tractor_Energy", (tractorData.energy / tractorData.maxEnergy) * 100, soundObject);
			return soundData;
		}
		#endregion

		#region Pull
		// TODO: Jobify this (This will be damn hard)
		private void Pull()
		{
			NativeArray<Entity> tractorArray = pullQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<TractorData> tractorDataArray = pullQuery.ToComponentDataArray<TractorData>(Allocator.TempJob);
			NativeArray<LocalToWorld> localToWorldArray = pullQuery.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);

			NativeArray<Entity> pullableArray = pullableQuery.ToEntityArray(Allocator.TempJob);

			for (int i = 0; i < tractorArray.Length; ++i)
			{
				var tractor = tractorArray[i];
				var tractorData = tractorDataArray[i];

				Vector3 tractorPosition = localToWorldArray[i].Position;
				List<Rect> pullAreas = GenerateRects(tractorData, tractorPosition);

				if (tractorData.active)
				{
					if (tractorData.currentEntity == Entity.Null)
					{
						tractorData.currentEntity = SearchForNewEntity(pullAreas, pullableArray);
					}
					else
					{
						tractorData = UpdateCurrentEntity(tractorData, tractorPosition, pullAreas);
					}
				}
				else
				{
					tractorData = ReleaseCurrentEntity(tractor, tractorData);
				}

				EntityManager.SetComponentData(tractor, tractorData);
			} // for entity

			tractorArray.Dispose();
			tractorDataArray.Dispose();
			localToWorldArray.Dispose();

			pullableArray.Dispose();
		}
		#endregion

		/// <summary> Searches for a new entity to pull </summary>
		private Entity SearchForNewEntity(List<Rect> pullAreas, NativeArray<Entity> pullables)
		{
			for (int i = 0; i < pullables.Length; i++)
			{
				FactionData factionData = EntityManager.GetComponentData<FactionData>(pullables[i]);
				if (factionData.faction != Faction.Player)
				{
					Translation translation = EntityManager.GetComponentData<Translation>(pullables[i]);
					RectColliderData collider = EntityManager.GetComponentData<RectColliderData>(pullables[i]);
					Rect rect = CollisionDetectionSystem.GetRect(collider, translation);

					if (IsInAreas(pullAreas, rect))
					{
						return pullables[i];
					}
				}
			}
			return Entity.Null;
		}

		private TractorData UpdateCurrentEntity(TractorData tractorData, Vector3 tractorPosition, List<Rect> pullAreas)
		{
			Entity entity = tractorData.currentEntity;
			if (!ValidatePullable(entity)) // Check if the entity is invalid
			{
				DisableShip(entity, false);
				tractorData.currentEntity = Entity.Null;
			}
			else // Entity is valid
			{
				RectColliderData collider = EntityManager.GetComponentData<RectColliderData>(entity);
				Translation translation = EntityManager.GetComponentData<Translation>(entity);
				Vector3 position = translation.Value;
				if (EntityManager.HasComponent<LocalToWorld>(entity))
				{
					position = EntityManager.GetComponentData<LocalToWorld>(entity).Position;
				}

				Rect pulledRect = CollisionDetectionSystem.GetRect(position, collider.size);

				if (IsInAreas(pullAreas, pulledRect)) // Check if the entity is still in the pulling area
				{
					DisableShip(entity, true);
					tractorData = PullCurrentEntity(tractorData, tractorPosition, position);

					tractorData = AbsorbCurrentEntity(tractorData, tractorPosition, pulledRect);
				}
				else // Entity went out of the pulling area
				{
					DisableShip(entity, false);
					tractorData.currentEntity = Entity.Null;
				}
			}
			return tractorData;
		}

		private TractorData PullCurrentEntity(TractorData tractorData, Vector3 tractorPosition, Vector3 pulledPosition)
		{
			if (debug) Debug.Log("Pulling " + tractorData.currentEntity);
			VelocityData velocity = EntityManager.GetComponentData<VelocityData>(tractorData.currentEntity);

			Vector3 diff = (tractorPosition + (Vector3)tractorData.absorbAreaPosition) - pulledPosition;
			velocity.Value = diff.normalized * tractorData.pullSpeed;
			EntityManager.SetComponentData(tractorData.currentEntity, velocity);

			return tractorData;
		}

		private TractorData ReleaseCurrentEntity(Entity player, TractorData tractorData)
		{
			if (tractorData.currentEntity != Entity.Null)
			{
				SoundData soundData = EntityManager.GetComponentData<SoundData>(player);
				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				AkSoundEngine.PostEvent("Chiyori_Weapon_Tractorbeam_EnemyPush", soundObject);

				PullableData pullableData = EntityManager.GetComponentData<PullableData>(tractorData.currentEntity);

				if (pullableData.absorbTimer < pullableData.absorbTime) // Did we start absorbing?
				{
					float absorbRatio = pullableData.absorbTime != 0 ? (pullableData.absorbTimer / pullableData.absorbTime) : 1;
					float projectileSpeed = 300 + (absorbRatio * 200);

					EntityPrefab projectilePrefab = Config.GetSetting<EntityPrefab>("ReleasedEnemy");

					Entity projectile = projectilePrefab.Instantiate(EntityUtility.GetGlobalPosition(tractorData.currentEntity));

					EntityUtility.SetOrAddComponentData(projectile, new BulletData() { damage = (int)(projectileSpeed * 0.1f) });
					EntityUtility.SetOrAddComponentData(projectile, new FactionData() { faction = Faction.Player });
					EntityUtility.SetOrAddComponentData(projectile, new VelocityData() { Value = Vector3.right * projectileSpeed });

					SpriteAnimationData animationData = EntityManager.GetComponentData<SpriteAnimationData>(tractorData.currentEntity);
					animationData.normalized = false;
					animationData.play = false;
					EntityUtility.SetOrAddComponentData(projectile, animationData);

					EntityManager.AddComponentData(tractorData.currentEntity, new DestroyData());
				}
				else
				{
					// Stun for a few seconds
					EntityUtility.SetOrAddComponentData(tractorData.currentEntity, new StunData() { stunTimer = 1, deccelerate = true });

					if (EntityManager.HasComponent<VelocityData>(tractorData.currentEntity)) // Shoot the pulled entity away
					{
						EntityManager.SetComponentData(tractorData.currentEntity, new VelocityData() { Value = Vector3.right * 200 });
					}
				}
				tractorData.currentEntity = Entity.Null;
			}
			return tractorData;
		}

		#region Absorbing
		private TractorData AbsorbCurrentEntity(TractorData tractorData, Vector3 tractorPosition, Rect pulledRect)
		{
			PullableData pullableData = EntityManager.GetComponentData<PullableData>(tractorData.currentEntity);
			if (pullableData.type != UpgradeType.None)
			{
				if (debug) Debug.Log("Absorbing");

				Rect absorbArea = new Rect();
				absorbArea.size = tractorData.absorbAreaSize;
				absorbArea.center = (Vector2)tractorPosition + tractorData.absorbAreaPosition;

				if (pulledRect.Overlaps(absorbArea))
				{
					EntityManager.SetComponentData(tractorData.currentEntity, new VelocityData()); // Reset the speed to prevent jittering

					if (pullableData.absorbTimer > 0)
					{
						pullableData.absorbTimer -= Time.deltaTime;
					}

					if (pullableData.absorbTimer <= 0)
					{
						Absorb(tractorData.player, tractorData.currentEntity);
						tractorData.currentEntity = Entity.Null;
						return tractorData;
					}
					EntityManager.SetComponentData(tractorData.currentEntity, pullableData);

					if (EntityManager.HasComponent<SpriteAnimationData>(tractorData.currentEntity))
					{
						SpriteAnimationData spriteAnimationData = EntityManager.GetComponentData<SpriteAnimationData>(tractorData.currentEntity);
						spriteAnimationData.animationID = pullableData.absorbAnimationID;
						spriteAnimationData.play = false;
						spriteAnimationData.normalized = true;
						spriteAnimationData.currentTime = 1 - (pullableData.absorbTime != 0 ? (pullableData.absorbTimer / pullableData.absorbTime) : 0);

						EntityManager.SetComponentData(tractorData.currentEntity, spriteAnimationData);
					}

				}
			}
			return tractorData;
		}

		private void Absorb(Entity player, Entity absorbedEntity)
		{
			PullableData upgraderData = EntityManager.GetComponentData<PullableData>(absorbedEntity);
			switch (upgraderData.type)
			{
				case UpgradeType.Drone:
					Vector3 position = EntityManager.GetComponentData<Translation>(absorbedEntity).Value;
					AbsorbAsDrone(player, position);
					break;
				case UpgradeType.Health:
					AbsorbForHealth(player, absorbedEntity);
					break;
				case UpgradeType.Weapon:
					AbsorbForWeapon(player, absorbedEntity);
					break;
			}
			EntityManager.AddComponentData(absorbedEntity, new DestroyData());
		}

		private void AbsorbAsDrone(Entity player, Vector3 position)
		{
			SoundData soundData = EntityManager.GetComponentData<SoundData>(player);
			GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
			AkSoundEngine.PostEvent("Chiyori_Weapon_Tractorbeam_EnemyMorph", soundObject);

			Entity drone = PrefabManager.Instantiate(Config.GetSetting<EntityPrefab>("Drone"));

			#region Drone

			DroneData droneData = EntityManager.GetComponentData<DroneData>(drone);
			droneData.player = player;
			EntityUtility.SetOrAddComponentData<DroneData>(drone, droneData);

			DynamicBuffer<DronePosition> dronePositions;
			// Get or intialize the drone position buffer
			if (EntityManager.HasComponent<DronePosition>(player))
			{
				dronePositions = EntityManager.GetBuffer<DronePosition>(player);
			}
			else
			{
				var playerData = EntityManager.GetComponentData<PlayerData>(player);
				dronePositions = EntityManager.AddBuffer<DronePosition>(player);
				NativeArray<DronePosition> positionArray = new NativeArray<DronePosition>(playerData.maxDroneCount, Allocator.TempJob);
				for (int i = 0; i < positionArray.Length; ++i)
				{
					positionArray[i] = new DronePosition() { drone = Entity.Null, position = new float3(0, 0, 0) };
				}
				dronePositions.AddRange(positionArray);
				positionArray.Dispose();
			}
			// Add the drone to the player 
			if (AddDroneToPlayer(drone, dronePositions))
			{
				if (debug) Debug.Log("Successfully added the ship " + drone + "as a drone to the player " + player);
			}
			else
			{ // Did not add the drone
				if (debug) Debug.Log("There were no empty slots left, drone gets destroyed");
				return;
			}
			#endregion

			#region Input
			InputData playerInputData = EntityManager.GetComponentData<InputData>(player);
			InputData inputData = new InputData()
			{
				inputIndex = playerInputData.inputIndex
			};
			EntityManager.SetComponentData(drone, inputData);
			#endregion

			EntityUtility.SetOrAddComponentData(drone, new Translation() { Value = position });
		}
		private bool AddDroneToPlayer(Entity drone, DynamicBuffer<DronePosition> dronePositions)
		{

			for (int i = 0; i < dronePositions.Length; ++i)
			{
				if (dronePositions[i].drone == Entity.Null)
				{
					DronePosition dronePosition = dronePositions[i];
					dronePosition.drone = drone;
					dronePositions[i] = dronePosition;
					return true;
				}
			}
			return false;
		}

		private void AbsorbForHealth(Entity player, Entity absorbedEntity)
		{
			SoundData soundData = EntityManager.GetComponentData<SoundData>(player);
			GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
			AkSoundEngine.PostEvent("Chiyori_Weapon_Tractorbeam_Absorb", soundObject);

			HealthData playerHealth = EntityManager.GetComponentData<HealthData>(player);
			playerHealth.health = Mathf.Clamp(playerHealth.health + 1, 0, playerHealth.maxHealth);
			EntityManager.SetComponentData(player, playerHealth);
			EntityManager.AddComponentData(absorbedEntity, new DestroyData());

		}
		private void AbsorbForWeapon(Entity player, Entity absorbedEntity)
		{
			SoundData soundData = EntityManager.GetComponentData<SoundData>(player);
			GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
			AkSoundEngine.PostEvent("Chiyori_Weapon_Tractorbeam_Absorb", soundObject);

			PlayerData playerData = EntityManager.GetComponentData<PlayerData>(player);
			playerData.weaponLevel++;
			EntityManager.SetComponentData(player, playerData);
			if (debug) Debug.Log("Upgraded Weapon to level " + playerData.weaponLevel);
			EntityManager.AddComponentData(absorbedEntity, new DestroyData());

		}
		#endregion

		#region Utility
		private void DisableShip(Entity entity, bool disabled)
		{
			if (entity != Entity.Null && EntityManager.HasComponent<ShipData>(entity))
			{
				ShipData shipData = EntityManager.GetComponentData<ShipData>(entity);
				shipData.disabled = disabled;
				EntityManager.SetComponentData(entity, shipData);

				TintShip(entity, disabled);
			}
		}

		private void TintShip(Entity entity, bool pulled)
		{
			Color color = Color.white;
			if (EntityManager.HasComponent<PullableData>(entity))
			{
				PullableData pullable = EntityManager.GetComponentData<PullableData>(entity);
				Color baseColor = PullableComponent.GetColorFromType(pullable.type);
				color = baseColor;
			}

			if (pulled)
			{
				color -= new Color(0.5f, 0.5f, 0, 0);
			}
			EntityUtility.SetOrAddComponentData(entity, new SpriteTinterData() { multiplyColor = (Vector4)color });

		}
		private bool ValidatePullable(Entity entity)
		{
			return entity != Entity.Null
				&& EntityManager.HasComponent<PullableData>(entity)
				&& EntityManager.HasComponent<Translation>(entity)
				&& EntityManager.HasComponent<RectColliderData>(entity)
				&& EntityManager.HasComponent<FactionData>(entity)
				&& EntityManager.GetComponentData<FactionData>(entity).faction != Faction.Player;
		}

		private bool IsInAreas(List<Rect> areas, Rect rect)
		{
			foreach (Rect area in areas)
			{
				if (area.Overlaps(rect))
				{
					return true;
				}
			}
			return false;
		}

		#endregion

		public static List<Rect> GenerateRects(TractorData tractorData, Vector2 position)
		{
			List<Rect> result = new List<Rect>();
			float incrementLength = 10;
			for (float x = 0; x < tractorData.pullAreaSize.x; x += incrementLength)
			{
				Rect rect = new Rect();

				float perc = x / tractorData.pullAreaSize.x;

				rect.size = new Vector2(incrementLength, tractorData.pullAreaSize.y * perc);

				rect.center = tractorData.pullAreaPosition + position + new Vector2(x, 0);
				result.Add(rect);
			}
			return result;
		}
	}
}