using System.Collections;
using System.Collections.Generic;
using StarForce.Sound;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButtonScript : MonoBehaviour
{
	public int selectbutton;
	public GameObject Button1;
	public GameObject Button2;
	public GameObject Button3;
	public GameObject controlRef;
	public GameObject TractorVisual;
	public GameObject logoRef;
	public bool dontMove = false;
	bool pressed;

	void Update()
	{
		if (Input.GetAxis("Player 1 Tractor") > 0 && pressed == false || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E)) // TODO: controller uppoert
		{
			pressed = true;

			if (controlRef.gameObject.GetComponent<SpriteRenderer>().enabled == true)
			{
				controlRef.gameObject.GetComponent<SpriteRenderer>().enabled = false;
				gameObject.GetComponent<SpriteRenderer>().enabled = true;
				logoRef.GetComponent<SpriteRenderer>().enabled = true;
				Button1.gameObject.GetComponent<SpriteRenderer>().enabled = true;
				Button2.gameObject.GetComponent<SpriteRenderer>().enabled = true;
				Button3.gameObject.GetComponent<SpriteRenderer>().enabled = true;
			}
			else
			{
				dontMove = true;
				Instantiate(TractorVisual, transform.position + new Vector3(60, 0, 0), transform.rotation);
				AkSoundEngine.PostEvent("Menu_Enter", SoundManager.uiSoundObject);
				if (selectbutton == 0)
				{
					Button1.GetComponent<SpriteScript>().absorb = true;
				}
				if (selectbutton == 1)
				{
					Button2.GetComponent<SpriteScript>().absorb = true;
				}
				if (selectbutton == 2)
				{
					Button3.GetComponent<SpriteScript>().absorb = true;
				}
			}
		}
		if (Input.GetAxis("Player 1 Vertical") > 0 && pressed == false || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
		{
			if (dontMove == false)
				selectbutton--;
			AkSoundEngine.PostEvent("Menu_Hover", SoundManager.uiSoundObject);
			pressed = true;
		}
		if (Input.GetAxis("Player 1 Vertical") < 0 && pressed == false || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
		{
			if (dontMove == false)
				selectbutton++;
			AkSoundEngine.PostEvent("Menu_Hover", SoundManager.uiSoundObject);
			pressed = true;
		}
		if (Input.GetAxis("Player 1 Vertical") == 0 && Input.GetAxis("Player 1 Shoot") == 0)
		{
			pressed = false;
		}

		selectbutton = Mathf.Clamp(selectbutton, 0, 2);
		if (selectbutton == 0 && dontMove == false)
		{
			transform.position = Button1.transform.position + new Vector3(-80, 0, 0);
		}
		if (selectbutton == 1 && dontMove == false)
		{
			transform.position = Button2.transform.position + new Vector3(-80, 0, 0);
		}
		if (selectbutton == 2 && dontMove == false)
		{
			transform.position = Button3.transform.position + new Vector3(-80, 0, 0);
		}

	}

	public void DoIt(int num)
	{
		if (num == 0)
		{
			SceneController.singleton.StartGame();
		}
		if (num == 1)
		{
			controlRef.gameObject.GetComponent<SpriteRenderer>().enabled = true;
			gameObject.GetComponent<SpriteRenderer>().enabled = false;
			logoRef.GetComponent<SpriteRenderer>().enabled = false;
			Button1.gameObject.GetComponent<SpriteRenderer>().enabled = false;
			Button2.gameObject.GetComponent<SpriteRenderer>().enabled = false;
			Button2.gameObject.transform.position = new Vector3(0, Button2.gameObject.transform.position.y, 0);
			Button3.gameObject.GetComponent<SpriteRenderer>().enabled = false;
			Button2.GetComponent<SpriteScript>().absorb = false;
			dontMove = false;
			Button2.GetComponent<SpriteScript>().absorbtimer = 0;
		}
		if (num == 2)
		{
			Application.Quit();
		}

	}
}