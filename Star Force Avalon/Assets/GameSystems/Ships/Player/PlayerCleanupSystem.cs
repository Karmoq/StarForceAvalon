using KAR.ECS.Cleanup;
using StarForce.Sound;
using TriggerActionSystem.Events;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Player
{
	[UpdateInGroup(typeof(CleanupSystemGroup))]
	[UpdateBefore(typeof(DestroySystem))]
	public class PlayerCleanupSystem : ComponentSystem
	{

		public EntityQuery playerQuery;
		public EntityQuery tractorQuery;
		public EntityQuery deathQuery;
		protected override void OnCreate()
		{
			playerQuery = GetEntityQuery(typeof(PlayerData), typeof(DestroyData), typeof(DronePosition));

			tractorQuery = GetEntityQuery(typeof(TractorData), typeof(DestroyData), typeof(SoundData));
			deathQuery = GetEntityQuery(typeof(PlayerData), typeof(DestroyData), typeof(SoundData));
		}
		protected override void OnUpdate()
		{
			CleanupPlayer();
			CleanupTractor();
			StopMusic();
		}
		private void CleanupPlayer()
		{
			NativeArray<Entity> playerArray = playerQuery.ToEntityArray(Allocator.TempJob);
			for (int i = 0; i < playerArray.Length; i++)
			{
				Entity player = playerArray[i];

				#region Drones
				DynamicBuffer<DronePosition> dronesBuffer = EntityManager.GetBuffer<DronePosition>(player);

				NativeArray<DronePosition> droneArray = dronesBuffer.ToNativeArray(Allocator.TempJob);
				foreach (var drone in droneArray)
				{
					if (drone.drone != Entity.Null)
					{
						EntityManager.RemoveComponent<DroneData>(drone.drone);
						EntityManager.AddComponentData(drone.drone, new DestroyData());
					}
				}
				droneArray.Dispose();
				#endregion
			}
			playerArray.Dispose();

			GameEventManager.TriggerEvent<GameFlowEvent>(new GameFlowEvent() { type = GameFlow.Die });
		}

		private void CleanupTractor()
		{
			NativeArray<Entity> tractorArray = tractorQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<SoundData> soundArray = tractorQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);

			for (int i = 0; i < tractorArray.Length; i++)
			{
				Entity tractor = tractorArray[i];
				SoundData sound = soundArray[i];
				if (sound.isPlaying)
				{
					GameObject soundObject = SoundManager.GetSoundInstance(sound.ID);
					AkSoundEngine.PostEvent("Chiyori_Weapon_Tractorbeam_Deactivate", soundObject);
					sound.isPlaying = false;
				}
			}
			tractorArray.Dispose();
			soundArray.Dispose();
		}
		private void StopMusic()
		{
			NativeArray<Entity> deathArray = deathQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<SoundData> soundArray = deathQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);
			for (int i = 0; i < deathArray.Length; i++)
			{
				Entity death = deathArray[i];
				SoundData sound = soundArray[i];

				GameObject soundObject = SoundManager.GetSoundInstance(sound.ID);

				AkSoundEngine.PostEvent("Player_Dead", SoundManager.musicObject);
				AkSoundEngine.PostEvent("Chiyori_Ship_Explosion", soundObject);

			}
			deathArray.Dispose();
			soundArray.Dispose();
		}
	}
}