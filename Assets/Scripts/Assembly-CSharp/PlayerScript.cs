using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
	private float mobileLookInput;

	public bool mobileJumpHeld;

	private Vector2 joystickInput;

	public GameControllerScript gc;

	public BaldiScript baldi;

	public DoorScript door;

	public PlaytimeScript playtime;

	public bool gameOver;

	public bool jumpRope;

	public bool sweeping;

	public bool hugging;

	public bool bootsActive;

	public int principalBugFixer;

	public float sweepingFailsave;

	public float fliparoo;

	public float flipaturn;

	public Quaternion playerRotation;

	private Vector2 smoothStick;

	public Vector3 frozenPosition;

	public float mouseSensitivity;

	public float walkSpeed;

	public float runSpeed;

	public float slowSpeed;

	public float maxStamina;

	public float staminaRate;

	public float guilt;

	public float initGuilt;

	private Vector3 moveDirection;

	private float playerSpeed;

	public float stamina;

	public CharacterController cc;

	public NavMeshAgent gottaSweep;

	public NavMeshAgent firstPrize;

	public Transform firstPrizeTransform;

	public Image staminaBar;

	private RectTransform staminaBarRect;

	public float db;

	public string guiltType;

	public GameObject jumpRopeScreen;

	public float height;

	public Material blackSky;

	public Canvas hud;

	public Canvas mob;

	private void Start()
	{
		height = transform.position.y;
		stamina = maxStamina;
		playerRotation = transform.rotation;
		mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
		if (mouseSensitivity < 0.1f || mouseSensitivity > 20f)
		{
			mouseSensitivity = 2f;
		}
		principalBugFixer = 1;
		flipaturn = 1f;
		if (staminaBar != null)
		{
			staminaBarRect = staminaBar.GetComponent<RectTransform>();
		}
	}

	private void Update()
	{
		transform.position = new Vector3(transform.position.x, height, transform.position.z);
		MouseMove();
		PlayerMove();
		StaminaCheck();
		GuiltCheck();
		if (jumpRope & ((transform.position - frozenPosition).magnitude >= 1f))
		{
			DeactivateJumpRope();
		}
		if (sweepingFailsave > 0f)
		{
			sweepingFailsave -= Time.deltaTime;
			return;
		}
		sweeping = false;
		hugging = false;
	}

	private void MouseMove()
	{
		Vector3 eulerAngles = transform.rotation.eulerAngles;
		float num = 0f;
		if (!(MobileModeManager.Instance != null) || !MobileModeManager.Instance.IsMobile)
		{
			num = ControlFreak2.CF2Input.GetAxis("Mouse X") * mouseSensitivity * Time.timeScale * flipaturn;
		}
		num += mobileLookInput;
		mobileLookInput = 0f;
		Quaternion rotation = Quaternion.Euler(eulerAngles.x, eulerAngles.y + num, fliparoo);
		transform.rotation = rotation;
		playerRotation = rotation;
	}

	public void AddMobileLook(float deltaX)
	{
		mobileLookInput += deltaX;
	}

	public void SetMobileJump(bool held)
	{
		mobileJumpHeld = held;
	}

	public void SetJoystickInput(Vector2 input)
	{
		joystickInput = input;
	}

	private void PlayerMove()
	{
		// Joystick: kisa bir yumusatma, itme miktari hizi belirler.
		Vector2 stick = Vector2.ClampMagnitude(new Vector2(ControlFreak2.CF2Input.GetAxis("Strafe"), ControlFreak2.CF2Input.GetAxis("Forward")), 1f);
		smoothStick = Vector2.Lerp(smoothStick, stick, 1f - Mathf.Exp(-25f * Time.deltaTime));
		if (stick == Vector2.zero && smoothStick.sqrMagnitude < 0.001f)
		{
			smoothStick = Vector2.zero;
		}
		playerSpeed = walkSpeed;
		if (stamina > 0f && Singleton<InputManager>.Instance.GetActionKey(InputAction.Run))
		{
			playerSpeed = runSpeed;
			if ((cc.velocity.magnitude > 0.1f) & !hugging & !sweeping)
			{
				ResetGuilt("running", 0.1f);
			}
		}
		moveDirection = (transform.right * smoothStick.x + transform.forward * smoothStick.y) * (playerSpeed * Time.deltaTime);
		if (!(!jumpRope & !sweeping & !hugging))
		{
			if (sweeping && !bootsActive)
			{
				moveDirection = gottaSweep.velocity * Time.deltaTime + moveDirection * 0.3f;
			}
			else if (hugging && !bootsActive)
			{
				moveDirection = (firstPrize.velocity * 1.2f * Time.deltaTime + (new Vector3(firstPrizeTransform.position.x, height, firstPrizeTransform.position.z) + new Vector3(Mathf.RoundToInt(firstPrizeTransform.forward.x), 0f, Mathf.RoundToInt(firstPrizeTransform.forward.z)) * 3f - transform.position)) * principalBugFixer;
			}
			else if (jumpRope)
			{
				moveDirection = new Vector3(0f, 0f, 0f);
			}
		}
		cc.Move(moveDirection);
	}

	private void StaminaCheck()
	{
		bool flag = Singleton<InputManager>.Instance.GetActionKey(InputAction.Run);
		if (smoothStick.sqrMagnitude > 0.01f)
		{
			if (flag & (stamina > 0f))
			{
				stamina -= staminaRate * Time.deltaTime;
			}
			if ((stamina < 0f) & (stamina > -5f))
			{
				stamina = -5f;
			}
		}
		else if (stamina < maxStamina)
		{
			stamina += staminaRate * Time.deltaTime;
		}
		if (staminaBarRect != null)
		{
			float t = Mathf.Clamp01(stamina / maxStamina);
			float x = Mathf.Lerp(9f, 139f, t);
			staminaBarRect.anchoredPosition = new Vector2(x, staminaBarRect.anchoredPosition.y);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.transform.name.StartsWith("Baldi") & !gc.debugMode)
		{
			gameOver = true;
			RenderSettings.skybox = blackSky;
			StartCoroutine(KeepTheHudOff());
		}
		else if ((other.transform.name == "Playtime") & !jumpRope & (playtime.playCool <= 0f))
		{
			ActivateJumpRope();
		}
	}

	public IEnumerator KeepTheHudOff()
	{
		while (gameOver)
		{
			hud.enabled = false;
			jumpRopeScreen.SetActive(value: false);
			yield return new WaitForEndOfFrame();
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.transform.name == "Gotta Sweep")
		{
			sweeping = true;
			sweepingFailsave = 1f;
		}
		else if ((other.transform.name == "1st Prize") & (firstPrize.velocity.magnitude > 5f))
		{
			hugging = true;
			sweepingFailsave = 1f;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.transform.name == "Office Trigger")
		{
			ResetGuilt("escape", door.lockTime);
		}
		else if (other.transform.name == "Gotta Sweep")
		{
			sweeping = false;
		}
		else if (other.transform.name == "1st Prize")
		{
			hugging = false;
		}
	}

	public void ResetGuilt(string type, float amount)
	{
		if (amount >= guilt)
		{
			guilt = amount;
			guiltType = type;
		}
	}

	private void GuiltCheck()
	{
		if (guilt > 0f)
		{
			guilt -= Time.deltaTime;
		}
	}

	public void ActivateJumpRope()
	{
		jumpRopeScreen.SetActive(value: true);
		jumpRope = true;
		frozenPosition = transform.position;
	}

	public void DeactivateJumpRope()
	{
		jumpRopeScreen.SetActive(value: false);
		jumpRope = false;
	}

	public void ActivateBoots()
	{
		bootsActive = true;
		StartCoroutine(BootTimer());
	}

	private IEnumerator BootTimer()
	{
		float time = 15f;
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		bootsActive = false;
	}
}
