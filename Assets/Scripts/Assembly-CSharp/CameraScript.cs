using System;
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

	[Header("Kalp Ritmi FOV Efekti")]
	public Camera playerCamera;

	public GameControllerScript gameController;

	private float defaultFov = 60f;

	public float fovPulseStrength = 5f;

	public float pulseSpeed = 4f;

	private void Start()
	{
		offset = transform.position - player.transform.position;
		if (playerCamera == null)
		{
			playerCamera = GetComponent<Camera>();
		}
		if (playerCamera != null)
		{
			defaultFov = playerCamera.fieldOfView;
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
		if (gameController != null && gameController.chaseMusic != null && gameController.chaseMusic.isPlaying && playerCamera != null && !ps.gameOver)
		{
			float num = Time.time * pulseSpeed;
			float num2 = Mathf.Pow(Mathf.Abs(Mathf.Sin(num * (float)Math.PI * 0.75f)), 8f) * Mathf.Abs(Mathf.Cos(num * 0.5f)) * fovPulseStrength;
			playerCamera.fieldOfView = defaultFov + num2;
		}
		else if (playerCamera != null)
		{
			playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, defaultFov, Time.deltaTime * 5f);
		}
	}

	private void LateUpdate()
	{
		transform.position = player.transform.position + offset;
		if (!ps.gameOver & !ps.jumpRope)
		{
			transform.position = player.transform.position + offset;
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
