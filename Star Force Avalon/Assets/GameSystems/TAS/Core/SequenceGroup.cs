using System.Collections;
using System.Collections.Generic;
using KAR.Utility;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace TriggerActionSystem
{
	public class SequenceGroup : Sequence
	{
		[SerializeField] private List<Sequence> sequences = new List<Sequence>();
		public List<Sequence> GetSequences() => sequences;
		public Mode mode;
		public enum Mode
		{
			Sequence,
			Parallel,
			OneRandom
		}

		public override IEnumerator Execute()
		{
			if (CheckMandatoryConditions())
			{
				switch (mode)
				{
					case Mode.Sequence:
						yield return ExecuteSequence();
						break;
					case Mode.Parallel:
						ExecuteParallel();
						break;
					case Mode.OneRandom:
						ExecuteOneRandom();
						break;
				}
			}
			if (false) yield return null;
		}

		private IEnumerator ExecuteSequence()
		{
			if (debug) Debug.Log("Started Sequence Group in Sequence Mode");

			foreach (Sequence sequence in sequences)
			{
				yield return sequence.Execute();
			}
		}

		private void ExecuteParallel()
		{
			if (debug) Debug.Log("Started Sequence Group in Sequence Mode");
			foreach (Sequence sequence in sequences)
			{
				CoroutineHandler.StartNew(sequence.Execute());
			}
		}

		private void ExecuteOneRandom()
		{
			if (debug) Debug.Log("Starte one Random Sequence");
			if (sequences.Count > 0)
			{
				int rand = Random.Range(0, sequences.Count - 1);
				CoroutineHandler.StartNew(sequences[rand].Execute());
			}
		}

		#region Editor 
#if UNITY_EDITOR
		#region Data
		public void AddSequence(Sequence sequence)
		{
			sequences.Add(sequence);
			UnityEditor.EditorUtility.SetDirty(this);
		}

		public void RemoveSequence(Sequence sequence)
		{
			if (sequences.Contains(sequence))
			{
				sequences.Remove(sequence);
				UnityEditor.EditorUtility.SetDirty(this);
			}
		}

		//TODO: THIS IS VERY HACKY AND SHOULD NOT BE NECESSARY
		public void CleanupSequences()
		{
			sequences.RemoveAll(x => x == null);
		}
		#endregion

		#region Visualization
		public override void DrawInGUI()
		{
			using (var background = new EditorGUILayout.VerticalScope(GUILib.Style("Sequence/Background")))
			{
				GUI.Box(background.rect, "", GUILib.Style("Sequence/Background"));
				GUI.backgroundColor = Color.white;
				ProcessEvents(background.rect);

				using (new EditorGUILayout.HorizontalScope())
				{
					using (new EditorGUILayout.VerticalScope(GUILayout.MaxWidth(300)))
					{
						using (new EditorGUILayout.HorizontalScope())
						{
							GUI.SetNextControlName("TextField");
							string _name = EditorGUILayout.TextField(name, GUILib.Style("Sequence/Header"));
							if (_name != name)
							{
								name = _name;
								EditorUtility.SetDirty(this);
							}
							if (Event.current.control && GUI.GetNameOfFocusedControl() != "TextField")
							{
								if (GUILayout.Button("Delete", GUILib.Style("Sequence/DeleteButton")))
								{
									database.DeleteSequence(this);
								}
							}
						}

						mode = (SequenceGroup.Mode)EditorGUILayout.EnumPopup(mode, GUILib.Style("SequenceGroup/Popup"));

						DrawMandatoryConditions();
					}

					using (new EditorGUILayout.VerticalScope())
					{
						foreach (Sequence sequence in GetSequences())
						{
							if (sequence == null)
							{
								CleanupSequences();
								break;
							}
							sequence.DrawInGUI();
						}

						if (GUILayout.Button("Add Sequence", GUILib.Style("Sequence/AddButton")))
						{
							AddSequence(database.CreateSequence());
						}
					}
				}
			}
		}
		#endregion
#endif
		#endregion
	}
}