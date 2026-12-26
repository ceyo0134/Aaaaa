using UnityEngine;
using UnityEngine.UI;

public class HandScript : MonoBehaviour
{
	public Animator hands;

	public bool isWalking;

	public ItemImageScript itemImage;

	public Image hand;

	public Sprite normal;

	public Sprite holding;

	private void Update()
	{
		if (ControlFreak2.CF2Input.GetKey(KeyCode.W) | ControlFreak2.CF2Input.GetKey(KeyCode.D) | ControlFreak2.CF2Input.GetKey(KeyCode.A) | ControlFreak2.CF2Input.GetKey(KeyCode.S))
		{
			hands.SetTrigger("Walking");
			hands.ResetTrigger("Idle");
			isWalking = true;
		}
		else
		{
			hands.ResetTrigger("Walking");
			hands.SetTrigger("Idle");
			isWalking = false;
		}
		if (itemImage.sprite.texture == itemImage.blankSprite)
		{
			hand.sprite = normal;
		}
		else
		{
			hand.sprite = holding;
		}
	}
}
