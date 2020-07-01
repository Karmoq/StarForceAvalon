using System.Collections;
using KAR.ECS;
using StarForce.Dialogue;
using StarForce.Ships.Enemies;
using StarForce.Sound;
using TriggerActionSystem.Events;
using Unity.Entities;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneController : MonoBehaviour, IGameEventListener<GameFlowEvent>
{
	#region Singleton
	private static SceneController _singleton;
	public static SceneController singleton
	{
		get
		{
			if (_singleton == null) _singleton = FindObjectOfType<SceneController>();
			return _singleton;
		}
	}
	#endregion

	public Image fadeImage;
	#region Unity Functions
	public void Awake()
	{
		if (singleton != this) Destroy(gameObject);
		if (fadeImage == null)
		{
			fadeImage = GetComponentInChildren<Image>();
		}
		DontDestroyOnLoad(gameObject);

		GameEventManager.RegisterListener<GameFlowEvent>(this);
	}

	public void Start()
	{
		StartCoroutine(LoadMenu());
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.O))
		{
			StartCredits();
		}
	}
	#endregion

	#region Main Menu
	public IEnumerator LoadMenu()
	{
		yield return StartCoroutine(SoundManager.singleton.Reload());
		AkSoundEngine.PostEvent("Menu_Music_Start", SoundManager.musicObject);
		StartCoroutine(LoadScene("Menu"));
	}
	#endregion

	public void StartGame()
	{
		StartCoroutine(StartGameCo());
	}

	#region Game
	private IEnumerator StartGameCo()
	{
		StomperSystem.activeSingleton = Entity.Null;

		yield return StartCoroutine(SoundManager.singleton.Reload());

		AkSoundEngine.PostEvent("Menu_Music_Stop", SoundManager.musicObject);
		AkSoundEngine.PostEvent("Switch_Resets", SoundManager.musicObject);
		AkSoundEngine.PostEvent("Dialogue_Resets", SoundManager.voiceLineObject);
		AkSoundEngine.PostEvent("Music_Start", SoundManager.musicObject);

		StartCoroutine(LoadScene("Level"));
	}
	#endregion

	#region PlayerDeath
	public void Die()
	{
		StartCoroutine(DieCo());
	}

	private IEnumerator DieCo()
	{
		AkSoundEngine.PostEvent("Chiyori_Hyperdrive_Stop", SoundManager.musicObject);
		yield return StartCoroutine(LoadScene("DeathScreen"));

		EntityUtility.KillAllEntities();

		float counter = 10;
		while (counter > 0 && !DialogueController.Continue())
		{
			counter -= Time.deltaTime;
			yield return null;
		}

		AkSoundEngine.PostEvent("Music_Stop", SoundManager.musicObject);
		AkSoundEngine.PostEvent("Switch_Resets", SoundManager.musicObject);
		AkSoundEngine.PostEvent("Dialogue_Resets", SoundManager.voiceLineObject);

		yield return StartCoroutine(SoundManager.singleton.Reload());

		AkSoundEngine.PostEvent("Music_Start", SoundManager.musicObject);
		StartCoroutine(LoadScene("Level"));
	}
	#endregion

	#region Credits
	public void StartCredits()
	{
		StartCoroutine(CreditsCo());
	}

	private IEnumerator CreditsCo()
	{
		AkSoundEngine.SetSwitch("Level_Progress", "Credits", SoundManager.musicObject);

		EntityUtility.KillAllEntities();

		yield return StartCoroutine(LoadScene("Credits_Scene"));
		yield return new WaitForSeconds(40);

		AkSoundEngine.PostEvent("Music_Stop", SoundManager.musicObject);

		EntityUtility.KillAllEntities();

		StartCoroutine(LoadMenu());
	}
	#endregion

	public void OnGameEvent(GameFlowEvent gameEvent)
	{
		switch (gameEvent.type)
		{
			case GameFlow.Die:
				Die();
				break;
			case GameFlow.Start:
				StartCoroutine(StartGameCo());
				break;
			case GameFlow.Credits:
				StartCredits();
				break;
		}
	}

	public string currentSceneName = "Preload";
	private IEnumerator LoadScene(string sceneName)
	{
		AsyncOperation loadScene = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		loadScene.allowSceneActivation = false;

		float fadeTime = 0.5f;
		float fadeSpeed = 1 / fadeTime;

		while (fadeImage.color.a < 1)
		{
			Color color = fadeImage.color;
			color.a += Time.deltaTime * fadeSpeed;
			color.a = Mathf.Clamp01(color.a);
			fadeImage.color = color;
			yield return null;
		}

		loadScene.allowSceneActivation = true;
		while (loadScene.progress < 1f)
		{
			yield return null;
		}

		AsyncOperation unloadScene = SceneManager.UnloadSceneAsync(currentSceneName);
		while (unloadScene.progress < 1)
		{
			yield return null;
		}

		while (fadeImage.color.a > 0)
		{
			Color color = fadeImage.color;
			color.a -= Time.deltaTime * fadeSpeed;
			color.a = Mathf.Clamp01(color.a);
			fadeImage.color = color;
			yield return null;
		}

		currentSceneName = sceneName;
	}
}