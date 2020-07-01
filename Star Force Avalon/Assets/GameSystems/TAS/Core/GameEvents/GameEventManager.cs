using System;
using System.Collections.Generic;
using UnityEngine;

namespace TriggerActionSystem.Events
{
	public static class GameEventManager
	{
		private static Dictionary<Type, List<IGameEventListener>> listeners = new Dictionary<Type, List<IGameEventListener>>();

		public static void TriggerEvent<T>(T gameEvent) where T : GameEvent
		{
			foreach (var entry in listeners)
			{
				if (gameEvent.GetType() == entry.Key)
				{
					foreach (IGameEventListener listener in entry.Value)
					{
						(listener as IGameEventListener<T>)?.OnGameEvent(gameEvent);
					}
				}
			}
		}

		/// <summary> Register a listener to the list. If there is no entry with the type, create a new one </summary>
		public static void RegisterListener<T>(IGameEventListener<T> listener) where T : GameEvent
		{
			Type type = typeof(T);
			foreach (var entry in listeners)
			{
				if (entry.Key == type)
				{
					entry.Value.Add(listener);
					return;
				}
			}

			// Create a new entry
			List<IGameEventListener> newList = new List<IGameEventListener>();
			newList.Add(listener);
			listeners.Add(type, newList);
		}
		/// <summary> Remove a listener from the list. </summary>
		public static void UnregisterListener<T>(IGameEventListener<T> listener) where T : GameEvent
		{
			Type type = typeof(T);
			foreach (var entry in listeners)
			{
				if (entry.Key == type)
				{
					if (entry.Value.Contains(listener))
					{
						entry.Value.Remove(listener);
					}
					else
					{
						Debug.LogWarning("Listener " + listener + " not found in the event listener list");
					}
				}
			}
		}
	}
}