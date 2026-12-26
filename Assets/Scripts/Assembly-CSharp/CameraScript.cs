using UnityEngine;

public class CameraScript : MonoBehaviour
{
	public BaldersonScript baldersonScript;

	private GameControllerScript gc;

	public GameObject player;

	public PlayerScript ps;

	public Transform baldi;

	public Transform balderson;

	public float initVelocity;

	public float velocity;

	public float gravity;

	private int lookBehind;

	public Vector3 offset;

	public float jumpHeight;

	public Vector3 jumpHeightV3;

	public float FreecamLookX;

	private void Start()
	{
		offset = transform.position - player.transform.position;
		GetComponent<Camera>().fieldOfView = Mathf.Max(PlayerPrefs.GetFloat("FOV", 60f), 30f);
		gc = Object.FindObjectOfType<GameControllerScript>();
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
				if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact))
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
		float num = ControlFreak2.CF2Input.GetAxis("Mouse Y") * MobileInput.LookScale * ps.mouseSensitivity;
		FreecamLookX -= num;
		FreecamLookX = Mathf.Clamp(FreecamLookX, -90f, 90f);
		transform.position = player.transform.position + offset;
		if (!ps.gameOver & !ps.jumpRope & !gc.gamePaused & !gc.learningActive & !baldersonScript.isStunning)
		{
			transform.position = player.transform.position + offset;
			transform.rotation = player.transform.rotation * Quaternion.Euler(FreecamLookX, lookBehind, 0f);
		}
		else if (ps.gameOver)
		{
			transform.position = baldi.transform.position + baldi.transform.forward * 2f + new Vector3(0f, 5f, 0f);
			transform.LookAt(new Vector3(baldi.position.x, baldi.position.y + 5f, baldi.position.z));
		}
		else if (ps.jumpRope)
		{
			transform.position = player.transform.position + offset + jumpHeightV3;
			transform.rotation = player.transform.rotation * Quaternion.Euler(FreecamLookX, lookBehind, 0f);
		}
		else if (baldersonScript.isStunning)
		{
			transform.position = balderson.transform.position + balderson.transform.forward * 2f + new Vector3(0f, 5f, 0f);
			transform.LookAt(new Vector3(balderson.position.x, balderson.position.y + 5f, balderson.position.z));
		}
	}
}
