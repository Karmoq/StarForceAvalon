using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.ECS;
using KAR.ECS.Physics;
using KAR.ECS.Rendering;
using KAR.Utility;
using StarForce.Ships;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
#if UNITY_EDITOR
using StarForce.Encounters.Editor;
using UnityEditor;
#endif
namespace StarForce.Encounters
{
	public class EncounterGroup : ScriptableObject
	{
		[System.Serializable]
		public struct EncounterMember
		{
			public EnemyPrefab prefab;
			public float pause;
			public EncounterPath path;
			public bool pullable;
			public UpgradeType upgradeType;
#if UNITY_EDITOR
			[HideInInspector] [System.NonSerialized] public bool foldout;
#endif
		}
		public Encounter encounter;
		public List<EncounterMember> members = new List<EncounterMember>();

		public IEnumerator Spawn(List<Entity> entities = null)
		{
			List<EncounterMember> _entities = new List<EncounterMember>(members);
			foreach (EncounterMember member in _entities)
			{
				Entity entity = SpawnMember(member);
				if (entities != null) entities.Add(entity);
				yield return new WaitForSeconds(member.pause);
			}
		}

		private Entity SpawnMember(EncounterMember member)
		{
			EntityManager manager = World.Active.EntityManager;

			Entity entity = PrefabManager.Instantiate(member.prefab);

			#region Position
			var translation = new Translation() { Value = member.path.pathPositions[0].position };
			EntityUtility.SetOrAddComponentData(entity, translation);
			#endregion

			#region Rotation
			if (member.path.setRotation)
			{
				var rotation = new Rotation() { Value = Quaternion.Euler(0, 0, member.path.pathPositions[0].rotationAngle) };
				EntityUtility.SetOrAddComponentData(entity, rotation);
			}
			#endregion

			#region Speed
			if (member.path.setSpeed)
			{
				var velocity = new VelocityData() { Value = member.path.pathPositions[0].speed };
				EntityUtility.SetOrAddComponentData(entity, velocity);
			}
			#endregion

			// Check if the path has only one position
			if (member.path.pathPositions.Count == 1)
			{
				// if the path only has one position, we should not add a followEncounterPath
			}
			else
			{
				EntityUtility.SetOrAddComponentData(entity, new VelocityData() { Value = Vector3.zero });

				float speed = member.path.pathPositions[0].speed;
				#region FollowPathData
				var followEncounterPathData = new FollowEncounterPathData()
				{
					pointIndex = 0,
					rejoinIndex = member.path.GetRejoinIndex(),
					deleteOnEnd = member.path.endMode == EncounterPath.EndMode.Destroy,
					setRotation = member.path.setRotation,
					setSpeed = member.path.setSpeed,
					currentSpeed = (speed != 0 ? speed : 100)
				};
				manager.AddComponentData<FollowEncounterPathData>(entity, followEncounterPathData);

				var buffer = manager.AddBuffer<EncounterPath.PathPosition>(entity);
				member.path.InsertPositionsToBuffer(buffer);
				#endregion
			}

			#region Upgrade
			if (member.pullable)
			{
				PullableData pullableData = EntityUtility.GetOrAddComponentData<PullableData>(entity);
				pullableData.type = member.upgradeType;
				pullableData.absorbTime = 1;
				pullableData.absorbTimer = 1;

				EntityUtility.SetOrAddComponentData(entity, pullableData);

				#region Sprite tint
				SpriteTinterData tinter = new SpriteTinterData();
				switch (member.upgradeType)
				{
					case UpgradeType.None:
						tinter.multiplyColor = (Vector4)Color.white;
						break;
					case UpgradeType.Drone:
						tinter.multiplyColor = (Vector4)Color.red;
						break;
					case UpgradeType.Health:
						tinter.multiplyColor = (Vector4)Color.green;
						break;
					case UpgradeType.Weapon:
						tinter.multiplyColor = (Vector4)Color.yellow;
						break;
				}

				EntityUtility.SetOrAddComponentData(entity, tinter);
				#endregion
			}
			else
			{
				EntityUtility.RemoveSafeComponentData<PullableData>(entity); // Remove it in case there is already a component on the entity
			}
			#endregion
#if UNITY_EDITOR
			manager.SetName(entity, member.prefab.name);
#endif
			return entity;
		}

		#region Editor
#if UNITY_EDITOR
		private Vector2 groupScrollView = new Vector2();
		public void OnDrawGUI()
		{
			using (new EditorGUILayout.VerticalScope())
			{
				GUILayout.Label(name, GUILib.Style("EncounterEditor/GroupHeader"));

				using (var scrollView = new EditorGUILayout.ScrollViewScope(groupScrollView))
				{
					for (int i = 0; i < members.Count; ++i)
					{
						using (new EditorGUILayout.HorizontalScope(GUILib.Style("EncounterEditor/MemberBackground")))
						{
							members[i] = DrawMemberInGUI(members[i]);

							if (Event.current.control && GUILayout.Button("Delete", GUILib.Style("EncounterEditor/DeleteButtonSide")))
							{
								members.RemoveAt(i);
								break;
							}
						}
					}
					if (GUILayout.Button("Add Member", GUILib.Style("EncounterEditor/AddButtonDown")))
					{
						EncounterMember member = new EncounterMember();
						member.pause = 1;
						members.Add(member);
					}
					groupScrollView = scrollView.scrollPosition;
				}
				GUILayout.FlexibleSpace();
			}
		}

		private EncounterMember DrawMemberInGUI(EncounterMember member)
		{

			using (new EditorGUILayout.VerticalScope())
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					if (GUILayout.Button("", GUILib.Style("EncounterEditor/Foldout"))) member.foldout = !member.foldout;
					GUILayout.Label(member.prefab != null ? member.prefab.name : "No Enemy selected");
				}

				if (member.foldout)
				{
					member.prefab = EnemyPrefab.Popup("Prefab", member.prefab);
					member.pause = EditorGUILayout.FloatField("Pause after", member.pause);
					member.path = PathDropDown("Path", member, EncounterEditor.singleton.currentEncounter?.paths);
					member.pullable = EditorGUILayout.Toggle("Is Pullable", member.pullable);
					if (member.pullable)
					{
						member.upgradeType = (UpgradeType)EditorGUILayout.EnumPopup("Absorbing Upgrade Type", member.upgradeType);
					}
				}
			}
			return member;
		}

		private EncounterPath PathDropDown(string label, EncounterMember member, List<EncounterPath> paths)
		{
			string[] pathNames = paths.Select(entry => entry.name).ToArray();
			int selectedIndex = 0;
			if (member.path == null)
				selectedIndex = 0;
			else
				selectedIndex = paths.IndexOf(member.path);

			int index = EditorGUILayout.Popup(label, selectedIndex, pathNames);
			return paths[index];
		}
#endif
		#endregion
	}
}