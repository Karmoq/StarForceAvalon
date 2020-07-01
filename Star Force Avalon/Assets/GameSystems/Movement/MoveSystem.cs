using KAR.ECS.Physics;
using Unity.Collections;
using Unity.Entities;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Movement
{
	[UpdateInGroup(typeof(MovementUpdateGroup))]
	public class MoveSystem : JobComponentSystem
	{
		public struct MoveJob : IJobForEach<Translation, VelocityData>
			{
				public float deltaTime;
				public void Execute(ref Translation translation, [ReadOnly] ref VelocityData velocity)
				{
					float3 position = translation.Value;
					position += velocity.Value * Mathf.Clamp(deltaTime, 0, 0.2f);
					translation.Value = position;
				}
			}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{

			MoveJob move = new MoveJob()
			{
				deltaTime = Time.deltaTime
			};
			return move.Schedule(this, inputDeps);
		}
	}
}