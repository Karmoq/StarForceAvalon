using KAR.ECS.Cleanup;
using KAR.ECS.Physics;
using StarForce.Enemies;
using StarForce.Ships;
using StarForce.Ships.Player;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Encounters
{
	// TODO: Rework this to use splines or smthng... Pretty buggy movement at high speeds
	/// This System is responsible for:
	/// - Calculating the direction of the next point based on position and the path position buffer
	/// - Setting the velocity based on the ship speed
	/// - Incrementing the index of the FollowPath component
	/// - Removing the FollowPathComponent when it is supposed to
	[UpdateInGroup(typeof(ShipUpdateGroup))]
	[UpdateAfter(typeof(PlayerUpdateGroup))]
	[UpdateAfter(typeof(EnemyUpdateGroup))]
	public class FollowEncounterPathSystem : JobComponentSystem
	{
		private EntityCommandBufferSystem barrier;
		protected override void OnCreate()
		{
			barrier = World.GetOrCreateSystem<EndSimulationEntityCommandBufferSystem>();
		}
		public struct FollowPath : IJobForEachWithEntity<Translation, FollowEncounterPathData, VelocityData, ShipData, Rotation>
		{
			public float deltaTime;
			[WriteOnly] public EntityCommandBuffer.Concurrent cmdBuffer;
			[ReadOnly] public BufferFromEntity<EncounterPath.PathPosition> pathBuffers;
			public void Execute(Entity entity, int index, [ReadOnly] ref Translation translation, ref FollowEncounterPathData followPathData, [WriteOnly] ref VelocityData velocity, [ReadOnly] ref ShipData ship, ref Rotation rotation)
			{
				EncounterPath.PathPosition targetPoint = pathBuffers[entity][followPathData.pointIndex];

				float3 target = targetPoint.position;
				float3 position = translation.Value;
				Vector3 delta = target - position;
				float distanceToTarget = math.length(delta);

				if (!ship.disabled)
				{
					// Are we currently waiting?
					if (followPathData.waitTimer > 0)
					{
						followPathData.waitTimer -= deltaTime;
						velocity.Value = Vector3.zero;
					}
					// Is the entity at the point?
					else if (distanceToTarget < ship.maxSpeed * deltaTime)
					{
						followPathData.pointIndex++;

						// Check if we reached the end of the path
						if (followPathData.pointIndex >= pathBuffers[entity].Length)
						{
							if (followPathData.deleteOnEnd)
							{
								cmdBuffer.AddComponent(index, entity, new DestroyData());
								cmdBuffer.RemoveComponent<FollowEncounterPathData>(index, entity);
								return;
							}
							else if (followPathData.rejoinIndex == -1)
							{
								velocity.Value = Vector3.zero;
								cmdBuffer.RemoveComponent<FollowEncounterPathData>(index, entity);
								return;
							}
							else
							{
								followPathData.pointIndex = followPathData.rejoinIndex;
							}
						}

						followPathData.waitTimer = targetPoint.waitTime;

						// Update the pointdata to the next point
						targetPoint = pathBuffers[entity][followPathData.pointIndex];
						distanceToTarget = math.length(targetPoint.position - position);

						if (followPathData.setSpeed && targetPoint.speed != 0)
						{
							followPathData.currentSpeed = targetPoint.speed;
						}

						if (followPathData.setRotation)
						{
							// Set the rotation to the exact amount to comprehend lag loss
							followPathData.currentRotation = targetPoint.rotationAngle;
							var eulerAngles = ((Quaternion)rotation.Value).eulerAngles;
							eulerAngles.z = followPathData.currentRotation;
							rotation.Value = Quaternion.Euler(eulerAngles);

							// Calculate the rotationspeed needed to the next point
							float deltaRotation = targetPoint.rotationAngle - followPathData.currentRotation;
							// Calculate the time needed to the next point
							float timeToPoint = distanceToTarget / followPathData.currentSpeed;
							if (timeToPoint != 0)
							{
								followPathData.rotationSpeed = deltaRotation / timeToPoint;
							}
						}
					}
					else // Not waiting and did not reach the target
					{
						velocity.Value = delta.normalized * followPathData.currentSpeed;
						if (followPathData.setRotation)
						{
							followPathData.currentRotation += followPathData.rotationSpeed * deltaTime;
							var eulerAngles = ((Quaternion)rotation.Value).eulerAngles;
							eulerAngles.z = followPathData.currentRotation;
							rotation.Value = Quaternion.Euler(eulerAngles);
						}
					}
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			var commandBuffer = barrier.CreateCommandBuffer().ToConcurrent();

			var buffer = GetBufferFromEntity<EncounterPath.PathPosition>();
			FollowPath job = new FollowPath()
			{
				deltaTime = Time.deltaTime,
				pathBuffers = buffer,
				cmdBuffer = commandBuffer
			};

			return job.Schedule(this, inputDeps);
		}
	}
}