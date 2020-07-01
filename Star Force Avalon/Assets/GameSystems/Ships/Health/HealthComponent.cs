using Unity.Entities;

namespace StarForce.Ships
{
	[System.Serializable]
	public struct HealthData : IComponentData
	{
		public int health;
		public int maxHealth;
		public int damageLastFrame;
		public bool destroyOnDeath;
		public float invulnerableTimer;
		public const float invulnerable = -1337; // This can be any larger negative value, since the timer should never be able to go very far below zero;
	}

	public class HealthComponent : ComponentDataProxy<HealthData> { }
}