using UnityEngine;

public class CameraScript : MonoBehaviour
{
	public GameObject player;

	public PlayerScript ps;

	public Transform baldi;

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
			transform.position = player.transform.position + offset;
			float z = transform.localEulerAngles.z;
			Vector3 eulerAngles = (player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f)).eulerAngles;
			eulerAngles.z = z;
			transform.rotation = Quaternion.Euler(eulerAngles);
		}
		else if (ps.gameOver)
		{
			transform.position = baldi.transform.position + baldi.transform.forward * BaldiOffset.z + new Vector3(0f, BaldiOffset.y, 0f);
			transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + BaldiOffset.y, baldi.position.z));
		}
		else if (ps.jumpRope)
		{
			transform.position = player.transform.position + offset + jumpHeightV3;
			float z2 = transform.localEulerAngles.z;
			Vector3 eulerAngles2 = player.transform.rotation.eulerAngles;
			eulerAngles2.z = z2;
			transform.rotation = Quaternion.Euler(eulerAngles2);
		}
	}
}
