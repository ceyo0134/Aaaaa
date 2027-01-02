using UnityEngine;

public class CameraScript : MonoBehaviour
{
	public GameObject player;

	public PlayerScript ps;

	public Vector3 BaldiOffset;

	public float initVelocity;

	public float velocity;

	public float gravity;

	private int lookBehind;

	public Vector3 offset;

	public float jumpHeight;

	public Vector3 jumpHeightV3;

	private void Start()
	{
		offset = transform.position - player.transform.position;
		if (PlayerPrefs.GetString("CurrentMode") == "3^3")
		{
			BaldiOffset = new Vector3(6f, 3.5f, 1.5f);
		}
	}

	private void Update()
	{
		if (ps.jumpRope)
		{
			velocity -= gravity * Time.deltaTime;
			jumpHeight += velocity * Time.deltaTime;
			if (jumpHeight <= 0f)
			{
				jumpHeight = 0f;
				if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Jump))
				{
					velocity = initVelocity;
				}
			}
			jumpHeightV3 = new Vector3(0f, jumpHeight, 0f);
		}
		else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.LookBehind))
		{
			lookBehind = 180;
		}
		else
		{
			lookBehind = 0;
		}
	}

	private void LateUpdate()
	{
		if (!ps.gameOver & !ps.jumpRope)
		{
			transform.SetPositionAndRotation(player.transform.position + offset, player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f));
		}
		else if (ps.gameOver)
		{
			Transform deadTrans = ps.deadTrans;
			transform.position = deadTrans.position + deadTrans.forward * BaldiOffset.z + new Vector3(0f, BaldiOffset.y, 0f);
			transform.LookAt(new Vector3(deadTrans.position.x, deadTrans.position.y + BaldiOffset.y, deadTrans.position.z));
		}
		else if (ps.jumpRope)
		{
			transform.SetPositionAndRotation(player.transform.position + offset + jumpHeightV3, player.transform.rotation);
		}
	}
}
