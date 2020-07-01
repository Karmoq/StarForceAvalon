using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Projectiles
{
	[System.Serializable]
	public struct HomingData : IComponentData
	{
		public Faction targetFaction;
		public Entity currentTarget;
		public bool initialized;
		public float speed;
		public float accelerationMultiplier;
		public int damage;
		public float searchTimer;
	}
	public class HomingComponent : ComponentDataProxy<HomingData> { }
}