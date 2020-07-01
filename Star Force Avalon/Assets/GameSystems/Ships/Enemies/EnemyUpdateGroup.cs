using StarForce.Ships;
using Unity.Entities;

namespace StarForce.Enemies
{
	[UpdateInGroup(typeof(ShipUpdateGroup))]
	public class EnemyUpdateGroup : ComponentSystemGroup
	{
		public static bool debug = true;
	}
}