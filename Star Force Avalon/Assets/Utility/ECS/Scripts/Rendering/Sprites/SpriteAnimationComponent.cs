using System.Collections.Generic;
using System.Linq;
using KAR.Systems;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.ECS.Rendering.Animation
{
	[System.Serializable]
	public struct SpriteAnimationData : IComponentData
	{
		public int animationID;
		public float currentTime;
		public bool normalized;
		public float speed;
		public bool play;
		public bool destroyAfterPlay;
		public float4 color;
		public int renderingOrder;
	}

	[RequireComponent(typeof(NonUniformScaleComponent))]
	public class SpriteAnimationComponent : ComponentDataProxy<SpriteAnimationData>
	{
		public static void InitializeEntity(Entity entity, EntityManager manager)
		{
			SpriteAnimationData spriteRenderer = manager.GetComponentData<SpriteAnimationData>(entity);
			InitializeComponent(spriteRenderer);
			manager.SetComponentData<NonUniformScale>(entity, new NonUniformScale() { Value = Vector3.one });
		}
		public static void InitializeComponent(SpriteAnimationData data)
		{
			for (int i = 0; i < Config.GetSetting<SpriteAnimation>(data.animationID).sprites.Count; i++)
			{
				Sprite sprite = Config.GetSetting<SpriteAnimation>(data.animationID).sprites[i];
				SpriteRendererSystem.GetMaterialForSprite(sprite); // Initialize all the materials
			}
		}

		public int previewFrame = 0;

		public void OnDrawGizmos()
		{
			SpriteAnimation animation = Config.GetSetting<SpriteAnimation>(Value.animationID);
			if (animation != null)
			{
				Vector3 position;
				var translation = GetComponent<TranslationComponent>();
				if (translation != null)
				{
					position = translation.Value.Value;
				}
				else
				{
					position = transform.position;
				}

				Sprite sprite = animation.sprites[previewFrame];
				position += SpriteRendererSystem.GetPivotFromSprite(sprite);

				Vector3 scale = ((sprite != null) ? (Vector3)sprite.rect.size : Vector3.one);
				Gizmos.color = Color.red;
				Gizmos.DrawWireMesh(RenderUtility.Quad, position, Quaternion.identity, scale);
			}
		}
	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(SpriteAnimationComponent))]
	public class SpriteAnimationComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as SpriteAnimationComponent;
			var data = instance.Value;
			EditorGUI.BeginChangeCheck();

			Dictionary<int, SpriteAnimation> spriteAnimations = Config.GetIndexSettings<SpriteAnimation>();

			string[] names = spriteAnimations.Select(x => x.Value.name).ToArray();
			int[] indexes = spriteAnimations.Select(x => x.Key).ToArray();
			int index = EditorGUILayout.IntPopup("Animation", data.animationID, names, indexes);

			data.animationID = index;

			data.speed = EditorGUILayout.Slider("Animation speed", data.speed, -5f, 5f);
			data.play = EditorGUILayout.Toggle("Playing", data.play);
			data.destroyAfterPlay = EditorGUILayout.Toggle("Destroy Entity after playing once", data.destroyAfterPlay);
			data.color = (Vector4)EditorGUILayout.ColorField("Color Tint", (Vector4)data.color);

			data.renderingOrder = EditorGUILayout.IntField("Rendering Order", data.renderingOrder);

			if (EditorGUI.EndChangeCheck())
			{
				instance.Value = data;
				EditorUtility.SetDirty(instance);
				Undo.RegisterCompleteObjectUndo(instance, "Data change");
			}

			if (spriteAnimations.ContainsKey(data.animationID))
			{
				instance.previewFrame = EditorGUILayout.IntSlider(instance.previewFrame, 0, spriteAnimations[data.animationID].sprites.Count - 1);
			}
			// DrawSprite(instance);
		}

		public void OnSceneGUI()
		{
			var instance = target as SpriteAnimationComponent;
			SpriteAnimation animation = Config.GetSetting<SpriteAnimation>(instance.Value.animationID);
			if (animation != null)
			{
				Sprite sprite = animation.GetSpriteFromTime(instance.previewFrame);
				if (sprite == null) return;
				Vector3 scale = sprite.rect.size;
				Material material = SpriteRendererSystem.GetMaterialForSprite(sprite);

				Vector3 position = Vector3.zero;

				TranslationComponent translationComp = instance.GetComponent<TranslationComponent>();
				if (translationComp != null && instance.transform.root == instance.transform)
				{
					position = translationComp.Value.Value;
				}
				else
				{
					position = instance.transform.position;
				}

				position += SpriteRendererSystem.GetPivotFromSprite(sprite);

				Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);

				Graphics.DrawMesh(RenderUtility.Quad, matrix, material, 0);
			}
		}
	}
#endif
}