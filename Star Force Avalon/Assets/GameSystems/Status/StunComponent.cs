using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Status
{
	[System.Serializable]
	public struct StunData : IComponentData
	{
		public float stunTimer;
		public bool deccelerate;
	}
	public class StunComponent : ComponentDataProxy<StunData> { }
}