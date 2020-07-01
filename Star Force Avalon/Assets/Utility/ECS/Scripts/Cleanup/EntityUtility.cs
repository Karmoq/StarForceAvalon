using KAR.ECS.Cleanup;
using Unity.Collections;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace KAR.ECS
{
	public class EntityUtility
	{
		public static EntityManager manager { get { return World.Active.EntityManager; } }

		#region General Component Utility
		public static void SetOrAddComponentData<T>(Entity entity, T component) where T : struct, IComponentData
		{
			if (!manager.HasComponent<T>(entity))
			{
				manager.AddComponentData<T>(entity, component);
			}
			else
			{
				manager.SetComponentData<T>(entity, component);
			}
		}

		public static void RemoveSafeComponentData<T>(Entity entity) where T : struct, IComponentData
		{
			if (manager.HasComponent<T>(entity))
			{
				manager.RemoveComponent<T>(entity);
			}
		}

		public static T GetOrAddComponentData<T>(Entity entity) where T : struct, IComponentData
		{
			if (manager.HasComponent<T>(entity))
			{
				return manager.GetComponentData<T>(entity);
			}
			else
			{
				T component = new T();
				manager.AddComponentData<T>(entity, component);
				return component;
			}
		}
		#endregion

		#region Archetypes
		private static EntityArchetype _emptyArchteype;
		public static EntityArchetype emptyArchetype
		{
			get
			{
				if (_emptyArchteype == null)
				{
					_emptyArchteype = World.Active.EntityManager.CreateArchetype(
						typeof(Translation),
						typeof(Rotation),
						typeof(Scale),
						typeof(LocalToWorld));
				}
				return _emptyArchteype;
			}
		}
		#endregion

		#region Empty
		public static Entity CreateEmpty()
		{
			Entity result = manager.CreateEntity();
			InitializeEmpty(result);
			return result;
		}
		public static void CreateEmpties(NativeArray<Entity> entities)
		{
			manager.Instantiate(CreateEmpty(), entities);
			for (int i = 0; i < entities.Length; ++i)
			{
				InitializeEmpty(entities[i]);
			}
		}

		public static void InitializeEmpty(Entity entity)
		{
			Translation translation = new Translation() { Value = Vector3.zero };
			SetOrAddComponentData(entity, translation);

			Rotation rotation = new Rotation() { Value = Quaternion.identity };
			SetOrAddComponentData(entity, rotation);

			Scale scale = new Scale() { Value = 1 };
			SetOrAddComponentData(entity, scale);

			LocalToWorld localToWorld = new LocalToWorld();
			SetOrAddComponentData(entity, localToWorld);
		}
		#endregion

		public static void SetParent(Entity parent, Entity child)
		{
			EntityManager manager = World.Active.EntityManager;

			Vector3 parentPosition = EntityUtility.GetGlobalPosition(parent);
			Vector3 childPosition = EntityUtility.GetGlobalPosition(parent);

			Vector3 diff = childPosition - parentPosition;
			SetOrAddComponentData(child, new Translation() { Value = diff });

			Quaternion rotation = GetOrAddComponentData<Rotation>(child).Value;

			Matrix4x4 matrix = Matrix4x4.TRS(Vector3.zero, rotation, Vector3.one);

			manager.AddComponentData(child, new LocalToParent() { Value = matrix });
			manager.AddComponentData(child, new LocalToWorld());
			manager.AddComponentData(child, new Parent() { Value = parent });
		}

		public static void DestroyWithChildren(Entity parent)
		{

			if (manager.HasComponent<Child>(parent))
			{
				var childBuffer = manager.GetBuffer<Child>(parent);
				NativeArray<Child> children = childBuffer.ToNativeArray(Allocator.TempJob);
				foreach (var child in children)
				{
					DestroyWithChildren(child.Value);
				}
				children.Dispose();
			}

			manager.AddComponentData(parent, new DestroyData());
		}

		public static Vector3 GetGlobalPosition(Entity entity)
		{
			if (manager.HasComponent<LocalToWorld>(entity))
			{
				return manager.GetComponentData<LocalToWorld>(entity).Position;
			}
			else if (manager.HasComponent<Translation>(entity))
			{
				return manager.GetComponentData<Translation>(entity).Value;
			}
			return Vector3.zero;
		}

		public static Entity CreateFromPrefab(GameObject prefab)
		{
			Entity prefabEntity = GameObjectConversionUtility.ConvertGameObjectHierarchy(prefab, World.Active);

			Entity result = manager.Instantiate(prefabEntity);
			manager.DestroyEntity(prefabEntity);
			return result;
		}

		public static void KillAllEntities()
		{
			NativeArray<Entity> allEntities = manager.GetAllEntities(Allocator.TempJob);
			manager.DestroyEntity(allEntities);
			allEntities.Dispose();
		}

		public static void SetName(Entity entity, string name)
		{
#if UNITY_EDITOR
			manager.SetName(entity, name);
#endif
		}
	}
}