using System.Collections.Generic;
using Sirenix.OdinInspector;
using Unity.Entities;
using UnityEngine;
using UnityEngine.Tilemaps;
#if UNITY_EDITOR
#endif

namespace StarForce.Level
{
	public class ParallaxLayerTiled : ParallaxLayer
	{
		#region Data
		[FoldoutGroup("Visuals")] public Color color = Color.white;
		[FoldoutGroup("Visuals")] public string sortingLayerName;
		#region Tilemap
		private List<Tilemap> tilemaps = new List<Tilemap>();
		private List<Tilemap> movingTilemaps = new List<Tilemap>();
		public Tilemap GetTileMap(int i)
		{
			while (tilemaps.Count <= i)
			{
				Tilemap tilemap = new GameObject().AddComponent<Tilemap>();
				tilemap.name = "Tilemap " + i;
				tilemap.transform.SetParent(transform);
				tilemap.transform.localPosition = Vector3.zero;
				tilemap.color = color;
				TilemapRenderer renderer = tilemap.gameObject.AddComponent<TilemapRenderer>();
				renderer.sortingLayerName = sortingLayerName;
				tilemaps.Add(tilemap);
			}
			return tilemaps[i];
		}

		public TilemapRenderer GetTileMapRenderer(int i)
		{
			Tilemap tilemap = GetTileMap(i);
			TilemapRenderer renderer = tilemap.GetComponent<TilemapRenderer>();
			if (renderer == null)
			{
				renderer = tilemap.gameObject.AddComponent<TilemapRenderer>();
			}
			renderer.sortingLayerName = sortingLayerName;

			return renderer;
		}
		#endregion

		#region Collider
		public bool useColliders = false;
		private GameObject _colliderObject;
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

		public List<EdgeCollider2D> additionalColliders
		{
			get
			{
				List<EdgeCollider2D> result = new List<EdgeCollider2D>();
				foreach (Tilemap tilemap in movingTilemaps)
				{
					result.AddRange(tilemap.GetComponentsInChildren<EdgeCollider2D>());
				}
				return result;
			}
		}

		private EdgeCollider2D _upperCollider;
		public EdgeCollider2D upperCollider
		{
			get
			{
				if (_upperCollider == null)
				{
					var edgeColliders = colliderObject.GetComponents<EdgeCollider2D>();
					if (edgeColliders.Length > 0)
					{
						_upperCollider = edgeColliders[0];
					}
					else
					{
						_upperCollider = colliderObject.AddComponent<EdgeCollider2D>();
					}
				}
				return _upperCollider;
			}
		}
		private EdgeCollider2D _lowerCollider;
		public EdgeCollider2D lowerCollider
		{
			get
			{
				if (_lowerCollider == null)
				{
					var edgeColliders = colliderObject.GetComponents<EdgeCollider2D>();
					if (edgeColliders.Length > 1)
					{
						_lowerCollider = edgeColliders[1];
					}
					else
					{
						_lowerCollider = colliderObject.AddComponent<EdgeCollider2D>();
					}
				}
				return _lowerCollider;
			}
		}
		#endregion

		#region Chunk spawning
		/// <summary> The current collection of chunks to spawn </summary>
		[FoldoutGroup("Spawning")] public ChunkCollection currentCollection;

		/// <summary> The collection this should transition to next </summary>
		[HideInInspector] public ChunkCollection nextCollection;

		public Queue<Chunk> priorityChunks = new Queue<Chunk>();

		[FoldoutGroup("Chunk history")] public List<Chunk> chunkHistory = new List<Chunk>();

		/// <summary> The distance at which the next chunk is spawned </summary>
		[FoldoutGroup("Spawning")] public float spawnDistance = 500;
		/// <summary> The distance at which cells get deleted (should be larger than the spawnPoint) </summary>
		[FoldoutGroup("Spawning")] public float despawnDistance = 1000;

		/// <summary> Used as index in the list of chunks of the chunk collection </summary>
		[FoldoutGroup("Spawning")] public int repeatCounter = 0;
		#endregion

		#region Movement Control
		[FoldoutGroup("Hooks"), SerializeField] private Queue<CameraHook> cameraHooks = new Queue<CameraHook>();
		/// <summary> The hook that the level currently is scrolling towards </summary>
		[FoldoutGroup("Hooks"), SerializeField] private CameraHook targetHook;

		/// <summary> The hook that the next chunk will be spawned at </summary>
		[FoldoutGroup("Hooks"), SerializeField] private Vector3Int spawnHook;
		#endregion
		#endregion

