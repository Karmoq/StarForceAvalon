using System.Collections.Generic;
using Sirenix.OdinInspector;
using StarForce.Encounters;
using TriggerActionSystem;
using UnityEngine;


namespace StarForce.Level
{

	[CreateAssetMenu(fileName = "New LevelData", menuName = "Assets/LevelData")]
	public class LevelData : SerializedScriptableObject
	{
		public TASDatabase TASController;

		public List<Encounter> encounters = new List<Encounter>();
		public List<ChunkCollection> collections = new List<ChunkCollection>();
		public List<Dialogue.Dialogue> dialogue = new List<Dialogue.Dialogue>();

		public bool debug = false;
		private void Awake()
		{
			if (debug) Debug.Log("Loaded " + this);
		}
	}
}