using System.Collections;
using System.Collections.Generic;
using TriggerActionSystem;
using UnityEngine;



namespace StarForce.Level.TAS
{
	public class SetLevelAcceleration : Action
	{
		public float acceleration = 0;

		public override string displayName => "Set Level Acceleration to " + acceleration;

		public override void Execute()
		{
			ParallaxController.singleton.acceleration = acceleration;
		}
	}
}