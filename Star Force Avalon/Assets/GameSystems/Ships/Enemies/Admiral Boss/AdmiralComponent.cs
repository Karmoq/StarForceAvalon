using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Enemies.Bosses
{

	[System.Serializable]
	public struct AdmiralData : IComponentData
	{
		public int phase;

		public Entity core;

		#region CoreShield
		public Entity coreShield;
		public Entity upperCoreShieldHinge;
		public Entity lowerCoreShieldHinge;
		public Vector2 coreShieldOriginalPosition;
		#endregion

		#region Legs
		public Entity upperLeg;
		public Entity upperLegHinge;
		public Entity lowerLeg;
		public Entity lowerLegHinge;
		#endregion

		#region LegShields
		public Entity upperLegShield;
		public Entity upperLegShieldHinge;
		public Entity lowerLegShield;
		public Entity lowerLegShieldHinge;

		public Vector2 upperLegShieldOriginalPosition;
		public Vector2 lowerLegShieldOriginalPosition;
		#endregion

		#region Lasers
		public Entity upperLaser;
		public Entity lowerLaser;
		public float laserPosition;
		#endregion

		public float colliderPosition;
		public float pushBackTargetPosition;
	}
	public class AdmiralComponent : ComponentDataProxy<AdmiralData> { }
}