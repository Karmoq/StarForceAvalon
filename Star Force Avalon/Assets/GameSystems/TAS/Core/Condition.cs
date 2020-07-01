using KAR.Utility;
using UnityEngine;


namespace TriggerActionSystem
{
	[System.Serializable]
	public class Condition
	{
		public virtual bool GetResult() { return true; }

		public void DrawInGUI()
		{
			GUI.backgroundColor = GetResult() ? Color.green : Color.red;
			GUILayout.Label(GetType().ToString(), GUILib.Style("Condition/Header"));
			GUI.backgroundColor = Color.white;
		}
	}
}