using KAR.ECS.Physics;
using KAR.ECS.Rendering.Animation;
using StarForce.Enemies;
using StarForce.Ships.Player;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Ships.Enemies
{
	[UpdateInGroup(typeof(EnemyUpdateGroup))]
	public class FlaupeSystem : ComponentSystem
	{

		public EntityQuery flaupeQuery;
		public EntityQuery playerQuery;

		protected override void OnCreate()
		{
			flaupeQuery = GetEntityQuery(typeof(FlaupeData), typeof(Translation), typeof(RectColliderData), typeof(SpriteAnimationData));
			playerQuery = GetEntityQuery(typeof(PlayerData), typeof(Translation), typeof(RectColliderData));
		}

		protected override void OnUpdate()
		{
			UpdateFlaupe();
		}

		private void UpdateFlaupe()
		{

			NativeArray<Entity> flaupeArray = flaupeQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<FlaupeData> flaupeDataArray = flaupeQuery.ToComponentDataArray<FlaupeData>(Allocator.TempJob);
			NativeArray<Translation> flaupeTranslationArray = flaupeQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<RectColliderData> flaupeColliderArray = flaupeQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> flaupeAnimationArray = flaupeQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);

			NativeArray<Entity> playerArray = playerQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> playerTranslationArray = playerQuery.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<RectColliderData> playerColliderArray = playerQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);

			for (int i = 0; i < flaupeArray.Length; i++)
			{
				Entity flaupe = flaupeArray[i];
				FlaupeData flaupeData = flaupeDataArray[i];
				Translation flaupeTranslation = flaupeTranslationArray[i];
				RectColliderData flaupeCollider = flaupeColliderArray[i];
				SpriteAnimationData flaupeAnimation = flaupeAnimationArray[i];

				Rect trigger = CollisionDetectionSystem.GetRect(flaupeData.triggerPosition, flaupeData.triggerSize, flaupeTranslation);
				Rect collider = CollisionDetectionSystem.GetRect(flaupeCollider, flaupeTranslation);

				bool shouldStretch = false;
				// Check trigger
				for (int p = 0; p < playerArray.Length; p++)
				{
					Entity player = playerArray[p];
					Translation playerTranslation = playerTranslationArray[p];
					RectColliderData playerCollider = playerColliderArray[p];
					Rect playerRect = CollisionDetectionSystem.GetRect(playerCollider, playerTranslation);

					if (trigger.Overlaps(playerRect))
					{
						shouldStretch = true;
					}

					if (collider.Overlaps(playerRect))
					{
						HealthData healthData = EntityManager.GetComponentData<HealthData>(player);
						healthData.damageLastFrame += 1;
						EntityManager.SetComponentData(player, healthData);

						if (CollisionDetectionSystem.debug) Debug.Log("Took damage from flaupe");
						PlayerUpdateSystem.PlayHitSound(player);

					}
				}

				if (shouldStretch == true)
				{
					if (flaupeData.stretch == false)
					{
						SoundData soundData = EntityManager.GetComponentData<SoundData>(flaupe);
						GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
						AkSoundEngine.PostEvent("Flaupe_Engage", soundObject);
						flaupeData.stretch = true;
					}
				}
				else
				{
					flaupeData.stretch = false;
				}

				collider.width *= flaupeData.stretch ? 1.5f : 1;

				flaupeAnimation.animationID = flaupeData.stretch ? flaupeData.stretchAnimationID : flaupeData.baseAnimationID;

				EntityManager.SetComponentData(flaupe, flaupeAnimation);
				EntityManager.SetComponentData(flaupe, flaupeData);
			}

			flaupeArray.Dispose();
			flaupeDataArray.Dispose();
			flaupeTranslationArray.Dispose();
			flaupeColliderArray.Dispose();
			flaupeAnimationArray.Dispose();

			playerArray.Dispose();
			playerTranslationArray.Dispose();
			playerColliderArray.Dispose();
		}
	}
}