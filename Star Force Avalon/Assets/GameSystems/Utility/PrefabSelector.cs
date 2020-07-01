#if UNITY_EDITOR
using System.Collections.Generic;
using KAR.ECS;
using KAR.Utility;
using UnityEditor;
using UnityEngine;

public class PrefabSelector : EditorWindow
{
	#region Singleton
	private static PrefabSelector _singleton;
	public static PrefabSelector singleton
	{
		get
		{
			if (_singleton == null) _singleton = GetWindow<PrefabSelector>();
			return _singleton;
		}
	}
	#endregion

	[MenuItem("Tools/PrefabSelector")]
	public static void Open()
	{
		singleton.Show();
	}

	public Dictionary<string, List<EntityPrefab>> prefabs = null;

	private Vector2 scrollPosition;
	private void OnGUI()
	{
		if (prefabs == null)
		{
			var allPrefabs = new List<EntityPrefab>((ScriptableObjectUtility.FindAll<EntityPrefab>()));
			prefabs = new Dictionary<string, List<EntityPrefab>>();

			foreach (var prefab in allPrefabs)
			{
				string groupName = prefab.GetType().Name;
				if (prefabs.ContainsKey(groupName))
				{
					prefabs[groupName].Add(prefab);
				}
				else
				{
					var list = new List<EntityPrefab>();
					list.Add(prefab);
					prefabs.Add(groupName, list);
				}
			}
		}

		using (new EditorGUILayout.HorizontalScope())
		{
			EditorGUILayout.LabelField("Prefab Selector");
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("Refresh"))
			{
				prefabs = null;
				return;
			}
		}


		GUILayout.Space(10);
		using (var scrollView = new EditorGUILayout.ScrollViewScope(scrollPosition))
		{
			foreach (var entry in prefabs)
			{
				using (new EditorGUILayout.VerticalScope())
				{
					EditorGUILayout.LabelField(entry.Key, GUILib.Style("PrefabSelector/TypeHeader"));

					using (new EditorGUILayout.HorizontalScope())
					{
						using (new EditorGUILayout.VerticalScope())
						{
							foreach (var prefab in entry.Value)
							{
								using (new EditorGUILayout.HorizontalScope())
								{
									if (prefab.gameObject == null) GUI.backgroundColor = Color.gray;
									if (GUILayout.Button(prefab.name))
									{
										if (prefab.gameObject != null)
										{
											AssetDatabase.OpenAsset(prefab.gameObject.GetInstanceID());
										}
										else
										{
											Selection.activeObject = prefab;
										}
									}
									if (GUILayout.Button("S", GUILayout.MaxWidth(30)))
									{
										Selection.activeObject = prefab;
									}
									GUI.backgroundColor = Color.white;
								}
							}
						}
					}
				}
			}
			scrollPosition = scrollView.scrollPosition;
		}
	}
}
#endif