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

	public float bobSpeed;

	public float bobHeight;

	public float swayAmount;

	public float runningBobSpeedMultiplier;

	private float bobTimer;

	private Vector3 bobPosition = Vector3.zero;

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
		float magnitude = ps.cc.velocity.magnitude;
		if (magnitude > 0.1f)
		{
			float num = ((Singleton<InputManager>.Instance.GetActionKey(InputAction.Run) && ps.stamina > 0f) ? runningBobSpeedMultiplier : 1f);
			bobTimer += Time.deltaTime * magnitude * bobSpeed * num;
			float y = Mathf.Sin(bobTimer) * bobHeight;
			bobPosition = new Vector3(0f, y, 0f);
			float x = Mathf.Sin(bobTimer * 0.5f) * swayAmount;
			bobPosition.x = x;
		}
		else
		{
			bobPosition = Vector3.Lerp(bobPosition, Vector3.zero, Time.deltaTime * 5f);
			bobTimer = 0f;
		}
	}

	private void LateUpdate()
	{
		transform.position = player.transform.position + offset;
		if (!ps.gameOver & !ps.jumpRope)
		{
			transform.position = player.transform.position + offset + bobPosition;
			transform.rotation = player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f);
		}
		else if (ps.gameOver)
		{
			transform.position = baldi.transform.position + baldi.transform.forward * BaldiOffset.z + new Vector3(0f, BaldiOffset.y, 0f);
			transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + BaldiOffset.y, baldi.position.z));
		}
		else if (ps.jumpRope)
		{
			transform.position = player.transform.position + offset + jumpHeightV3;
			transform.rotation = player.transform.rotation;
		}
	}
}
