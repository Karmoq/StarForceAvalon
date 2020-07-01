using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace KAR.ECS.Rendering
{
	[System.Serializable]
	public struct SpriteFlipperData : IComponentData
	{
		public bool flipX;
		public bool flipY;
	}
	public class SpriteFlipperComponent : ComponentDataProxy<SpriteFlipperData> { }
}