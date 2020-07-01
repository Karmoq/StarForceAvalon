using Unity.Entities;

namespace KAR.ECS {
	public struct InitTag : IComponentData { }

	public class InitTagComponent : ComponentDataProxy<InitTag> { }
}