using System.Collections;
using System.Collections.Generic;
using TriggerActionSystem;
using UnityEngine;

namespace StarForce.Level.TAS
{
	public class ForceChunk : Action
	{
		public Chunk chunk;
		public int layer = 0;

		public override string displayName => ("Force Chunk " + (chunk != null ? chunk.name : ""));

		public override void Execute()
		{
			if (chunk == null) return;
			ParallaxLayerTiled parallaxLayer = ParallaxController.singleton.GetTiledLayer(layer);
			if (parallaxLayer != null)
			{
				parallaxLayer.priorityChunks.Enqueue(chunk);
			}
		}
	}
}