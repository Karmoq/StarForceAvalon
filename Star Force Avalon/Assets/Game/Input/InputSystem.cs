using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputSystem : MonoBehaviour
{
	public static InputMode inputMode = InputMode.KeyboardOrNintendoPro;
}
public enum InputMode
{
	KeyboardOrNintendoPro = 0,
	Arcade = 1,
	Touch = 2
}
