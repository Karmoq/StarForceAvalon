using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

namespace StarForce.Encounters.Editor
{
	public class EncounterEditor : EditorWindow
	{
		#region Singleton
		private static EncounterEditor _singleton;
		public static EncounterEditor singleton
		{
			get
			{
				if (_singleton == null) _singleton = GetWindow<EncounterEditor>();
				return _singleton;
			}
		}
		#endregion

		#region Assets
		private static List<Encounter> _encounters = null;
		public static List<Encounter> encounters
		{
			get
			{

				if (_encounters == null)
				{
					_encounters = ScriptableObjectUtility.FindAll<Encounter>();
				}
				_encounters.RemoveAll(x => x == null);
				return _encounters;
			}
		}
		public Encounter currentEncounter;

		public EncounterPath currentEncounterPath;
		public EncounterGroup currentEncounterGroup;
		#endregion

		[MenuItem("Editors/Encounter Editor")]
		public static void Open()
		{
			singleton.Show();
			singleton.name = "Encounter Editor";
		}

		public void OnGUI()
		{
			if (currentEncounter == null)
			{
				GUILayout.Label("Please Select an encounter to edit");
				if (Selection.activeObject is Encounter)
				{
					currentEncounter = Selection.activeObject as Encounter;
				}
				currentEncounter = EditorGUILayout.ObjectField(currentEncounter, typeof(Encounter), false) as Encounter;
			}
			using (new EditorGUILayout.HorizontalScope())
			{
				using (new EditorGUILayout.VerticalScope())
				{
					DrawEncounterList();
					GUILayout.FlexibleSpace();
					AddEncounterButton();
					if (GUILayout.Button("Refresh"))
					{
						_singleton = null;
						currentEncounter = null;
						currentEncounterGroup = null;
						currentEncounterPath = null;
					}
				}
				DrawCurrentEncounter();
				Repaint();
			}
		}

		private Vector2 encounterListScrollPosition;
		public void DrawEncounterList()
		{
			using (var scrollView = new EditorGUILayout.ScrollViewScope(encounterListScrollPosition))
			{
				using (new EditorGUILayout.VerticalScope())
				{
					foreach (Encounter encounter in encounters)
					{
						using (new EditorGUILayout.HorizontalScope(GUILib.Style("EncounterEditor/Selector")))
						{
							GUI.backgroundColor = encounter == currentEncounter ? Color.green : Color.white;
							if (GUILayout.Button(encounter.name, GUILib.Style("EncounterEditor/Name")))
							{
								if (currentEncounter != encounter)
								{
									currentEncounterGroup = null;
									currentEncounterPath = null;
								}

								currentEncounter = encounter;
								Selection.activeObject = currentEncounter;
								EncounterEditorController.EditEncounter(encounter);

							}
							GUI.backgroundColor = Color.white;
							DrawEncounterDeleteButton(encounter);
						}
						GUI.backgroundColor = Color.white;
					}
				}
				encounterListScrollPosition = scrollView.scrollPosition;
			}
		}

		private void DrawEncounterDeleteButton(Encounter encounter)
		{
			if (Event.current.control && GUI.GetNameOfFocusedControl() != "TextField")
			{
				if (GUILayout.Button("Delete", GUILib.Style("EncounterEditor/DeleteButtonSide")))
				{
					ScriptableObjectUtility.DeleteAsset(encounter);
					_singleton = null;
				}
			}
		}

		public void DrawCurrentEncounter()
		{
			if (currentEncounter == null) return;
			using (new EditorGUILayout.HorizontalScope())
			{
				currentEncounter.OnDrawGUI();
			}
		}

		#region Buttons
		private bool AddEncounterButton()
		{
			if (GUILayout.Button("New Encounter"))
			{
				ScriptableObjectUtility.Create<Encounter>();
				_encounters = null;
				return true;
			}
			return false;
		}
		#endregion

	}
}
#endif