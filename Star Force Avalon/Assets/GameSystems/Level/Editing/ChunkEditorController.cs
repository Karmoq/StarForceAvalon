using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static StarForce.Level.Chunk;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace StarForce.Level.Editor
{
	[ExecuteInEditMode]
	public class ChunkEditorController : MonoBehaviour
	{
		#region Singleton
		private static ChunkEditorController _singleton;
		public static ChunkEditorController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<ChunkEditorController>();
				return _singleton;
			}
		}
		#endregion
		public static Chunk currentChunk { get { return singleton?.chunk; } }

		#region Fields
		[SerializeField] public Chunk chunk;
		private Grid _grid;
		public Grid grid
		{
			get
			{
				if (_grid == null) _grid = transform.GetComponent<Grid>();
				return _grid;
			}
		}
		public List<Tilemap> tilemaps = new List<Tilemap>();
		public List<Tilemap> movingTilemaps = new List<Tilemap>();
		public Vector3Int entryHook;
		public Vector3Int exitHook;
		public List<CameraHook> hooks = new List<CameraHook>();

		#region Colliders
		public EdgeCollider2D GetCollider(int index)
		{
			List<EdgeCollider2D> colliders = new List<EdgeCollider2D>(colliderObject.GetComponentsInChildren<EdgeCollider2D>());
			while (colliders.Count <= index)
			{
				colliders.Add(colliderObject.AddComponent<EdgeCollider2D>());
			}
			return colliders[index];
		}
		public GameObject _colliderObject;
		public GameObject colliderObject
		{
			get
			{
				if (_colliderObject == null)
				{
					_colliderObject = GetComponentInChildren<EdgeCollider2D>()?.gameObject;
				}
				if (_colliderObject == null)
				{
					_colliderObject = new GameObject();
					_colliderObject.transform.SetParent(transform);
					_colliderObject.name = "Colliders";
				}
				return _colliderObject;
			}
		}
		#endregion
		#endregion

