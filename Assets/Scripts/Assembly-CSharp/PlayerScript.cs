using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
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

	private Quaternion playerRotation;

	public Vector3 frozenPosition;

	private bool sensitivityActive;

	private float sensitivity;

	public float mouseSensitivity;

	public float walkSpeed;

	public float runSpeed;

	public float slowSpeed;

	public float maxStamina;

	private float staminaRate = 20f;

	public float guilt;

	public float initGuilt;

	private Vector3 moveDirection;

	private float playerSpeed;

	public float stamina;

	public CharacterController cc;

	public NavMeshAgent gottaSweep;

	public NavMeshAgent firstPrize;

	public Transform firstPrizeTransform;

	public Slider staminaBar;

	public float db;

	public string guiltType;

	public GameObject jumpRopeScreen;

	public float height;

	public Material blackSky;

	public Canvas hud;

	public GameObject BlackScreen;

	private void Start()
	{
		if (PlayerPrefs.GetInt("AnalogMove") == 1)
		{
			sensitivityActive = true;
		}
		height = base.transform.position.y;
		stamina = maxStamina;
		playerRotation = base.transform.rotation;
		mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity");
		principalBugFixer = 1;
		flipaturn = 1f;
	}

	private void Update()
	{
		base.transform.position = new Vector3(base.transform.position.x, height, base.transform.position.z);
		MouseMove();
		PlayerMove();
		StaminaCheck();
		GuiltCheck();
		if (cc.velocity.magnitude > 0f)
		{
			gc.LockMouse();
		}
		if (jumpRope & ((base.transform.position - frozenPosition).magnitude >= 1f))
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
		playerRotation.eulerAngles = new Vector3(playerRotation.eulerAngles.x, playerRotation.eulerAngles.y, fliparoo);
		playerRotation.eulerAngles += Vector3.up * ControlFreak2.CF2Input.GetAxis("Mouse X") * mouseSensitivity * Time.timeScale * flipaturn;
		base.transform.rotation = playerRotation;
	}

	private void PlayerMove()
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.MoveForward))
		{
			vector = base.transform.forward;
		}
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.MoveBackward))
		{
			vector = -base.transform.forward;
		}
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.MoveLeft))
		{
			vector2 = -base.transform.right;
		}
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.MoveRight))
		{
			vector2 = base.transform.right;
		}
		Vector2 stick = MobileInput.Stick;
		if (stick.sqrMagnitude > 0.04f)
		{
			vector = base.transform.forward * stick.y;
			vector2 = base.transform.right * stick.x;
		}
		if (stamina > 0f)
		{
			if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Run))
			{
				playerSpeed = runSpeed;
				sensitivity = 1f;
				if ((cc.velocity.magnitude > 0.1f) & !hugging & !sweeping)
				{
					ResetGuilt("running", 0.1f);
				}
			}
			else
			{
				playerSpeed = walkSpeed;
				if (sensitivityActive)
				{
					sensitivity = Mathf.Clamp((vector + vector2).magnitude, 0f, 1f);
				}
				else
				{
					sensitivity = 1f;
				}
			}
		}
		else
		{
			playerSpeed = walkSpeed;
			if (sensitivityActive)
			{
				sensitivity = Mathf.Clamp((vector2 + vector).magnitude, 0f, 1f);
			}
			else
			{
				sensitivity = 1f;
			}
		}
		playerSpeed *= Time.deltaTime;
		moveDirection = (vector + vector2).normalized * playerSpeed * sensitivity;
		if (!(!jumpRope & !sweeping & !hugging))
		{
			if (sweeping && !bootsActive)
			{
				moveDirection = gottaSweep.velocity * Time.deltaTime + moveDirection * 0.3f;
			}
			else if (hugging && !bootsActive)
			{
				moveDirection = (firstPrize.velocity * 1.2f * Time.deltaTime + (new Vector3(firstPrizeTransform.position.x, height, firstPrizeTransform.position.z) + new Vector3(Mathf.RoundToInt(firstPrizeTransform.forward.x), 0f, Mathf.RoundToInt(firstPrizeTransform.forward.z)) * 3f - base.transform.position)) * principalBugFixer;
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
		bool flag = Singleton<InputManager>.Instance.GetActionKey(InputAction.Run) && cc.velocity.magnitude > 0.1f;
		if (flag && stamina > 0f)
		{
			stamina -= staminaRate * Time.deltaTime;
		}
		else if (!flag && stamina < maxStamina)
		{
			stamina += staminaRate * Time.deltaTime;
		}
		stamina = Mathf.Clamp(stamina, 0f, maxStamina);
		staminaBar.value = stamina / maxStamina * 100f;
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((other.transform.name == "Baldi") & !gc.debugMode)
		{
			gameOver = true;
			RenderSettings.skybox = blackSky;
			StartCoroutine(KeepTheHudOff());
		}
		else if ((other.transform.name == "Playtime") & !jumpRope & (playtime.playCool <= 0f))
		{
			ActivateJumpRope();
		}
		else if ((other.transform.name == "Araba") & !gc.debugMode)
		{
			Time.timeScale = 0f;
			StartCoroutine(SahneBekleme());
		}
	}

	public IEnumerator SahneBekleme()
	{
		BlackScreen.SetActive(value: true);
		yield return new WaitForSecondsRealtime(2f);
		switch (Random.Range(0, 2))
		{
		case 1:
			SceneManager.LoadScene("ArabaKazasıNormal");
			break;
		case 0:
			SceneManager.LoadScene("ArabaKazasıKötüSon");
			break;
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
		frozenPosition = base.transform.position;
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
