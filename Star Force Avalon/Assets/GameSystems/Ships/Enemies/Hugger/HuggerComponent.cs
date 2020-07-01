using System.Collections;
using System.Collections.Generic;
using KAR.ECS.Physics;
using StarForce.Movement;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Ships.Enemies
{
	[System.Serializable]
	public struct HuggerData : IComponentData
	{
		public Entity currentTarget;
		public float explosionTimer;
		public float explosionSize;
		public bool isAttached;
		public int damage;
	}

	[RequireComponent(typeof(VelocityComponent), typeof(FaceDirectionComponent))]
	public class HuggerComponent : ComponentDataProxy<HuggerData> { }
}