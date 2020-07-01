using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Projectiles
{
	[System.Serializable]
	public struct HomingTargetData : IComponentData
	{
		public bool targetable;
	}
	public class HomingTargetComponent : ComponentDataProxy<HomingTargetData> { }
}