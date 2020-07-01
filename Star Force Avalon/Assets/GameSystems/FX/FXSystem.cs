using KAR.ECS;
using KAR.ECS.Rendering;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace StarForce.FX
{
	public class FXSystem : ComponentSystem
	{
		public EntityQuery flashQuery;
		protected override void OnCreate()
		{
			flashQuery = GetEntityQuery(typeof(FlashData));

		}
		protected override void OnUpdate()
		{

			UpdateFlashes();
		}
		private void UpdateFlashes()
		{
			NativeArray<Entity> flashArray = flashQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<FlashData> flashDataArray = flashQuery.ToComponentDataArray<FlashData>(Allocator.TempJob);
			for (int i = 0; i < flashArray.Length; i++)
			{
				Entity flasher = flashArray[i];
				FlashData flashData = flashDataArray[i];

				SpriteTinterData tinterData;
				if (!EntityManager.HasComponent<SpriteTinterData>(flasher))
				{
					tinterData = new SpriteTinterData();
					tinterData.additionColor = flashData.color;
					tinterData.multiplyColor = Vector4.one;
					EntityManager.AddComponentData(flasher, tinterData);
				}
				else
				{
					tinterData = EntityManager.GetComponentData<SpriteTinterData>(flasher);
				}

				if (flashData.timer > 0)
				{
					flashData.timer -= Time.deltaTime;
					tinterData.additionColor = flashData.color;
					EntityManager.SetComponentData(flasher, flashData);
				}
				else
				{
					EntityManager.RemoveComponent<FlashData>(flasher);
					tinterData.additionColor = Vector4.zero;
				}


				EntityManager.SetComponentData(flasher, tinterData);
			}

			flashArray.Dispose();
			flashDataArray.Dispose();
		}
	}
}