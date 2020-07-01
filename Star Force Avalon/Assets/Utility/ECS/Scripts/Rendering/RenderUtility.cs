using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Rendering;
using UnityEngine;

namespace KAR.ECS
{
	public class RenderUtility : EntityUtility
	{

		#region Mesh
		#region Quad
		private static Mesh _quad;
		public static Mesh Quad
		{
			get
			{
				if (_quad == null)
				{
					_quad = new Mesh();
					_quad.vertices = new Vector3[]
					{
						(Vector3.left + Vector3.up) * 0.5f,
						(Vector3.right + Vector3.up) * 0.5f,
						(Vector3.right + Vector3.down) * 0.5f,
						(Vector3.left + Vector3.down) * 0.5f
					};

					_quad.triangles = new int[]
					{
						0,
						2,
						3,
						0,
						1,
						2
					};
					_quad.uv = new Vector2[]
					{
						Vector2.up,
							Vector2.one,
							Vector2.right,
							Vector2.zero
					};

					_quad.RecalculateNormals();
					_quad.RecalculateBounds();
					_quad.RecalculateTangents();
					_quad.Optimize();

				}
				return _quad;
			}
		}
		#endregion

		/// <summary> Adds or sets a RenderMesh to an entity </summary>
		public static void AddMesh(Entity entity, Mesh _mesh, Material _material)
		{
			RenderMesh renderMesh = new RenderMesh()
			{
				mesh = _mesh,
				material = _material
			};
			if (!manager.HasComponent<RenderMesh>(entity))
			{
				manager.AddSharedComponentData<RenderMesh>(entity, renderMesh);
			}
			else
			{
				manager.SetSharedComponentData<RenderMesh>(entity, renderMesh);
			}
		}

		/// <summary> Adds or sets a RenderMesh to an array of entities </summary>
		public static void AddMesh(NativeArray<Entity> entities, Mesh _mesh, Material _material)
		{
			RenderMesh renderMesh = new RenderMesh()
			{
				mesh = _mesh,
				material = _material
			};

			for (int i = 0; i < entities.Length; ++i)
			{
				if (!manager.HasComponent<RenderMesh>(entities[i]))
				{
					manager.AddSharedComponentData<RenderMesh>(entities[i], renderMesh);
				}
				else
				{
					manager.SetSharedComponentData<RenderMesh>(entities[i], renderMesh);
				}
			}
		}

		#endregion

		#region Matrices
		public static DecomposedMatrix DecomposeMatrix(Matrix4x4 matrix)
		{
			DecomposedMatrix result;
			// Position
			float4 thirdColumn = matrix.GetColumn(3);
			result.position = new float3(thirdColumn.x, thirdColumn.y, thirdColumn.z);

			// Rotation
			// we're checking this to prevent the "Looking direction was zero" warning
			if ((Vector3)matrix.GetColumn(2) == Vector3.zero && (Vector3)matrix.GetColumn(1) == Vector3.zero)
			{
				result.rotation = Quaternion.identity;
			}
			else
			{
				result.rotation = Quaternion.LookRotation(matrix.GetColumn(2), matrix.GetColumn(1));
			}

			// Scale
			result.scale = new Vector3(
				matrix.GetColumn(0).magnitude,
				matrix.GetColumn(1).magnitude,
				matrix.GetColumn(2).magnitude
			);
			return result;
		}
		public struct DecomposedMatrix
		{
			public float3 position;
			public quaternion rotation;
			public float3 scale;
		}
		#endregion
	}
}