using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;


namespace StarForce.Movement
{
	[UpdateInGroup(typeof(MovementUpdateGroup))]
	[UpdateAfter(typeof(FaceDirectionSystem))]
	public class SnapToAngleSystem : ComponentSystem
	{
		public EntityQuery snapToAngleQuery;
		protected override void OnCreate()
		{
			snapToAngleQuery = GetEntityQuery(typeof(SnapToAngleData), typeof(Rotation));
		}
		protected override void OnUpdate()
		{
			SnapToAngle();
		}

		private void SnapToAngle()
		{
			NativeArray<Entity> snapEntityArray = snapToAngleQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<Rotation> rotationArray = snapToAngleQuery.ToComponentDataArray<Rotation>(Allocator.TempJob);
			NativeArray<SnapToAngleData> snapToAngleArray = snapToAngleQuery.ToComponentDataArray<SnapToAngleData>(Allocator.TempJob);

			for (int i = 0; i < snapEntityArray.Length; i++)
			{
				Entity snapEntity = snapEntityArray[i];
				var rotation = rotationArray[i];
				var snapToAngle = snapToAngleArray[i];

				if (snapToAngle.snapAngle == 0) continue;
				if (360 % snapToAngle.snapAngle != 0) Debug.LogWarning("Illegal snap angle! Make sure that snap angles are divisors of 360");

				Vector3 eulerAngles = ((Quaternion)rotation.Value).eulerAngles;

				float angle = eulerAngles.z;
				angle /= snapToAngle.snapAngle;
				angle = Mathf.RoundToInt(angle);
				angle *= snapToAngle.snapAngle;
				eulerAngles.z = angle;


				rotation.Value = Quaternion.Euler(eulerAngles);
				EntityManager.SetComponentData(snapEntity, rotation);
			}
			snapEntityArray.Dispose();
			rotationArray.Dispose();
			snapToAngleArray.Dispose();
		}
	}
}