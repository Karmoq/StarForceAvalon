using UnityEngine;

public class TouchUI : MonoBehaviour
{
	#region Singleton
	private static TouchUI _singleton;
	public static TouchUI singleton
	{
		get
		{
			if (_singleton == null) _singleton = FindObjectOfType<TouchUI>();
			return _singleton;
		}
	}
	#endregion

	public GameObject gameObjects;

	private void Update()
	{
		gameObjects.SetActive(InputSystem.inputMode == InputMode.Touch);
	}
}
