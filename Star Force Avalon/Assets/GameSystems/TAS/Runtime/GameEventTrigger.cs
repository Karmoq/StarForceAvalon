using System.Collections;
using Sirenix.OdinInspector;
using TriggerActionSystem.Events;
using UnityEngine;

namespace TriggerActionSystem
{
	public class GameEventTrigger : MonoBehaviour
	{

		public string eventName;
		public bool debug = false;
		public float waitTime = 0;
		public bool TriggerOnStart = false;
		public bool TriggerOnAwake = false;

		public bool TriggerOnDisable = false;

		private void Awake()
		{
			if (TriggerOnAwake) Trigger();
		}

		private void Start()
		{
			if (TriggerOnStart)
			{
				Trigger();
			}
		}

		private IEnumerator SpawnAfter(float seconds)
		{
			yield return new WaitForSeconds(seconds);
			if (debug) Debug.Log("Triggering Event " + eventName);
			GameEventManager.TriggerEvent(new TASGameEvent(eventName));
		}

		private void OnDisable()
		{
			if (TriggerOnDisable) Trigger();
		}

		[Button]
		public void Trigger()
		{
			StartCoroutine(SpawnAfter(waitTime));
		}
	}
}