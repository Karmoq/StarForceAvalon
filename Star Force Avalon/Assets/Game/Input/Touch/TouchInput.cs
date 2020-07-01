using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouchInput : SerializedMonoBehaviour
{
	#region Singleton
	private static TouchInput _singleton;
	public static TouchInput singleton
	{
		get
		{
			if (_singleton == null) _singleton = FindObjectOfType<TouchInput>();
			return _singleton;
		}
	}
	#endregion


	public static bool touchContinue = false;

	private TouchInfo positionTouch;
	private TouchInfo shootTouch;
	private TouchInfo tractorTouch;

	public bool positionIsTouched => positionTouch != null;
	public Vector2 playerTargetPosition = new Vector2();
	public Vector2 playerOffset;

	public bool shooting = false;
	public bool tractorBeam = false;
	public bool switchWeapon = false;


	#region Unity Functions
	private void Awake()
	{
		Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = false;
		DontDestroyOnLoad(gameObject);
	}

	private void Start()
	{
		TouchControl.OnTouchEnter.AddListener(OnTouchEnter);
		TouchControl.OnTouchExit.AddListener(OnTouchExit);
		TouchControl.OnTouchStay.AddListener(OnTouchStay);
		TouchControl.OnTap.AddListener(OnTap);
	}

	private void Update()
	{
		UpdatePlayerPosition();
	}

	// used for resets of variables
	private void LateUpdate()
	{
		switchWeapon = false;
		touchContinue = false;
		shooting = false;
		tractorBeam = false;
	}
	#endregion

	#region UpdateData

	private Camera _camera;
	private Camera camera
	{
		get
		{
			if (_camera == null) _camera = FindObjectOfType<Camera>();
			return _camera;
		}
	}

	private void UpdatePlayerPosition()
	{

		if (positionTouch == null)
		{
			playerTargetPosition = new Vector2(float.NaN, float.NaN);
		}
		else
		{
			if (camera != null)
			{
				playerTargetPosition = camera.ScreenToWorldPoint(positionTouch.position);
				playerTargetPosition += playerOffset;
			}
		}
	}
	#endregion

	#region Touch State Changes

	private void OnTap(TouchInfo touchInfo)
	{

	}

	public void OnTouchEnter(TouchInfo touchInfo)
	{
		InputSystem.inputMode = InputMode.Touch;

		TouchButton touchButton = GetTouchButton(touchInfo);
		if (touchButton != null)
		{
			Debug.Log(touchButton.id);
			switch (touchButton.id)
			{
				case "Start Game":
					SceneController.singleton.StartGame();
					break;
				case "Quit":
					Application.Quit();
					break;
				case "Dialogue":
					touchContinue = true;
					break;
				case "Switch Weapon":
					switchWeapon = true;
					break;
				case "Restart Game":
					touchContinue = true;
					break;

			}
		}
	}

	private void OnTouchStay(TouchInfo touchInfo)
	{
		if (!TouchControl.IsPointerOverUIObject(touchInfo))
		{
			if (positionTouch == null && !touchInfo.isTap)
			{
				positionTouch = touchInfo;
			}
		}
		else
		{
			TouchButton button = GetTouchButton(touchInfo);
			if (button != null)
			{
				switch (button.id)
				{
					case "Shoot":
						shooting = true;
						shootTouch = touchInfo;
						break;
					case "Tractorbeam":
						tractorBeam = true;
						tractorTouch = touchInfo;
						break;
				}
			}
		}
	}

	private void OnTouchExit(TouchInfo touchInfo)
	{
		if (touchInfo == positionTouch)
		{
			positionTouch = null;
		}

		TouchButton button = GetTouchButton(touchInfo);
		if (button != null)
		{
			switch (button.id)
			{
				case "Shoot":
					shooting = false;
					shootTouch = null;
					break;
				case "Tractorbeam":
					tractorBeam = false;
					tractorTouch = null;
					break;
			}
		}
	}

	#endregion

	public static TouchButton GetTouchButton(TouchInfo touchInfo)
	{
		PointerEventData touchEvent = new PointerEventData(EventSystem.current);
		touchEvent.position = touchInfo.position;
		List<RaycastResult> results = new List<RaycastResult>();
		EventSystem.current.RaycastAll(touchEvent, results);

		TouchButton button;
		foreach (var result in results)
		{
			button = result.gameObject.GetComponent<TouchButton>();
			if (button != null) return button;
		}
		return null;
	}
}