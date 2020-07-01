using KAR.ECS.Physics;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Movement
{
	[System.Serializable]
	public struct ClampOnScreenData : IComponentData
	{
		public float border;
	}

	[RequireComponent(typeof(VelocityComponent), typeof(VelocityComponent))]
	public class ClampOnScreenComponent : ComponentDataProxy<ClampOnScreenData> { }
}