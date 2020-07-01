using StarForce.Level;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Movement
{
	[UpdateInGroup(typeof(MovementUpdateGroup))]
	[UpdateBefore(typeof(MoveSystem))]
	public class HookToLevelSystem : ComponentSystem
	{
		public EntityQuery hookQuery;
		protected override void OnCreate()
		{
			hookQuery = GetEntityQuery(typeof(HookToLevelData), typeof(Translation));
		}

		protected override void OnUpdate()
		{
			if (ParallaxController.singleton == null) return;
			NativeArray<Entity> entityArray = hookQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> translationArray = hookQuery.ToComponentDataArray<Translation>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Vector3 position = translationArray[i].Value;
				Vector3 levelVelocity = ParallaxController.singleton.velocity;
				position -= levelVelocity * Time.deltaTime;
				EntityManager.SetComponentData(entityArray[i], new Translation() { Value = position });
			}

			entityArray.Dispose();
			translationArray.Dispose();
		}
	}
}