// #define JOBSYSTEM
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;
using static KAR.ECS.RenderUtility;

namespace KAR.ECS.Physics
{
#if !JOBSYSTEM
	[UpdateInGroup(typeof(SimulationSystemGroup))]
	public class CollisionDetectionSystem : ComponentSystem
	{
		public static bool debug = false;
		public EntityQuery colliderQueryT;
		public EntityQuery colliderQueryLtW;
		protected override void OnCreate()
		{
			colliderQueryT = GetEntityQuery(
				new EntityQueryDesc()
				{
					All = new ComponentType[] { typeof(RectColliderData), typeof(Translation) },
					None = new ComponentType[] { typeof(LocalToWorld) }
				}
			);

			colliderQueryLtW = GetEntityQuery(
				new EntityQueryDesc()
				{
					All = new ComponentType[] { typeof(RectColliderData), typeof(Translation), typeof(LocalToWorld) },
					None = new ComponentType[] { }
				}
			);
		}

		public struct Collision
		{
			public Entity collider;
			public Entity collidee;
			public EdgeCollider2D edgeCollidee;
			public Vector3 point;
		}

		public static readonly List<Collision> collisions = new List<Collision>();
		public static EdgeCollider2D[] edgeColliders = new EdgeCollider2D[0];

		public struct CollisionMember
		{
			public Entity entity;
			public Vector3 position;
			public Rect rect;
		}

		public static readonly List<CollisionMember> colliders = new List<CollisionMember>();
		protected override void OnUpdate()
		{
			colliders.Clear();
			collisions.Clear();

			CollectTranslationColliders();
			CollectLocalToWorldColliders();

			CalculateCollisions();
		}

		private void CollectTranslationColliders()
		{
			NativeArray<Entity> entities = colliderQueryT.ToEntityArray(Allocator.TempJob);
			NativeArray<RectColliderData> rectColliders = colliderQueryT.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<Translation> translations = colliderQueryT.ToComponentDataArray<Translation>(Allocator.TempJob);

			for (int i = 0; i < entities.Length; i++)
			{
				if (rectColliders[i].deactivated) continue;

				colliders.Add(new CollisionMember()
				{
					entity = entities[i],
					position = translations[i].Value,
					rect = GetRect(rectColliders[i], translations[i])
				});

			}

			rectColliders.Dispose();
			translations.Dispose();
			entities.Dispose();
		}

		private void CollectLocalToWorldColliders()
		{
			NativeArray<Entity> entityArray = colliderQueryLtW.ToEntityArray(Allocator.TempJob);
			NativeArray<LocalToWorld> localToWorldArray = colliderQueryLtW.ToComponentDataArray<LocalToWorld>(Allocator.TempJob);
			NativeArray<RectColliderData> rectColliderArray = colliderQueryLtW.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			for (int i = 0; i < entityArray.Length; i++)
			{
				Entity entity = entityArray[i];
				LocalToWorld localToWorld = localToWorldArray[i];
				RectColliderData rectCollider = rectColliderArray[i];

				if (rectCollider.deactivated) continue;

				DecomposedMatrix decMatrix = RenderUtility.DecomposeMatrix(localToWorld.Value);

				colliders.Add(new CollisionMember()
				{
					entity = entity,
					position = decMatrix.position,
					rect = GetRect(rectCollider.position + (Vector2)(Vector3)decMatrix.position, rectCollider.size)
				});
			}
			entityArray.Dispose();
			localToWorldArray.Dispose();
			rectColliderArray.Dispose();
		}

		private void CalculateCollisions()
		{
			for (int a = 0; a < colliders.Count; ++a)
			{
				var colliderA = colliders[a];
				Rect rectA = colliderA.rect;

				if (debug)
				{
					Matrix4x4 matrix = Matrix4x4.TRS((Vector3)rectA.center,
						Quaternion.identity,
						rectA.size
					);
					Graphics.DrawMesh(RenderUtility.Quad, matrix, null, 0);
				}

				int collisionCount = 0;

				#region Collide With other rectColliders
				for (int b = 0; b < colliders.Count; b++)
				{
					if (b == a) continue;
					var colliderB = colliders[b];
					Rect rectB = colliderB.rect;

					if (rectA.Overlaps(rectB))
					{
						Vector3 position = GetClosestPoint(rectA.position, rectB);

						Collision collision = new Collision()
						{
							collider = colliderA.entity,
							collidee = colliderB.entity,
							point = position
						};
						collisions.Add(collision);
						collisionCount++;
					}
				}
				#endregion

				#region Collide with Edges
				foreach (EdgeCollider2D edgeCollider in edgeColliders)
				{
					if (edgeCollider == null) continue;
					Vector2 closestPoint = edgeCollider.ClosestPoint(rectA.center);
					if (rectA.Contains(closestPoint))
					{
						collisionCount++;
						collisions.Add(new Collision()
						{
							collider = colliderA.entity,
							edgeCollidee = edgeCollider,
							point = closestPoint
						});
					}

					if (debug)
					{
						Vector3 point = closestPoint;
						Matrix4x4 matrix1 = Matrix4x4.TRS(point + Vector3.forward * -10, Quaternion.identity, Vector3.one * 10);
						Graphics.DrawMesh(RenderUtility.Quad, matrix1, null, 0);

						Vector3 point2 = rectA.center;
						Matrix4x4 matrix2 = Matrix4x4.TRS(point2 + Vector3.forward * -10, Quaternion.identity, Vector3.one * 5);
						Graphics.DrawMesh(RenderUtility.Quad, matrix2, null, 0);
					}
				}
				#endregion

				RectColliderData rectColliderData = EntityManager.GetComponentData<RectColliderData>(colliderA.entity);
				rectColliderData.collisionCount = collisionCount;
				EntityManager.SetComponentData<RectColliderData>(colliderA.entity, rectColliderData);
			}
		}

