using Unity.Entities;


namespace StarForce.Projectiles
{
	[System.Serializable]
	public struct BulletData : IComponentData
	{
		public int damage;
	}

	public class BulletComponent : ComponentDataProxy<BulletData> { }
}