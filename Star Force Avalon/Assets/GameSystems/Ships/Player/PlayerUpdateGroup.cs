using Unity.Entities;

namespace StarForce.Ships.Player
{
	[UpdateInGroup(typeof(ShipUpdateGroup))]
	public class PlayerUpdateGroup : ComponentSystemGroup { }
}