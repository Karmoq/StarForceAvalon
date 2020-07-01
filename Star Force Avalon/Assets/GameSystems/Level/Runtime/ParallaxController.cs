using System.Collections;
using System.Collections.Generic;
using KAR.ECS.Physics;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.U2D;

namespace StarForce.Level
{
	public class ParallaxController : MonoBehaviour
	{
		#region singleton
		private static ParallaxController _singleton;
		public static ParallaxController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<ParallaxController>();
				return _singleton;
			}
		}
		#endregion
		[SerializeField] private float targetSpeed = 10;
		public float currentSpeed = 0;
		public Vector2 direction
		{
			get
			{
				if (mainLayer != null)
				{
					return mainLayer.GetDirection().normalized;
				}
				else
				{
					return Vector2.right;
				}
			}
		}
		public float speed
		{
			get { return currentSpeed; }
			set { targetSpeed = value; }
		}
		public Vector3 velocity
		{
			get
			{
				return direction * currentSpeed;
			}
		}
		public float acceleration = 10;

		public ParallaxLayerTiled mainLayer;
		public ParallaxLayerTiled GetTiledLayer(int index)
		{
			ParallaxLayerTiled[] layers = GetComponentsInChildren<ParallaxLayerTiled>(true);
			if (index > 0 && index < layers.Length)
			{
				return layers[index];
			}
			return null;
		}

		private Grid _grid;
		public Grid grid
		{
			get
			{
				if (_grid == null) _grid = GetComponent<Grid>();
				if (_grid == null) _grid = gameObject.AddComponent<Grid>();
				return _grid;
			}
		}
		private void Update()
		{
			currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime); /// Accelerate or decelerate to the target speed
			CollisionDetectionSystem.edgeColliders = transform.GetComponentsInChildren<EdgeCollider2D>();
		}

	}
}