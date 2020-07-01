
using KAR.ECS;
using KAR.ECS.Rendering;
using StarForce.FX;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships
{
	[UpdateInGroup(typeof(ShipUpdateGroup))]
	[UpdateBefore(typeof(HealthSystem))]
	public class DamageSystem : ComponentSystem
	{
		public EntityQuery damageQuery;
		public EntityQuery flashQuery;

		protected override void OnCreate()
		{
			damageQuery = GetEntityQuery(typeof(HealthData));
			flashQuery = GetEntityQuery(typeof(HealthData), typeof(FactionData), typeof(SpriteTinterData));
		}

		protected override void OnUpdate()
		{
			TakeDamage();
			FlashDamaged();
		}

		private void TakeDamage()
		{
			NativeArray<Entity> damagedArray = damageQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HealthData> healthDataArray = damageQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);

			for (int i = 0; i < damagedArray.Length; i++)
			{
				Entity damaged = damagedArray[i];
				HealthData healthData = healthDataArray[i];

				if (healthData.damageLastFrame != 0)
				{
					if (healthData.invulnerableTimer == 0)
					{
						healthData.health -= healthData.damageLastFrame;

						FactionData factionData = EntityManager.GetComponentData<FactionData>(damaged);
						if (factionData.faction == Faction.Player)
						{
							healthData.invulnerableTimer = 1f;
						}
						else
						{
							EntityUtility.SetOrAddComponentData(damaged, new FlashData() { color = Vector4.one * 0.8f, timer = 0.1f });
						}
					}
				}
				healthData.damageLastFrame = 0;

				EntityManager.SetComponentData(damaged, healthData);
			}
			healthDataArray.Dispose();
			damagedArray.Dispose();
		}

		private void FlashDamaged()
		{
			NativeArray<Entity> damagedArray = flashQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HealthData> healthArray = flashQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);
			NativeArray<FactionData> factionArray = flashQuery.ToComponentDataArray<FactionData>(Allocator.TempJob);
			NativeArray<SpriteTinterData> spriteTinterArray = flashQuery.ToComponentDataArray<SpriteTinterData>(Allocator.TempJob);
			for (int i = 0; i < damagedArray.Length; i++)
			{
				Entity damaged = damagedArray[i];
				HealthData health = healthArray[i];
				FactionData faction = factionArray[i];
				SpriteTinterData spriteTinter = spriteTinterArray[i];

				if (health.damageLastFrame > 0)
				{
					if (faction.faction == Faction.Enemy)
					{
						spriteTinter.additionColor = (Vector4)Color.white;
					}
				}
				else
				{
					spriteTinter.additionColor = (Vector4)Color.clear;
				}
			}

			damagedArray.Dispose();
			spriteTinterArray.Dispose();
			factionArray.Dispose();
			healthArray.Dispose();
		}
	}
}