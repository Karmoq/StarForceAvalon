using System;
using TriggerActionSystem;
using TriggerActionSystem.Events;
using UnityEngine;

public class ActionTriggerEvent : TriggerActionSystem.Action
{
	public override string displayName => "Trigger Event";
	public string eventName = "";
	public override void Execute()
	{
		GameEventManager.TriggerEvent(new TASGameEvent(eventName));
	}
}