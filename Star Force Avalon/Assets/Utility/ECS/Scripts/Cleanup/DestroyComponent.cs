using Unity.Entities;

namespace KAR.ECS.Cleanup
{
	[System.Serializable]
	public struct DestroyData : IComponentData
	{ }
	public class DestroyComponent : ComponentDataProxy<DestroyData> { }
}