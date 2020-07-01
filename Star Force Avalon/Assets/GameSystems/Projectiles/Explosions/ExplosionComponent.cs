using Unity.Entities;

namespace StarForce.Projectiles
{
	[System.Serializable]
	public struct ExplosionData : IComponentData
	{
		public int damage;
		public float radius;
		public float timer;
	}
	public class ExplosionComponent : ComponentDataProxy<ExplosionData> { }
}