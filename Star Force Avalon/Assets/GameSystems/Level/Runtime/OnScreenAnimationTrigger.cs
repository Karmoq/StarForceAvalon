using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class OnScreenAnimationTrigger : MonoBehaviour
{

	public Animator animator;
	public Tilemap tilemap;
	public float cameraLeft;
	public void Awake()
	{
		animator = GetComponent<Animator>();
		tilemap = GetComponent<Tilemap>();
	}

	public void Update()
	{
		if (animator == null) return;
		if (tilemap.CellToWorld(tilemap.cellBounds.min).x < cameraLeft)
		{
			animator.SetTrigger("isOnScreen");
		}
	}
}