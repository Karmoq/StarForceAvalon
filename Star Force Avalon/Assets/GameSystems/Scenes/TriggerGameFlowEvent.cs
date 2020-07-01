using TriggerActionSystem;
using TriggerActionSystem.Events;

public class TriggerGameFlowEvent : Action
{
	public GameFlow flowEvent;
	public override string displayName => "Trigger Game Flow Event";

	public override void Execute()
	{
		GameEventManager.TriggerEvent(new GameFlowEvent() { type = flowEvent });
	}
}