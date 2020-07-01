using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Enemies.Bosses
{
	[System.Serializable]
	public struct AdmiralPartData : IComponentData
	{
		public AdmiralPart part;
		public int variation; // e.g. 0 for upper, 1 for lower
	}
	public class AdmiralPartComponent : ComponentDataProxy<AdmiralPartData> { }

	public enum AdmiralPart
	{
		Core,
		CoreShield,
		CoreShieldHinge,
		LegShield,
		LegShieldHinge,
		Leg,
		LegHinge,
		Laser
	}
}