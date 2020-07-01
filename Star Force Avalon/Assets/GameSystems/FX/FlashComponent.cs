using Unity.Entities;
using Unity.Mathematics;

namespace StarForce.FX
{
	[System.Serializable]
	public struct FlashData : IComponentData
	{
		public float4 color;
		public float timer;
	}
	public class FlashComponent : ComponentDataProxy<FlashData> { }
}