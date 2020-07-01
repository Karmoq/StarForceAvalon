using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;
using Unity.Entities;
#if UNITY_EDITOR
using StarForce.Encounters.Editor;
using UnityEditor;
#endif
namespace StarForce.Encounters
{
	public class Encounter : ScriptableObject
	{
		public static bool debug = false;
		public List<EncounterPath> paths = new List<EncounterPath>();
		public List<EncounterGroup> groups = new List<EncounterGroup>();

		public void OnEnable()
		{
			//Cleanup
			paths.RemoveAll(item => item == null);
			groups.RemoveAll(item => item == null);
		}

		public IEnumerator Spawn(List<Entity> entities = null)
		{
			foreach (EncounterGroup group in groups)
			{
				if (debug) Debug.Log("Spawning Group " + group.name);
				yield return group.Spawn(entities);
			}
		}

		#region Editor
#if UNITY_EDITOR
		public void OnDrawGUI()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUI.BeginChangeCheck();
				DrawPathsInGUI();
				GUILayout.Space(100);
				DrawGroupsInGUI();
				if (EditorGUI.EndChangeCheck())
				{
					EditorUtility.SetDirty(this);
				}
			}
		}

		#region Paths
		private void DrawPathsInGUI()
		{
			using (new EditorGUILayout.VerticalScope(GUILib.Style("EncounterEditor/PathMenu")))
			{
				paths.RemoveAll(item => item == null);
				DrawPathListInGUI();
				using (new EditorGUILayout.VerticalScope())
				{
					if (EncounterEditor.singleton.currentEncounterPath != null)
					{
						EncounterEditor.singleton.currentEncounterPath.OnDrawGUI();
					}
				}
				GUILayout.FlexibleSpace();
			}
		}
		private Vector2 pathListScrollPosition;
		private void DrawPathListInGUI()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				using (var scrollView = new EditorGUILayout.ScrollViewScope(pathListScrollPosition))
				{
					using (new EditorGUILayout.HorizontalScope())
					{
						foreach (EncounterPath path in paths)
						{
							using (new EditorGUILayout.VerticalScope(GUILib.Style("EncounterEditor/PathSelector")))
							{
								GUI.backgroundColor = EncounterEditor.singleton.currentEncounterPath == path ? Color.green : Color.white;
								if (GUILayout.Button(path.name, GUILib.Style("EncounterEditor/PathName")))
								{
									EncounterEditor.singleton.currentEncounterPath = path;
									Selection.activeObject = path;
								}
								GUI.backgroundColor = Color.white;

								if (Event.current.control)
								{
									if (GUILayout.Button("Delete", GUILib.Style("EncounterEditor/DeleteButtonDown")))
									{
										paths.Remove(path);
										ScriptableObjectUtility.DeleteSubAsset(path);
										break;
									}
								}
							}
						}
					}
					pathListScrollPosition = scrollView.scrollPosition;
				}
				GUI.backgroundColor = Color.white;
				GUILayout.FlexibleSpace();
				if (GUILayout.Button("Add Path", GUILib.Style("EncounterEditor/PathSelector")))
				{
					EncounterPath newPath = CreateInstance<EncounterPath>();
					newPath.name = "Path " + (paths.Count + 1);
					paths.Add(newPath);
					EditorUtility.SetDirty(this);
					AssetDatabase.AddObjectToAsset(newPath, this);
					AssetDatabase.SaveAssets();
				}
			}
		}
		#endregion

		#region Groups
		private void DrawGroupsInGUI()
		{
			using (new EditorGUILayout.VerticalScope(GUILib.Style("EncounterEditor/GroupMenu")))
			{
				groups.RemoveAll(group => group == null);
				DrawGroupListInGUI();
				using (new EditorGUILayout.VerticalScope())
				{
					if (EncounterEditor.singleton.currentEncounterGroup != null)
					{
						EncounterEditor.singleton.currentEncounterGroup.OnDrawGUI();
					}
				}
				GUILayout.FlexibleSpace();
			}
		}

		private Vector2 groupListScrollPosition;
		private void DrawGroupListInGUI()
		{
			// List and add button
			using (new EditorGUILayout.HorizontalScope())
			{
				using (var scrollView = new EditorGUILayout.ScrollViewScope(groupListScrollPosition))
				{
					// List
					using (new EditorGUILayout.HorizontalScope())
					{
						foreach (EncounterGroup group in groups)
						{
							using (new EditorGUILayout.VerticalScope(GUILib.Style("EncounterEditor/GroupSelector")))
							{
								GUI.backgroundColor = EncounterEditor.singleton.currentEncounterGroup == group ? Color.green : Color.white;
								if (GUILayout.Button(group.name, GUILib.Style("EncounterEditor/GroupName")))
								{
									EncounterEditor.singleton.currentEncounterGroup = group;
									Selection.activeObject = group;
								}
								GUI.backgroundColor = Color.white;

								if (Event.current.control)
								{
									if (GUILayout.Button("Delete", GUILib.Style("EncounterEditor/DeleteButtonDown")))
									{
										groups.Remove(group);
										ScriptableObjectUtility.DeleteSubAsset(group);

										break;
									}
								}
							}
						}
					}
					groupListScrollPosition = scrollView.scrollPosition;
				}
				GUILayout.FlexibleSpace();

				if (GUILayout.Button("Add Group", GUILib.Style("EncounterEditor/GroupSelector")))
				{
					EncounterGroup newGroup = CreateInstance<EncounterGroup>();
					newGroup.name = "Group " + (groups.Count + 1);
					newGroup.encounter = this;
					groups.Add(newGroup);
					EditorUtility.SetDirty(this);
					AssetDatabase.AddObjectToAsset(newGroup, this);
					AssetDatabase.SaveAssets();
				}
			}
		}
		#endregion
#endif
		#endregion
	}
}