using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ScreenshakeController : MonoBehaviour
{
	#region Singleton
	private static ScreenshakeController _singleton;
	public static ScreenshakeController singleton
	{
		get
		{
			if (_singleton == null) _singleton = FindObjectOfType<ScreenshakeController>();
			return _singleton;
		}
	}
	#endregion


	public float currentStrength = 0;
	public float currentTimer = 0;
	public List<Shake> currentShakes = new List<Shake>();

	public void Update()
	{
		for (int i = 0; i < currentShakes.Count; i++)
		{
			if (currentShakes[i].duration < 0)
			{
				currentShakes.Remove(currentShakes[i]);
				break;
			}
			currentShakes[i].duration -= Time.deltaTime;
			currentTimer = Mathf.Max(currentTimer, currentShakes[i].duration);

			currentStrength = Mathf.Max(currentStrength, currentShakes[i].strength);
		}


		float offsetX = 0;
		float offsetY = 0;
		if (currentTimer > 0)
		{
			currentTimer -= Time.deltaTime;

			currentStrength = Mathf.Min(currentStrength, currentTimer * 2);

			offsetX = Mathf.Sin(Time.time * 50) * currentStrength;
			offsetY = Mathf.Sin(Time.time * 70) * currentStrength;
		}

		Vector3 position = transform.position;
		position.x = offsetX;
		position.y = offsetY;
		transform.position = position;
	}




	public static void CreateShake(float strength, float duration)
	{
		singleton.currentShakes.Add(new Shake(duration, strength));
	}

	public static void StopShakes()
	{
		singleton.currentShakes.Clear();
		singleton.currentTimer = 0;
		singleton.currentStrength = 0;
	}


	public class Shake
	{
		public Shake(float dur, float str)
		{
			duration = dur;
			strength = str;
		}
		public float duration;
		public float strength;
	}
}
