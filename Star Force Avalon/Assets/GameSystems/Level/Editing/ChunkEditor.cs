#if UNITY_EDITOR
using System.Collections.Generic;
using KAR.Utility;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor.Tilemaps;

namespace StarForce.Level.Editor
{
	public class ChunkEditor : EditorWindow
	{
		#region Singleton
		private static ChunkEditor _singleton;
		public static ChunkEditor singleton
		{
			get
			{
				if (_singleton == null) _singleton = GetWindow<ChunkEditor>();
				return _singleton;
			}
		}
		#endregion

		#region Assets
		private static List<ChunkCollection> _collections = null;
		public static List<ChunkCollection> collections
		{
			get
			{
				if (_collections == null)
				{
					_collections = ScriptableObjectUtility.FindAll<ChunkCollection>();
				}
				return _collections;
			}
		}

		public static ChunkCollection selectedCollection;
		#endregion

		[MenuItem("Editors/Chunk Editor")]
		public static void Open()
		{
			singleton.Show();
		}

		#region GUI
		public void OnGUI()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				DrawChunkCollectionMenu();

				GUILayout.Space(20);
				if (selectedCollection != null)
				{
					selectedCollection.DrawInGUI();
				}
			}
			Repaint();
		}

		private Vector2 collectionListScrollPosition = new Vector2();
		private string selectedGroup = "x";
		private void DrawChunkCollectionMenu()
		{
			#region Grouping
			Dictionary<string, List<ChunkCollection>> groups = new Dictionary<string, List<ChunkCollection>>();
			foreach (var collection in collections)
			{
				string groupName = "";
				if (collection.name.Contains("_"))
				{
					groupName = collection.name.Substring(0, collection.name.IndexOf('_'));
				}
				List<ChunkCollection> group;
				if (groups.TryGetValue(groupName, out group))
				{
					group.Add(collection);
				}
				else
				{
					groups.Add(groupName, new List<ChunkCollection>(new ChunkCollection[] { collection }));
				}
			}
			#endregion

			using (new EditorGUILayout.VerticalScope(GUILib.Style("ChunkEditor/CollectionMenu")))
			{
				GUILayout.Label("Collections", GUILib.Style("ChunkEditor/MenuHeader"));
				using (var scrollView = new EditorGUILayout.ScrollViewScope(collectionListScrollPosition))
				{
					using (new EditorGUILayout.VerticalScope())
					{
						foreach (var entry in groups)
						{
							if (!string.IsNullOrEmpty(entry.Key))
							{
								GUI.backgroundColor = selectedGroup == entry.Key ? Color.green : Color.white;
								if (GUILayout.Button(entry.Key, GUILib.Style("ChunkEditor/CollectionName")))
								{
									selectedGroup = entry.Key;
								}
								GUI.backgroundColor = Color.white;
								if (selectedGroup == entry.Key)
								{
									using (new EditorGUILayout.HorizontalScope())
									{
										GUILayout.Space(30);
										using (new EditorGUILayout.VerticalScope())
										{
											foreach (var collection in entry.Value)
											{
												collection.DrawSelector();
											}
										}
									}
								}
							}
							else
							{
								foreach (var collection in entry.Value)
								{
									collection.DrawSelector();
								}
							}
						}
					}
					collectionListScrollPosition = scrollView.scrollPosition;
				}
				GUI.backgroundColor = Color.white;
				GUILayout.FlexibleSpace();
				if (GUILayout.Button("Create new Collection"))
				{
					ChunkCollection collection = ChunkCollection.CreateInstance<ChunkCollection>();
					string path = EditorUtility.SaveFilePanel("Save new Collection", "/Assets", "New Collection", "asset");
					AssetDatabase.CreateAsset(collection, path.Substring(path.IndexOf("Assets")));
					AssetDatabase.SaveAssets();
					_collections = null; // reset the collections for reload
				}

			}
		}


		public Chunk selectedChunk;

		#endregion // DrawChunks

		private bool selectionIsValid { get { return GridSelection.target != null && GridSelection.position.size.magnitude > 0; } }

		#region Rewriting data
		// TODO: These need to be fixed
		public Chunk CreateChunkFromSelection()
		{
			GameObject tilemapObject = GridSelection.target;
			if (tilemapObject == null) return null;
			Tilemap tilemap = tilemapObject.GetComponent<Tilemap>();
			if (tilemap == null) return null;

			BoundsInt selection = GridSelection.position;

			TileBase[] allTiles = tilemap.GetTilesBlock(selection);

			Chunk result = Chunk.CreateInstance<Chunk>();
			// result.SetTiles(allTiles, selection);
			EditorUtility.SetDirty(result);
			return result;
		}

		public void ReplaceChunkWithSelection(Chunk chunk)
		{
			GameObject tilemapObject = GridSelection.target;
			if (tilemapObject == null) return;
			Tilemap tilemap = tilemapObject.GetComponent<Tilemap>();
			if (tilemap == null) return;

			BoundsInt selection = GridSelection.position;
			TileBase[] allTiles = tilemap.GetTilesBlock(selection);

			// chunk.SetTiles(allTiles, selection);
			EditorUtility.SetDirty(chunk);
		}
		#endregion
	}
}
#endif