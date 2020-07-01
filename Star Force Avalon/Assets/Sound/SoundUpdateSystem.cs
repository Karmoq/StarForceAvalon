using KAR.ECS.Physics;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Sound
{
	[UpdateBefore(typeof(CollisionDetectionSystem))]
	public class SoundSystem : ComponentSystem
	{
		public EntityQuery soundQuery;
		public EntityQuery spatialQuery;
		public EntityQuery spatialLtWQuery;
		protected override void OnCreate()
		{
			soundQuery = GetEntityQuery(typeof(SoundData));

			spatialQuery = GetEntityQuery(
				new EntityQueryDesc()
				{
					All = new ComponentType[] { typeof(SoundData), typeof(Translation) },
					None = new ComponentType[] { typeof(LocalToWorld) }
				}
			);

			spatialLtWQuery = GetEntityQuery(typeof(SoundData), typeof(LocalToWorld));
		}

		public static int nextID = 1;
		protected override void OnUpdate()
		{
			Initialize();
			UpdateSpatials();
			UpdateSpatialsLtW();
			UpdateTimers();
		}

		private void Initialize()
		{
			NativeArray<Entity> soundArray = soundQuery.ToEntityArray(Allocator.TempJob);

			NativeArray<SoundData> soundDataArray = soundQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);

			for (int i = 0; i < soundArray.Length; i++)
			{
				Entity sound = soundArray[i];
				SoundData soundData = soundDataArray[i];

				if (soundData.ID == 0)
				{
					soundData.ID = SoundManager.AddSoundInstance();
					EntityManager.SetComponentData(sound, soundData);
					nextID++;
				}
			}
			soundArray.Dispose();
			soundDataArray.Dispose();
		}

		private void UpdateSpatials()
		{
			NativeArray<Entity> soundArray = spatialQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<SoundData> soundDataArray = spatialQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);
			NativeArray<Translation> translationArray = spatialQuery.ToComponentDataArray<Translation>(Allocator.TempJob);

			for (int i = 0; i < soundArray.Length; i++)
			{
				Entity sound = soundArray[i];
				SoundData soundData = soundDataArray[i];
				Translation translation = translationArray[i];

				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				soundObject.transform.position = translation.Value;

			}
			soundArray.Dispose();
			translationArray.Dispose();
			soundDataArray.Dispose();
		}

		private void UpdateSpatialsLtW()
		{
			NativeArray<Entity> soundArray = spatialLtWQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<SoundData> soundDataArray = spatialLtWQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);
			NativeArray<LocalToWorld> localToWorldArray = spatialLtWQuery.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);

			for (int i = 0; i < soundArray.Length; i++)
			{
				Entity sound = soundArray[i];
				SoundData soundData = soundDataArray[i];
				LocalToWorld localToWorld = localToWorldArray[i];

				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				soundObject.transform.position = localToWorld.Position;
			}
			soundArray.Dispose();
			localToWorldArray.Dispose();
			soundDataArray.Dispose();
		}

		private void UpdateTimers()
		{
			NativeArray<Entity> soundArray = soundQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<SoundData> soundDataArray = soundQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);
			for (int i = 0; i < soundArray.Length; i++)
			{
				Entity sound = soundArray[i];

				SoundData soundData = soundDataArray[i];

				if (soundData.cooldown > 0)
				{
					soundData.cooldown -= Time.deltaTime;
				}
				else
				{
					soundData.cooldown = 0;
				}

				EntityManager.SetComponentData(sound, soundData);
			}
			soundArray.Dispose();
			soundDataArray.Dispose();
		}
	}
}