using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

namespace StarForce
{
	public enum Faction
	{
		Player,
		Enemy,
		None
	}

	[System.Serializable]
	public struct FactionData : IComponentData
	{
		public Faction faction;
	}

	public class FactionComponent : ComponentDataProxy<FactionData> { }
}