using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Enemies.Bosses
{
	[System.Serializable]
	public struct HingeData : IComponentData
	{
		public Status status;
	}

	public enum Status
	{
		Inactive,
		Active,
		Destroyed
	}

	public class HingeComponent : ComponentDataProxy<HingeData> { }
}