		#region Unity Functions
		protected override void Awake()
		{
			if (useColliders)
			{
				upperCollider.points = new Vector2[] { Vector2.left * 500 + Vector2.up * 200, Vector2.left * 490 + Vector2.up * 200 };
				lowerCollider.points = new Vector2[] { Vector2.left * 500 + Vector2.down * 200, Vector2.left * 490 + Vector2.down * 200 };
			}

			for (int i = 0; i < tilemaps.Count; ++i)
			{
				GetTileMap(i).color = color;
				GetTileMapRenderer(i).enabled = true;
			}

			CheckLevelBounds();
		}
		protected override void Start()
		{
			base.Start();
			CheckLevelBounds();
			while (cameraHooks.Count > 1) cameraHooks.Dequeue();
		}
		protected override void Update()
		{
			base.Update();

			if (targetHook.stop == true)
			{
				float distance = GetDirection().magnitude;
				ParallaxController.singleton.acceleration = 1000000;
				ParallaxController.singleton.speed = Mathf.Clamp(GetDirection().magnitude * 1 - 10, 0, ParallaxController.singleton.speed);
				if (ParallaxController.singleton.currentSpeed < 0.1f)
				{
					targetHook = cameraHooks.Dequeue();
				}
			}

			CheckLevelBounds();
			if (GetDirection().magnitude < 10)
			{
				targetHook = cameraHooks.Dequeue();
			}
		}

		protected void OnDrawGizmosSelected()
		{
			if (despawnDistance > 0)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawWireSphere(Vector3.zero, despawnDistance);
			}
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(Vector3.zero, spawnDistance);
			Gizmos.color = Color.yellow;
			foreach (var hook in cameraHooks)
			{
				Gizmos.DrawSphere(ParallaxController.singleton.grid.CellToWorld(hook.position) + transform.position, ParallaxController.singleton.grid.cellSize.x);
			}
			Gizmos.color = Color.blue;
			Gizmos.DrawSphere(ParallaxController.singleton.grid.CellToWorld(spawnHook) + transform.position, ParallaxController.singleton.grid.cellSize.x);
		}
		#endregion

		/// <summary> Returns the direction of the current Hook </summary>
		public override Vector2 GetDirection()
		{
			return GetTileMap(0).CellToWorld(targetHook.position);
		}

		#region Spawning
		private void CheckLevelBounds()
		{
			if (despawnDistance > 0)
			{
				DespawnTiles();
			}
			while (GetTileMap(0).CellToWorld(spawnHook).magnitude < spawnDistance)
			{
				SpawnChunk();
			}
		}

		[ContextMenu("Spawn")]
		private Chunk SelectNewChunk()
		{
			Chunk chunk = null;

			if (priorityChunks.Count > 0) // Forced Chunks
			{
				chunk = priorityChunks.Dequeue();
			}
			else if (nextCollection != null) // Transition Chunks
			{
				Debug.Log(currentCollection + " - " + nextCollection);
				chunk = currentCollection.GetTransition(nextCollection);
				currentCollection = nextCollection;
				nextCollection = null;
			}
			else
			{
				// Standard spawning
				if (isMainLayer)
				{
					if (currentCollection.spawnMode == ChunkCollection.SpawnMode.Random)
					{
						chunk = currentCollection.GetRandomChunk();
					}
					else
					{
						chunk = currentCollection.GetChunk(repeatCounter++);
					}
				}
				else
				{
					// get the chunk that is closest to the offset to the main layer
					chunk = currentCollection.GetChunkWithDirection(ParallaxController.singleton.direction);
				}
			}
			return chunk;
		}

