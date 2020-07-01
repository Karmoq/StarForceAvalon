namespace TriggerActionSystem.Events
{
	[System.Serializable]
	public class TASGameEvent : GameEvent
	{
		public string name;

		public TASGameEvent(string _name)
		{
			name = _name;
		}
	}
}