using System.Collections.Generic;
using KAR.Utility;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
#if UNITY_EDITOR
using StarForce.Encounters.Editor;
using UnityEditor;
#endif
namespace StarForce.Encounters
{
	public class EncounterPath : ScriptableObject
	{
		public List<PathPosition> pathPositions = new List<PathPosition>();

		[System.Serializable]
		public struct PathPosition : IBufferElementData
		{
			public float3 position;
			public float waitTime;
			public bool shoot;
			public float rotationAngle;
			public float speed;
		}

		#region EndMode
		/// <summary> What happens to the entity if it reaches the end of the path </summary>
		public enum EndMode { Stop, Rejoin, Destroy }
		public EndMode endMode;
		/// <summary> The index of the point at which the entity rejoins the path </summary>
		[SerializeField] private int rejoinIndex = 0;
		#endregion

		public bool setRotation = false;
		public bool setSpeed = false;

		public int GetRejoinIndex()
		{
			return endMode == EndMode.Stop ? -1 : rejoinIndex;
		}

		public void InsertPositionsToBuffer(DynamicBuffer<PathPosition> buffer)
		{
			NativeArray<PathPosition> pathArray = new NativeArray<PathPosition>(pathPositions.ToArray(), Allocator.TempJob);
			buffer.AddRange(pathArray);
			pathArray.Dispose();
		}

		#region Editor
#if UNITY_EDITOR
		#region Gizmos
		public void OnDrawGizmos()
		{
			if (EncounterEditor.singleton.currentEncounterPath == this)
			{
				Gizmos.color = Color.yellow;
				foreach (var pathPosition in pathPositions)
				{
					Gizmos.DrawSphere(pathPosition.position, 5);
				}
				Gizmos.color = Color.gray;

				for (int i = 0; i < pathPositions.Count - 1; ++i)
				{
					Gizmos.DrawLine(pathPositions[i].position, pathPositions[i + 1].position);
				}

				if (endMode == EndMode.Rejoin)
				{
					Gizmos.DrawLine(pathPositions[pathPositions.Count - 1].position, pathPositions[rejoinIndex].position);
				}
				Gizmos.color = Color.white;
			}
		}
		#endregion

		#region Handles
		// TODO: Maybe add a GUI indicator with the name of the path for easier identification in scene view
		public void OnDrawHandles()
		{
			if (EncounterEditor.singleton.currentEncounterPath == this)
			{
				for (int i = 0; i < pathPositions.Count; ++i)
				{
					var pos = Handles.PositionHandle(pathPositions[i].position, Quaternion.identity);
					pos = new Vector3Int((int) pos.x, (int) pos.y, (int) pos.z);
					if (pos != (Vector3) pathPositions[i].position)
					{
						EditorUtility.SetDirty(this);
						EncounterEditor.singleton.Repaint();
						PathPosition pathPosition = pathPositions[i];
						pathPosition.position = pos;
						pathPositions[i] = pathPosition;
					}
				}
			}
		}
		#endregion

