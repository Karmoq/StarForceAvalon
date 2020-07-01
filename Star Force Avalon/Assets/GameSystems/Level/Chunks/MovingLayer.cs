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
	public class MovingLayer : ChunkLayer
	{
		public RuntimeAnimatorController animatorController;
		public bool addTrigger = true;
		public List<List<Vector2>> colliders = new List<List<Vector2>>();

		public List<List<Vector2>> GetColliders(Vector3 offset)
		{
			List<List<Vector2>> result = new List<List<Vector2>>();
			foreach (var list in colliders)
			{
				List<Vector2> points = new List<Vector2>();
				foreach (var point in list)
				{
					points.Add(point + (Vector2) offset);
				}
				result.Add(points);
			}
			return result;
		}

		[Button]
		public void ConvertToNormalLayer()
		{
			ChunkLayer chunkLayer = new ChunkLayer();
			chunkLayer.chunk = chunk;
			chunkLayer.name = "ChunkLayer";
			chunkLayer.sortingOrder = sortingOrder;
			chunkLayer.tiles = new Dictionary<Vector3Int, TileBase>(tiles);

			chunk.layers.Add(chunkLayer);
#if UNITY_EDITOR

			if (ChunkEditorController.singleton != null)
			{
				ChunkEditorController.singleton.LoadLayer(chunkLayer);
			}
#endif
		}

		#region Editor
#if UNITY_EDITOR

		public override void DrawInGUI(int layerIndex)
		{
			using(new EditorGUILayout.VerticalScope())
			{
				using(new EditorGUILayout.HorizontalScope())
				{
					name = EditorGUILayout.TextField(name);
					EditorGUILayout.LabelField(GetTiles().Count + " tiles");
				}
				sortingOrder = EditorGUILayout.IntField("Rendering order", sortingOrder);

				if (colliders == null) colliders = new List<List<Vector2>>();
				for (int i = 0; i < colliders.Count; i++)
				{
					List<Vector2> points = colliders[i];
					using(new EditorGUILayout.HorizontalScope())
					{
						EditorGUILayout.LabelField("Collider " + i + " - " + points.Count + " points");
						if (Event.current.control)
						{
							if (GUILayout.Button("Delete", GUILib.Style("ChunkEditor/DeleteButtonSide")))
							{
								colliders.RemoveAt(i);
								break;
							}
						}
					}
				}
				if (GUILayout.Button("Add Collider"))
				{
					colliders.Add(new List<Vector2>());
					if (ChunkEditorController.singleton != null)
					{
						Tilemap tilemap = ChunkEditorController.singleton.tilemaps[layerIndex];
						tilemap.gameObject.AddComponent<EdgeCollider2D>();
					}
				}

				animatorController = (RuntimeAnimatorController) EditorGUILayout.ObjectField(animatorController, typeof(RuntimeAnimatorController), false);
				addTrigger = EditorGUILayout.Toggle("Add On-Screen-Trigger", addTrigger);

				if (editorTilemap != null)
				{
					editorTilemap.GetComponent<Animator>().runtimeAnimatorController = animatorController;
					editorTilemap.name = name;
					editorTilemap.GetComponent<TilemapRenderer>().sortingOrder = sortingOrder;
				}
			}
		}
#endif
		#endregion
	}

}