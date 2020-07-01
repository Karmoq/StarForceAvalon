using StarForce.Ships.Enemies.Bosses;
using TriggerActionSystem;
using TriggerActionSystem.Events;

public class TriggerAdmiralEvent : Action
{
	public override string displayName => "Trigger Admiral Event";
	public AdmiralEvent admiralEvent;
	public override void Execute()
	{
		GameEventManager.TriggerEvent(admiralEvent);
	}
}