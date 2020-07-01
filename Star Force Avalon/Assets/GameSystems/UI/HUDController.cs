using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
	#region Singleton
	private static HUDController _singleton;
	public static HUDController singleton
	{
		get
		{
			if (_singleton == null) _singleton = FindObjectOfType<HUDController>();
			return _singleton;
		}
	}
	#endregion

	public Image weaponIcon;
	public Image healthImage;
	public Image tractorEnergyImage;

	public Sprite[] healthSprites;
	public Sprite[] tractorEnergySprites;

	public static void SetHealth(int health)
	{
		if (singleton != null)
		{
			health = Mathf.Clamp(health, 0, singleton.healthSprites.Length - 1);
			singleton.healthImage.sprite = singleton.healthSprites[health];
			singleton.healthImage.color = (singleton.healthImage.sprite == null ? Color.clear : Color.white);
		}

	}

	public static void SetTractorEnergy(float energy)
	{
		if (singleton != null)
		{
			energy = Mathf.Clamp(energy, 0, singleton.tractorEnergySprites.Length - 1);
			int index = Mathf.FloorToInt((energy) * (singleton.tractorEnergySprites.Length - 1));
			singleton.tractorEnergyImage.sprite = singleton.tractorEnergySprites[index];

			singleton.tractorEnergyImage.color = (singleton.tractorEnergyImage.sprite == null ? Color.clear : Color.white);
		}
	}

	public static void SetWeaponIcon(Sprite icon)
	{
		if (singleton != null)
		{
			singleton.weaponIcon.sprite = icon;
		}
	}
}