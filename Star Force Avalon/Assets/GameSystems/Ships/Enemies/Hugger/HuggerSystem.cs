using System;
using KAR.ECS;
using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using KAR.ECS.Rendering.Animation;
using StarForce.Enemies;
using StarForce.FX;
using StarForce.Ships.Player;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships.Enemies
{
	[UpdateInGroup(typeof(EnemyUpdateGroup))]
	public class HuggerSystem : ComponentSystem
	{
		public EntityQuery huggerQuery;
		public EntityQuery playerQuery;
		protected override void OnCreate()
		{
			huggerQuery = GetEntityQuery(typeof(HuggerData), typeof(VelocityData), typeof(Translation), typeof(SpriteAnimationData), typeof(RectColliderData), typeof(ShipData), typeof(FactionData));
			playerQuery = GetEntityQuery(typeof(PlayerData), typeof(Translation), typeof(RectColliderData));
		}

		protected override void OnUpdate()
		{
			UpdateHugger();
		}

		private void UpdateHugger()
		{
			NativeArray<Entity> huggerArray = huggerQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HuggerData> huggerDataArray = huggerQuery.ToComponentDataArray<HuggerData>(Allocator.TempJob);
			NativeArray<VelocityData> huggerVelocityArray = huggerQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<Translation> huggerTranslationArray = huggerQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> huggerAnimationArray = huggerQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<RectColliderData> huggerColliderArray = huggerQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<ShipData> huggerShipArray = huggerQuery.ToComponentDataArray<ShipData>(Allocator.TempJob);
			NativeArray<FactionData> huggerFactionArray = huggerQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<Entity> playerArray = playerQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> playerTranslationArray = playerQuery.ToComponentDataArray<Translation>(Allocator.TempJob);

			for (int i = 0; i < huggerArray.Length; i++)
			{
				Entity hugger = huggerArray[i];
				HuggerData huggerData = huggerDataArray[i];
				VelocityData huggerVelocity = huggerVelocityArray[i];
				Translation huggerTranslation = huggerTranslationArray[i];
				SpriteAnimationData huggerAnimation = huggerAnimationArray[i];
				ShipData huggerShip = huggerShipArray[i];
				FactionData huggerFaction = huggerFactionArray[i];

				RectColliderData rectCollider = huggerColliderArray[i];
				Rect huggerRect = CollisionDetectionSystem.GetRect(rectCollider, huggerTranslation);

				Entity target = huggerData.currentTarget;

				// Is attached
				if (huggerData.isAttached)
				{
					huggerAnimation.play = true;
					huggerVelocity.Value = Vector3.zero;
					if (huggerData.explosionTimer > 0)
					{
						huggerData.explosionTimer -= Time.deltaTime;
					}
					else
					{
						// Explode
						Vector3 position = RenderUtility.DecomposeMatrix(EntityManager.GetComponentData<LocalToWorld>(hugger).Value).position;

						ExplosionPrefab.CreateDamaging(position, huggerData.explosionSize, huggerData.damage, huggerFaction.faction, false);
						EntityManager.AddComponentData(hugger, new DestroyData());
						continue;
					}
				}
				else // Is not attached
				{
					// Has a target
					if (target != Entity.Null)
					{
						if (!ValidateTarget(target))
						{
							target = Entity.Null;
							continue;
						}
						RectColliderData targetCollider = EntityManager.GetComponentData<RectColliderData>(target);
						Translation targetTranslation = EntityManager.GetComponentData<Translation>(target);

						Rect targetRect = CollisionDetectionSystem.GetRect(targetCollider, targetTranslation);

						Vector3 targetPosition = EntityManager.GetComponentData<Translation>(huggerData.currentTarget).Value;
						Vector3 diff = targetPosition - (Vector3)huggerTranslation.Value;
						float distance = diff.magnitude;

						// Did we get to the player?
						if (huggerRect.Overlaps(targetRect))
						{
							SoundData soundData = EntityManager.GetComponentData<SoundData>(hugger);
							GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
							AkSoundEngine.PostEvent("Hugger_Hug", soundObject);

							// Attach to the player
							EntityUtility.SetParent(target, hugger);
							huggerAnimation.play = true;
							huggerVelocity.Value = Vector3.zero;
							huggerData.isAttached = true;

							RectColliderData huggerCollider = EntityManager.GetComponentData<RectColliderData>(hugger);
							huggerCollider.deactivated = true;
							EntityManager.SetComponentData(hugger, huggerCollider);

						}
						else // Did not get the player
						{
							// Move towards the player
							huggerVelocity.Value = diff.normalized * huggerShip.maxSpeed;
						}
					}
					else // Has no target
					{
						Entity closestEntity = Entity.Null;
						float smallestDistance = float.PositiveInfinity;
						for (int t = 0; t < playerArray.Length; t++)
						{
							Translation playerTranslation = playerTranslationArray[t];
							float distance = math.length(playerTranslation.Value - huggerTranslation.Value);
							if (distance < smallestDistance)
							{
								smallestDistance = distance;
								closestEntity = playerArray[t];
							}
						}
						// We can set this even if we did not find an entity, as we are checking for Entity.Null anyways
						huggerData.currentTarget = closestEntity;
					}
				}

				EntityManager.SetComponentData(hugger, huggerData);
				EntityManager.SetComponentData(hugger, huggerAnimation);
				EntityManager.SetComponentData(hugger, huggerVelocity);
			}

			huggerArray.Dispose();
			huggerDataArray.Dispose();
			huggerVelocityArray.Dispose();
			huggerTranslationArray.Dispose();
			huggerAnimationArray.Dispose();
			huggerColliderArray.Dispose();
			huggerShipArray.Dispose();
			huggerFactionArray.Dispose();

			playerArray.Dispose();
			playerTranslationArray.Dispose();
		}

		private bool ValidateTarget(Entity target)
		{
			return EntityManager.HasComponent<PlayerData>(target);
		}
	}
}