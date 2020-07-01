using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using static StarForce.Encounters.EncounterPath;

namespace StarForce.Encounters
{
	[System.Serializable]
	public struct FollowEncounterPathData : IComponentData
	{
		public DynamicBuffer<PathPosition> positions;
		public int pointIndex;
		public int rejoinIndex;
		public bool deleteOnEnd;
		public float waitTimer;
		public bool setRotation;
		public float currentRotation;
		public float rotationSpeed;
		public bool setSpeed;
		public float currentSpeed;
	}

	public class FollowEncounterPathComponent : ComponentDataProxy<FollowEncounterPathData> { }

}