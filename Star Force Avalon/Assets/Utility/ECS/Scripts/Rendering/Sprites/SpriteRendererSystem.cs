using System.Collections.Generic;
using KAR.Systems;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using static KAR.ECS.RenderUtility;

namespace KAR.ECS.Rendering
{
	[ExecuteAlways]
	[UpdateInGroup(typeof(SpriteRenderingSystemGroup))]
	[AlwaysUpdateSystem]
	public class SpriteRendererSystem : ComponentSystem
	{
		// TODO: Write initialization system
		EntityQuery rendererQueryT;
		EntityQuery rendererQueryTR;
		EntityQuery rendererQueryTRS;
		EntityQuery rendererQueryLtW;
		EntityQuery spriteInitQuery;

		public static Dictionary<int, Sprite> sprites;

		protected override void OnCreate()
		{
			rendererQueryT = GetEntityQuery(
				new EntityQueryDesc()
				{
					All = new ComponentType[] { typeof(SpriteRendererData), typeof(Translation) },
					None = new ComponentType[] { typeof(Scale), typeof(Rotation), typeof(LocalToWorld) }
				}
			);

			rendererQueryTR = GetEntityQuery(
				new EntityQueryDesc()
				{
					All = new ComponentType[] { typeof(SpriteRendererData), typeof(Translation), typeof(Rotation) },
					None = new ComponentType[] { typeof(Scale), typeof(LocalToWorld) }
				}
			);

			rendererQueryTRS = GetEntityQuery(
				new EntityQueryDesc()
				{
					All = new ComponentType[] { typeof(SpriteRendererData), typeof(Translation), typeof(Rotation), typeof(Scale) },
					None = new ComponentType[] { typeof(LocalToWorld) }
				}
			);

			rendererQueryLtW = GetEntityQuery(
				new EntityQueryDesc()
				{
					All = new ComponentType[] { typeof(SpriteRendererData), typeof(LocalToWorld) }
				}
			);

			sprites = Config.GetIndexSettings<Sprite>();
		}

		protected override void OnUpdate()
		{
			RenderT();
			RenderTR();
			RenderTRS();
			RenderLtW();

			RenderInstanceGroups();
		}



