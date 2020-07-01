using System;
using System.Collections.Generic;
using KAR.Utility;
using Sirenix.OdinInspector;
using StarForce.Level.Editor;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Tilemaps;

namespace StarForce.Level
{
	public class Chunk : SerializedScriptableObject
	{
		public List<ChunkLayer> layers = new List<ChunkLayer>();

		#region EnemySpawners
		public struct EnemySpawner
		{
			public EnemyPrefab prefab;
			public Vector2 position;
			public Faction faction;
		}
		public List<EnemySpawner> spawners = new List<EnemySpawner>();
		#endregion

		#region Colliders
		[SerializeField] public List<Vector2> upperColliderPositions = new List<Vector2>();
		[SerializeField] public List<Vector2> lowerColliderPositions = new List<Vector2>();
		[SerializeField] public List<List<Vector2>> additionalColliders = new List<List<Vector2>>();

		public List<Vector2> GetUpperCollider(Vector2 offset = new Vector2())
		{
			List<Vector2> result = new List<Vector2>();
			foreach (var pos in upperColliderPositions)
			{
				result.Add(pos + offset);
			}
			return result;
		}
		public List<Vector2> GetLowerCollider(Vector2 offset = new Vector2())
		{
			List<Vector2> result = new List<Vector2>();
			foreach (var pos in lowerColliderPositions)
			{
				result.Add(pos + offset);
			}
			return result;
		}

		public bool hasColliders
		{
			get
			{
				return upperColliderPositions.Count != 0 && lowerColliderPositions.Count != 0;
			}
		}

		public void SetColliders(Vector2[] upperPoints, Vector2[] lowerPoints, params Vector2[][] additionalPoints)
		{
			upperColliderPositions.Clear();
			upperColliderPositions.AddRange(upperPoints);

			lowerColliderPositions.Clear();
			lowerColliderPositions.AddRange(lowerPoints);

			additionalColliders.Clear();
			foreach (Vector2[] collider in additionalPoints)
			{
				additionalColliders.Add(new List<Vector2>(collider));
			}
		}
		#endregion

		#region Hooks  
		/// <summary> Used as entry point of a chunk </summary>
		[SerializeField] public Vector3Int entryHook;
		/// <summary> Used as exit point of a chunk </summary> 
		[SerializeField] public Vector3Int exitHook;
		/// <summary> Used for finer positioning of the level </summary>

		public List<CameraHook> cameraHooks = new List<CameraHook>();

		public ChunkCollection collection;

		public Vector3Int hookOffset
		{
			get
			{
				return exitHook - entryHook;
			}
		}

		#endregion

		#region Editor
#if UNITY_EDITOR
		#region GUI
		protected bool fold = true;

		// Returns true if deleted or reordered
		public virtual bool DrawInGUI()
		{
			GUIStyle style = GUILib.Style("ChunkEditor/ChunkBackground");
			if (ChunkEditorController.singleton != null)
			{
				if (ChunkEditorController.singleton.chunk == this)
				{
					style = GUILib.Style("ChunkEditor/Highlight");
				}
			}
			using (var field = new EditorGUILayout.VerticalScope(style))
			{

				if (DrawHeader())
				{
					return true;
				}

				SelectChunkButton(field.rect);

				if (!fold)
				{
					DrawFields();
					EditButton();

				}
			}
			return false;
		}

		// Returns true if deleted
		public virtual bool DrawHeader()
		{
			using (new EditorGUILayout.HorizontalScope(GUILib.Style("ChunkEditor/ChunkHeader")))
			{
				if (GUILayout.Button("", GUILib.Style("ChunkEditor/Foldout")))
				{
					fold = !fold;
				}
				GUILayout.Label(name, GUILib.Style("ChunkEditor/ChunkName"));
				GUILayout.FlexibleSpace();
				if (OrderButtons()) return true;
				if (DeleteButton()) return true;
			}
			return false;
		}

		public virtual void DrawFields()
		{
			EditorGUILayout.LabelField("Layers");
			DrawLayers();
			GUILayout.Space(10);
			DrawSpawners();
			GUILayout.Space(10);
			AddButtons();
		}

		public virtual void DrawLayers()
		{
			for (int i = 0; i < layers.Count; i++)
			{
				using (var layerScope = new EditorGUILayout.HorizontalScope(GUILib.Style("ChunkEditor/ChunkLayer")))
				{
					ChunkLayer layer = layers[i];
					layer.chunk = this;
					layer.DrawInGUI(i);

					if (Event.current.control)
					{
						if (GUILayout.Button("Delete", GUILib.Style("ChunkEditor/DeleteButtonSide")))
						{
							layers.Remove(layer);
							if (ChunkEditorController.singleton != null && ChunkEditorController.singleton.chunk == this)
							{
								Tilemap tilemap = ChunkEditorController.singleton.tilemaps[i];
								DestroyImmediate(tilemap.gameObject);
								ChunkEditorController.singleton.tilemaps.RemoveAt(i);
							}
							break;
						}
					}
				}
			}
		}

