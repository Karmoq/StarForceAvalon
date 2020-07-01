using System;
using System.Collections.Generic;
using Sirenix.Serialization;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Tilemaps;

namespace StarForce.Level
{
	public class ChunkLayer
	{
		public Chunk chunk;
		public string name = "Chunklayer";
		public int sortingOrder = 0;
		public Dictionary<Vector3Int, TileBase> tiles = new Dictionary<Vector3Int, TileBase>();
		public List<Vector3Int> GetPositions(Vector3Int offset = new Vector3Int())
		{
			List<Vector3Int> result = new List<Vector3Int>();
			foreach (var pos in tiles.Keys)
			{
				result.Add(pos + offset);
			}
			return result;
		}

		public List<TileBase> GetTiles()
		{
			List<TileBase> result = new List<TileBase>();
			foreach (var tile in tiles)
			{
				result.Add(tile.Value);
			}
			return result;
		}

		public void SetTiles(TileBase[] allTiles, BoundsInt bounds, bool clear = true)
		{
			if (clear) tiles.Clear();
			int index = 0;
			for (int y = bounds.yMin; y < bounds.yMax; ++y)
			{
				for (int x = bounds.xMin; x < bounds.xMax; ++x)
				{
					TileBase tile = allTiles[index];
					Vector3Int position = new Vector3Int(x, y, 0);
					if (tile != null)
					{
						if (tiles.ContainsKey(position))
						{
							tiles[position] = tile;
						}
						else
						{
							tiles.Add(position, tile);
						}
					}
					index++;
				}
			}
		}

		#region Editor
#if UNITY_EDITOR
		/// <summary> The tilemap in the chunk editor scene </summary>
		[System.NonSerialized] public Tilemap editorTilemap;
		public virtual void DrawInGUI(int layerIndex)
		{
			using (new EditorGUILayout.VerticalScope())
			{
				using (new EditorGUILayout.HorizontalScope())
				{
					name = EditorGUILayout.TextField(name);
					EditorGUILayout.LabelField(GetTiles().Count + " tiles");
				}
				sortingOrder = EditorGUILayout.IntField("Rendering order", sortingOrder);
				if (editorTilemap != null)
				{
					editorTilemap.name = name;
					editorTilemap.GetComponent<TilemapRenderer>().sortingOrder = sortingOrder;
				}
			}
		}
#endif
		#endregion
	}
}