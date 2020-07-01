using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

namespace KAR.ECS
{
	[CreateAssetMenu(fileName = "New EntityPrefab", menuName = "Assets/EntityPrefabs/Entity Prefab")]
	public class EntityPrefab : SerializedScriptableObject
	{
		public GameObject gameObject;

		public virtual Entity Instantiate()
		{
			Entity result = PrefabManager.Instantiate(this);
			return result;
		}

		public virtual Entity Instantiate(Vector3 position)
		{
			Entity result = Instantiate();
			EntityUtility.SetOrAddComponentData(result, new Translation() { Value = position });
			return result;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		protected virtual void OnCreate()
		{

		}
	}
}