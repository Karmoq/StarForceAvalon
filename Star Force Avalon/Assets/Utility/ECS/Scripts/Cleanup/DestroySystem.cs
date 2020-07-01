using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

namespace KAR.ECS.Cleanup
{

	[UpdateInGroup(typeof(CleanupSystemGroup))]
	public class DestroySystem : ComponentSystem
	{
		public EntityQuery destroyQuery;
		protected override void OnCreate()
		{
			destroyQuery = GetEntityQuery(typeof(DestroyData));
		}

		protected override void OnUpdate()
		{
			NativeArray<Entity> destroyArray = destroyQuery.ToEntityArray(Allocator.TempJob);
			for (int i = 0; i < destroyArray.Length; i++)
			{
				Entity destroy = destroyArray[i];

				if (EntityManager.HasComponent<Child>(destroy))
					EntityManager.RemoveComponent<Child>(destroy);
			}

			EntityManager.DestroyEntity(destroyArray);
			destroyArray.Dispose();
		}
	}
}
