using System.Collections.Generic;
using KAR.ECS;
using KAR.Systems;
using Sirenix.OdinInspector;
using StarForce.Projectiles;
using Unity.Entities;
using UnityEngine;
using static KAR.ECS.RenderUtility;

namespace StarForce.Weapons
{
	[CreateAssetMenu(fileName = "New Weapon", menuName = "Assets/Weapon")]
	public class Weapon : SerializedScriptableObject
	{
		#region Structs
		[System.Serializable]
		public class SpawnPoint
		{
			public Vector3 position;
			public Vector3 eulerAngles;
		}

		[System.Serializable]
		public struct WeaponConfig
		{
			public ProjectilePrefab projectilePrefab;
			public List<SpawnPoint> spawnPoints;
			public Sprite icon;
			public float cooldown;
		}
		#endregion

		public Dictionary<int, WeaponConfig> weaponConfigs = new Dictionary<int, WeaponConfig>();

		public float Shoot(int level, Vector3 position, Quaternion rotation, Faction faction, bool playSound = true)
		{
			WeaponConfig config = GetLevel(level);

			foreach (SpawnPoint spawnPoint in config.spawnPoints)
			{
				position += spawnPoint.position;
				rotation = Quaternion.Euler(rotation.eulerAngles + spawnPoint.eulerAngles);

				config.projectilePrefab.SpawnEntity(position + spawnPoint.position, rotation, faction, level, playSound);
			}
			return config.cooldown;
		}

		public Sprite GetIcon(int level)
		{
			return GetLevel(level).icon;
		}

		public float Shoot(int level, Matrix4x4 matrix, Faction faction)
		{
			DecomposedMatrix decMatrix = RenderUtility.DecomposeMatrix(matrix);
			return Shoot(level, decMatrix.position, decMatrix.rotation, faction);
		}

		private WeaponConfig GetLevel(int level)
		{
			while (level >= 0 && !weaponConfigs.ContainsKey(level)) { level--; }
			if (level == -1) return default(WeaponConfig);
			return weaponConfigs[level];
		}

		[Button]
		private void AddToConfig()
		{
			Config.SetNextSetting<Weapon>(this);
		}
	}
}