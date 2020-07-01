using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace KAR.ECS.Physics
{

	[System.Serializable]
	public struct Gravity2DData : IComponentData
	{
		public Vector2 acceleration;
		public bool keepOnScreen;
	}
	public class Gravity2DComponent : ComponentDataProxy<Gravity2DData> { }
}