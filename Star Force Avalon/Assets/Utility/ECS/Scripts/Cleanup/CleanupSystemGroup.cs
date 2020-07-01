using Unity.Entities;


namespace KAR.ECS.Cleanup
{
	[UpdateInGroup(typeof(SimulationSystemGroup))]
	public class CleanupSystemGroup : ComponentSystemGroup { }
}