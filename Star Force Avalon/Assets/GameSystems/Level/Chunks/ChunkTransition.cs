#if UNITY_EDITOR
using System.Linq;
using KAR.Utility;
using StarForce.Level.Editor;
using UnityEditor;
using UnityEngine;
#endif

namespace StarForce.Level
{
	public class ChunkTransition : Chunk
	{
		public ChunkCollection nextCollection;

#if UNITY_EDITOR
		// Returns true if deleted
		public override bool DrawInGUI()
		{
			GUIStyle style = GUILib.Style("ChunkEditor/ChunkBackground");
			if (ChunkEditorController.singleton != null)
			{
				if (ChunkEditorController.singleton.chunk == this)
				{
					style = GUILib.Style("ChunkEditor/Highlight");
				}
			}
			using(var field = new EditorGUILayout.VerticalScope(style))
			{
				if (DrawHeader()) // if true it was deleted
				{
					return true;
				}

				SelectChunkButton(field.rect);

				if (!fold)
				{
					ChunkCollection selected = ChunkCollection.Popup("Next Collection", nextCollection);
					if (selected != nextCollection)
					{
						nextCollection = selected;
						EditorUtility.SetDirty(this);
						AssetDatabase.SaveAssets();
					}
					name = "Transition to " + nextCollection?.name;
					DrawFields();
					EditButton();
				}
			}

			return false;
		}

		public override bool DrawHeader()
		{
			using(new EditorGUILayout.HorizontalScope(GUILib.Style("ChunkEditor/ChunkHeader")))
			{
				if (GUILayout.Button("", GUILib.Style("ChunkEditor/Foldout")))
				{
					fold = !fold;
				}
				GUILayout.Label(name, GUILib.Style("ChunkEditor/ChunkName"));
				GUILayout.FlexibleSpace();
				if (DeleteButton()) return true;
			}
			return false;
		}
#endif
	}
}