		public void RenderT()
		{
			NativeArray<Entity> entityArray = rendererQueryT.ToEntityArray(Allocator.TempJob);
			NativeArray<SpriteRendererData> rendererArray = rendererQueryT.ToComponentDataArray<SpriteRendererData>(Allocator.TempJob);
			NativeArray<Translation> translationArray = rendererQueryT.ToComponentDataArray<Translation>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				SpriteRendererData renderer = rendererArray[i];
				Translation translation = translationArray[i];

				Sprite sprite = sprites[renderer.spriteIndex];

				Vector3 position = (Vector3)translation.Value + GetPivotFromSprite(sprite);
				position.z = -renderer.renderingOrder + 0.01f;
				Vector3 scale = GetScaleFromSprite(sprite);

				Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);
				Tint tint = GetColorTint(entity);
				AddInstance(renderer.material, new Instance(matrix, tint));
			}
			entityArray.Dispose();
			rendererArray.Dispose();
			translationArray.Dispose();
		}

		public void RenderTR()
		{
			NativeArray<Entity> entityArray = rendererQueryTR.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> translationArray = rendererQueryTR.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<SpriteRendererData> rendererArray = rendererQueryTR.ToComponentDataArray<SpriteRendererData>(Allocator.TempJob);
			NativeArray<Rotation> rotationArray = rendererQueryTR.ToComponentDataArray<Rotation>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				Translation translation = translationArray[i];
				SpriteRendererData renderer = rendererArray[i];
				Rotation rotation = rotationArray[i];


				Vector3 position = (Vector3)translation.Value + GetPivotFromSprite(renderer.sprite);
				position.z = -renderer.renderingOrder + 0.01f;
				Quaternion rotationQuaternion = rotation.Value;
				Vector3 scale = GetScaleFromSprite(renderer.sprite);

				Matrix4x4 matrix = Matrix4x4.TRS(position, rotationQuaternion, scale);
				Tint tint = GetColorTint(entity);
				AddInstance(renderer.material, new Instance(matrix, tint));
			}
			entityArray.Dispose();
			translationArray.Dispose();
			rendererArray.Dispose();
			rotationArray.Dispose();
		}
		public void RenderTRS()
		{
			NativeArray<Entity> entityArray = rendererQueryTRS.ToEntityArray(Allocator.TempJob);
			NativeArray<Translation> translationArray = rendererQueryTRS.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<SpriteRendererData> rendererArray = rendererQueryTRS.ToComponentDataArray<SpriteRendererData>(Allocator.TempJob);
			NativeArray<Rotation> rotationArray = rendererQueryTRS.ToComponentDataArray<Rotation>(Allocator.TempJob);
			NativeArray<Scale> scaleArray = rendererQueryTRS.ToComponentDataArray<Scale>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				Translation translation = translationArray[i];
				SpriteRendererData renderer = rendererArray[i];
				Rotation rotation = rotationArray[i];
				Scale scaleData = scaleArray[i];


				Vector3 position = (Vector3)translation.Value + GetPivotFromSprite(renderer.sprite);
				position.z = -renderer.renderingOrder + 0.01f;

				Quaternion rotationQuaternion = rotation.Value;
				Vector3 scale = GetScaleFromSprite(renderer.sprite);

				Matrix4x4 matrix = Matrix4x4.TRS(position, rotationQuaternion, scale * scaleData.Value);
				Tint tint = GetColorTint(entity);
				AddInstance(renderer.material, new Instance(matrix, tint));
			}

			entityArray.Dispose();
			translationArray.Dispose();
			rendererArray.Dispose();
			rotationArray.Dispose();
			scaleArray.Dispose();
		}

		public void RenderLtW()
		{

			NativeArray<Entity> entityArray = rendererQueryLtW.ToEntityArray(Allocator.TempJob);
			NativeArray<LocalToWorld> localToWorldArray = rendererQueryLtW.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);
			NativeArray<SpriteRendererData> rendererArray = rendererQueryLtW.ToComponentDataArray<SpriteRendererData>(Allocator.TempJob);

			for (int i = 0; i < entityArray.Length; ++i)
			{
				Entity entity = entityArray[i];
				LocalToWorld localToWorld = localToWorldArray[i];
				SpriteRendererData renderer = rendererArray[i];


				DecomposedMatrix decMatrix = RenderUtility.DecomposeMatrix(localToWorld.Value);

				Vector3 position = (Vector3)decMatrix.position + GetPivotFromSprite(renderer.sprite);
				position.z = -renderer.renderingOrder * 0.01f;
				Quaternion rotation = decMatrix.rotation;
				Vector3 scale = (Vector3)renderer.sprite.rect.size * renderer.sprite.pixelsPerUnit;

				Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, scale);

				Tint tint = GetColorTint(entity);
				AddInstance(renderer.material, new Instance(matrix, tint));
			}

			entityArray.Dispose();
			localToWorldArray.Dispose();
			rendererArray.Dispose();
		}

		#region Instanced Rendering
		public struct InstanceGroup
		{
			public MaterialPropertyBlock propertyBlock;
			public List<Instance> instances;
		}

		public struct Instance
		{
			public Matrix4x4 matrix;
			public Tint tint;
			public Instance(Matrix4x4 _material, Tint _tint)
			{
				matrix = _material;
				tint = _tint;
			}
		}
		public static Dictionary<Material, InstanceGroup> instanceGroups = new Dictionary<Material, InstanceGroup>();
		public static void RenderInstanceGroups()
		{
			int batchCount = 1000;
			foreach (var entry in instanceGroups)
			{
				InstanceGroup group = entry.Value;
				for (int i = 0; i * batchCount < group.instances.Count; i++)
				{
					int startIndex = i * batchCount;
					int count = Mathf.Clamp(batchCount, 0, group.instances.Count - (startIndex));
					List<Instance> clampedList = group.instances.GetRange(startIndex, count);

					Matrix4x4[] matrices = new Matrix4x4[clampedList.Count];
					Vector4[] addColors = new Vector4[clampedList.Count];
					Vector4[] multiplyColors = new Vector4[clampedList.Count];

					for (int instance = 0; instance < clampedList.Count; instance++)
					{
						matrices[instance] = clampedList[instance].matrix;
						addColors[instance] = clampedList[instance].tint.add;
						multiplyColors[instance] = clampedList[instance].tint.multiply;
					}

					group.propertyBlock.SetVectorArray("_AddColor", addColors);
					group.propertyBlock.SetVectorArray("_MultiplierColor", multiplyColors);

					Graphics.DrawMeshInstanced(RenderUtility.Quad, 0, entry.Key, matrices, matrices.Length, group.propertyBlock);
				}
			}
			instanceGroups.Clear();
		}

		public static void AddInstance(Material material, Instance instance)
		{
			if (instanceGroups.ContainsKey(material))
			{
				InstanceGroup instanceGroup = instanceGroups[material];
				instanceGroup.instances.Add(instance);
				instanceGroups[material] = instanceGroup;
			}
			else
			{
				InstanceGroup instanceGroup = new InstanceGroup();
				instanceGroup.instances = new List<Instance>();
				instanceGroup.instances.Add(instance);
				instanceGroup.propertyBlock = new MaterialPropertyBlock();
				instanceGroups.Add(material, instanceGroup);
			}
		}
		#endregion

		#region Sprite-Material Database
		public static Dictionary<Sprite, Material> materialDatabase = new Dictionary<Sprite, Material>();

		public static Material GetMaterialForSprite(Sprite sprite)
		{
			if (!materialDatabase.ContainsKey(sprite))
			{
				Material material = new Material(Config.GetSetting<Material>("DefaultSpriteMaterial"));
				Rect spriteRect = sprite.textureRect;
				spriteRect.x /= sprite.texture.width;
				spriteRect.width /= sprite.texture.width;
				spriteRect.y /= sprite.texture.height;
				spriteRect.height /= sprite.texture.height;

				material.SetTexture("_MainTex", sprite.texture);
				material.SetTextureOffset("_MainTex", spriteRect.position);
				material.SetTextureScale("_MainTex", spriteRect.size);

				materialDatabase.Add(sprite, material);
			}
			return materialDatabase[sprite];
		}
		#endregion

		#region Tint
		public struct Tint
		{
			public Color add;
			public Color multiply;
		}

		public static Tint GetColorTint(Entity entity)
		{
			if (World.Active.EntityManager.HasComponent<SpriteTinterData>(entity))
			{
				SpriteTinterData tinterData = World.Active.EntityManager.GetComponentData<SpriteTinterData>(entity);
				return new Tint()
				{

					add = (Vector4)tinterData.additionColor,
					multiply = (Vector4)tinterData.multiplyColor
				};
			}
			return new Tint()
			{
				add = Vector4.zero,
				multiply = Vector4.one
			};
		}
		#endregion


		#region Utility
		public static Sprite GetSprite(int index)
		{
			if (sprites == null)
			{
				sprites = Config.GetIndexSettings<Sprite>();
			}
			return sprites[index];
		}
		public static Vector3 GetScaleFromSprite(Sprite sprite)
		{
			return new Vector3(sprite.rect.width, sprite.rect.height, 1) * sprite.pixelsPerUnit;
		}
		public static Vector3 GetPivotFromSprite(Sprite sprite)
		{
			if (sprite == null) return Vector3.zero;
			return (sprite.rect.center - sprite.rect.position) - sprite.pivot;
		}
		#endregion
	}
}