using System.Collections.Generic;
using KAR.ECS.Cleanup;
using KAR.Systems;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using static KAR.ECS.Rendering.SpriteRendererSystem;
using static KAR.ECS.RenderUtility;

namespace KAR.ECS.Rendering.Animation
{
	[UpdateInGroup(typeof(SpriteRenderingSystemGroup))]
	[UpdateBefore(typeof(SpriteRendererSystem))]
	public class SpriteAnimationSystem : ComponentSystem
	{
		public static bool debug = false;
		EntityQuery animationRendererT;
		EntityQuery animationRendererTR;
		EntityQuery animationRendererTRS;
		EntityQuery animationRendererLtW;

		private static Dictionary<int, SpriteAnimation> animations;
		protected override void OnCreate()
		{
			var animationRendererDescT = new EntityQueryDesc()
			{
				All = new ComponentType[] { typeof(SpriteAnimationData), typeof(Translation) },
				None = new ComponentType[] { typeof(Scale), typeof(Rotation), typeof(LocalToWorld) }
			};
			animationRendererT = GetEntityQuery(animationRendererDescT);

			var animationRendererDescTR = new EntityQueryDesc()
			{
				All = new ComponentType[] { typeof(SpriteAnimationData), typeof(Translation), typeof(Rotation) },
				None = new ComponentType[] { typeof(Scale), typeof(LocalToWorld) }
			};
			animationRendererTR = GetEntityQuery(animationRendererDescTR);

			var animationRendererDescTRS = new EntityQueryDesc()
			{
				All = new ComponentType[] { typeof(SpriteAnimationData), typeof(Translation), typeof(Rotation), typeof(Scale) },
				None = new ComponentType[] { typeof(LocalToWorld) }
			};
			animationRendererTRS = GetEntityQuery(animationRendererDescTRS);

			var animationRendererDescLtW = new EntityQueryDesc()
			{
				All = new ComponentType[] { typeof(SpriteAnimationData), typeof(LocalToWorld) }
			};
			animationRendererLtW = GetEntityQuery(animationRendererDescLtW);

			animations = Config.GetIndexSettings<SpriteAnimation>();
		}

		protected override void OnUpdate()
		{
			RenderT();
			RenderTR();
			RenderTRS();
			RenderLtW();
		}

