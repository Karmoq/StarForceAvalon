

using TriggerActionSystem;
using TriggerActionSystem.Events;

namespace StarForce.Ships.Enemies
{
	public class TriggerStomperEvent : Action
	{
		public override string displayName => "Trigger Stomper Event";

		public StomperEvent stomperEvent = new StomperEvent();

		public override void Execute()
		{
			GameEventManager.TriggerEvent(stomperEvent);
		}
	}
}