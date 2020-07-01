// #define JOB

using System.Collections.Generic;
using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using StarForce.FX;
using StarForce.Ships;
using StarForce.Ships.Player;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Projectiles
{
#if !JOB
	[UpdateInGroup(typeof(WeaponUpdateGroup))]
	public class BulletSystem : ComponentSystem
	{
		#region Queries
		public EntityQuery bulletQuery;
		public EntityQueryDesc collideeDesc;
		public EntityQuery collideeQuery;
		public EntityQuery collideeHealthQuery;
		#endregion

		protected override void OnCreate()
		{
			bulletQuery = GetEntityQuery(typeof(BulletData), typeof(FactionData), typeof(RectColliderData));

			collideeDesc = new EntityQueryDesc()
			{
				All = new ComponentType[] { typeof(RectColliderData), typeof(FactionData) },
				None = new ComponentType[] { typeof(HealthData) }
			};
			collideeQuery = GetEntityQuery(collideeDesc);

			collideeHealthQuery = GetEntityQuery(typeof(RectColliderData), typeof(FactionData), typeof(HealthData));

		}

		protected override void OnUpdate()
		{
			UpdateCollision();
			UpdateCollisionHealth();
		}
		protected void UpdateCollision()
		{
			NativeArray<BulletData> bulletDataArray = bulletQuery.ToComponentDataArray<BulletData>(Allocator.TempJob);
			NativeArray<FactionData> colliderFactionDataArray = bulletQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<RectColliderData> colliderDataArray = bulletQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<Entity> colliderEntityArray = bulletQuery.ToEntityArray(Allocator.TempJob);

			NativeArray<RectColliderData> collideeDataArray = collideeQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<FactionData> collideeFactionDataArray = collideeQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<Entity> collideeEntityDataArray = collideeQuery.ToEntityArray(Allocator.TempJob);

			for (int a = 0; a < colliderEntityArray.Length; ++a)
			{
				RectColliderData colliderData = colliderDataArray[a];
				Entity collider = colliderEntityArray[a];
				BulletData bullet = bulletDataArray[a];

				if (colliderData.collisionCount > 0) // has the collider collided with anything?
				{
					List<CollisionDetectionSystem.Collision> collisions = CollisionDetectionSystem.GetCollisions(colliderEntityArray[a]);
					foreach (var collision in collisions)
					{
						if (collision.collidee != Entity.Null)
						{
							#region Collide with Others
							for (int b = 0; b < collideeEntityDataArray.Length; b++)
							{
								Entity collidee = collideeEntityDataArray[b];
								if (collidee.Index == collision.collidee.Index)
								{
									FactionData colliderFactionData = colliderFactionDataArray[a];
									FactionData collideeFactionData = collideeFactionDataArray[b];

									if (colliderFactionData.faction != collideeFactionData.faction)
									{
										ExplosionPrefab.CreateFX(collision.point, 10f);
										EntityManager.AddComponentData(collider, new DestroyData());
									}
								}
							}
							#endregion
						}
						if (collision.edgeCollidee != null)
						{
							ExplosionPrefab.CreateFX(collision.point, 10, true);
							EntityManager.AddComponentData(collider, new DestroyData());
						}
					}
				}
			}

			bulletDataArray.Dispose();
			colliderFactionDataArray.Dispose();
			colliderDataArray.Dispose();
			colliderEntityArray.Dispose();

			collideeDataArray.Dispose();
			collideeFactionDataArray.Dispose();
			collideeEntityDataArray.Dispose();
		}

		protected void UpdateCollisionHealth()
		{
			NativeArray<BulletData> bulletDataArray = bulletQuery.ToComponentDataArray<BulletData>(Allocator.TempJob);
			NativeArray<FactionData> colliderFactionDataArray = bulletQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<RectColliderData> colliderDataArray = bulletQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<Entity> colliderEntityArray = bulletQuery.ToEntityArray(Allocator.TempJob);

			NativeArray<RectColliderData> collideeDataArray = collideeHealthQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<FactionData> collideeFactionDataArray = collideeHealthQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<Entity> collideeEntityDataArray = collideeHealthQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HealthData> collideeHealthDataArray = collideeHealthQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);

			for (int a = 0; a < colliderEntityArray.Length; ++a)
			{
				RectColliderData colliderData = colliderDataArray[a];
				Entity collider = colliderEntityArray[a];
				BulletData bullet = bulletDataArray[a];

				if (colliderData.collisionCount > 0) // has the collider collided with anything?
				{
					List<CollisionDetectionSystem.Collision> collisions = CollisionDetectionSystem.GetCollisions(colliderEntityArray[a]);
					foreach (var collision in collisions)
					{
						if (collision.collidee != Entity.Null) // This was null and not Entity.Null... biiiiig mistake
						{
							for (int b = 0; b < collideeEntityDataArray.Length; b++)
							{
								Entity collidee = collideeEntityDataArray[b];
								if (collidee == collision.collidee)
								{
									FactionData colliderFactionData = colliderFactionDataArray[a];
									FactionData collideeFactionData = collideeFactionDataArray[b];

									if (colliderFactionData.faction != collideeFactionData.faction)
									{
										EntityManager.AddComponentData(collider, new DestroyData());
										ExplosionPrefab.CreateFX(collision.point, 10, true);

										HealthData health = EntityManager.GetComponentData<HealthData>(collidee);
										health.damageLastFrame += bullet.damage;
										EntityManager.SetComponentData(collidee, health);

										PlayerUpdateSystem.PlayHitSound(collidee);
									}
								}
							}
						}
						else if (collision.edgeCollidee != null)
						{
							ExplosionPrefab.CreateFX(collision.point, 10f, true);
							EntityManager.AddComponentData(collider, new DestroyData());
						}
					}
				}
			}

			bulletDataArray.Dispose();
			colliderFactionDataArray.Dispose();
			colliderDataArray.Dispose();
			colliderEntityArray.Dispose();

			collideeDataArray.Dispose();
			collideeFactionDataArray.Dispose();
			collideeHealthDataArray.Dispose();
			collideeEntityDataArray.Dispose();
		}

	}

#else

#endif
}