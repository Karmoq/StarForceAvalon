using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace StarForce.Level
{
	public class ParallaxLayer : MonoBehaviour
	{
		public float multiplier = 1;
		public bool isMainLayer { get { return ParallaxController.singleton.mainLayer == this; } }

		protected virtual void Awake() { }
		protected virtual void Start() { }
		protected virtual void Update()
		{
			Vector2 direction = ParallaxController.singleton.mainLayer.GetDirection().normalized;
			transform.position -= new Vector3(direction.x, direction.y, 0) * ParallaxController.singleton.speed * multiplier * Time.deltaTime;
		}

		public virtual Vector2 GetDirection() { return Vector2.zero; }
	}
}