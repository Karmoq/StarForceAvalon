using System.Collections;
using System.Collections.Generic;
using KAR.ECS;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships
{
	[System.Serializable]
	public struct ShipData : IComponentData
	{
		public bool disabled;
		public float maxSpeed;
		public float acceleration;
	}
	public class ShipComponent : ComponentDataProxy<ShipData> { }

}