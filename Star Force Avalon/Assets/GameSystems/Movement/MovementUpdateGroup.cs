using KAR.ECS.Cleanup;
using Unity.Entities;


namespace StarForce.Movement
{
	[UpdateInGroup(typeof(SimulationSystemGroup))]
	[UpdateBefore(typeof(CleanupSystemGroup))]
	public class MovementUpdateGroup : ComponentSystemGroup { }
}