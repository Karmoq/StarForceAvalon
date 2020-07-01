using System.Collections;
using TriggerActionSystem;

namespace StarForce.Dialogue
{
	public class PlayDialogue : Action
	{
		public override string displayName => "Set Dialogue: " + ((dialogue != null) ? dialogue.name : "");

		public Dialogue dialogue;

		public override bool isImmediate { get { return false; } }

		public override IEnumerator ExecuteCoroutine()
		{
			yield return CoroutineHandler.StartNew(DialogueController.singleton.PlayDialogue(dialogue));
		}
	}
}