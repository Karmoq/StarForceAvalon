using System.Collections.Generic;
using System.Linq;
using KAR.Utility;
using StarForce.Level.Editor;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace StarForce.Level
{
	[CreateAssetMenu(menuName = "Level/ChunkCollection", fileName = "New Collection")]
	public class ChunkCollection : ScriptableObject
	{
		public List<Chunk> chunks = new List<Chunk>();
		public List<Chunk> GetChunks() => chunks;
		public SpawnMode spawnMode;

		public enum SpawnMode
		{
			Random,
			Repeat
		}

		[SerializeField] private List<ChunkTransition> chunkTransitions = new List<ChunkTransition>();
		public List<ChunkTransition> GetTransitions() => chunkTransitions;

		public Chunk GetTransition(ChunkCollection nextCollection)
		{
			foreach (var transition in chunkTransitions)
			{
				if (transition.nextCollection == nextCollection)
				{
					return transition;
				}
			}
			Debug.LogWarning("There is no transition chunk set up for the transition from " + this + " to " + nextCollection);
			return null;
		}

		public Chunk GetRandomChunk()
		{
			if (chunks.Count == 0) return null;
			return chunks[Random.Range(0, chunks.Count)];
		}
		public Chunk GetChunk(int index)
		{
			if (chunks.Count == 0) return null;
			while (index > chunks.Count - 1) index -= chunks.Count;
			while (index < 0) index += chunks.Count;
			return chunks[index];
		}

		/// <summary> Returns the chunk with the direction closest to target direciton </summary>
		public Chunk GetChunkWithDirection(Vector3 targetDirection)
		{
			if (chunks.Count == 0) return null;

			// the currently best chunk
			Chunk current = null;
			// the angle of the current chunk towards the target direction
			float currentChunkAngle = 180;
			foreach (Chunk chunk in chunks)
			{
				Vector3 chunkDirection = ((Vector3)chunk.hookOffset).normalized;
				float chunkAngle = Vector3.Angle(chunkDirection, targetDirection);
				if (chunkAngle < currentChunkAngle)
				{
					current = chunk;
					currentChunkAngle = chunkAngle;
				}
			}
			return current;
		}

#if UNITY_EDITOR

		public static Chunk selectedChunk;
		private Vector2 chunkListScrollPosition = new Vector2();
		public virtual void DrawInGUI()
		{
			using (var check = new EditorGUI.ChangeCheckScope())
			{
				using (new EditorGUILayout.VerticalScope(GUILib.Style("ChunkEditor/ChunkMenu")))
				{
					spawnMode = (SpawnMode)EditorGUILayout.EnumPopup("Spawn Mode", spawnMode, GUILib.Style("ChunkEditor/CollectionSpawnMode"));

					GUILayout.Label("Chunks", GUILib.Style("ChunkEditor/MenuHeader"));
					using (var scrollView = new EditorGUILayout.ScrollViewScope(chunkListScrollPosition))
					{
						// Chunks
						foreach (Chunk chunk in chunks)
						{
							if (chunk == selectedChunk)
							{
								GUI.backgroundColor = Color.green;
							}
							chunk.collection = this;
							if (chunk.DrawInGUI()) break;
							GUI.backgroundColor = Color.white;
						}
						GUILayout.Space(20);

						// Transitions
						foreach (ChunkTransition transition in chunkTransitions)
						{
							if (transition == selectedChunk)
							{
								GUI.backgroundColor = Color.green;
							}
							transition.collection = this;
							transition.DrawInGUI();
							GUI.backgroundColor = Color.white;
						}
						chunkListScrollPosition = scrollView.scrollPosition;
					}
					using (new EditorGUILayout.HorizontalScope())
					{
						if (GUILayout.Button("Create Chunk"))
						{
							AddChunk(Chunk.CreateInstance<Chunk>());
						}
						if (GUILayout.Button("Create Transition"))
						{
							AddTransition(Chunk.CreateInstance<ChunkTransition>());
						}
					}
				}
				if (check.changed)
				{
					Undo.RegisterCompleteObjectUndo(this, "Change");
					EditorUtility.SetDirty(this);
				}
			}
		}

		public virtual void DrawSelector()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				GUI.backgroundColor = ChunkEditor.selectedCollection == this ? Color.gray : Color.white;
				if (GUILayout.Button(name, GUILib.Style("ChunkEditor/CollectionName")))
				{
					ChunkEditor.selectedCollection = this;
					Selection.activeObject = this;
				}
				if (Event.current.control && GUILayout.Button("Delete", GUILib.Style("ChunkEditor/DeleteButtonSide")))
				{
					ChunkEditor.collections.Remove(this);
					AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(this));
					AssetDatabase.SaveAssets();
				}
			}
		}

		public void AddChunk(Chunk chunk)
		{
			chunks.Add(chunk);
			chunk.name = "Chunk " + chunks.Count;
			chunk.collection = this;
			AssetDatabase.AddObjectToAsset(chunk, this);
			AssetDatabase.SaveAssets();
		}

		public void AddTransition(ChunkTransition transition)
		{
			transition.name = "Transition to " + transition.nextCollection?.name;
			chunkTransitions.Add(transition);
			transition.collection = this;
			AssetDatabase.AddObjectToAsset(transition, this);
			AssetDatabase.SaveAssets();
		}

		public void RemoveChunk(Chunk chunk)
		{
			if (chunks.Contains(chunk))
			{
				chunks.Remove(chunk);
			}
		}

		public static ChunkCollection Popup(string label, ChunkCollection selected)
		{
			string[] names = ChunkEditor.collections.Select(x => x.name).ToArray();
			int index = 0;
			if (selected != null)
			{
				index = ChunkEditor.collections.IndexOf(selected);
			}
			return ChunkEditor.collections[EditorGUILayout.Popup(label, index, names)];
		}

#endif
	}
}