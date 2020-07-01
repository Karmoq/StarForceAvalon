using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.ECS.Physics
{

	[System.Serializable]
	public struct VelocityData : IComponentData
	{
		public float3 Value;
	}

	public class VelocityComponent : ComponentDataProxy<VelocityData> { }
}