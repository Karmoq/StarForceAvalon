using KAR.ECS;
using KAR.ECS.Physics;
using KAR.ECS.Rendering.Animation;
using StarForce.Ships;
using StarForce.Ships.Player;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Projectiles
{
	[UpdateInGroup(typeof(WeaponUpdateGroup))]
	public class ExplosionSystem : ComponentSystem
	{

		public EntityQuery explosionQuery;
		public EntityQuery targetQuery;
		public EntityQuery updateQuery;
		protected override void OnCreate()
		{
			explosionQuery = GetEntityQuery(typeof(ExplosionData), typeof(Translation));
			targetQuery = GetEntityQuery(typeof(FactionData), typeof(Translation), typeof(RectColliderData), typeof(HealthData));
			updateQuery = GetEntityQuery(typeof(ExplosionData), typeof(SpriteAnimationData));
		}

		protected override void OnUpdate()
		{
			UpdateExplosion();
			Trigger();
		}

		private void Trigger()
		{
			NativeArray<Entity> explosionArray = explosionQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<ExplosionData> explosionDataArray = explosionQuery.ToComponentDataArray<ExplosionData>(Allocator.TempJob);
			NativeArray<Translation> translationArray = explosionQuery.ToComponentDataArray<Translation>(Allocator.TempJob);

			NativeArray<Entity> targetArray = targetQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<FactionData> targetFactionArray = targetQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<Translation> targetTranslationArray = targetQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<RectColliderData> targetColliderArray = targetQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<HealthData> targetHealthArray = targetQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);

			for (int i = 0; i < explosionArray.Length; i++)
			{
				Entity explosion = explosionArray[i];
				ExplosionData explosionData = explosionDataArray[i];
				Translation translation = translationArray[i];

				if (explosionData.timer <= 0)
				{
					if (explosionData.damage > 0)
					{
						for (int t = 0; t < targetArray.Length; t++)
						{
							FactionData faction = EntityManager.GetComponentData<FactionData>(explosion);

							Entity target = targetArray[t];
							FactionData targetFaction = targetFactionArray[t];
							Translation targetTranslation = targetTranslationArray[t];
							RectColliderData targetCollider = targetColliderArray[t];
							HealthData targetHealth = targetHealthArray[t];
							Rect targetRect = CollisionDetectionSystem.GetRect(targetCollider, targetTranslation);

							if (targetFaction.faction != faction.faction)
							{
								if (CollisionDetectionSystem.CircleOverlapsWithRect((Vector3)translation.Value, explosionData.radius, targetRect))
								{
									targetHealth.damageLastFrame += explosionData.damage;
									EntityManager.SetComponentData(target, targetHealth);

									if (CollisionDetectionSystem.debug) Debug.Log("Took damage from explosion");
									PlayerUpdateSystem.PlayHitSound(target);
								}
							}
						}
					}
					EntityUtility.RemoveSafeComponentData<ExplosionData>(explosion);
				}

			}

			explosionArray.Dispose();
			explosionDataArray.Dispose();
			translationArray.Dispose();

			targetArray.Dispose();
			targetFactionArray.Dispose();
			targetTranslationArray.Dispose();
			targetColliderArray.Dispose();
			targetHealthArray.Dispose();
		}

		private void UpdateExplosion()
		{
			NativeArray<Entity> explosionArray = updateQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<ExplosionData> explosionDataArray = updateQuery.ToComponentDataArray<ExplosionData>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> spriteAnimationArray = updateQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			for (int i = 0; i < explosionArray.Length; i++)
			{
				Entity explosion = explosionArray[i];
				ExplosionData explosionData = explosionDataArray[i];
				SpriteAnimationData spriteAnimation = spriteAnimationArray[i];

				if (explosionData.timer > 0)
				{
					explosionData.timer -= Time.deltaTime;
				}
				spriteAnimation.play = explosionData.timer <= 0;
				spriteAnimation.speed = explosionData.timer <= 0 ? 1 : 0;

				EntityManager.SetComponentData(explosion, explosionData);
				EntityManager.SetComponentData(explosion, spriteAnimation);

			}
			explosionArray.Dispose();
			explosionDataArray.Dispose();
			spriteAnimationArray.Dispose();
		}

	}
}