		//TODO: There should me a centralized (job)system for matrix creation
		protected void RenderT()
		{
			NativeArray<Entity> entities = animationRendererT.ToEntityArray(Allocator.TempJob);
			NativeArray<SpriteAnimationData> animationRenderers = animationRendererT.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<Translation> translations = animationRendererT.ToComponentDataArray<Translation>(Allocator.TempJob);

			for (int i = 0; i < animationRenderers.Length; ++i)
			{
				SpriteAnimationData animationData = animationRenderers[i];
				if (animationData.play) animationData.currentTime += Time.deltaTime * animationData.speed; // Update animationtime

				SpriteAnimation animation;
				if (animations.TryGetValue(animationData.animationID, out animation))
				{
					if (animationData.destroyAfterPlay)
					{
						Debug.Log(animation.length);
						if (animationData.currentTime > animation.length)
						{
							EntityManager.AddComponentData(entities[i], new DestroyData());

							break;
						}
					}

					Sprite sprite = GetSpriteFromData(animationData, animation);
					if (sprite != null)
					{
						Vector3 scale = new Vector3(sprite.rect.width, sprite.rect.height, 1) * sprite.pixelsPerUnit;
						Vector3 position = (Vector3)translations[i].Value + SpriteRendererSystem.GetPivotFromSprite(sprite);
						position.z = -animationData.renderingOrder * 0.01f;

						Material material = SpriteRendererSystem.GetMaterialForSprite(sprite);
						Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);

						Tint tint = SpriteRendererSystem.GetColorTint(entities[i]);
						SpriteRendererSystem.AddInstance(material, new SpriteRendererSystem.Instance(matrix, tint));
					}
					else
					{
						if (debug) Debug.Log("Sprite is null");
					}
				}
				else
				{
					Debug.LogWarning("Animation with ID " + animationData.animationID + " not found in the indexed Config");
				}
				EntityManager.SetComponentData<SpriteAnimationData>(entities[i], animationData);
			}
			entities.Dispose();
			animationRenderers.Dispose();
			translations.Dispose();
		}
		protected void RenderTR()
		{
			NativeArray<Entity> entities = animationRendererTR.ToEntityArray(Allocator.TempJob);
			NativeArray<SpriteAnimationData> animationRenderers = animationRendererTR.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<Translation> translations = animationRendererTR.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<Rotation> rotations = animationRendererTR.ToComponentDataArray<Rotation>(Allocator.TempJob);

			for (int i = 0; i < animationRenderers.Length; ++i)
			{
				SpriteAnimationData animationData = animationRenderers[i];
				if (animationData.play) animationData.currentTime += Time.deltaTime * animationData.speed; // Update animationtime

				SpriteAnimation animation;
				if (animations.TryGetValue(animationData.animationID, out animation))
				{
					if (animationData.destroyAfterPlay)
					{
						Debug.Log(animation.length);
						if (animationData.currentTime > animation.length)
						{
							EntityManager.AddComponentData(entities[i], new DestroyData());
							break;
						}
					}

					Sprite sprite = GetSpriteFromData(animationData, animation);
					if (sprite != null)
					{

						Material material = SpriteRendererSystem.GetMaterialForSprite(sprite);

						Vector3 scale = new Vector3(sprite.rect.width, sprite.rect.height, 1) * sprite.pixelsPerUnit;
						Vector3 position = (Vector3)translations[i].Value + SpriteRendererSystem.GetPivotFromSprite(sprite);
						position.z = -animationData.renderingOrder * 0.01f;

						Matrix4x4 matrix = Matrix4x4.TRS(position, rotations[i].Value, scale);

						Tint tint = SpriteRendererSystem.GetColorTint(entities[i]);
						SpriteRendererSystem.AddInstance(material, new SpriteRendererSystem.Instance(matrix, tint));
					}
				}
				EntityManager.SetComponentData<SpriteAnimationData>(entities[i], animationData);
			}
			entities.Dispose();
			animationRenderers.Dispose();
			translations.Dispose();
			rotations.Dispose();
		}
		protected void RenderTRS()
		{
			NativeArray<Entity> entities = animationRendererTRS.ToEntityArray(Allocator.TempJob);
			NativeArray<SpriteAnimationData> animationRenderers = animationRendererTRS.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<Translation> translations = animationRendererTRS.ToComponentDataArray<Translation>(Allocator.TempJob);
			NativeArray<Rotation> rotations = animationRendererTRS.ToComponentDataArray<Rotation>(Allocator.TempJob);
			NativeArray<Scale> scales = animationRendererTRS.ToComponentDataArray<Scale>(Allocator.TempJob);

			for (int i = 0; i < animationRenderers.Length; ++i)
			{
				SpriteAnimationData animationData = animationRenderers[i];
				if (animationData.play) animationData.currentTime += Time.deltaTime * animationData.speed; // Update animationtime

				SpriteAnimation animation;
				if (animations.TryGetValue(animationData.animationID, out animation))
				{
					if (animationData.destroyAfterPlay)
					{
						if (animationData.currentTime > animation.length)
						{
							EntityManager.AddComponentData(entities[i], new DestroyData());
							break;
						}
					}

					Sprite sprite = GetSpriteFromData(animationData, animation);
					if (sprite != null)
					{

						Vector3 size = new Vector3(sprite.rect.width, sprite.rect.height, 1) * sprite.pixelsPerUnit;
						Material material = SpriteRendererSystem.GetMaterialForSprite(sprite);

						Vector3 position = (Vector3)translations[i].Value + SpriteRendererSystem.GetPivotFromSprite(sprite);
						position.z = -animationData.renderingOrder * 0.01f;
						Quaternion rotation = rotations[i].Value;
						float scale = scales[i].Value;

						Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, size * scale);

						Tint tint = SpriteRendererSystem.GetColorTint(entities[i]);
						SpriteRendererSystem.AddInstance(material, new SpriteRendererSystem.Instance(matrix, tint));
					}
				}
				EntityManager.SetComponentData<SpriteAnimationData>(entities[i], animationData);
			}
			entities.Dispose();
			animationRenderers.Dispose();
			translations.Dispose();
			rotations.Dispose();
			scales.Dispose();
		}
		protected void RenderLtW()
		{
			NativeArray<Entity> entities = animationRendererLtW.ToEntityArray(Allocator.TempJob);
			NativeArray<SpriteAnimationData> animationRenderers = animationRendererLtW.ToComponentDataArray<SpriteAnimationData>(Allocator.TempJob);
			NativeArray<LocalToWorld> localToWorldDataArray = animationRendererLtW.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);

			for (int i = 0; i < animationRenderers.Length; ++i)
			{
				SpriteAnimationData animationData = animationRenderers[i];
				if (animationData.play) animationData.currentTime += Time.deltaTime * animationData.speed; // Update animationtime

				SpriteAnimation animation;
				if (animations.TryGetValue(animationData.animationID, out animation))
				{
					if (animationData.destroyAfterPlay)
					{
						if (animationData.currentTime > animation.length)
						{
							EntityManager.AddComponentData(entities[i], new DestroyData());
							break;
						}
					}

					Sprite sprite = GetSpriteFromData(animationData, animation);
					if (sprite != null)
					{
						Material material = SpriteRendererSystem.GetMaterialForSprite(sprite);

						#region Matrix
						DecomposedMatrix decMatrix = RenderUtility.DecomposeMatrix(localToWorldDataArray[i].Value);
						Vector3 position = (Vector3)decMatrix.position + SpriteRendererSystem.GetPivotFromSprite(sprite);
						position.z = -animationData.renderingOrder * 0.01f;
						Vector3 size = (Vector3)sprite.rect.size * sprite.pixelsPerUnit;

						// HACK: This is done because the local to world does not seem to use the rotation values as it does the translation
						if (EntityManager.HasComponent<Rotation>(entities[i]))
						{
							decMatrix.rotation = EntityManager.GetComponentData<Rotation>(entities[i]).Value;
						}

						Matrix4x4 matrix = Matrix4x4.TRS(position, decMatrix.rotation, size);
						#endregion

						Tint tint = SpriteRendererSystem.GetColorTint(entities[i]);
						SpriteRendererSystem.AddInstance(material, new SpriteRendererSystem.Instance(matrix, tint));
					}
				}
				EntityManager.SetComponentData<SpriteAnimationData>(entities[i], animationData);
			}
			entities.Dispose();
			animationRenderers.Dispose();
			localToWorldDataArray.Dispose();
		}

		public static SpriteAnimation GetAnimation(int animationID)
		{
			if (animations.ContainsKey(animationID)) return animations[animationID];
			return null;
		}

		public static Sprite GetSpriteFromData(SpriteAnimationData animationData, SpriteAnimation animation)
		{
			if (animationData.normalized)
			{
				return animation.GetSpriteFromNormalizedTime(animationData.currentTime);
			}
			else
			{
				return animation.GetSpriteFromTime(animationData.currentTime);
			}
		}
	}
}