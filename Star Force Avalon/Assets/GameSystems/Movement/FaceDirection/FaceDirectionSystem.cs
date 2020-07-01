using KAR.ECS.Physics;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Movement
{
	[UpdateInGroup(typeof(MovementUpdateGroup))]
	[UpdateBefore(typeof(MoveSystem))]
	public class FaceDirectionSystem : ComponentSystem
	{
		public EntityQuery faceDirectionQuery;
		protected override void OnCreate()
		{
			faceDirectionQuery = GetEntityQuery(typeof(FaceDirectionData), typeof(Rotation), typeof(VelocityData));
		}

		protected override void OnUpdate()
		{
			FaceDirection();
		}

		private void FaceDirection()
		{
			NativeArray<Entity> entityArray = faceDirectionQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Rotation> rotationArray = faceDirectionQuery.ToComponentDataArray<Rotation>(Allocator.TempJob);
			NativeArray<VelocityData> velocityArray = faceDirectionQuery.ToComponentDataArray<VelocityData>(Allocator.TempJob);
			NativeArray<FaceDirectionData> faceDirectionArray = faceDirectionQuery.ToComponentDataArray<FaceDirectionData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				Rotation rotation = rotationArray[i];
				FaceDirectionData faceDirection = faceDirectionArray[i];
				VelocityData velocity = velocityArray[i];

				if ((Vector3)velocity.Value != Vector3.zero)
				{
					float angle = Vector2.SignedAngle(Vector2.right, (Vector3)velocityArray[i].Value);

					Vector3 eulerAngles = ((Quaternion)rotation.Value).eulerAngles;
					eulerAngles.z = angle + faceDirection.addRotation;
					rotation.Value = Quaternion.Euler(eulerAngles);

					EntityManager.SetComponentData(entity, rotation);
				}
			}

			rotationArray.Dispose();
			entityArray.Dispose();
			velocityArray.Dispose();
			faceDirectionArray.Dispose();
		}


	}
}