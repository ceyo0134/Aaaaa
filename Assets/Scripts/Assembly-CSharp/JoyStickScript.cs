using UnityEngine;
using UnityEngine.UI;

public class JoyStickScript : MonoBehaviour
{
	public Image JoyStick;

	public Sprite[] joyStickSprites;

	private float cooldown;

	private void Update()
	{
		if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.A))
		{
			cooldown = 0.1f;
			JoyStick.sprite = joyStickSprites[1];
			return;
		}
		if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.D))
		{
			cooldown = 0.1f;
			JoyStick.sprite = joyStickSprites[2];
			return;
		}
		if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.W))
		{
			cooldown = 0.1f;
			JoyStick.sprite = joyStickSprites[3];
			return;
		}
		if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.S))
		{
			cooldown = 0.1f;
			JoyStick.sprite = joyStickSprites[4];
			return;
		}
		cooldown -= 1f * Time.deltaTime;
		if (cooldown <= 0f)
		{
			JoyStick.sprite = joyStickSprites[0];
		}
	}
}
