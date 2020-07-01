using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KAR.Systems;
using Sirenix.OdinInspector;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.ECS.Rendering.Animation
{
	[CreateAssetMenu(fileName = "New SpriteAnimation", menuName = "Assets/Sprite Animation")]
	[System.Serializable]
	public class SpriteAnimation : ScriptableObject
	{
		[ReadOnly] int ID = 0;
		public List<Sprite> sprites = new List<Sprite>();
		public float frameRate = 10;
		public float length { get { return sprites.Count / frameRate; } }
		public bool loop = false;

		public Sprite GetSpriteFromTime(float time)
		{
			if (sprites.Count == 0) return null;
			int index = Mathf.FloorToInt(time * frameRate);
			if (loop)
			{
				while (index > sprites.Count - 1) index -= sprites.Count;
				while (index < 0) index += sprites.Count;
			}
			else
			{
				index = Mathf.Clamp(index, 0, sprites.Count - 1);
			}
			return sprites[index];
		}

		public Sprite GetSpriteFromNormalizedTime(float normalized)
		{
			if (sprites.Count == 0) return null;
			int index = Mathf.FloorToInt(Mathf.Clamp01(normalized) * sprites.Count);
			index = Mathf.Clamp(index, 0, sprites.Count - 1);
			return sprites[index];
		}

#if UNITY_EDITOR
		private static Dictionary<int, SpriteAnimation> animations;
		public static int IndexPopup(int selected, string label = "")
		{
			if (animations == null)
			{
				animations = Config.GetIndexSettings<SpriteAnimation>();
			}

			string[] names = animations.Select(x => x.Value.name).ToArray();
			int[] indices = animations.Select(x => x.Key).ToArray();

			if (string.IsNullOrEmpty(label))
			{
				return EditorGUILayout.IntPopup(selected, names, indices);
			}
			else
			{
				return EditorGUILayout.IntPopup(label, selected, names, indices);
			}
		}

		[Button]
		public void AddToConfig()
		{

			Config.SetNextSetting<SpriteAnimation>(this);
			animations = null;
		}
#endif
	}
}