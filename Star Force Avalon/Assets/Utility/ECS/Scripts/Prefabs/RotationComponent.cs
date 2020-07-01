using Unity.Entities;
using Unity.Transforms;
using UnityEditor;
using UnityEngine;

public class RotationComponent : ComponentDataProxy<Rotation> { }

#if UNITY_EDITOR
[CustomEditor(typeof(RotationComponent))]
public class RotationComponentInspector : Editor
{
	RotationComponent instance;
	public override void OnInspectorGUI()
	{
		instance = target as RotationComponent;
		if (instance == null) return;

		Rotation rotation = instance.Value;

		EditorGUI.BeginChangeCheck();
		Vector3 eulerRotation = ((Quaternion)instance.Value.Value).eulerAngles;
		eulerRotation = EditorGUILayout.Vector3Field("Rotation", eulerRotation);

		if (EditorGUI.EndChangeCheck())
		{
			rotation.Value = Quaternion.Euler(eulerRotation);
			instance.Value = rotation;
		}

		base.OnInspectorGUI();
	}
}
#endif