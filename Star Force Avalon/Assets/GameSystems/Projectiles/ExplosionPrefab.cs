using System.Collections.Generic;
using System.Linq;
using KAR.ECS;
using KAR.ECS.Rendering.Animation;
using KAR.Systems;
using Sirenix.OdinInspector;
using StarForce.Movement;
using StarForce.Projectiles;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.FX
{

	[CreateAssetMenu(fileName = "New Explosion", menuName = "Assets/EntityPrefabs/Explosion")]
	public class ExplosionPrefab : EntityPrefab
	{
		public SpriteAnimation animation;
		public float spriteSize = 30;

		private static Dictionary<int, ExplosionPrefab> explosionPrefabs;
		private static EntityManager manager { get { return World.Active.EntityManager; } }

		public static Entity CreateFX(Vector3 position, float size, bool hookToLevel = false, float timer = 0)
		{
			if (explosionPrefabs == null)
			{
				explosionPrefabs = Config.GetIndexSettings<ExplosionPrefab>();
			}

			// Get a random prefab
			List<int> indices = new List<int>(explosionPrefabs.Select(x => x.Key));
			int randomIndex = UnityEngine.Random.Range(0, indices.Count);
			ExplosionPrefab prefab = explosionPrefabs[randomIndex];

			// Get the entity from the prefab
			Entity entity = PrefabManager.Instantiate(prefab);

			// Set the position
			manager.SetComponentData(entity, new Translation() { Value = position });

			// Set the scale
			Scale scale = manager.GetComponentData<Scale>(entity);
			scale.Value = size / prefab.spriteSize;
			manager.SetComponentData<Scale>(entity, scale);

			ExplosionData explosionData = EntityUtility.GetOrAddComponentData<ExplosionData>(entity);
			explosionData.timer = timer;
			explosionData.damage = 0;
			explosionData.radius = 0;
			EntityUtility.SetOrAddComponentData(entity, explosionData);

			// Hook it to the level if demanded
			if (hookToLevel)
			{
				manager.AddComponentData<HookToLevelData>(entity, new HookToLevelData());
			}
			return entity;
		}

		public static Entity CreateDamaging(Vector3 position, float size, int damage, Faction faction, bool hookToLevel = false)
		{

			Entity entity = CreateFX(position, size, hookToLevel, 0);

			// Add damage
			if (damage > 0)
			{
				EntityUtility.SetOrAddComponentData<ExplosionData>(entity, new ExplosionData() { damage = damage, radius = size * 0.5f });
				manager.AddComponentData<FactionData>(entity, new FactionData() { faction = faction });
			}

			return entity;
		}

		[Button]
		protected void AddToConfig()
		{
			Config.SetNextSetting<ExplosionPrefab>(this);
		}
	}
}