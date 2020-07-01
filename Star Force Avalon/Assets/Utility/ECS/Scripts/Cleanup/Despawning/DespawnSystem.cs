using KAR.Systems;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;


namespace KAR.ECS.Cleanup
{
	[UpdateInGroup(typeof(CleanupSystemGroup))]
	[UpdateBefore(typeof(DestroySystem))]
	public class DespawnSystem : ComponentSystem
	{
		EntityQuery despawnQuery;
		protected override void OnCreate()
		{
			despawnQuery = GetEntityQuery(typeof(DespawnData), typeof(Translation));
			cleanupArea = Config.GetSetting<CleanupArea>("Cleanup Area");
		}
		private static CleanupArea cleanupArea;

		protected override void OnUpdate()
		{
			if (cleanupArea.bounds.size == Vector3.zero) return;

			NativeArray<Entity> entityArray = despawnQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> translationDataArray = despawnQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			for (int i = 0; i < translationDataArray.Length; ++i)
			{
				Entity entity = entityArray[i];
				if (!cleanupArea.Contains(translationDataArray[i].Value))
				{
					EntityManager.AddComponentData(entity, new DestroyData());
				}
			}

			translationDataArray.Dispose();
			entityArray.Dispose();
		}


	}
}