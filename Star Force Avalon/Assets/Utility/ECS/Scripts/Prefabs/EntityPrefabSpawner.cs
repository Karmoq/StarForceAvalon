using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace KAR.ECS
{
	public class EntityPrefabSpawner : MonoBehaviour
	{
		public EntityPrefab prefab;
		public int count = 1;

		#region SpawnRules
		public bool spawnOnStart = false;

		public bool spawnOnTimer = false;
		public float spawnCooldown = 0;
		#endregion

		public bool destroyAfterSpawn = false;

		#region Manager
		protected static EntityManager _manager;
		protected static EntityManager manager
		{
			get
			{
				if (_manager == null) _manager = World.Active.EntityManager;
				return _manager;
			}
		}
		#endregion

		protected virtual void Start()
		{
			if (spawnOnStart)
			{
				StartCoroutine(StartCo());
			}
			if (spawnOnTimer)
			{
				StartCoroutine(UpdateCo());
			}
		}

		protected virtual IEnumerator StartCo()
		{
			yield return new WaitForSeconds(spawnCooldown);
			SpawnEntity();
			if (destroyAfterSpawn) Destroy(gameObject);
		}

		protected virtual IEnumerator UpdateCo()
		{
			while (!destroyAfterSpawn)
			{
				yield return new WaitForSeconds(spawnCooldown);
				SpawnEntity();
			}
			Destroy(gameObject);
		}

		private void SpawnEntity()
		{
			Entity prefabEntity = PrefabManager.Instantiate(prefab);

			if (manager.HasComponent<Translation>(prefabEntity))
			{
				manager.SetComponentData(prefabEntity, new Translation() { Value = transform.position });
			}
			#region Name
#if UNITY_EDITOR
			manager.SetName(prefabEntity, prefab.name);
#endif
			#endregion

			if (count > 0)
			{
				NativeArray<Entity> entities = new NativeArray<Entity>(count, Allocator.Temp);
				manager.Instantiate(prefabEntity, entities);
				for (int i = 0; i < entities.Length; ++i)
				{
					#region Name
#if UNITY_EDITOR
					manager.SetName(entities[i], prefab.name);
#endif
					#endregion
				}
				entities.Dispose();
			}
			manager.DestroyEntity(prefabEntity);
		}
	}
}