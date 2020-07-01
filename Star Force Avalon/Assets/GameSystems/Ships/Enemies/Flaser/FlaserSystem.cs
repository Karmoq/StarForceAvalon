using KAR.ECS.Rendering.Animation;
using StarForce.Enemies;
using StarForce.Weapons;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Enemies
{
	[UpdateInGroup(typeof(EnemyUpdateGroup))]
	public class FlaserSystem : ComponentSystem
	{
		public EntityQuery flaserQuery;


		protected override void OnCreate()
		{
			flaserQuery = GetEntityQuery(typeof(FlaserData), typeof(WeaponData), typeof(SpriteAnimationData));
		}
		protected override void OnUpdate()
		{
			UpdateFlaser();
		}
		private void UpdateFlaser()
		{

			NativeArray<Entity> flaserArray = flaserQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<FlaserData> flaserDataArray = flaserQuery.ToComponentDataArray<FlaserData>(Allocator.TempJob);
			NativeArray<WeaponData> weaponDataArray = flaserQuery.ToComponentDataArray<WeaponData>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> spriteAnimationDataArray = flaserQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);

			for (int i = 0; i < flaserArray.Length; i++)
			{
				Entity flaser = flaserArray[i];
				var flaserData = flaserDataArray[i];
				var weaponData = weaponDataArray[i];
				var spriteAnimationData = spriteAnimationDataArray[i];


				flaserData.timer += Time.deltaTime;

				spriteAnimationData.play = flaserData.timer >= flaserData.animationTime;
				weaponData.shooting = flaserData.timer >= flaserData.shootingTime;
				if (flaserData.timer > flaserData.animationTime)
				{
					flaserData.fire = true;
				}
				/*if (flaserData.timer > flaserData.shootingTime)
                {
                    flaserData.fire = false;
                    flaserData.timer = 0;
                }*/

				EntityManager.SetComponentData(flaser, flaserData);
				EntityManager.SetComponentData(flaser, weaponData);
				spriteAnimationData.animationID = flaserData.fire ? flaserData.stretchAnimationID : flaserData.baseAnimationID;

				EntityManager.SetComponentData(flaser, spriteAnimationData);
			}

			flaserArray.Dispose();
			flaserDataArray.Dispose();
			weaponDataArray.Dispose();
			spriteAnimationDataArray.Dispose();
		}
	}
}