		private void SpawnChunk()
		{
			Chunk chunk = SelectNewChunk();
			if (chunk == null) return;
			Vector2 spawnHookWorldPosition = GetTileMap(0).CellToWorld(spawnHook);
			for (int i = 0; i < chunk.layers.Count; ++i)
			{
				var layer = chunk.layers[i];

				if (layer is MovingLayer)
				{
					MovingLayer movingLayer = layer as MovingLayer;
					Tilemap movingTilemap = new GameObject().AddComponent<Tilemap>();
					movingTilemap.name = movingLayer.name;
					movingTilemap.transform.SetParent(transform);
					movingTilemap.transform.localPosition = Vector3.zero;
					movingTilemap.color = color;
					movingTilemap.SetTiles(layer.GetPositions(spawnHook).ToArray(), layer.GetTiles().ToArray());

					TilemapRenderer renderer = movingTilemap.gameObject.AddComponent<TilemapRenderer>();
					renderer.sortingOrder = layer.sortingOrder;
					renderer.sortingLayerName = sortingLayerName;

					movingTilemaps.Add(movingTilemap);

					if (movingLayer.animatorController != null)
					{
						Animator animator = movingTilemap.gameObject.AddComponent<Animator>();
						animator.runtimeAnimatorController = movingLayer.animatorController;

						foreach (AnimatorControllerParameter parameter in animator.parameters)
						{
							if (parameter.name == "speed")
							{
								animator.SetFloat("speed", Mathf.Clamp(ParallaxController.singleton.speed * 0.01f, 1, 5));
								break;
							}
						}
					}

					if (movingLayer.addTrigger)
					{
						OnScreenAnimationTrigger trigger = movingTilemap.gameObject.AddComponent<OnScreenAnimationTrigger>();
						trigger.cameraLeft = 240;
					}

					Vector2 offset = movingTilemap.CellToWorld(spawnHook) - movingTilemap.transform.position;
					foreach (List<Vector2> points in movingLayer.GetColliders(offset))
					{
						movingTilemap.gameObject.AddComponent<EdgeCollider2D>().points = points.ToArray();
					}
				}
				else
				{
					Tilemap tilemap = GetTileMap(layer.sortingOrder);
					TilemapRenderer renderer = GetTileMapRenderer(i);
					tilemap.name = layer.name;
					renderer.sortingOrder = layer.sortingOrder;
					tilemap.SetTiles(layer.GetPositions(spawnHook).ToArray(), layer.GetTiles().ToArray());
					GetTileMapRenderer(i).sortingOrder = layer.sortingOrder;
				}
			}

			if (useColliders && chunk.hasColliders)
			{
				Vector2 worldOffset = GetTileMap(0).CellToLocal(spawnHook);

				List<Vector2> upperPoints = new List<Vector2>();
				upperPoints.AddRange(upperCollider.points);
				upperPoints.AddRange(chunk.GetUpperCollider(worldOffset));
				upperCollider.points = upperPoints.ToArray();

				List<Vector2> lowerPoints = new List<Vector2>();
				lowerPoints.AddRange(lowerCollider.points);
				lowerPoints.AddRange(chunk.GetLowerCollider(worldOffset));
				lowerCollider.points = lowerPoints.ToArray();
			}

			foreach (Chunk.EnemySpawner spawner in chunk.spawners)
			{
				Entity entity = spawner.prefab.Instantiate(spawner.faction, spawner.position + spawnHookWorldPosition);
			}

			foreach (var hook in chunk.cameraHooks)
			{
				cameraHooks.Enqueue(
					new CameraHook()
					{
						position = spawnHook + hook.position,
							stop = hook.stop
					}
				);
			}

			cameraHooks.Enqueue(
				new CameraHook()
				{
					position = spawnHook + chunk.exitHook
				}
			);

			spawnHook = spawnHook + chunk.exitHook;
			chunkHistory.Add(chunk);
		}

		#region Despawning
		private void DespawnTiles()
		{
			foreach (var tilemap in GetComponentsInChildren<Tilemap>())
			{
				tilemap.CompressBounds();
				int despawnDistanceInt = Mathf.CeilToInt(despawnDistance / tilemap.cellSize.x);
				Vector3Int centerTile = tilemap.WorldToCell(Vector3.zero);

				#region DespawnAreas
				BoundsInt rightBounds = tilemap.cellBounds;
				rightBounds.xMin = Mathf.Min(rightBounds.xMax, centerTile.x + despawnDistanceInt);
				DespawnArea(rightBounds, tilemap);

				BoundsInt leftBounds = tilemap.cellBounds;
				leftBounds.xMax = Mathf.Max(leftBounds.xMin, centerTile.x - despawnDistanceInt);
				DespawnArea(leftBounds, tilemap);

				BoundsInt upperBounds = tilemap.cellBounds;
				upperBounds.yMin = Mathf.Min(rightBounds.yMax, centerTile.y + despawnDistanceInt);
				DespawnArea(upperBounds, tilemap);

				BoundsInt lowerBounds = tilemap.cellBounds;
				lowerBounds.yMax = Mathf.Max(rightBounds.yMin, centerTile.y - despawnDistanceInt);
				DespawnArea(lowerBounds, tilemap);
				#endregion
			}

			for (int i = movingTilemaps.Count - 1; i >= 0; i--)
			{
				Tilemap tilemap = movingTilemaps[i];
				tilemap.CompressBounds();
				if (tilemap.size.x == 0 && tilemap.size.y == 0)
				{
					movingTilemaps.RemoveAt(i);
					Destroy(tilemap.gameObject);
				}
			}

			Vector2 position = new Vector2(transform.position.x, transform.position.y);
			if (useColliders)
			{
				if (upperCollider != null)
				{
					List<Vector2> upperPoints = new List<Vector2>();
					foreach (var point in upperCollider.points)
					{
						if ((point + position).magnitude < despawnDistance)
						{
							upperPoints.Add(point);
						}
					}
					upperCollider.points = upperPoints.ToArray();
				}

				if (lowerCollider != null)
				{
					List<Vector2> lowerPoints = new List<Vector2>();
					foreach (var point in lowerCollider.points)
					{
						if ((point + position).magnitude < despawnDistance)
						{
							lowerPoints.Add(point);
						}
					}
					lowerCollider.points = lowerPoints.ToArray();
				}
			}
		}

		private void DespawnArea(BoundsInt bounds, Tilemap tilemap)
		{
			int size = bounds.size.x * bounds.size.y * bounds.size.z;
			if (size > 0)
			{
				TileBase[] tiles = new TileBase[size];
				tilemap.SetTilesBlock(bounds, tiles);
			}
		}
		#endregion
		#endregion
	}
}