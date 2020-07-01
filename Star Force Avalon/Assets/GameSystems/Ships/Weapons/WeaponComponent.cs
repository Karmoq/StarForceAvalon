using System.Collections.Generic;
using Unity.Entities;
using KAR.Systems;
using System.Linq;
using Unity.Mathematics;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Weapons
{
	[System.Serializable]
	public struct WeaponData : IComponentData
	{
		public bool disabled;
		public int weaponIndex;
		public int weaponLevel;
		public bool shooting;
		public float timer;
		public float3 position;
	}

	public class WeaponComponent : ComponentDataProxy<WeaponData> { }

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(WeaponComponent))]
	public class WeaponComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			WeaponComponent instance = target as WeaponComponent;
			if (instance == null) return;
			WeaponData data = instance.Value;

			Dictionary<int, Weapon> weapons = Config.GetIndexSettings<Weapon>();
			if (weapons == null) Config.AddSettingsType<Weapon>(false, true);
			if (weapons.Count == 0)
			{
				EditorGUILayout.LabelField("No weapons found. Please add weapons in the config asset");
			}
			else
			{
				string[] names = weapons.Select(x => x.Value.name).ToArray();
				int[] indices = weapons.Select(x => x.Key).ToArray();

				EditorGUI.BeginChangeCheck();
				int index = EditorGUILayout.IntPopup(instance.Value.weaponIndex, names, indices);

				Weapon weapon = weapons[index];
				data.weaponIndex = index;

				data.weaponLevel = EditorGUILayout.IntSlider("Weapon Level", data.weaponLevel, 0, weapon.weaponConfigs.Count - 1);
			}

			data.shooting = EditorGUILayout.Toggle("Shooting", data.shooting);

			data.timer = EditorGUILayout.FloatField("Timer", data.timer);

			if (EditorGUI.EndChangeCheck())
			{
				instance.Value = data;
				EditorUtility.SetDirty(instance);
				Undo.RegisterCompleteObjectUndo(instance, "Data change");
			}
		}
	}
#endif
}