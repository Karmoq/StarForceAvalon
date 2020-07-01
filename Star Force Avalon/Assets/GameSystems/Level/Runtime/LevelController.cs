using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace StarForce.Level
{
	public class LevelController : MonoBehaviour
	{
		#region Singleton
		private static LevelController _singleton;
		public static LevelController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<LevelController>();
				if (_singleton == null) _singleton = new GameObject().AddComponent<LevelController>();
				return _singleton;
			}
		}
		#endregion

		public LevelData currentLevelData;
		private void Start()
		{
			DontDestroyOnLoad(gameObject);
		}
	}
}