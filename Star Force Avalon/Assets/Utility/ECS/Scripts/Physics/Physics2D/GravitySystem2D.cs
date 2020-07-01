using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace KAR.ECS.Physics
{
	public class Gravity2DSystem : ComponentSystem
	{
		public EntityQuery gravityQuery;
		protected override void OnCreate()
		{
			gravityQuery = GetEntityQuery(typeof(Gravity2DData), typeof(VelocityData), typeof(Translation));

		}
		protected override void OnUpdate()
		{
			UpdateGravity();
		}
		private void UpdateGravity()
		{
			NativeArray<Entity> gravityArray = gravityQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Gravity2DData> gravityDataArray = gravityQuery.ToComponentDataArray<Gravity2DData>(Allocator.TempJob);
			NativeArray<VelocityData> velocityArray = gravityQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<Translation> translationArray = gravityQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			for (int i = 0; i < gravityArray.Length; i++)
			{
				Entity gravity = gravityArray[i];
				VelocityData velocityData = velocityArray[i];
				Translation translation = translationArray[i];
				Gravity2DData gravityData = gravityDataArray[i];

				Vector3 velocity = velocityData.Value;

				velocity += (Vector3)gravityData.acceleration * Time.deltaTime;

				if (translation.Value.y <= -100) // Keep in bounds
				{
					translation.Value.y = -100;
					velocity = Vector3.zero;
				}

				velocityData.Value = velocity;

				EntityManager.SetComponentData(gravity, translation);

				EntityManager.SetComponentData(gravity, velocityData);
			}

			gravityArray.Dispose();
			gravityDataArray.Dispose();
			velocityArray.Dispose();

			translationArray.Dispose();
		}
	}
}