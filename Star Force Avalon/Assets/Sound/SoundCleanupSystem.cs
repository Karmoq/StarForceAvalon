using KAR.ECS.Cleanup;
using Unity.Collections;
using Unity.Entities;

namespace StarForce.Sound
{

	[UpdateInGroup(typeof(CleanupSystemGroup))]
	[UpdateBefore(typeof(DestroySystem))]
	public class SoundCleanupSystem : ComponentSystem
	{

		public EntityQuery soundCleanupQuery;
		protected override void OnCreate()
		{
			soundCleanupQuery = GetEntityQuery(typeof(SoundData), typeof(DestroyData));

		}
		protected override void OnUpdate()
		{
			NativeArray<Entity> soundArray = soundCleanupQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<SoundData> soundDataArray = soundCleanupQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);
			for (int i = 0; i < soundArray.Length; i++)
			{
				Entity sound = soundArray[i];
				SoundData soundData = soundDataArray[i];

				SoundManager.DestroySoundInstance(soundData.ID, soundData.destroyTime);
			}

			soundArray.Dispose();
			soundDataArray.Dispose();
		}
	}
}