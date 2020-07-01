using KAR.ECS.Physics;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;


namespace StarForce.Movement
{
	[UpdateInGroup(typeof(MovementUpdateGroup))]
	[UpdateBefore(typeof(MoveSystem))]
	public class ClampOnScreenSystem : ComponentSystem
	{

		public EntityQuery clampQuery;
		protected override void OnCreate()
		{
			clampQuery = GetEntityQuery(typeof(ClampOnScreenData), typeof(Translation), typeof(VelocityData));
		}

		public Rect screenRect = new Rect(-240, -135, 480, 270);
		protected override void OnUpdate()
		{
			NativeArray<ClampOnScreenData> clampOnScreenArray = clampQuery.ToComponentDataArray<ClampOnScreenData>(Allocator.TempJob);
			NativeArray<Translation> translationArray = clampQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<VelocityData> velocityArray = clampQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<Entity> entityArray = clampQuery.ToEntityArray(Allocator.TempJob);

			for (int i = 0; i < clampOnScreenArray.Length; ++i)
			{
				Vector3 velocity = velocityArray[i].Value;
				Entity entity = entityArray[i];

				Vector3 position = translationArray[i].Value;
				float border = clampOnScreenArray[i].border;




				if (position.x <= screenRect.xMin + border)
				{
					velocity.x += ((screenRect.xMin + border) - position.x) * 100;
				}
				else if (position.x >= screenRect.xMax - border)
				{
					velocity.x -= (position.x - (screenRect.xMax - border)) * 100;
				}
				if (position.y <= screenRect.yMin + border)
				{
					velocity.y += ((screenRect.yMin + border) - position.y) * 100;
				}
				else if (position.y >= screenRect.yMax - border)
				{
					velocity.y -= (position.y - (screenRect.yMax - border)) * 100;
				}

				EntityManager.SetComponentData(entity, new VelocityData() { Value = velocity });
			}

			entityArray.Dispose();
			velocityArray.Dispose();
			translationArray.Dispose();
			clampOnScreenArray.Dispose();
		}
	}
}