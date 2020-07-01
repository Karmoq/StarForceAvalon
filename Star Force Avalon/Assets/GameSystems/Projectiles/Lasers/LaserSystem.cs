using KAR.ECS;
using KAR.ECS.Physics;
using KAR.ECS.Rendering.Animation;
using StarForce.Ships;
using StarForce.Ships.Player;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Projectiles.Lasers
{
	[UpdateInGroup(typeof(WeaponUpdateGroup))]
	public class LaserSystem : ComponentSystem
	{

		public EntityQuery laserQuery;
		public EntityQuery playerQuery;
		protected override void OnCreate()
		{
			laserQuery = GetEntityQuery(typeof(LaserData));
			playerQuery = GetEntityQuery(typeof(PlayerData), typeof(Translation), typeof(RectColliderData), typeof(HealthData));
		}

		protected override void OnUpdate()
		{
			InitializeLaser();
			UpdateLaser();
		}

		private void InitializeLaser()
		{
			NativeArray<Entity> laserArray = laserQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<LaserData> laserDataArray = laserQuery.ToComponentDataArray<LaserData>(Allocator.TempJob);

			for (int i = 0; i < laserArray.Length; i++)
			{
				Entity laser = laserArray[i];
				LaserData laserData = laserDataArray[i];

				Vector3 position = EntityUtility.GetGlobalPosition(laser);

				if (laserData.initialized == 0)
				{
					laserData.initialized++;
				}
				else if (laserData.initialized == 1)
				{

					var children = EntityManager.GetBuffer<Child>(laser);
					var childrenArray = children.ToNativeArray(Allocator.TempJob);
					laserData.laserAnimationEntity = childrenArray[0].Value;
					childrenArray.Dispose();

#if UNITY_EDITOR
					EntityManager.SetName(laserData.laserAnimationEntity, "Laser Animation");
					EntityManager.SetName(laser, "Laser");
#endif

					laserData.shootingTimer = laserData.shootingTime;
					laserData.cooldownTimer = laserData.cooldown;

					laserData.initialized++;
				}
				EntityManager.SetComponentData(laser, laserData);
			}
			laserArray.Dispose();
			laserDataArray.Dispose();
		}

		private void UpdateLaser()
		{
			NativeArray<Entity> laserArray = laserQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<LaserData> laserDataArray = laserQuery.ToComponentDataArray<LaserData>(Allocator.TempJob);
			for (int i = 0; i < laserArray.Length; i++)
			{
				Entity laser = laserArray[i];
				LaserData laserData = laserDataArray[i];

				Vector3 position = EntityUtility.GetGlobalPosition(laserData.laserAnimationEntity);

				if (laserData.shooting && laserData.initialized == 2)
				{
					if (laserData.cooldownTimer > 0)
					{
						laserData.cooldownTimer -= Time.deltaTime;
					}
					else
					{
						SpriteAnimationData spriteAnimation = EntityManager.GetComponentData<SpriteAnimationData>(laserData.laserAnimationEntity);
						if (laserData.shootingTimer == laserData.shootingTime)
						{
							SoundData soundData = EntityManager.GetComponentData<SoundData>(laser);
							GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
							AkSoundEngine.PostEvent("Boss_Laser", soundObject);
						}
						if (laserData.shootingTimer > 0)
						{
							spriteAnimation.play = true;
							laserData = FireLaser(laser, laserData, position);
							laserData.shootingTimer -= Time.deltaTime;
						}
						else
						{
							spriteAnimation.play = false;
							spriteAnimation.currentTime = 0;

							laserData.shootingTimer = laserData.shootingTime;
							laserData.cooldownTimer = laserData.cooldown;
						}
						EntityManager.SetComponentData(laserData.laserAnimationEntity, spriteAnimation);
					}
				}

				EntityManager.SetComponentData(laser, laserData);

			}
			laserArray.Dispose();
			laserDataArray.Dispose();
		}

		private LaserData FireLaser(Entity laser, LaserData laserData, Vector3 position)
		{
			Rect laserRect = new Rect();
			laserRect.center = (Vector2)position + Vector2.left * 500;
			laserRect.height = laserData.width;
			laserRect.width = 1000;

			DetectPlayers(laserData, laserRect);

			return laserData;
		}
		private void DetectPlayers(LaserData laserData, Rect laserRect)
		{

			NativeArray<Entity> playerArray = playerQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> translationArray = playerQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<RectColliderData> colliderArray = playerQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<HealthData> healthArray = playerQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);

			for (int i = 0; i < playerArray.Length; i++)
			{
				Entity player = playerArray[i];
				Translation translation = translationArray[i];
				RectColliderData collider = colliderArray[i];
				HealthData health = healthArray[i];

				Rect playerRect = CollisionDetectionSystem.GetRect(collider, translation);

				if (laserRect.Overlaps(playerRect))
				{
					health.damageLastFrame += 1;
					EntityManager.SetComponentData(player, health);

					PlayerUpdateSystem.PlayHitSound(player);
					if (CollisionDetectionSystem.debug) Debug.Log("Took damage from laser");
				}
			}

			playerArray.Dispose();
			translationArray.Dispose();
			colliderArray.Dispose();
			healthArray.Dispose();
		}
	}
}