using Sirenix.OdinInspector;
using Unity.Entities;

namespace StarForce.Ships.Enemies
{
	[System.Serializable]
	public struct FighterData : IComponentData
	{
		public float timer;

		[LabelText("Time to wait to start the animation")]
		public float animationTime;
		[LabelText("Time to wait to start shooting")]
		public float shootingTime;
	}
	public class FighterComponent : ComponentDataProxy<FighterData> { }
}