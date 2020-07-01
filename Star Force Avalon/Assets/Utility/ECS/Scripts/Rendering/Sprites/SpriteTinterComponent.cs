using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace KAR.ECS.Rendering
{
	[System.Serializable]
	public struct SpriteTinterData : IComponentData
	{
		public float4 multiplyColor;
		public float4 additionColor;
	}
	public class SpriteTinterComponent : ComponentDataProxy<SpriteTinterData> { }
}