using System.Collections;
using UnityEngine;

namespace StarForce.Dialogue.Cutscenes
{
	public class CutsceneController : MonoBehaviour
	{
		#region Singleton
		private static CutsceneController _singleton;
		public static CutsceneController singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<CutsceneController>();
				return _singleton;
			}
		}
		#endregion
		public static bool debug = false;

		public float speed = 2;

		public AnimatorOverrideController animatorOverrider;
		public RectTransform leftParent;
		public RectTransform leftRect;
		public Animator leftAnimator;
		public RectTransform rightParent;
		public RectTransform rightRect;
		public Animator rightAnimator;

		private void Awake() { }

		public static void PlayCutscene(AnimationClip clip, Actor.SpritePosition side)
		{
			singleton.StartCoroutine(singleton.OpenPanel(side));

			string name = side == Actor.SpritePosition.Right ? "Right Anim" : "Left Anim";
			singleton.animatorOverrider[name] = clip;
			if (debug) Debug.Log(singleton.animatorOverrider.overridesCount);

			Animator animator = side == Actor.SpritePosition.Right ? singleton.rightAnimator : singleton.leftAnimator;

			animator.enabled = true;
			animator.Play(name, 0, 0);
		}

		public static void StopCutscene(Actor.SpritePosition side)
		{
			Animator animator = side == Actor.SpritePosition.Right ? singleton.rightAnimator : singleton.leftAnimator;
			animator.enabled = false;
		}

		public static void CloseCutscenes()
		{
			singleton.StopAllCoroutines();
			singleton.StartCoroutine(singleton.ClosePanel(Actor.SpritePosition.Left));
			singleton.StartCoroutine(singleton.ClosePanel(Actor.SpritePosition.Right));
		}

		private IEnumerator OpenPanel(Actor.SpritePosition side)
		{
			RectTransform parentTransform = side == Actor.SpritePosition.Right ? rightParent : leftParent;
			RectTransform animTransform = side == Actor.SpritePosition.Right ? rightRect : leftRect;

			Vector3 targetPos = side == Actor.SpritePosition.Right ? new Vector3(240, 135, 0) : new Vector3(-240, 135, 0);
			Vector3 delta = parentTransform.transform.position - targetPos;

			while (delta.magnitude > 0.05f)
			{
				parentTransform.position = Vector3.Lerp(parentTransform.position, targetPos, Time.deltaTime * speed);
				delta = parentTransform.transform.position - targetPos;

				animTransform.position = targetPos;
				yield return null;
			}
		}

		private IEnumerator ClosePanel(Actor.SpritePosition side)
		{
			RectTransform parentTransform = side == Actor.SpritePosition.Right ? rightParent : leftParent;
			RectTransform animTransform = side == Actor.SpritePosition.Right ? rightRect : leftRect;

			Vector3 targetPos = side == Actor.SpritePosition.Right ? new Vector3(500, 135, 0) : new Vector3(-500, 135, 0);
			Vector3 delta = parentTransform.transform.position - targetPos;

			while (delta.magnitude > 0.05f)
			{
				parentTransform.position = Vector3.Lerp(parentTransform.position, targetPos, Time.deltaTime * speed);
				delta = parentTransform.transform.position - targetPos;

				animTransform.position = targetPos;
				yield return null;
			}
		}

	}
}