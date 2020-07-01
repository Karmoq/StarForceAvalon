using System.Collections;
using System.Collections.Generic;
using KAR.Systems;
using Sirenix.OdinInspector;
using StarForce.Dialogue.Cutscenes;
using StarForce.Ships.Player;
using StarForce.Sound;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StarForce.Dialogue
{
	public class DialogueController : MonoBehaviour
	{
		#region Singleton
		private static DialogueController _singleton;
		public static DialogueController singleton
		{
			get
			{
				if (_singleton == null) _singleton = GameObject.FindObjectOfType<DialogueController>();
				return _singleton;
			}
		}
		#endregion

		public bool debug = false;

		public Animator animator;
		public TMP_Text text;

		public GameObject leftCharacterBox;
		public Image leftCharacterImage;
		public GameObject rightCharacterBox;
		public Image rightCharacterImage;

		public static Dictionary<int, InputSetting> inputSettings;

		[FoldoutGroup("Text")] public float charactersPerSecond;

		private void Awake()
		{
			if (animator == null) animator = GetComponent<Animator>();
			if (text == null) text = GetComponentInChildren<TMP_Text>();
			inputSettings = Config.GetIndexSettings<InputSetting>();
		}

		public IEnumerator PlayDialogue(Dialogue dialogue)
		{
			text.text = "";
			animator.SetBool("Open", true);
			AkSoundEngine.PostEvent("Dialogue_Duck_On", SoundManager.musicObject);

			yield return new WaitForSeconds(1);

			if (debug) Debug.Log("Started playing Dialogue " + dialogue, dialogue);

			foreach (DialogueLine line in dialogue.lines)
			{
				if (debug) Debug.Log("Set Line to " + line, line);

				if (line.cutsceneAnimation != null)
				{
					CutsceneController.PlayCutscene(line.cutsceneAnimation, line.actor.spritePosition);
					Actor.SpritePosition otherside = line.actor.spritePosition == Actor.SpritePosition.Right ? Actor.SpritePosition.Left : Actor.SpritePosition.Right;
					CutsceneController.StopCutscene(otherside);
				}
				else
				{
					SetActorSprite(line);
				}

				if (!string.IsNullOrEmpty(dialogue.soundEventName))
				{
					AkSoundEngine.PostEvent(dialogue.soundEventName, SoundManager.voiceLineObject);
				}

				yield return StartCoroutine(PlayText(line));

				if (!string.IsNullOrEmpty(line.musicEventName))
				{
					AkSoundEngine.PostEvent(line.musicEventName, SoundManager.musicObject);
				}

				if (line.time == -1) // If the line is user controlled
				{
					while (Continue() == false)
					{
						yield return null;
					}
				}
				else
				{
					yield return new WaitForSeconds(line.time);
				}
			}

			CutsceneController.CloseCutscenes();
			animator.SetBool("Open", false);
			AkSoundEngine.PostEvent("Dialogue_Duck_Off", SoundManager.musicObject);
		}

		private IEnumerator PlayText(DialogueLine line)
		{
			yield return null; // we need to wait a frame to prevent immediate skipping
			if (charactersPerSecond == 0)
			{
				text.text = line.text;
				yield return null;
			}
			else
			{
				for (float chars = 0; chars < line.text.Length; chars += Time.deltaTime * charactersPerSecond)
				{
					if (line.time == -1 && Continue()) // Line is user controlled and the user pressed continue
					{
						chars = line.text.Length;
						text.text = line.text;
						break;
					}

					chars = Mathf.Clamp(chars, 0, line.text.Length);
					text.text = line.text.Substring(0, (int)chars);

					yield return null;
				}
				text.text = line.text;
			}

		}

		public static bool continued = false;
		public static bool Continue()
		{
			foreach (InputSetting inputSetting in inputSettings.Values)
			{
				if (IsAxisAvailable(inputSetting.continueButton))
				{
					if (Input.GetAxis(inputSetting.continueButton) > 0 && !continued)
					{
						continued = true;
						return true;
					}
					else if (Input.GetAxis(inputSetting.continueButton) == 0)
					{
						continued = false;
					}
				}

				if (Input.GetKeyDown(inputSetting.continueKey))
				{
					return true;
				}
			}
			if (TouchInput.touchContinue)
			{
				TouchInput.touchContinue = false;
				return true;
			}
			return false;
		}

		private static bool IsAxisAvailable(string axis)
		{
			try
			{
				Input.GetAxis(axis);
				return true;
			}
			catch
			{
				return false;
			}
		}
		private void SetActorSprite(DialogueLine line)
		{
			leftCharacterBox.SetActive(line.actor.spritePosition == Actor.SpritePosition.Left);
			rightCharacterBox.SetActive(line.actor.spritePosition == Actor.SpritePosition.Right);

			if (line.actor.spritePosition == Actor.SpritePosition.Right)
			{
				singleton.rightCharacterImage.sprite = line.actor.sprite;
			}
			else
			{
				singleton.leftCharacterImage.sprite = line.actor.sprite;
			}
		}

		public static void SetDialogueLine(DialogueLine line)
		{
			singleton.animator.SetBool("Open", line != null);

			if (line == null) return;

			singleton.text.text = line.text;

		}

	}
}