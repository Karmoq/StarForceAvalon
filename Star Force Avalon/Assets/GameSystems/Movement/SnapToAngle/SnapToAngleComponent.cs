using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Movement
{
	[System.Serializable]
	public struct SnapToAngleData : IComponentData
	{
		public float snapAngle;
	}
	public class SnapToAngleComponent : ComponentDataProxy<SnapToAngleData> { }
}