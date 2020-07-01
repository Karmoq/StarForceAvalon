using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;


namespace StarForce.Projectiles
{
	[System.Serializable]
	public struct MissileData : IComponentData
	{
		public float acceleration;
		public float explosionSize;
		public int damage;
		public float timer;
	}
	public class MissileComponent : ComponentDataProxy<MissileData> { }
}