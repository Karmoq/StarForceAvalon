using System;
using KAR.Systems;
using Sirenix.OdinInspector;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace KAR.ECS.Rendering
{
	[System.Serializable]
	public struct SpriteRendererData : IComponentData
	{
		public Sprite sprite => SpriteRendererSystem.GetSprite(spriteIndex);
		public int spriteIndex;
		[ReadOnly] public Material material => SpriteRendererSystem.GetMaterialForSprite(sprite);
		public float4 color;
		public int renderingOrder;
	}

	[ExecuteAlways]
	public class SpriteRendererComponent : ComponentDataProxy<SpriteRendererData>
	{

		public static NonUniformScale GetScaleData(SpriteRendererData data)
		{
			NonUniformScale scale = new NonUniformScale();
			Sprite sprite = SpriteRendererSystem.GetSprite(data.spriteIndex);
			scale.Value = new Vector3(sprite.rect.width, sprite.rect.height, 1) * 1 / sprite.pixelsPerUnit;
			return scale;
		}

		public void OnDrawGizmos()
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

			Sprite sprite = SpriteRendererSystem.GetSprite(Value.spriteIndex);
			if (sprite == null) return;
			position += SpriteRendererSystem.GetPivotFromSprite(sprite);

			Vector3 scale = sprite.rect.size;
			Gizmos.color = Color.red;
			Gizmos.DrawWireMesh(RenderUtility.Quad, position, Quaternion.identity, scale);
		}
	}

#if UNITY_EDITOR
	[CanEditMultipleObjects]
	[CustomEditor(typeof(SpriteRendererComponent))]
	public class SpriteRendererComponentEditor : Editor
	{
		public override void OnInspectorGUI()
		{
			var instance = target as SpriteRendererComponent;

			var value = instance.Value;

			if (value.spriteIndex <= 0)
			{
				value.spriteIndex = Config.SetNextSetting<Sprite>(value.sprite);
				instance.Value = value;
				EditorUtility.SetDirty(instance.gameObject);
				AssetDatabase.SaveAssets();
			}
			base.OnInspectorGUI();
		}

		public void OnSceneGUI()
		{
			var instance = target as SpriteRendererComponent;

			Sprite sprite = instance.Value.sprite;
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
#endif
}