		private Vector2 pointScrollPosition = Vector2.zero;
		public void OnDrawGUI()
		{
			using(var changeScope = new EditorGUI.ChangeCheckScope())
			{
				DrawInGUI();
				if (changeScope.changed)
				{
					EditorUtility.SetDirty(this);
				}
			}
		}
		public void DrawInGUI()
		{
			using(new EditorGUILayout.VerticalScope())
			{
				GUILayout.Label(name, GUILib.Style("EncounterEditor/PathHeader"));

				using(var scope = new EditorGUILayout.ScrollViewScope(pointScrollPosition))
				{
					for (int i = 0; i < pathPositions.Count; ++i)
					{
						using(new EditorGUILayout.HorizontalScope())
						{
							PathPosition pathPosition = pathPositions[i];
							#region Path Position
							GUILayout.Label("Position\n " + pathPosition.position.x + " - " + pathPosition.position.y, GUILib.Style("EncounterEditor/PathPosition"));
							#endregion

							#region Rotation
							if (setRotation)
							{
								using(new EditorGUILayout.VerticalScope(GUILib.Style("EncounterEditor/PathRotation")))
								{
									EditorGUILayout.LabelField("Rotation");
									using(new EditorGUILayout.HorizontalScope())
									{
										pathPosition.rotationAngle = EditorGUILayout.FloatField(pathPosition.rotationAngle);
									}
								}
							}
							#endregion

							#region Speed
							if (setSpeed)
							{
								using(new EditorGUILayout.VerticalScope(GUILib.Style("EncounterEditor/PathSpeed")))
								{
									EditorGUILayout.LabelField("Speed");
									using(new EditorGUILayout.HorizontalScope())
									{
										pathPosition.speed = EditorGUILayout.FloatField(pathPosition.speed);
									}
								}
							}
							#endregion

							#region Wait Time
							using(new EditorGUILayout.VerticalScope(GUILib.Style("EncounterEditor/PathWaitTime")))
							{
								EditorGUILayout.LabelField("Wait Time");
								pathPosition.waitTime = EditorGUILayout.FloatField(pathPosition.waitTime);
							}
							#endregion

							#region Delete
							if (Event.current.control && GUI.GetNameOfFocusedControl() != "TextField")
							{
								if (GUILayout.Button("Delete", GUILib.Style("EncounterEditor/DeleteButtonSide")))
								{
									pathPositions.Remove(pathPosition);
									break;
								}
							}
							#endregion
							pathPositions[i] = pathPosition;
						}
						DrawInsertButton(i);
					}
					if (GUILayout.Button("Add Point", GUILib.Style("EncounterEditor/AddButtonDown")))
					{
						// Add a new position. If it is the first position, add a position at the right side of the screen
						PathPosition newPosition = new PathPosition();
						newPosition.position = (pathPositions.Count > 0 ? (Vector3) pathPositions[pathPositions.Count - 1].position : Vector3.right * 300) + Vector3.left * 50;
						newPosition.rotationAngle = (pathPositions.Count > 0 ? pathPositions[pathPositions.Count - 1].rotationAngle : 0);
						newPosition.speed = (pathPositions.Count > 0 ? pathPositions[pathPositions.Count - 1].speed : 0);
						pathPositions.Add(newPosition);
					}
					pointScrollPosition = scope.scrollPosition;
				}
				GUILayout.Space(10);
				setRotation = EditorGUILayout.Toggle("Set Rotation", setRotation);
				setSpeed = EditorGUILayout.Toggle("Set Speed", setSpeed);
				DrawEndModeInGUI();
				GUILayout.Space(10);
				GUILayout.FlexibleSpace();
			}
		}
		private void DrawEndModeInGUI()
		{
			endMode = (EndMode) EditorGUILayout.EnumPopup(endMode);
			if (endMode == EndMode.Rejoin)
			{
				rejoinIndex = EditorGUILayout.IntField("Repeat Point", rejoinIndex);
				rejoinIndex = Mathf.Clamp(rejoinIndex, 0, pathPositions.Count - 1);
			}
		}

		public void DrawInsertButton(int i)
		{
			// Insert Button
			if (i != pathPositions.Count - 1)
			{
				if (GUILayout.Button("Insert point", GUILib.Style("EncounterEditor/AddButtonDown")))
				{
					var newPosition = new PathPosition();
					newPosition.position = (pathPositions[i].position + pathPositions[i + 1].position) * 0.5f;
					if (setRotation)
					{
						newPosition.rotationAngle = (pathPositions[i].rotationAngle + pathPositions[i + 1].rotationAngle) * 0.5f;
					}
					if (setSpeed)
					{
						newPosition.speed = (pathPositions[i].speed + pathPositions[i + 1].speed) * 0.5f;
					}
					pathPositions.Insert(i + 1, newPosition);
				}
			}
		}
#endif
		#endregion
	}
}