		protected virtual void DrawSpawners()
		{
			for (int i = 0; i < spawners.Count; i++)
			{
				EnemySpawner spawner = spawners[i];
				using (new EditorGUILayout.HorizontalScope())
				{
					using (new EditorGUILayout.VerticalScope())
					{
						spawner.position = EditorGUILayout.Vector2Field("Spawner Position", spawner.position);
						spawner.prefab = EnemyPrefab.Popup("Spawner Prefab", spawner.prefab);
						spawner.faction = (Faction)EditorGUILayout.EnumPopup("Faction", spawner.faction);
					}

					if (Event.current.control && GUILayout.Button("Delete", GUILib.Style("ChunkEditor/DeleteButtonSide")))
					{
						spawners.Remove(spawner);
						break;
					}
				}
				spawners[i] = spawner;
			}
		}

		#region Buttons
		public virtual void AddButtons()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				if (GUILayout.Button("Add Layer", GUILib.Style("ChunkEditor/AddLayerButton")))
				{
					ChunkLayer chunkLayer = new ChunkLayer();
					chunkLayer.chunk = this;
					layers.Add(chunkLayer);
					ChunkEditorController.singleton?.LoadLayer(chunkLayer);
				}
				if (GUILayout.Button("Add Moving Layer", GUILib.Style("ChunkEditor/AddLayerButton")))
				{
					MovingLayer chunkLayer = new MovingLayer();
					chunkLayer.chunk = this;
					layers.Add(chunkLayer);
					ChunkEditorController.singleton?.LoadLayer(chunkLayer);
				}
				if (GUILayout.Button("Add EnemySpawner", GUILib.Style("ChunkEditor/AddLayerButton")))
				{
					spawners.Add(new EnemySpawner());
				}
			}
		}

		// Returns true if indices changed
		protected bool DeleteButton()
		{
			if (Event.current.control)
			{
				if (GUILayout.Button("Delete", GUILib.Style("ChunkEditor/DeleteButtonSide")))
				{
					collection.RemoveChunk(this);
					AssetDatabase.RemoveObjectFromAsset(this);
					AssetDatabase.SaveAssets();
					return true;
				}
			}
			return false;
		}

		protected void EditButton()
		{
			if (GUILayout.Button("Edit", GUILib.Style("ChunkEditor/EditChunkButton")))
			{
				ChunkEditorController.EditChunk(this);
				ChunkEditor.singleton.selectedChunk = this;
			}
		}

		// Returns true if reordered
		protected bool OrderButtons()
		{
			int currentIndex = collection.chunks.IndexOf(this);

			using (new EditorGUILayout.HorizontalScope())
			{
				if (currentIndex > 0)
				{
					if (GUILayout.Button("^", GUILib.Style("ChunkEditor/OrderChunkButton")))
					{
						collection.chunks.RemoveAt(currentIndex);
						collection.chunks.Insert(currentIndex - 1, this);
						return true;
					}
				}
				if (currentIndex < collection.chunks.Count - 1)
				{
					if (GUILayout.Button("v", GUILib.Style("ChunkEditor/OrderChunkButton")))
					{
						collection.chunks.RemoveAt(currentIndex);
						collection.chunks.Insert(currentIndex + 1, this);
						return true;
					}
				}
			}
			return false;
		}

		protected void SelectChunkButton(Rect rect)
		{
			if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
			{
				ChunkEditor.singleton.selectedChunk = this;
				Selection.activeObject = this;
			}
		}
		#endregion

		#endregion

		#region SceneView
		public virtual void DrawInScene(SceneView sceneView)
		{
			for (int i = 0; i < spawners.Count; i++)
			{
				EnemySpawner spawner = spawners[i];
				Handles.color = Color.magenta;
				Handles.SphereHandleCap(1, spawner.position, Quaternion.identity, 8, EventType.Repaint);

				spawner.position = Handles.PositionHandle(spawner.position, Quaternion.identity);
				spawners[i] = spawner;
			}
		}
		#endregion
#endif
		#endregion
	}

	[System.Serializable]
	public class CameraHook
	{
		public Vector3Int position;
		public bool stop = false;
	}
}