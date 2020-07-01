using System.Collections;
using System.Collections.Generic;
using StarForce.Level;
using TriggerActionSystem;
using UnityEngine;

public class StopAtCamHook : Action
{

	public string identifier = "";
	public override string displayName => "Stop at camHook " + identifier;

	public override bool isImmediate { get { return false; } }

	public override IEnumerator ExecuteCoroutine()
	{
		yield return null;
	}

}
