using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TriggerActionSystem
{
	public class TASDatabase : ScriptableObject
	{
		/// <summary> A list of all triggers in this database </summary>
		public List<Trigger> triggers = new List<Trigger>();
		/// <summary> A list of all sequences in this database, including groups </summary>
		public List<Sequence> sequences = new List<Sequence>();

		/// <summary> A list of all sequences that are in groups </summary>
		public List<Sequence> groupedSequences = new List<Sequence>();
		/// <summary> A list of all root sequences (Both groups and standalones) </summary>
		public List<Sequence> rootSequences = new List<Sequence>();

#if UNITY_EDITOR
		#region Trigger
		[ContextMenu("Create Trigger")]
		public Trigger CreateTrigger()
		{
			Trigger newTrigger = CreateInstance<Trigger>();
			newTrigger.name = "New Trigger";
			newTrigger.database = this;

			triggers.Add(newTrigger);

			AssetDatabase.AddObjectToAsset(newTrigger, this);
			AssetDatabase.SaveAssets();
			return newTrigger;
		}

		public void DeleteTrigger(Trigger trigger)
		{
			foreach (Sequence sequence in trigger.GetSequences())
			{
				sequence.RemoveTrigger(trigger);
				EditorUtility.SetDirty(sequence);
			}
			triggers.Remove(trigger);

			AssetDatabase.RemoveObjectFromAsset(trigger);
			EditorUtility.SetDirty(this);

			DestroyImmediate(trigger);
			AssetDatabase.SaveAssets();
		}
		#endregion

		#region Sequence
		[ContextMenu("Create Sequence")]
		public Sequence CreateSequence()
		{
			Sequence newSequence = CreateInstance<Sequence>();
			newSequence.name = "New Sequence";
			newSequence.database = this;

			sequences.Add(newSequence);

			AssetDatabase.AddObjectToAsset(newSequence, this);
			AssetDatabase.SaveAssets();
			return newSequence;
		}

		public void DeleteSequence(Sequence sequence)
		{
			foreach (Action action in sequence.GetActions())
			{
				AssetDatabase.RemoveObjectFromAsset(action);
			}

			foreach (Trigger trigger in sequence.GetTriggers())
			{
				trigger.RemoveSequence(sequence);
				EditorUtility.SetDirty(trigger);
			}

			sequences.Remove(sequence);
			if (rootSequences.Contains(sequence)) rootSequences.Remove(sequence);
			if (groupedSequences.Contains(sequence))
			{
				groupedSequences.Remove(sequence);
				foreach (SequenceGroup group in rootSequences)
				{
					if (group.GetSequences().Contains(sequence))
					{
						group.RemoveSequence(sequence);
					}
				}
			}

			AssetDatabase.RemoveObjectFromAsset(sequence);
			EditorUtility.SetDirty(this);

			DestroyImmediate(sequence);
			AssetDatabase.SaveAssets();
		}

		[ContextMenu("Create ActionSequenceGroup")]
		public SequenceGroup CreateSequenceGroup()
		{
			SequenceGroup newSequenceGroup = CreateInstance<SequenceGroup>();
			newSequenceGroup.name = "New Sequence Group";
			newSequenceGroup.database = this;
			sequences.Add(newSequenceGroup);

			AssetDatabase.AddObjectToAsset(newSequenceGroup, this);
			AssetDatabase.SaveAssets();
			return newSequenceGroup;
		}
		#endregion

		public T CreateAction<T>(Sequence sequence) where T : Action
		{
			T result = ScriptableObject.CreateInstance<T>();
			result.name = result.displayName;
			sequence.AddAction(result);
			result.sequence = sequence;

			AssetDatabase.SaveAssets();
			return result;
		}

		public Action CreateAction(Sequence sequence, Type type, int index = -1)
		{
			Action result = ScriptableObject.CreateInstance(type) as Action;
			if (result == null) return null;
			result.name = result.displayName;
			if (index == -1)
			{
				sequence.AddAction(result);
			}
			else
			{
				sequence.InsertAction(result, index);
			}
			result.sequence = sequence;
			AssetDatabase.SaveAssets();
			return result;
		}

		[ContextMenu("Copy")]
		public TASDatabase Copy()
		{
			return KAR.Utility.ScriptableObjectUtility.CreateCopy<TASDatabase>(this);
		}
#endif
	}
}