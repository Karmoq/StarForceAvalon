using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using KAR.ECS.Rendering.Animation;
using StarForce.Enemies;
using StarForce.Projectiles;
using StarForce.Sound;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;

namespace StarForce.Ships.Enemies.Bosses
{
	[UpdateInGroup(typeof(EnemyUpdateGroup))]
	[UpdateBefore(typeof(AdmiralSystem))]
	public class HingeSystem : ComponentSystem
	{
		public EntityQuery hingeQuery;
		protected override void OnCreate()
		{
			hingeQuery = GetEntityQuery(typeof(HingeData), typeof(HealthData), typeof(SpriteAnimationData), typeof(RectColliderData), typeof(HomingTargetData), typeof(SoundData));
		}

		protected override void OnUpdate()
		{
			UpdateHinge();
		}
		private void UpdateHinge()
		{
			NativeArray<Entity> hingeArray = hingeQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<HingeData> hingeDataArray = hingeQuery.ToComponentDataArray<HingeData>(Allocator.TempJob);
			NativeArray<HealthData> healthArray = hingeQuery.ToComponentDataArray<HealthData>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> spriteAnimationArray = hingeQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<RectColliderData> colliderArray = hingeQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<HomingTargetData> homingTargetArray = hingeQuery.ToComponentDataArray<HomingTargetData>(Allocator.TempJob);

			NativeArray<SoundData> soundArray = hingeQuery.ToComponentDataArray<SoundData>(Allocator.TempJob);

			for (int i = 0; i < hingeArray.Length; i++)
			{
				Entity hinge = hingeArray[i];
				HealthData health = healthArray[i];
				HingeData hingeData = hingeDataArray[i];
				SpriteAnimationData spriteAnimation = spriteAnimationArray[i];
				RectColliderData collider = colliderArray[i];
				HomingTargetData homingTarget = homingTargetArray[i];
				SoundData soundData = soundArray[i];


				if (health.health <= 0)
				{
					hingeData.status = Status.Destroyed;
					EntityManager.SetComponentData(hinge, hingeData);

					if (soundData.playCount == 0)
					{
						AkSoundEngine.PostEvent("Boss_Hinge_Destroyed", SoundManager.GetSoundInstance(soundData.ID));
						soundData.playCount++;
						EntityManager.SetComponentData(hinge, soundData);
					}
				}

				spriteAnimation.normalized = true;

				if (hingeData.status == Status.Inactive)
				{
					// Set SpriteAnimation
					spriteAnimation.currentTime = 0;

					// Deactive Collider
					collider.deactivated = true;
					EntityManager.SetComponentData(hinge, collider);

					// Make it invulnerable
					health.invulnerableTimer = HealthData.invulnerable;
					EntityManager.SetComponentData(hinge, health);

					// Make it untargetable
					homingTarget.targetable = false;
					EntityManager.SetComponentData(hinge, homingTarget);
				}
				else if (hingeData.status == Status.Active)
				{
					// Set Sprite animation
					spriteAnimation.currentTime = 0.5f;

					// Enable collider
					collider.deactivated = false;
					EntityManager.SetComponentData(hinge, collider);

					// Make it vulnerable
					health.invulnerableTimer = 0;
					EntityManager.SetComponentData(hinge, health);

					// Make it targetable
					homingTarget.targetable = true;
					EntityManager.SetComponentData(hinge, homingTarget);
				}
				else
				{
					spriteAnimation.currentTime = 1;

					// Deactive Collider
					collider.deactivated = true;
					EntityManager.SetComponentData(hinge, collider);

					// Make it invulnerable
					health.invulnerableTimer = HealthData.invulnerable;
					EntityManager.SetComponentData(hinge, health);

					// Make it untargetable
					homingTarget.targetable = false;
					EntityManager.SetComponentData(hinge, homingTarget);
				}

				EntityManager.SetComponentData(hinge, spriteAnimation);

				if (hingeData.status == Status.Destroyed && !EntityManager.HasComponent<PreviousParent>(hinge))
				{
					EntityManager.AddComponentData(hinge, new DestroyData());
				}
			}

			hingeArray.Dispose();
			hingeDataArray.Dispose();
			healthArray.Dispose();
			spriteAnimationArray.Dispose();
			colliderArray.Dispose();
			homingTargetArray.Dispose();
			soundArray.Dispose();
		}
	}
}