using ControlFreak2;
using UnityEngine;

// Dokunmatik kontroller eksen adiyla calisiyor, oyun ise InputAction bekliyor; burada birlestiriliyor.
public static class MobileInput
{
	private const float DeadZone = 0.2f;

	// Parmakla bakma, fareye gore yavas kaliyor.
	public const float LookScale = 2f;

	private static int tapFrame = -100;

	private static Vector2 tapPosition;

	// Atari makinesi menusu acikken oyun kontrolleri gizlenir.
	public static bool menuOpen;

	public static Vector2 Stick
	{
		get
		{
			if (CF2Input.activeRig == null)
			{
				return Vector2.zero;
			}
			return new Vector2(CF2Input.GetAxis("Strafe"), CF2Input.GetAxis("Forward"));
		}
	}

	// Ekrana kisa dokunus: sol tik yerine gecer.
	public static void Tap(Vector2 position)
	{
		tapFrame = Time.frameCount;
		tapPosition = position;
	}

	private static bool TapActive => Time.frameCount - tapFrame <= 1;

	// Dokunulan yer; dokunus yoksa ekranin ortasi (nisan noktasi).
	public static Vector3 AimPoint
	{
		get
		{
			if (Time.frameCount - tapFrame <= 2)
			{
				return tapPosition;
			}
			return new Vector3(Screen.width / 2, Screen.height / 2, 0f);
		}
	}

	// Menulerde: bu karede yeni bir dokunus basladi mi?
	public static bool TouchBegan(out Vector2 position)
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase == TouchPhase.Began)
			{
				position = touch.position;
				return true;
			}
		}
		position = Vector2.zero;
		return false;
	}

	public static bool GetAction(InputAction action)
	{
		if (CF2Input.activeRig == null)
		{
			return false;
		}
		switch (action)
		{
		case InputAction.MoveLeft:
			return Stick.x < -DeadZone;
		case InputAction.MoveRight:
			return Stick.x > DeadZone;
		case InputAction.MoveForward:
			return Stick.y > DeadZone;
		case InputAction.MoveBackward:
			return Stick.y < -DeadZone;
		case InputAction.Interact:
			return TapActive;
		case InputAction.Run:
			return CF2Input.GetButton("Run");
		case InputAction.LookBehind:
			return CF2Input.GetButton("Look Behind");
		case InputAction.Jump:
			return CF2Input.GetButton("Look Behind") || CF2Input.GetButton("Fire1") || TapActive;
		case InputAction.PauseOrCancel:
			return CF2Input.GetButton("Pause");
		default:
			return false;
		}
	}
}
