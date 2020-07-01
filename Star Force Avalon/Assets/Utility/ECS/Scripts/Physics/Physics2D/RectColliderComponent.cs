using Unity.Entities;
using UnityEngine;

namespace KAR.ECS.Physics
{
	[System.Serializable]
	public struct RectColliderData : IComponentData
	{
		public Vector2 position;
		public Vector2 size;
		public bool isTrigger;
		public bool deactivated;
		public int collisionCount;
	}

	public class RectColliderComponent : ComponentDataProxy<RectColliderData>
		{
			public void OnDrawGizmos()
			{
				Gizmos.color = Color.green;
				if (Value.deactivated) Gizmos.color = new Color(0, 0.5f, 0, 1);

				Vector3 position = transform.position + (Vector3) Value.position;
				Vector3 scale = Value.size;
				Gizmos.DrawWireMesh(RenderUtility.Quad, position, Quaternion.identity, scale);
			}
		}
}