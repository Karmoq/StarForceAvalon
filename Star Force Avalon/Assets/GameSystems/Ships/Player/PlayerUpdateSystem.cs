using System.Collections.Generic;
using KAR.ECS;
using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using KAR.ECS.Rendering;
using KAR.ECS.Rendering.Animation;
using KAR.Systems;
using StarForce.Sound;
using StarForce.Weapons;
using TriggerActionSystem.Events;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace StarForce.Ships.Player
{
	[UpdateInGroup(typeof(PlayerUpdateGroup))]
	public class PlayerUpdateSystem : ComponentSystem
	{
		public static bool godMode = false;

		#region Singleton
		private static PlayerUpdateSystem _singleton;
		public static PlayerUpdateSystem singleton
		{
			get
			{
				return _singleton;
			}
		}
		#endregion
		public static bool debug = false;
		#region Queries
		public EntityQuery weaponQuery;
		public EntityQuery shootQuery;
		public EntityQuery healthQuery;
		public EntityQuery animationQuery;
		public EntityQuery blinkingQuery;
		#endregion

		private Dictionary<int, Weapon> weapons;
		protected override void OnCreate()
		{
			_singleton = this;
			weaponQuery = GetEntityQuery(typeof(PlayerData), typeof(WeaponData), typeof(InputData));
			shootQuery = GetEntityQuery(typeof(InputData), typeof(WeaponData));
			healthQuery = GetEntityQuery(typeof(PlayerData), typeof(HealthData), typeof(RectColliderData));
			animationQuery = GetEntityQuery(typeof(PlayerData), typeof(VelocityData), typeof(SpriteAnimationData), typeof(ShipData));
			blinkingQuery = GetEntityQuery(typeof(PlayerData), typeof(HealthData), typeof(SpriteTinterData));

			weapons = Config.GetIndexSettings<Weapon>();
		}
		protected override void OnUpdate()
		{
			UpdateWeapon();
			Shoot();
			UpdateHealth();
			Animate();
		}

		#region Weapon
		public void UpdateWeapon()
		{
			NativeArray<Entity> entityArray = weaponQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<PlayerData> playerDataArray = weaponQuery.ToComponentDataArray<PlayerData>(Allocator.TempJob);
			NativeArray<WeaponData> weaponDataArray = weaponQuery.ToComponentDataArray<WeaponData>(Allocator.TempJob);
			NativeArray<InputData> inputDataArray = weaponQuery.ToComponentDataArray<InputData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				WeaponData weaponData = weaponDataArray[i];
				PlayerData playerData = playerDataArray[i];
				InputData inputData = inputDataArray[i];

				int selected = playerData.selectedWeapon;
				weaponData.weaponLevel = playerData.weaponLevel;
				if (inputData.switchWeaponAxis != 0)
				{
					SoundData soundData = EntityManager.GetComponentData<SoundData>(entity);
					GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
					AkSoundEngine.PostEvent("Chiyori_Ship_ChangeWeapon", soundObject);

					if (debug) Debug.Log(inputData.switchWeaponAxis);

					playerData.selectedWeapon += inputData.switchWeaponAxis;
					if (playerData.selectedWeapon >= 4) playerData.selectedWeapon = 1;
					if (playerData.selectedWeapon <= 0) playerData.selectedWeapon = 3;

					switch (playerData.selectedWeapon)
					{
						case 1:
							weaponData.weaponIndex = playerData.weapon1Index;
							break;
						case 2:
							weaponData.weaponIndex = playerData.weapon2Index;
							break;
						case 3:
							weaponData.weaponIndex = playerData.weapon3Index;
							break;
					}

					Weapon weapon;
					if (weapons.TryGetValue(weaponData.weaponIndex, out weapon))
					{
						HUDController.SetWeaponIcon(weapon.GetIcon(playerData.weaponLevel));
					}
				}

				if (playerData.tractor != Entity.Null)
				{
					TractorData tractorData = EntityManager.GetComponentData<TractorData>(playerData.tractor);
					weaponData.disabled = tractorData.active;
				}
				EntityManager.SetComponentData(entity, playerData);
				EntityManager.SetComponentData(entity, weaponData);
			}

			entityArray.Dispose();
			playerDataArray.Dispose();
			inputDataArray.Dispose();
			weaponDataArray.Dispose();
		}
		#endregion

		#region Shoot
		private void Shoot()
		{
			NativeArray<Entity> entityArray = shootQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<InputData> inputDataArray = shootQuery.ToComponentDataArray<InputData>(Allocator.TempJob);
			NativeArray<WeaponData> weaponDataArray = shootQuery.ToComponentDataArray<WeaponData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				InputData inputData = inputDataArray[i];
				WeaponData weaponData = weaponDataArray[i];
				weaponData.shooting = inputData.shootButton;
				EntityManager.SetComponentData(entityArray[i], weaponData);
			}

			entityArray.Dispose();
			inputDataArray.Dispose();
			weaponDataArray.Dispose();
		}
		#endregion

		#region Health
		public void UpdateHealth()
		{
			NativeArray<Entity> entityArray = healthQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<PlayerData> playerArray = healthQuery.ToComponentDataArray<PlayerData>(Allocator.TempJob);
			NativeArray<HealthData> healthArray = healthQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; ++i)
			{
				Entity entity = entityArray[i];
				List<CollisionDetectionSystem.Collision> collisions = CollisionDetectionSystem.GetCollisions(entity);
				HealthData healthData = healthArray[i];

				foreach (var collision in collisions)
				{

					if (collision.edgeCollidee != null) // Collision with walls
					{
						healthData.damageLastFrame += 1;

						SoundData soundData = World.Active.EntityManager.GetComponentData<SoundData>(entity);
						if (soundData.cooldown == 0)
						{
							GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
							AkSoundEngine.PostEvent("Chiyori_Ship_Collision", soundObject);

							soundData.cooldown = 0.5f;
							EntityManager.SetComponentData(entity, soundData);

						}


						if (CollisionDetectionSystem.debug) Debug.Log("Took damage from wall collision");
					}
				}

				if (healthData.health < 1 && godMode)
				{
					healthData.invulnerableTimer = HealthData.invulnerable;
					healthData.health = 1;
				}

				EntityManager.SetComponentData(entity, healthData);
				HUDController.SetHealth(healthData.health);
				AkSoundEngine.SetRTPCValue("Player_Health", healthData.health);
			}

			entityArray.Dispose();
			playerArray.Dispose();
			healthArray.Dispose();
		}
		#endregion

		#region Animate
		public void Animate()
		{
			NativeArray<Entity> entityArray = animationQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<VelocityData> velocityDataArray = animationQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> spriteAnimationDataArray = animationQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<ShipData> shipDataArray = animationQuery.ToComponentDataArray<ShipData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				SpriteAnimationData animationData = spriteAnimationDataArray[i];
				VelocityData velocityData = velocityDataArray[i];

				float verticalVelocity = velocityData.Value.y;
				ShipData shipData = shipDataArray[i];

				verticalVelocity /= shipData.maxSpeed;
				verticalVelocity *= 0.5f;
				verticalVelocity += 0.5f;

				SpriteAnimation animation = Config.GetSetting<SpriteAnimation>(animationData.animationID);
				animationData.play = false;
				animationData.currentTime = verticalVelocity / animation.length;

				EntityManager.SetComponentData(entityArray[i], animationData);
			}

			shipDataArray.Dispose();
			spriteAnimationDataArray.Dispose();
			velocityDataArray.Dispose();
			entityArray.Dispose();

			Blink();
		}

		public void Blink()
		{
			NativeArray<Entity> blinkArray = blinkingQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HealthData> healthDataArray = blinkingQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);
			NativeArray<SpriteTinterData> spriteTinterArray = blinkingQuery.ToComponentDataArray<SpriteTinterData>(Allocator.TempJob);
			for (int i = 0; i < blinkArray.Length; i++)
			{
				Entity player = blinkArray[i];
				HealthData healthData = healthDataArray[i];
				SpriteTinterData spriteTinter = spriteTinterArray[i];

				if (healthData.invulnerableTimer > 0)
				{
					spriteTinter.multiplyColor = (float4)((Mathf.Sin(healthData.invulnerableTimer * 100) > 0)
						? new Vector4(1, 1, 1, 1) : new Vector4(0, 0, 0, 0));
				}
				else
				{
					spriteTinter.multiplyColor = (float4)new Vector4(1, 1, 1, 1);
				}

				EntityManager.SetComponentData(player, spriteTinter);

			}
			blinkArray.Dispose();
			healthDataArray.Dispose();
			spriteTinterArray.Dispose();
		}

		#endregion

		public static void DestroyAllPlayers()
		{
			NativeArray<Entity> playerArray = singleton.healthQuery.ToEntityArray(Allocator.TempJob);
			for (int i = 0; i < playerArray.Length; i++)
			{
				Entity player = playerArray[i];
				EntityUtility.RemoveSafeComponentData<PlayerData>(player);
				singleton.EntityManager.AddComponentData(player, new DestroyData());
			}
			playerArray.Dispose();
		}

		public static void PlayHitSound(Entity collidee)
		{
			if (World.Active.EntityManager.HasComponent<FactionData>(collidee))
			{
				FactionData factionData = World.Active.EntityManager.GetComponentData<FactionData>(collidee);
				Faction faction = factionData.faction;
				if (faction == Faction.Enemy)
				{
					if (!World.Active.EntityManager.HasComponent<SoundData>(collidee))
					{
						SoundData soundData = new SoundData();
						soundData.ID = SoundManager.AddSoundInstance();
						World.Active.EntityManager.AddComponentData(collidee, soundData);
					}

					SoundData playerSoundData = World.Active.EntityManager.GetComponentData<SoundData>(collidee);
					GameObject soundObject = SoundManager.GetSoundInstance(playerSoundData.ID);
					AkSoundEngine.PostEvent("Chiyori_Weapon_HitConfirm", soundObject);
				}
				else
				{
					SoundData playerSoundData = World.Active.EntityManager.GetComponentData<SoundData>(collidee);
					GameObject soundObject = SoundManager.GetSoundInstance(playerSoundData.ID);
					AkSoundEngine.PostEvent("Chiyori_Ship_Hit", soundObject);
				}
			}
		}
	}
}