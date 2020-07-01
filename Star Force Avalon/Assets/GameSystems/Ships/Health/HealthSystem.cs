using KAR.ECS;
using KAR.ECS.Physics;
using StarForce.Enemies;
using StarForce.FX;
using StarForce.Ships.Player;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships
{
	[UpdateInGroup(typeof(ShipUpdateGroup))]
	[UpdateBefore(typeof(EnemyUpdateGroup))]
	[UpdateBefore(typeof(PlayerUpdateGroup))]
	public class HealthSystem : ComponentSystem
	{
		public static bool debug = false;
		public EntityQuery healthQuery;
		public EntityQuery onDamageQuery;
		protected override void OnCreate()
		{
			healthQuery = GetEntityQuery(typeof(HealthData), typeof(Translation));
			onDamageQuery = GetEntityQuery(typeof(HealthData), typeof(FactionData));
		}
		protected override void OnUpdate()
		{
			NativeArray<Entity> entityArray = healthQuery.ToEntityArray(Allocator.TempJob);

			NativeArray<HealthData> healthDataArray = healthQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);
			NativeArray<Translation> translationDataArray = healthQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; ++i)
			{
				Entity entity = entityArray[i];
				HealthData healthData = healthDataArray[i];

				if (healthData.invulnerableTimer > 0)
				{
					healthData.invulnerableTimer = Mathf.Clamp(healthData.invulnerableTimer - Time.deltaTime, 0, healthData.invulnerableTimer);
				}

				if (healthData.health <= 0 && healthData.destroyOnDeath && healthData.invulnerableTimer == 0)
				{
					// TODO: Different explosion sizes

					EntityUtility.DestroyWithChildren(entity);

					#region Explosion
					float explosionSize = 40;
					if (EntityManager.HasComponent<RectColliderData>(entity))
					{
						RectColliderData collider = EntityManager.GetComponentData<RectColliderData>(entity);
						explosionSize = Mathf.Max(collider.size.x, collider.size.y) * 0.7f;
					}

					Entity explosion = ExplosionPrefab.CreateFX(translationDataArray[i].Value, explosionSize);

					SoundData soundData = EntityManager.GetComponentData<SoundData>(explosion);
					if (soundData.ID == 0)
					{
						soundData.ID = SoundManager.AddSoundInstance();
						EntityManager.SetComponentData(explosion, soundData);
					}
					GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);

					if (explosionSize > 30)
					{
						AkSoundEngine.PostEvent("Enemy_Explosion_Big", soundObject);
					}
					else if (explosionSize > 15)
					{
						AkSoundEngine.PostEvent("Enemy_Explosion_Medium", soundObject);
					}
					else
					{
						AkSoundEngine.PostEvent("Enemy_Explosion_Small", soundObject);
					}
					#endregion

				}

				EntityManager.SetComponentData(entity, healthData);
			}

			entityArray.Dispose();
			healthDataArray.Dispose();
			translationDataArray.Dispose();
		}
	}
}