using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.Utility;
using StarForce.Ships;
using TriggerActionSystem;
using Unity.Entities;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Encounters.TAS
{
	public class SpawnEncounter : Action
	{
		public Encounter encounter;
		public override bool isImmediate { get { return false; } }
		public override string displayName { get { return "Spawn " + encounter?.name; } }
		public bool waitForDeath = false;
		public override IEnumerator ExecuteCoroutine()
		{
			List<Entity> entities = new List<Entity>();
			yield return encounter.Spawn(entities);

			if (waitForDeath)
			{
				while (entities.Count > 0)
				{
					for (int i = entities.Count - 1; i >= 0; i--)
					{
						if (!ValidateEntity(entities[i]))
						{
							entities.RemoveAt(i);
						}
					}
					yield return null;
				}
			}
		}

		private bool ValidateEntity(Entity entity)
		{
			return
			entity != Entity.Null
				&& World.Active.EntityManager.HasComponent<ShipData>(entity)
				&& World.Active.EntityManager.HasComponent<FactionData>(entity)
				&& World.Active.EntityManager.GetComponentData<FactionData>(entity).faction == Faction.Enemy;
		}

#if UNITY_EDITOR
		public static List<Encounter> encounters; // TODO: Make a static function for the encounter popup

		public void DrawInInspector()
		{
			if (encounters == null)
			{
				encounters = ScriptableObjectUtility.FindAll<Encounter>();
			}

			string[] names = encounters.Select(x => x.name).ToArray();
			var selected = encounters[EditorGUILayout.Popup("Encounter", encounters.IndexOf(encounter), names)];

			waitForDeath = EditorGUILayout.Toggle("Wait for death of all entities", waitForDeath);
			if (selected != encounter)
			{
				encounter = selected;
				EditorUtility.SetDirty(this);
				AssetDatabase.SaveAssets();
			}
		}
#endif

	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(SpawnEncounter))]
	public class SpawnerEncounterEditor : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as SpawnEncounter;

			instance.DrawInInspector();
		}

		public void OnSceneGUI()
		{ }
	}
#endif
}