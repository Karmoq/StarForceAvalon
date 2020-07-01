using System.Collections;
using UnityEngine;
#if UNITY_EDITOR
#endif

namespace TriggerActionSystem
{
	[CreateAssetMenu(menuName = "TASystem/Actions/WaitForSeconds")]
	public class ActionWaitForSeconds : Action
	{
		public float seconds = 1;

		public override void Execute() { }

		public override bool isImmediate { get { return false; } }

		public override IEnumerator ExecuteCoroutine()
		{
			yield return new WaitForSeconds(seconds);
			if (debug) Debug.Log("Finished Action");
		}

		public override string displayName { get { return "Wait for " + seconds + " seconds"; } }

#if UNITY_EDITOR
		public override void DrawInTAS()
		{
			base.DrawInTAS();
		}
#endif
	}
}