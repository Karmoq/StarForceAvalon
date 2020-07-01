using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Movement
{
	[System.Serializable]
	public struct FaceDirectionData : IComponentData
	{
		public float addRotation;
	}
	public class FaceDirectionComponent : ComponentDataProxy<FaceDirectionData> { }
}
