using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteScript : MonoBehaviour
{
	public int selfselect;
	public GameObject buttonReference;
    public bool absorb;
    public int absorbtimer;

	void Update()
	{
		/*if (selfselect == buttonReference.GetComponent<StartButtonScript>().selectbutton)
		{
			gameObject.GetComponent<SpriteRenderer>().sprite = selectedbuttonSprite;
		}
		else
		{
			gameObject.GetComponent<SpriteRenderer>().sprite = buttonSprite;
		}*/
        if(absorb==true)
        {
            absorbtimer++;
            if (absorbtimer > 16 && absorbtimer <36)
            {
                transform.position = new Vector3(transform.position.x - 1, transform.position.y, transform.position.z);
            }
            else
            {
                if (absorbtimer > 36)
                gameObject.GetComponent<SpriteRenderer>().enabled = false;
                if (absorbtimer == 60)
                    buttonReference.GetComponent<StartButtonScript>().DoIt(selfselect);
            }
        }

	}

}