using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace StarForce.Sound
{
	public class SoundManager : MonoBehaviour
	{
		#region Singleton
		private static SoundManager _singleton;
		public static SoundManager singleton
		{
			get
			{
				if (_singleton == null) _singleton = FindObjectOfType<SoundManager>();
				if (_singleton == null) _singleton = new GameObject().AddComponent<SoundManager>();
				return _singleton;
			}
		}
		#endregion

		#region SoundObjects
		private static GameObject _musicObject = null;
		public static GameObject musicObject
		{
			get
			{
				if (_musicObject == null && Application.isPlaying)
				{
					_musicObject = singleton.transform.Find("Music")?.gameObject;
				}
				if (_musicObject == null && Application.isPlaying)
				{
					_musicObject = new GameObject("Music");
					_musicObject.AddComponent<AkGameObj>();
					_musicObject.transform.SetParent(singleton.transform);
				}
				return _musicObject;
			}
		}
		private static GameObject _voiceLineObject = null;
		public static GameObject voiceLineObject
		{
			get
			{
				if (_voiceLineObject == null && Application.isPlaying)
				{
					_voiceLineObject = singleton.transform.Find("Voice Lines")?.gameObject;
				}
				if (_voiceLineObject == null && Application.isPlaying)
				{
					_voiceLineObject = new GameObject("Voice Lines");
					_voiceLineObject.AddComponent<AkGameObj>();
					_voiceLineObject.transform.SetParent(singleton.transform);
				}
				return _voiceLineObject;
			}
		}
		private static GameObject _uiSoundObject = null;
		public static GameObject uiSoundObject
		{
			get
			{
				if (_uiSoundObject == null && Application.isPlaying)
				{
					_uiSoundObject = singleton.transform.Find("UI Sound")?.gameObject;
				}
				if (_uiSoundObject == null && Application.isPlaying)
				{
					_uiSoundObject = new GameObject("UI Sound");
					_uiSoundObject.AddComponent<AkGameObj>();
					_uiSoundObject.transform.SetParent(singleton.transform);
				}
				return _uiSoundObject;
			}
		}
		#endregion

		public static Dictionary<int, AkGameObj> soundObjectDatabase = new Dictionary<int, AkGameObj>();

		public static int nextID = 1;


		public static int AddSoundInstance()
		{
			int ID = nextID++;
			GameObject soundInstance = new GameObject("Sound Instance " + ID);
			soundInstance.transform.SetParent(singleton.transform);
			AkGameObj akObject = soundInstance.AddComponent<AkGameObj>();
			soundObjectDatabase.Add(ID, akObject);
			return ID;
		}

		public static GameObject GetSoundInstance(int ID)
		{
			return soundObjectDatabase[ID].gameObject;
		}

		public static void DestroySoundInstance(int ID, float timer = 0)
		{
			if (soundObjectDatabase.ContainsKey(ID))
			{
				Destroy(GetSoundInstance(ID), timer);
				soundObjectDatabase.Remove(ID);
			}
		}

		#region Volumes
		[FoldoutGroup("Volume")] [Range(0, 100)] public float musicVolume = 65;
		[FoldoutGroup("Volume")] [Range(0, 100)] public float voiceVolume = 65;
		[FoldoutGroup("Volume")] [Range(0, 100)] public float sfxVolume = 65;

		[FoldoutGroup("Volume")]
		[Button]
		public void ResetVolumes()
		{
			musicVolume = voiceVolume = sfxVolume = 65;
		}

		[FoldoutGroup("Volume")]
		[Button]
		public void Mute()
		{
			musicVolume = voiceVolume = sfxVolume = 0;
		}
		#endregion


		[ReadOnly] public GameObject soundBankLoader;
		public GameObject soundBankPrefab;
		private void Awake()
		{
			name = "Sound Manager";
			DontDestroyOnLoad(gameObject);
			Reload();
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.Period))
			{
				if (Input.GetKey(KeyCode.M))
				{
					musicVolume += 5;
				}
				if (Input.GetKey(KeyCode.X))
				{
					sfxVolume += 5;
				}
				if (Input.GetKey(KeyCode.V))
				{
					voiceVolume += 5;
				}
			}

			if (Input.GetKeyDown(KeyCode.Comma))
			{
				if (Input.GetKey(KeyCode.M))
				{
					musicVolume -= 5;
				}
				if (Input.GetKey(KeyCode.X))
				{
					sfxVolume -= 5;
				}
				if (Input.GetKey(KeyCode.V))
				{
					voiceVolume -= 5;
				}
			}

			AkSoundEngine.SetRTPCValue("Music_Volume", musicVolume);
			AkSoundEngine.SetRTPCValue("Dialogue_Volume", voiceVolume);
			AkSoundEngine.SetRTPCValue("SFX_Volume", sfxVolume);
		}

		public IEnumerator Reload()
		{
			foreach (var entry in soundObjectDatabase)
			{
				Destroy(entry.Value.gameObject);
			}
			soundObjectDatabase.Clear();

			yield return null;
			if (singleton.soundBankLoader != null)
			{
				Destroy(singleton.soundBankLoader);
			}
			singleton.soundBankLoader = Instantiate(soundBankPrefab, transform);
			singleton.soundBankLoader.name = "Sound Bank Loader";
			yield return null;
			Debug.Log("Reloaded soundbank");
		}
	}
}