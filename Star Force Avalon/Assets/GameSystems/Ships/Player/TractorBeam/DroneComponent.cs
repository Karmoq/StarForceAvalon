using Unity.Entities;
using Unity.Mathematics;

namespace StarForce.Ships
{
	[System.Serializable]
	public struct DroneData : IComponentData
	{
		public Entity player;
		/// <summary> Timer for the transformation animation </summary>
		public float transformTimer;
	}
	public class DroneComponent : ComponentDataProxy<DroneData> { }

	public struct DronePosition : IBufferElementData
	{
		public float3 position;
		public Entity drone;
	}

	public enum DroneFormation
	{
		Backline,
		Circle,
		Geese,
		Tail
	}
}