#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;


namespace StarForce.Encounters.Editor
{
	[ExecuteInEditMode]
	public class EncounterEditorController : MonoBehaviour
	{
		#region Singleton
		private static EncounterEditorController _singleton;
		public static EncounterEditorController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<EncounterEditorController>();
				return _singleton;
			}
		}
		#endregion

		public static Encounter currentEncounter { get { return singleton?.encounter; } }
		public Encounter encounter;

		public bool spawnOnStart = false;
		private void Start()
		{
			if (Application.isPlaying)
			{
				if (spawnOnStart)
				{
					StartCoroutine(encounter.Spawn());
				}
			}
		}

		public void OnDrawGizmos()
		{
			if (encounter == null) return;
			foreach (EncounterPath path in encounter.paths)
			{
				path.OnDrawGizmos();
			}
		}

		private static string scenePath = "Assets/GameSystems/Encounters/Editing/EncounterEditor.unity";
		public static void EditEncounter(Encounter encounter)
		{
			if (!EditorSceneManager.GetSceneByPath(scenePath).isLoaded)
			{
				EditorSceneManager.OpenScene(scenePath);
			}

			if (singleton == null) return;
			singleton.LoadEncounter(encounter);
		}

		public void LoadEncounter(Encounter _encounter)
		{
			encounter = _encounter;
		}

		#region SceneGUI
		private void OnEnable()
		{
			SceneView.duringSceneGui += OnSceneGUI;
		}
		private void OnDisable()
		{
			SceneView.duringSceneGui -= OnSceneGUI;
		}

		public void OnSceneGUI(SceneView sceneView)
		{
			if (encounter == null) return;

			foreach (EncounterPath path in encounter.paths)
			{
				path.OnDrawHandles();
			}
		}
		#endregion

	}
}
#endif