using System.Collections;
using System.Collections.Generic;
using TriggerActionSystem;
using UnityEngine;



namespace StarForce.Level.TAS
{
	public class SetLevelSpeed : Action
	{
		public float speed = 0;
		public bool waitForLevelSpeed = false;

		public override bool isImmediate { get { return waitForLevelSpeed; } }

		public override string displayName { get { return "Set Level Speed to " + speed; } }
		public override void Execute()
		{
			ParallaxController.singleton.speed = speed;
		}

		public override IEnumerator ExecuteCoroutine()
		{
			Execute();


			while (ParallaxController.singleton.speed < speed)
			{
				yield return null;
			}
		}
	}
}