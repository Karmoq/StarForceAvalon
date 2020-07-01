using System.Collections.Generic;
using System.Linq;
using KAR.ECS;
using UnityEngine;
using Unity.Entities;
using StarForce;
using StarForce.Sound;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "New EnemyPrefab", menuName = "Assets/EntityPrefabs/Enemy")]
public class EnemyPrefab : EntityPrefab
{

	public string spawnSound = "";
	public virtual Entity Instantiate(Faction faction, Vector3 position)
	{
		Entity result = Instantiate(position);
		EntityUtility.SetOrAddComponentData(result, new FactionData() { faction = faction });

		Debug.Log(name);

		if (!string.IsNullOrEmpty(spawnSound))
		{
			Debug.Log(spawnSound);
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
				Debug.Log("Triggered Spawn Sound for " + name);
			}
		}
		return result;
	}
#if UNITY_EDITOR
	private static List<EnemyPrefab> enemyPrefabs = null;

	public static EnemyPrefab Popup(string label, EnemyPrefab selected)
	{
		if (enemyPrefabs == null || enemyPrefabs.Count == 0)
		{
			enemyPrefabs = KAR.Utility.ScriptableObjectUtility.FindAll<EnemyPrefab>();
		}
		string[] names = enemyPrefabs.Select(x => x.name).ToArray();
		int index = selected != null ? enemyPrefabs.IndexOf(selected) : 0;

		return enemyPrefabs[EditorGUILayout.Popup(label, index, names)];
	}
#endif
}