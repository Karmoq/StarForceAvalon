using System.Collections;
using UnityEngine;

namespace TriggerActionSystem
{

	public class CoroutineHandler : MonoBehaviour
	{
		private static CoroutineHandler _singleton;
		public static CoroutineHandler singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<CoroutineHandler>();
				if (_singleton == null)
				{
					_singleton = new GameObject().AddComponent<CoroutineHandler>();
					_singleton.name = "Coroutine Handler";
				}
				return _singleton;
			}
		}

		public static Coroutine StartNew(IEnumerator coroutine)
		{
			return singleton.StartCoroutine(coroutine);
		}

		public static void Stop(Coroutine coroutine)
		{
			singleton.StopCoroutine(coroutine);
		}
	}
}