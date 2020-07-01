using System.Collections;
using KAR.ECS;
using StarForce.Ships.Player;
using UnityEngine;

public class DeveloperController : MonoBehaviour
{
	public bool godMode = false;
	public bool developerMode = false;
	private void Update()
	{
		PlayerUpdateSystem.godMode = godMode;

		if (developerMode)
		{
			if (Input.GetKeyDown(KeyCode.Alpha0))
			{
				Debug.Log("Started Transmissionbreakup");
				StartCoroutine(TransmissionBreakupCo());
			}
		}
	}


	#region Special
	public GameObject staticNoise;

	private IEnumerator TransmissionBreakupCo()
	{
		staticNoise.SetActive(true);
		EntityUtility.KillAllEntities();
		yield return new WaitForSeconds(1);
		Application.Quit();
	}

	#endregion

}