using System.Collections.Generic;
using StarForce.Sound;
using UnityEngine;

namespace TriggerActionSystem.Sound
{
	public class TriggerMusicEvent : Action
	{
		public List<string> eventNames = new List<string>();

		[System.Serializable]
		public struct Switch
		{
			public string name;
			public string value;
		}

		public List<Switch> switches = new List<Switch>();

		public override bool isImmediate { get { return true; } }
		public override string displayName { get { return "Trigger Sound Event: " + eventNames.Count; } }
		public override void Execute()
		{

			foreach (var eventName in eventNames)
			{
				if (debug) Debug.Log("Posting event " + eventName);
				AkSoundEngine.PostEvent(eventName, SoundManager.musicObject);
			}

			foreach (var x in switches)
			{
				if (debug) Debug.Log("Setting switch " + x.name + " to " + x.value);
				AkSoundEngine.SetSwitch(
					x.name,
					x.value, SoundManager.musicObject);
			}

		}
	}
}