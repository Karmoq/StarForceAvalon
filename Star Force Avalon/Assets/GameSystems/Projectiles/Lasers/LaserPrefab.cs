using Unity.Entities;
using Unity.Transforms;
using UnityEngine;


namespace StarForce.Projectiles.Lasers
{
	[CreateAssetMenu(fileName = "New Projectile", menuName = "Assets/EntityPrefabs/Projectile/Laser")]

	public class LaserPrefab : ProjectilePrefab
	{

		public override Entity SpawnEntity(Vector3 position, Quaternion rotation, Faction faction, int level = 0, bool playSound = true)
		{
			Entity laser = PrefabManager.Instantiate(this);

			var translationData = new Translation() { Value = position };
			manager.SetComponentData<Translation>(laser, translationData);

			var factionData = new FactionData() { faction = faction };
			manager.SetComponentData<FactionData>(laser, factionData);

			var rotationData = new Rotation() { Value = rotation };
			manager.SetComponentData<Rotation>(laser, rotationData);

#if UNITY_EDITOR
			manager.SetName(laser, name);
#endif
			return laser;
		}
	}
}