using Unity.Entities;
using UnityEngine;

namespace StarForce.Sound
{
	[System.Serializable]
	public struct SoundData : IComponentData
	{
		/// <summary> The synchronization ID in the SoundManager for matching with the respective sound source game object </summary>
		[HideInInspector] public int ID;
		/// <summary> Is this entity currently playing a sound? </summary>
		public bool isPlaying;
		public float destroyTime;


		/// <summary> This field can be used to play a sound only once or another certain amount of time </summary>
		public float playCount;
		/// <summary> This is a cooldown that is counted down consistently. It allows for custom timing of sounds </summary>
		public float cooldown;
	}
	public class SoundComponent : ComponentDataProxy<SoundData>
	{

	}
}