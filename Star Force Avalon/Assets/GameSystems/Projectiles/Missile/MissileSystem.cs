using System.Collections;
using System.Collections.Generic;
using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using StarForce.FX;
using StarForce.Ships;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Projectiles
{
	[UpdateInGroup(typeof(WeaponUpdateGroup))]
	public class MissileSystem : ComponentSystem
	{
		public EntityQuery velocityQuery;
		public EntityQuery collisionQuery;
		protected override void OnCreate()
		{
			velocityQuery = GetEntityQuery(typeof(MissileData), typeof(VelocityData), typeof(Rotation));
			collisionQuery = GetEntityQuery(typeof(MissileData), typeof(Translation), typeof(FactionData));
		}

		protected override void OnUpdate()
		{
			Accelerate();
			Collide();
		}

		#region Accelerate
		protected void Accelerate()
		{
			NativeArray<Entity> entityArray = velocityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<MissileData> missileDataArray = velocityQuery.ToComponentDataArray<MissileData>(Allocator.TempJob);
			NativeArray<VelocityData> velocityDataArray = velocityQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<Rotation> rotationDataArray = velocityQuery.ToComponentDataArray<Rotation>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				VelocityData velocityData = velocityDataArray[i];
				MissileData missileData = missileDataArray[i];
				Rotation rotationData = rotationDataArray[i];

				velocityData.Value += (float3)((Quaternion)rotationData.Value * Vector3.right * missileData.acceleration * Time.deltaTime);

				missileData.timer -= Time.deltaTime;
				EntityManager.SetComponentData(entity, missileData);
				EntityManager.SetComponentData(entity, velocityData);
			}

			entityArray.Dispose();
			missileDataArray.Dispose();
			velocityDataArray.Dispose();
			rotationDataArray.Dispose();
		}

		#endregion

		#region Collide
		protected void Collide()
		{
			NativeArray<Entity> colliderArray = collisionQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<MissileData> missileDataArray = collisionQuery.ToComponentDataArray<MissileData>(Allocator.TempJob);
			NativeArray<Translation> translationDataArray = collisionQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<FactionData> factionDataArray = collisionQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);

			for (int i = 0; i < colliderArray.Length; i++)
			{
				Entity missile = colliderArray[i];
				FactionData factionData = factionDataArray[i];
				MissileData missileData = missileDataArray[i];

				var collisions = CollisionDetectionSystem.GetCollisions(missile);

				if (missileData.timer <= 0)
				{
					ExplosionPrefab.CreateDamaging(translationDataArray[i].Value, missileData.explosionSize, missileData.damage, factionData.faction);

					SoundData soundData = EntityManager.GetComponentData<SoundData>(missile);
					GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
					AkSoundEngine.PostEvent("Chiyori_Weapon_Rocket_Explode", soundObject);

					EntityManager.AddComponentData(missile, new DestroyData());
					continue;
				}
				else if (collisions.Count > 0)
				{
					foreach (var collision in collisions)
					{
						if (collision.collidee != Entity.Null)
						{
							if (EntityManager.HasComponent<FactionData>(collision.collidee))
							{
								FactionData collideeFaction = EntityManager.GetComponentData<FactionData>(collision.collidee);
								if (collideeFaction.faction != factionDataArray[i].faction)
								{
									if (EntityManager.HasComponent<HealthData>(collision.collidee))
									{
										HealthData healthData = EntityManager.GetComponentData<HealthData>(collision.collidee);
										healthData.damageLastFrame += missileData.damage;
										EntityManager.SetComponentData(collision.collidee, healthData);

										if (CollisionDetectionSystem.debug) Debug.Log("Took damage from missile");
									}

									SoundData soundData = EntityManager.GetComponentData<SoundData>(missile);
									GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
									AkSoundEngine.PostEvent("Chiyori_Weapon_Rocket_Explode", soundObject);

									ExplosionPrefab.CreateDamaging(collision.point, missileData.explosionSize, missileData.damage, factionData.faction);
									EntityManager.AddComponentData(missile, new DestroyData());
								}
							}
						}
						else if (collision.edgeCollidee != null)
						{
							SoundData soundData = EntityManager.GetComponentData<SoundData>(missile);
							GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
							AkSoundEngine.PostEvent("Chiyori_Weapon_Rocket_Explode", soundObject);

							ExplosionPrefab.CreateDamaging(collision.point, missileData.explosionSize, missileData.damage, factionData.faction);
							EntityManager.AddComponentData(missile, new DestroyData());
						}
					}
				}
			}

			colliderArray.Dispose();
			missileDataArray.Dispose();
			translationDataArray.Dispose();
			factionDataArray.Dispose();
		}

		#endregion
	}

}