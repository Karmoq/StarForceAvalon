using KAR.ECS.Rendering.Animation;
using StarForce.Enemies;
using StarForce.Weapons;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Enemies
{
	[UpdateInGroup(typeof(EnemyUpdateGroup))]
	public class FighterSystem : ComponentSystem
	{
		public EntityQuery fighterQuery;

		protected override void OnCreate()
		{
			fighterQuery = GetEntityQuery(typeof(FighterData), typeof(WeaponData), typeof(SpriteAnimationData));
		}
		protected override void OnUpdate()
		{
			UpdateFighter();
		}
		private void UpdateFighter()
		{

			NativeArray<Entity> fighterArray = fighterQuery.ToEntityArray(Allocator.TempJob);
			NativeArray<FighterData> fighterDataArray = fighterQuery.ToComponentDataArray<FighterData>(Allocator.TempJob);
			NativeArray<WeaponData> weaponDataArray = fighterQuery.ToComponentDataArray<WeaponData>(Allocator.TempJob);
			NativeArray<SpriteAnimationData> spriteAnimationDataArray = fighterQuery.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);

			for (int i = 0; i < fighterArray.Length; i++)
			{
				Entity fighter = fighterArray[i];
				var fighterData = fighterDataArray[i];
				var weaponData = weaponDataArray[i];
				var spriteAnimationData = spriteAnimationDataArray[i];


				fighterData.timer += Time.deltaTime;

				spriteAnimationData.play = fighterData.timer >= fighterData.animationTime;
				weaponData.shooting = fighterData.timer >= fighterData.shootingTime;

				EntityManager.SetComponentData(fighter, fighterData);
				EntityManager.SetComponentData(fighter, weaponData);
				EntityManager.SetComponentData(fighter, spriteAnimationData);
			}

			fighterArray.Dispose();
			fighterDataArray.Dispose();
			weaponDataArray.Dispose();
			spriteAnimationDataArray.Dispose();
		}
	}
}