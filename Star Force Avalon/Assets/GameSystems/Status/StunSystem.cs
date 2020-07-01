using KAR.ECS.Physics;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Status
{
	public class StunSystem : ComponentSystem
	{
		// TODO: This should be easy to jobify
		public EntityQuery stunQuery;
		public EntityQuery shipQuery;
		public EntityQuery deccelerateQuery;
		protected override void OnCreate()
		{
			stunQuery = GetEntityQuery(typeof(StunData));
			shipQuery = GetEntityQuery(typeof(StunData), typeof(ShipData));
			deccelerateQuery = GetEntityQuery(typeof(StunData), typeof(VelocityData));

		}
		protected override void OnUpdate()
		{
			UpdateStunTimers();
			UpdateShips();
			Deccelerate();
		}
		private void UpdateStunTimers()
		{
			NativeArray<Entity> stunnedArray = stunQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<StunData> stunDataArray = stunQuery.ToComponentDataArray<StunData>(Allocator.TempJob);
			for (int i = 0; i < stunnedArray.Length; i++)
			{
				Entity stunned = stunnedArray[i];
				StunData stunData = stunDataArray[i];

				stunData.stunTimer -= Time.deltaTime;

				EntityManager.SetComponentData(stunned, stunData);
			}
			stunnedArray.Dispose();
			stunDataArray.Dispose();
		}

		private void UpdateShips()
		{
			NativeArray<Entity> stunnedArray = shipQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<StunData> stunDataArray = shipQuery.ToComponentDataArray<StunData>(Allocator.TempJob);
			NativeArray<ShipData> shipDataArray = shipQuery.ToComponentDataArray<ShipData>(Allocator.TempJob);

			for (int i = 0; i < stunnedArray.Length; i++)
			{
				Entity stunned = stunnedArray[i];
				StunData stunData = stunDataArray[i];
				ShipData shipData = shipDataArray[i];

				shipData.disabled = stunData.stunTimer > 0;

				if (stunData.stunTimer <= 0)
				{
					EntityManager.RemoveComponent<StunData>(stunned);
				}
				EntityManager.SetComponentData(stunned, shipData);
			}
			stunnedArray.Dispose();
			shipDataArray.Dispose();
			stunDataArray.Dispose();
		}
		private void Deccelerate()
		{
			NativeArray<Entity> stunnedArray = deccelerateQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<StunData> stunDataArray = deccelerateQuery.ToComponentDataArray<StunData>(Allocator.TempJob);
			NativeArray<VelocityData> velocityArray = deccelerateQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);

			for (int i = 0; i < stunnedArray.Length; i++)
			{
				Entity stunned = stunnedArray[i];
				StunData stunData = stunDataArray[i];
				VelocityData velocityData = velocityArray[i];

				if (stunData.deccelerate)
				{
					Vector3 velocity = velocityData.Value;
					if (stunData.stunTimer > 0)
					{
						velocity -= (velocity * Mathf.Clamp01(stunData.stunTimer)) * Time.deltaTime;
					}

					velocityData.Value = velocity;
					EntityManager.SetComponentData(stunned, velocityData);
				}
			}
			stunnedArray.Dispose();
			stunDataArray.Dispose();
			velocityArray.Dispose();
		}
	}
}