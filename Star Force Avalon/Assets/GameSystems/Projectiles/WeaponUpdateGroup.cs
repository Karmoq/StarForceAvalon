using KAR.ECS.Physics;
using StarForce.Movement;
using Unity.Entities;


namespace StarForce.Projectiles
{
	[UpdateInGroup(typeof(SimulationSystemGroup))]
	[UpdateAfter(typeof(CollisionDetectionSystem))]
	[UpdateBefore(typeof(MovementUpdateGroup))]
	public class WeaponUpdateGroup : ComponentSystemGroup { }
}