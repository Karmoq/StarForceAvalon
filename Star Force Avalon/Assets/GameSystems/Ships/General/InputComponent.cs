using System.Collections.Generic;
using System.Linq;
using KAR.Systems;
using Unity.Entities;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Ships.Player
{

	[System.Serializable]
	public struct InputData : IComponentData
	{
		public int inputIndex;
		public float verticalAxis;
		public float horizontalAxis;

		public bool shootButton;
		public bool tractorButton;
		public int switchWeaponAxis;
		public bool switchedWeapon;
		public int switchFormationAxis;
		public bool switchedFormation;
	}

	public class InputComponent : ComponentDataProxy<InputData>
		{

		}

#if UNITY_EDITOR
	[CustomEditor(typeof(InputComponent))]
	public class InputComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			InputComponent instance = target as InputComponent;
			if (instance == null) return;

			InputData data = instance.Value;

			Dictionary<int, InputSetting> settings = Config.GetIndexSettings<InputSetting>();
			if (settings == null) Config.AddSettingsType<InputSetting>(false, true);
			if (settings.Count == 0)
			{
				Debug.Log("No setting found. Please create an InputSetting and add it to the config asset");
			}
			else
			{
				EditorGUI.BeginChangeCheck();

				string[] names = settings.Select(x => x.Value.name).ToArray();
				int[] indices = settings.Select(x => x.Key).ToArray();

				data.inputIndex = EditorGUILayout.IntPopup("Input Setting", data.inputIndex, names, indices);

				if (EditorGUI.EndChangeCheck())
				{
					instance.Value = data;
					EditorUtility.SetDirty(instance);
					Undo.RegisterCompleteObjectUndo(instance, "Data change");
				}
			}
		}
	}
#endif
}