using KAR.ECS;
using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using StarForce.FX;
using StarForce.Ships;
using StarForce.Ships.Player;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Projectiles
{
	[UpdateInGroup(typeof(WeaponUpdateGroup))]
	public class HomingSystem : ComponentSystem
	{
		public static bool debug;
		public EntityQuery homingQuery;
		public EntityQuery targetQuery;
		public EntityQuery collisionQuery;

		protected override void OnCreate()
		{
			homingQuery = GetEntityQuery(typeof(HomingData), typeof(VelocityData), typeof(Translation));
			targetQuery = GetEntityQuery(typeof(FactionData), typeof(Translation), typeof(HomingTargetData));

			collisionQuery = GetEntityQuery(typeof(HomingData), typeof(Translation), typeof(FactionData));
		}
		protected override void OnUpdate()
		{
			Home();
			UpdateCollision();
		}

		public void Home()
		{
			NativeArray<Entity> entityArray = homingQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HomingData> homingDataArray = homingQuery.ToComponentDataArray<HomingData>(Allocator.TempJob);
			NativeArray<VelocityData> velocityDataArray = homingQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<Translation> translationDataArray = homingQuery.ToComponentDataArray<Translation>(Allocator.TempJob);

			NativeArray<Entity> targetEntityArray = targetQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HomingTargetData> targetDataArray = targetQuery.ToComponentDataArray<HomingTargetData>(Allocator.TempJob);
			NativeArray<FactionData> targetFactionDataArray = targetQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<Translation> targetTranslationArray = targetQuery.ToComponentDataArray<Translation>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; ++i)
			{
				Entity homingEntity = entityArray[i];
				HomingData homingData = homingDataArray[i];
				Translation homingTranslationData = translationDataArray[i];
				VelocityData homingVelocityData = velocityDataArray[i];

				// Wait for the initial search time
				if (homingData.searchTimer <= 0)
				{
					#region Initialize
					if (homingData.initialized == false)
					{
						// Are there any valid targets?
						if (targetEntityArray.Length > 0)
						{
							float smallestDistance = 1000;
							Entity closestEntity = targetEntityArray[0];
							for (int t = 0; t < targetEntityArray.Length; t++)
							{
								// Check if the target is the right faction and targetable
								if (targetFactionDataArray[t].faction != homingData.targetFaction
									|| targetDataArray[t].targetable == false) continue;

								// Compare distances
								Translation targetTranslationData = targetTranslationArray[t];
								float distance = Vector3.Distance(targetTranslationData.Value, homingTranslationData.Value);
								if (distance < smallestDistance)
								{
									smallestDistance = distance;
									closestEntity = targetEntityArray[t];
								}
							}
							homingData.currentTarget = closestEntity;
						}
						homingVelocityData.Value = Vector3.right * homingData.speed;
						homingData.initialized = true;
					}
					#endregion

					#region Update
					Entity currentTarget = homingData.currentTarget;
					if (currentTarget != Entity.Null)
					{
						// Is the target valid?
						int targetIndex = IndexOf<Entity>(targetEntityArray, currentTarget);
						if (targetIndex != -1)
						{
							Translation targetTranslation = targetTranslationArray[targetIndex];
							HomingTargetData targetData = targetDataArray[targetIndex];
							FactionData targetFaction = targetFactionDataArray[targetIndex];

							float3 position = targetTranslation.Value;

							if (EntityManager.HasComponent<LocalToWorld>(currentTarget))
							{
								position = EntityManager.GetComponentData<LocalToWorld>(currentTarget).Position;
							}

							// Is the target the right faction and targetable?
							if (targetFaction.faction == homingData.targetFaction && targetData.targetable != false)
							{
								// Calculate the velocity
								float3 diff = position - homingTranslationData.Value;

								if (math.length(homingVelocityData.Value) > math.length(diff))
								{
									homingVelocityData.Value = diff * 0.5f;
								}
								else
								{
									homingVelocityData.Value = math.normalize(diff) * homingData.speed;
								}
								// Accelerate the bullet
								homingData.speed *= 1 + ((homingData.accelerationMultiplier - 1) * Time.deltaTime);
							}
							else // Target has wrong faction or is untargetable
							{
								homingData.currentTarget = Entity.Null;
								if (debug) Debug.Log("Entity wrong faction or untargetable");

								homingVelocityData.Value = math.normalize(homingVelocityData.Value) * homingData.speed;
							}
						}
						else // Target invalid
						{
							homingData.currentTarget = Entity.Null;
							if (debug) Debug.Log("Entity not detected, fixing");

							homingVelocityData.Value = math.normalize(homingVelocityData.Value) * homingData.speed;
						}
					}
				}
				else
				{
					homingData.searchTimer -= Time.deltaTime;
					homingVelocityData.Value = Vector3.right * homingData.speed;
				}
				#endregion

				EntityManager.SetComponentData(homingEntity, homingData);
				EntityManager.SetComponentData(homingEntity, homingVelocityData);
			}

			entityArray.Dispose();
			homingDataArray.Dispose();
			velocityDataArray.Dispose();
			translationDataArray.Dispose();

			targetTranslationArray.Dispose();
			targetDataArray.Dispose();
			targetFactionDataArray.Dispose();
			targetEntityArray.Dispose();
		}

		protected bool Contains<T>(NativeArray<T> array, T value) where T : struct
		{
			for (int i = 0; i < array.Length; ++i)
			{
				if (array[i].Equals(value))
				{
					return true;
				}
			}
			return false;
		}

		protected int IndexOf<T>(NativeArray<T> array, T value) where T : struct
		{
			for (int i = 0; i < array.Length; ++i)
			{
				if (array[i].Equals(value))
				{
					return i;
				}
			}
			return -1;
		}

		protected void UpdateCollision()
		{
			NativeArray<Entity> colliderArray = collisionQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HomingData> homingDataArray = collisionQuery.ToComponentDataArray<HomingData>(Allocator.TempJob);
			NativeArray<Translation> translationDataArray = collisionQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<FactionData> factionDataArray = collisionQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);

			for (int i = 0; i < colliderArray.Length; i++)
			{
				Entity collider = colliderArray[i];

				var collisions = CollisionDetectionSystem.GetCollisions(collider);
				if (collisions.Count > 0)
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
										healthData.damageLastFrame += homingDataArray[i].damage;
										EntityManager.SetComponentData(collision.collidee, healthData);

										if (CollisionDetectionSystem.debug) Debug.Log("Took damage from homing bullet");
										PlayerUpdateSystem.PlayHitSound(collision.collidee);
									}

									ExplosionPrefab.CreateFX(collision.point, 10);
									EntityManager.AddComponentData(collider, new DestroyData());
								}
							}
						}
						else if (collision.edgeCollidee != null)
						{
							ExplosionPrefab.CreateFX(collision.point, 10, true);
							EntityManager.AddComponentData(collider, new DestroyData());
						}
					}
				}
			}

			colliderArray.Dispose();
			homingDataArray.Dispose();
			translationDataArray.Dispose();
			factionDataArray.Dispose();
		}
	}
}