		public static List<Collision> GetCollisions(Entity collider)
		{
			List<Collision> result = new List<Collision>();
			foreach (var collision in collisions)
			{
				if (collision.collider.Index == collider.Index)
				{
					result.Add(collision);
				}
			}
			return result;
		}

		#region Utility Functions
		public static Rect GetRect(RectColliderData rectCollider, Translation translation)
		{
			Rect result = new Rect();
			result.size = rectCollider.size;
			result.center = new Vector2(translation.Value.x, translation.Value.y) + rectCollider.position;
			return result;
		}
		public static Rect GetRect(Vector2 position, Vector2 size, Translation translation)
		{
			Rect result = new Rect();
			result.size = size;
			result.center = new Vector2(translation.Value.x, translation.Value.y) + position;
			return result;
		}

		public static Rect GetRect(Vector2 position, Vector2 size)
		{
			Rect result = new Rect();
			result.size = size;
			result.center = position;
			return result;
		}

		public static Vector2 GetClosestPoint(Vector2 position, Rect rect)
		{
			Vector2 closestPoint = new Vector2();
			closestPoint.x = Mathf.Clamp(position.x, rect.xMin, rect.xMax);
			closestPoint.y = Mathf.Clamp(position.y, rect.yMin, rect.yMax);
			return closestPoint;
		}

		public static bool CircleOverlapsWithRect(Vector2 circlePosition, float circleRadius, Rect rect)
		{
			// Find the closest point
			Vector2 closestPoint = new Vector2();
			closestPoint.x = Mathf.Clamp(circlePosition.x, rect.xMin, rect.xMax);
			closestPoint.y = Mathf.Clamp(circlePosition.y, rect.yMin, rect.yMax);

			// Compare squared distances (we dont need the expensive exact magnitude, we only need a comparision)
			float distanceSqr = (circlePosition - closestPoint).sqrMagnitude;
			return distanceSqr < (circleRadius * circleRadius);
		}

		#endregion
	}

#else

	public class CollisionDetectionSystem : JobComponentSystem
	{
		public EntityQuery rectColliderQuery;
		protected override void OnCreate()
		{
			rectColliderQuery = GetEntityQuery(typeof(RectColliderData), typeof(Translation));
		}

		public struct Collision
		{
			public RectColliderData collider;
			public RectColliderData collidee;
		}

		public List<Collision> collisions = new List<Collision>();

		public struct CheckCollisionsJob : IJob
		{
			[ReadOnly] public RectColliderData rectCollider;
			[ReadOnly] public Translation translation;
			[ReadOnly] public NativeSlice<RectColliderData> rectColliders;
			[ReadOnly] public NativeSlice<Translation> translations;
			[WriteOnly] public NativeArray<Collision> collisions;
			public void Execute()
			{
				Rect rectA = new Rect(
					rectCollider.position.x + translation.Value.x,
					rectCollider.position.y + translation.Value.y,
					rectCollider.size.x,
					rectCollider.size.y
				);

				for (int i = 0; i < rectColliders.Length; ++i)
				{
					Rect rectB = new Rect(
						rectColliders[i].position.x + translations[i].Value.x,
						rectColliders[i].position.y + translations[i].Value.y,
						rectColliders[i].size.x,
						rectColliders[i].size.y
					);
					if (rectA.Overlaps(rectB))
					{
						Debug.Log("Overlapped: " + rectA + " - " + rectB);
					}
				}
			}
		}

		protected override JobHandle OnUpdate(JobHandle inputDeps)
		{
			Dictionary<JobHandle, CheckCollisionsJob> jobs = new Dictionary<JobHandle, CheckCollisionsJob>();

			NativeArray<RectColliderData> rectColliders = rectColliderQuery.ToComponentDataArray<RectColliderData>(Allocator.TempJob);
			NativeArray<Translation> translations = rectColliderQuery.ToComponentDataArray<Translation>(Allocator.TempJob);

			for (int i = 0; i < rectColliders.Length - 1; ++i)
			{
				CheckCollisionsJob job = new CheckCollisionsJob()
				{
					rectCollider = rectColliders[i],
						translation = translations[i],
						rectColliders = rectColliders.Slice(i + 1),
						translations = translations.Slice(i + 1),
						collisions = new NativeArray<Collision>(translations.Length, Allocator.TempJob)
				};

				JobHandle handle = job.Schedule(inputDeps);

				jobs.Add(handle, job);
			}

			rectColliders.Dispose();
			translations.Dispose();

			collisions.Clear();
			foreach (var entry in jobs)
			{
				entry.Key.Complete();

				collisions.AddRange(entry.Value.collisions);
				entry.Value.collisions.Dispose();
			}
			return inputDeps;
		}
	}

#endif
}