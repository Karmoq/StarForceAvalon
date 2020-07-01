using System.Collections;
using System.Collections.Generic;
using KAR.ECS;
using StarForce.Sound;
using Unity.Entities;
using UnityEngine;

public class PrefabManager
{

	public static Dictionary<EntityPrefab, Entity> entities = new Dictionary<EntityPrefab, Entity>();

	private static World _prefabWorld;
	public static World prefabWorld
	{
		get
		{
			if (_prefabWorld == null)
			{
				_prefabWorld = new World("PrefabWorld");
			}
			return _prefabWorld;
		}
	}

	private static EntityManager manager => World.Active.EntityManager;
	private static EntityManager prefabManager => prefabWorld.EntityManager;

	public static bool usePrefabWorld = false;
	public static Entity Instantiate(EntityPrefab prefab)
	{
		Entity prefabEntity;
		Entity result;
		if (usePrefabWorld)
		{
			if (entities.ContainsKey(prefab))
			{
				prefabEntity = entities[prefab];
			}
			else
			{
				prefabEntity = prefabManager.Instantiate(prefab.gameObject);
				entities.Add(prefab, prefabEntity);
			}
			result = prefabManager.Instantiate(prefabEntity);
		}
		else
		{
			if (prefab.gameObject.GetComponentsInChildren<Transform>().Length > 1)
			{
				// TODO: Make a custom one for this. It seems to be very slow and could be optimized
				Entity fromConversion = GameObjectConversionUtility.ConvertGameObjectHierarchy(prefab.gameObject, World.Active);
				result = manager.Instantiate(fromConversion);
				manager.DestroyEntity(fromConversion);
			}
			else
			{
				result = manager.Instantiate(prefab.gameObject);

				if (prefab is EnemyPrefab)
				{
					string spawnSound = (prefab as EnemyPrefab).spawnSound;


					if (!string.IsNullOrEmpty(spawnSound))
					{
						if (EntityUtility.manager.HasComponent<SoundData>(result))
						{
							SoundData soundData = EntityUtility.manager.GetComponentData<SoundData>(result);
							if (soundData.ID == 0)
							{
								soundData.ID = SoundManager.AddSoundInstance();
								EntityUtility.manager.SetComponentData(result, soundData);
							}
							GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
							AkSoundEngine.PostEvent(spawnSound, soundObject);
						}
					}

				}
			}
#if UNITY_EDITOR
			manager.SetName(result, prefab.name);
#endif
		}
		return result;
	}
}