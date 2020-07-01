using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class TouchControl : MonoBehaviour
{

	public static TouchControl singleton;

	[SerializeField] private List<TouchInfo> touchInfos = new List<TouchInfo>();

	public class TouchEvent : UnityEngine.Events.UnityEvent<TouchInfo> { }

	public static TouchEvent OnTouchEnter = new TouchEvent();
	public static TouchEvent OnTouchExit = new TouchEvent();
	public static TouchEvent OnTouchStay = new TouchEvent();
	public static TouchEvent OnTap = new TouchEvent();

	public class MultiTouchEvent : UnityEngine.Events.UnityEvent<List<TouchInfo>> { }
	public static MultiTouchEvent OnMultiTouchEnter = new MultiTouchEvent();
	public static MultiTouchEvent OnMultiTouchStay = new MultiTouchEvent();

	[System.NonSerialized] public int touchCount;

	public void Awake()
	{
		singleton = this;
		touchCount = 0;
	}

	public void Update()
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase == TouchPhase.Began)
			{
				TouchInfo newTouchInfo = new TouchInfo(touch);
				touchInfos.Add(newTouchInfo);
				touchCount = touchInfos.Count;
				OnTouchEnter.Invoke(newTouchInfo);
				if (touchCount > 1) OnMultiTouchEnter.Invoke(touchInfos);
			}
			else
			{
				TouchInfo touchInfo = GetTouchInfoFromTouch(touch);
				touchInfo.position = touch.position;
				if (touchInfo.touchTime > 0.5f) touchInfo.isTap = false;
				if (touch.phase == TouchPhase.Moved)
				{
					touchInfo.hasMoved = true;
					touchInfo.isTap = false;
					touchInfo.touchTime += Time.deltaTime;
					touchInfo.deltaPos = touch.deltaPosition;
					OnTouchStay.Invoke(touchInfo);
					if (touchCount > 1) OnMultiTouchStay.Invoke(touchInfos);
				}
				else if (touch.phase == TouchPhase.Stationary)
				{
					touchInfo.touchTime += Time.deltaTime;
					OnTouchStay.Invoke(touchInfo);
					if (touchCount > 1) OnMultiTouchStay.Invoke(touchInfos);
				}
				else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
				{
					touchInfos.Remove(touchInfo);
					touchCount = touchInfos.Count;
					if (touchInfo.isTap) OnTap.Invoke(touchInfo);
					else OnTouchExit.Invoke(touchInfo);
				}
			}
		}

	}

	private TouchInfo GetTouchInfoFromTouch(Touch touch)
	{
		foreach (TouchInfo touchinfo in touchInfos)
		{
			if (touchinfo.GetTouch().fingerId == touch.fingerId) return touchinfo;
		}
		return null;
	}

	public int GetTouchCount() { return touchInfos.Count; }

	public static bool IsPointerOverUIObject(TouchInfo t_touchInfo)
	{
		PointerEventData touchEvent = new PointerEventData(EventSystem.current);
		touchEvent.position = t_touchInfo.position;
		List<RaycastResult> results = new List<RaycastResult>();
		EventSystem.current.RaycastAll(touchEvent, results);
		return results.Count > 0;
	}


	public static TouchInfo GetTouchInfoForFinger(int fingerID)
	{
		foreach (var touchInfo in singleton.touchInfos)
		{
			if (touchInfo.GetTouch().fingerId == fingerID) return touchInfo;
		}
		return null;
	}
}

[System.Serializable]
public class TouchInfo
{
	private Touch touch;
	public int index;
	public List<TouchPhase> touchPhases = new List<TouchPhase>();
	public bool hasMoved;
	public bool isTap;
	public float touchTime = 0;
	public Vector2 deltaPos;
	public Vector2 position;

	public TouchInfo(Touch _touch)
	{
		touch = _touch;
		index = touch.fingerId;
		hasMoved = false;
		isTap = true;
		deltaPos = Vector2.zero;
		position = touch.position;
	}

	public void AddTouchPhase(TouchPhase touchPhase)
	{
		touchPhases.Add(touchPhase);
	}

	public Touch GetTouch() { return touch; }
}