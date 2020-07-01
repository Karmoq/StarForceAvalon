using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce.Movement
{
	[System.Serializable]
	public struct HookToLevelData : IComponentData
	{
	}
	public class HookToLevelComponent : ComponentDataProxy<HookToLevelData> { }
}