#if UNITY_EDITOR
		#region Loading/Saving
		public void LoadChunk(Chunk _chunk)
		{
			if (chunk != null) SaveChunk(chunk);

			foreach (var tilemap in tilemaps)
			{
				DestroyImmediate(tilemap.gameObject);
			}
			tilemaps.Clear();

			foreach (var tilemap in movingTilemaps)
			{
				DestroyImmediate(tilemap.gameObject);
			}
			movingTilemaps.Clear();

			chunk = _chunk;

			for (int i = 0; i < chunk.layers.Count; ++i)
			{
				ChunkLayer layer = chunk.layers[i];
				LoadLayer(layer);
			}

			entryHook = chunk.entryHook;
			exitHook = chunk.exitHook;

			hooks = chunk.cameraHooks;

			#region Colliders
			GetCollider(0).Reset();
			GetCollider(1).Reset();

			List<Vector2> upperPoints = chunk.GetUpperCollider();
			if (upperPoints.Count == 0)
			{
				GetCollider(0).points = new Vector2[] { new Vector2(-125, 125), new Vector2(125, 125) };
			}
			else
			{
				GetCollider(0).points = chunk.GetUpperCollider().ToArray();
			}

			List<Vector2> lowerPoints = chunk.GetLowerCollider();
			if (lowerPoints.Count == 0)
			{
				GetCollider(1).points = new Vector2[] { new Vector2(-125, -125), new Vector2(125, -125) };
			}
			else
			{
				GetCollider(1).points = chunk.GetLowerCollider().ToArray();
			}
			#endregion
		}

		public void LoadLayer(ChunkLayer layer)
		{
			Tilemap tilemap = new GameObject().AddComponent<Tilemap>();
			TilemapRenderer renderer = tilemap.gameObject.AddComponent<TilemapRenderer>();

			tilemaps.Add(tilemap);
			tilemap.transform.SetParent(transform);

			tilemap.SetTiles(layer.GetPositions().ToArray(), layer.GetTiles().ToArray());
			renderer.sortingOrder = layer.sortingOrder;

			if (layer is MovingLayer)
			{
				MovingLayer movingLayer = layer as MovingLayer;
				Animator animator = tilemap.gameObject.AddComponent<Animator>();
				animator.runtimeAnimatorController = movingLayer.animatorController;

				foreach (var points in movingLayer.colliders)
				{
					EdgeCollider2D collider = tilemap.gameObject.AddComponent<EdgeCollider2D>();
					collider.points = points.ToArray();
				}
			}
			tilemap.name = layer.name;
			layer.editorTilemap = tilemap;
		}

		public BoundsInt bounds;
		public void SaveChunk(Chunk _chunk)
		{
			for (int i = 0; i < _chunk.layers.Count; ++i)
			{
				Tilemap tilemap = tilemaps[i];
				var layer = _chunk.layers[i];

				tilemap.CompressBounds();
				bounds = tilemap.cellBounds;

				TileBase[] tiles = tilemap.GetTilesBlock(bounds);
				layer.SetTiles(tiles, bounds);

				if (layer is MovingLayer)
				{
					MovingLayer movingLayer = layer as MovingLayer;
					Animator animator = tilemap.GetComponent<Animator>();
					movingLayer.animatorController = animator?.runtimeAnimatorController;
					movingLayer.colliders.Clear();
					foreach (EdgeCollider2D collider in tilemap.GetComponents<EdgeCollider2D>())
					{
						movingLayer.colliders.Add(new List<Vector2>(collider.points));
					}
				}
			}

			_chunk.SetColliders(GetCollider(0).points, GetCollider(1).points);

			_chunk.entryHook = entryHook;
			_chunk.exitHook = exitHook;

			_chunk.cameraHooks = hooks;

			EditorUtility.SetDirty(_chunk);
			AssetDatabase.SaveAssets();
		}

		private void OnDestroy()
		{
			if (chunk != null)
			{
				SaveChunk(chunk);
			}
		}

		private static string scenePath = "Assets/GameSystems/Level/Editing/ChunkEditor.unity";
		public static void EditChunk(Chunk chunk)
		{
			if (!AssetDatabase.LoadAssetAtPath(scenePath, typeof(SceneAsset)))
			{
				Scene editorScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
				EditorSceneManager.SaveScene(editorScene, scenePath);
			}

			if (!EditorSceneManager.GetSceneByPath(scenePath).isLoaded)
			{
				EditorSceneManager.OpenScene(scenePath);
			}
			if (singleton == null)
			{
				_singleton = new GameObject().AddComponent<ChunkEditorController>();
				Grid grid = singleton.gameObject.AddComponent<Grid>();
				grid.cellSize = Vector3.one * 16;
				grid.transform.position -= Vector3.one * 8;
				singleton.gameObject.name = "Editor Grid";
			}

			singleton.LoadChunk(chunk);
		}
		#endregion

		[MenuItem("GameObject/ChunkEditor/Create Editing Layer", false, -5)]
		public static void AddEditingLayer()
		{
			Tilemap tilemap = new GameObject().AddComponent<Tilemap>();
			tilemap.name = "Tilemap " + singleton.tilemaps.Count;
			singleton.tilemaps.Add(tilemap);
			tilemap.transform.SetParent(singleton.transform);
			tilemap.gameObject.AddComponent<TilemapRenderer>();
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
			if (chunk == null) return;

			DrawHooksInScene(sceneView);
			chunk.DrawInScene(sceneView);

			DrawLinesInScene(sceneView);
		}

		private void DrawHooksInScene(SceneView sceneView)
		{
			Vector3 halfTile = grid.cellSize * 0.5f;
			Vector3 entryHookPosition = grid.CellToWorld(entryHook) + halfTile;
			Vector3 exitHookPosition = grid.CellToWorld(exitHook) + halfTile;

			Handles.color = Color.gray;
			Handles.DrawLine(entryHookPosition, exitHookPosition);
			Handles.color = Color.white;

			Handles.color = Color.green;
			Handles.SphereHandleCap(0, entryHookPosition, Quaternion.identity, grid.cellSize.x, EventType.Repaint);

			Handles.color = Color.red;
			Handles.SphereHandleCap(0, exitHookPosition, Quaternion.identity, grid.cellSize.x, EventType.Repaint);

			Handles.color = Color.yellow;
			for (int i = 0; i < hooks.Count; ++i)
			{
				Vector3 position = grid.CellToWorld(hooks[i].position) + halfTile;
				Handles.SphereHandleCap(0, position, Quaternion.identity, grid.cellSize.x, EventType.Repaint);
				hooks[i].position = grid.WorldToCell(Handles.PositionHandle(position, Quaternion.identity));
			}
			Handles.color = Color.white;

			// entryHook = grid.WorldToCell(Handles.PositionHandle(entryHookPosition, Quaternion.identity));
			exitHook = grid.WorldToCell(Handles.PositionHandle(exitHookPosition, Quaternion.identity));
		}

		private void DrawLinesInScene(SceneView sceneView)
		{
			Handles.color = Color.green;
			Vector3[] points = new Vector3[]
			{
				new Vector3(0, 135),
					new Vector3(480, 135),
					new Vector3(0, -135),
					new Vector3(480, -135)
				// new Vector3(-240, 135)
			};
			Handles.DrawDottedLines(points, 1);
		}
		#endregion
#endif
	}
}