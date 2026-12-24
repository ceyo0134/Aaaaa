using ControlFreak2;
using UnityEngine;

// Dokunmatik kontroller eksen adiyla calisiyor, oyun ise InputAction bekliyor; burada birlestiriliyor.
public static class MobileInput
{
	private const float DeadZone = 0.2f;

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
		case InputAction.Run:
			return CF2Input.GetButton("Run");
		case InputAction.LookBehind:
			return CF2Input.GetButton("Look Behind");
		case InputAction.Jump:
			// Ip atlarken hem ayna hem etkilesim dugmesi ziplatir.
			return CF2Input.GetButton("Look Behind") || CF2Input.GetButton("Fire1");
		case InputAction.PauseOrCancel:
			return CF2Input.GetButton("Pause");
		default:
			return false;
		}
	}
}
