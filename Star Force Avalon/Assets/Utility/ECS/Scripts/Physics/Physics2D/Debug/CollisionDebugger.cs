using UnityEngine;

namespace KAR.ECS.Physics
{
	public class CollisionDebugger : MonoBehaviour
	{

		public Mesh sphere;
		public Material collisionPointMaterial;
		public Material colliderMaterial;


		private void Awake()
		{
			DontDestroyOnLoad(this);
		}

		public void Update()
		{
			if (sphere != null)
			{
				foreach (CollisionDetectionSystem.Collision collision in CollisionDetectionSystem.collisions)
				{

					Matrix4x4 matrix = Matrix4x4.TRS(collision.point, Quaternion.identity, Vector3.one * 5);

					Graphics.DrawMesh(sphere, matrix, collisionPointMaterial, 0);
				}

				foreach (var collider in CollisionDetectionSystem.colliders)
				{
					Matrix4x4 matrix = Matrix4x4.TRS(collider.position, Quaternion.identity, collider.rect.size);

					Graphics.DrawMesh(RenderUtility.Quad, matrix, colliderMaterial, 0);
				}
			}
		}
	}
}