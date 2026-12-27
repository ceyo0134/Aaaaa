using UnityEngine;

public class CameraScript : MonoBehaviour
{
	public GameObject player;

	public PlayerScript ps;

	public Transform baldi;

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
				if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.Space) || ControlFreak2.CF2Input.GetButton("Look Behind") || ControlFreak2.CF2Input.GetMouseButton(0))
				{
					velocity = initVelocity;
				}
			}
			jumpHeightV3 = new Vector3(0f, jumpHeight, 0f);
		}
		else if (ControlFreak2.CF2Input.GetButton("Look Behind"))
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
			Vector3 eulerAngles = (player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f)).eulerAngles;
			transform.rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y, transform.localEulerAngles.z);
		}
		else if (ps.gameOver)
		{
			transform.position = baldi.transform.position + baldi.transform.forward * 2f + new Vector3(0f, 5f, 0f);
			transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + 5f, baldi.position.z));
		}
		else if (ps.jumpRope)
		{
			transform.position = player.transform.position + offset + jumpHeightV3;
			transform.rotation = player.transform.rotation;
		}
	}
}
