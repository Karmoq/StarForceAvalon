
#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class SceneSelector : EditorWindow
{
	#region Singleton
	private static SceneSelector _singleton;
	public static SceneSelector singleton
	{
		get
		{
			if (_singleton == null) _singleton = GetWindow<SceneSelector>();
			return _singleton;
		}
	}
	#endregion

	[MenuItem("Tools/Scene Selector")]
	public static void Open()
	{
		singleton.Show();
	}

	public static List<SceneEntry> scenes = null;
	public struct SceneEntry
	{
		public SceneAsset scene;
		public string path;
	}
	private void OnGUI()
	{
		if (scenes == null)
		{
			scenes = new List<SceneEntry>();
			foreach (var guid in AssetDatabase.FindAssets("t:Scene"))
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				scenes.Add(new SceneEntry()
				{
					scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(path),
					path = path
				});
			}
		}
		using (new EditorGUILayout.HorizontalScope())
		{
			EditorGUILayout.LabelField("Scene Selector");
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("Refresh"))
			{
				scenes = null;
				return;
			}
		}
		GUILayout.Space(10);
		foreach (var entry in scenes)
		{
			if (GUILayout.Button(entry.scene.name))
			{
				var openMode = !Event.current.control ? OpenSceneMode.Single : OpenSceneMode.Additive;
				EditorSceneManager.OpenScene(entry.path, openMode);
			}
		}
	}
}
#endif