using Sirenix.OdinInspector;
using UnityEngine;

namespace StarForce.Ships.Player
{
	[CreateAssetMenu(fileName = "New InputSetting", menuName = "Assets/InputSetting")]
	public class InputSetting : SerializedScriptableObject
	{
		public string horizontalAxisName;
		public string horizontalAxisNameAlt;
		public string verticalAxisName;
		public string verticalAxisNameAlt;

		public string shootButton;
		public string tractorButton;
		public string continueButton;
		public string switchWeaponAxis;
		public string switchFormationAxis;

		public KeyCode rightKey;
		public KeyCode leftKey;
		public KeyCode upKey;
		public KeyCode downKey;

		public KeyCode shootKey;
		public KeyCode nextWeaponKey;
		public KeyCode prevWeaponKey;
		public KeyCode tractorKey;
		public KeyCode nextFormationKey;
		public KeyCode prevFormationKey;
		public KeyCode continueKey;
	}
}