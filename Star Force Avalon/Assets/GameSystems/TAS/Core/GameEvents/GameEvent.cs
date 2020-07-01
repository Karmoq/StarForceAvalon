using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TriggerActionSystem.Events
{
	public class GameEvent
	{

	}

	public interface IGameEventListener { }

	public interface IGameEventListener<T> : IGameEventListener where T : GameEvent
	{
		void OnGameEvent(T gameEvent);
	}

	public class GameFlowEvent : GameEvent
	{
		public GameFlow type;
	}

	public enum GameFlow
	{
		Start,
		Die,
		Restart,
		Credits
	}
}