


using TriggerActionSystem;

namespace StarForce.FX
{
	public class TriggerScreenshake : Action
	{

		public float duration = 1;
		public float strength = 1;

		public bool stopShaking = false;

		public override string displayName => "Screen shake: " + strength + " for " + duration + " seconds";


		public override void Execute()
		{
			if (!stopShaking)
			{
				ScreenshakeController.CreateShake(strength, duration);
			}
			else
			{
				ScreenshakeController.StopShakes();
			}
		}
	}
}
