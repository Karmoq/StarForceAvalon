using KAR.ECS;
using KAR.ECS.Physics;
using KAR.Systems;
using Sirenix.OdinInspector;
using StarForce.Sound;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace StarForce.Projectiles
{
	[CreateAssetMenu(fileName = "New Projectile", menuName = "Assets/EntityPrefabs/Projectile")]
	public class ProjectilePrefab : EntityPrefab
	{
		public float speed = 100;

		protected static EntityManager manager => World.Active.EntityManager;
		public string soundTriggerName = "";

		public virtual Entity SpawnEntity(Vector3 position, Quaternion rotation, Faction faction, int level = 0, bool playSound = true)
		{
			Entity projectile = PrefabManager.Instantiate(this);

			var translationData = new Translation() { Value = position };
			manager.SetComponentData<Translation>(projectile, translationData);

			var factionData = new FactionData() { faction = faction };
			manager.SetComponentData<FactionData>(projectile, factionData);

			var velocityData = new VelocityData() { Value = rotation * Vector3.right * speed };
			manager.SetComponentData<VelocityData>(projectile, velocityData);

			var rotationData = new Rotation() { Value = rotation };
			manager.SetComponentData<Rotation>(projectile, rotationData);

			if (playSound && !string.IsNullOrEmpty(soundTriggerName))
			{
				int ID = SoundSystem.nextID++;

				var soundData = new SoundData()
				{
					ID = SoundManager.AddSoundInstance()
				};
				GameObject soundObject = SoundManager.GetSoundInstance(soundData.ID);
				EntityUtility.SetOrAddComponentData(projectile, soundData);

				string state = "WLevel" + (Mathf.FloorToInt((level / 2)) + 1);
				AkSoundEngine.SetSwitch("WeaponLevel", state, soundObject);
				AkSoundEngine.PostEvent(soundTriggerName, soundObject);
			}

#if UNITY_EDITOR
			manager.SetName(projectile, name);
#endif
			return projectile;
		}

		[Button]
		protected void AddToConfig()
		{
			Config.SetNextSetting<ProjectilePrefab>(this);
		}
	}
}