using System.Collections;
using UnityEngine;
using UnityEngine.AI;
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

	public Quaternion playerRotation;

	private Vector2 smoothStick;

	public Vector3 frozenPosition;

	public float mouseSensitivity;

	public float baseWalkSpeed = 15f;

	public float baseRunSpeed = 24f;

	[HideInInspector]
	public float walkSpeed;

	[HideInInspector]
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

	public Slider staminaBar;

	public float db;

	public string guiltType;

	public GameObject jumpRopeScreen;

	public float height;

	public Material blackSky;

	public Canvas hud;

	public float staminaDoubleMax = 200f;

	public bool isOutside;

	public bool isPunched;

	public BaldersonScript baldersonScript;

	public float speedMultiplier = 1f;

	[Header("Sağlık Sistemi")]
	public float currentHP;

	public float maxHP;

	public Slider healthBar;

	public AudioSource healthAudio;

	public AudioClip damageHealth;

	public bool canBeDamaged;

	[Header("Kalkan Sistemi")]
	public float currentShield;

	public float maxShield;

	public Slider shieldBar;

	public bool shieldOn;

	public AudioClip damageShield;

	[Header("Flash Sistemi")]
	public Image healthFill;

	public Sprite healthNormal;

	public Sprite healthFlash;

	public Image shieldFill;

	public Sprite shieldNormal;

	public Sprite shieldFlash;

	private void Start()
	{
		height = transform.position.y;
		stamina = maxStamina;
		playerRotation = transform.rotation;
		mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
		if (mouseSensitivity < 0.1f)
		{
			mouseSensitivity = 1f;
		}
		principalBugFixer = 1;
		flipaturn = 1f;
		GetComponent<NavMeshObstacle>().enabled = false;
		canBeDamaged = true;
		walkSpeed = baseWalkSpeed;
		runSpeed = baseRunSpeed;
		UpdateHealthBar();
	}

	public void Update()
	{
		transform.position = new Vector3(transform.position.x, height, transform.position.z);
		MouseMove();
		PlayerMove();
		StaminaCheck();
		GuiltCheck();
		if (cc.velocity.magnitude > 0f)
		{
			gc.LockMouse();
		}
		if (jumpRope & ((transform.position - frozenPosition).magnitude >= 1f))
		{
			DeactivateJumpRope();
		}
		if (sweepingFailsave > 0f)
		{
			sweepingFailsave -= Time.deltaTime;
		}
		else
		{
			sweeping = false;
			hugging = false;
		}
		if (baldersonScript.isStunning && !isPunched && (ControlFreak2.CF2Input.GetKeyDown(KeyCode.E) || Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact)))
		{
			if (PlayerPrefs.GetInt("Objectasks") == 1 && PlayerPrefs.GetInt("Balderson") == 0)
			{
				PlayerPrefs.SetInt("Balderson", 1);
				TaskPointScript.Instance.AddPoint();
			}
			baldersonScript.StopScreaming();
			isPunched = true;
		}
	}

	private void MouseMove()
	{
		playerRotation.eulerAngles = new Vector3(playerRotation.eulerAngles.x, playerRotation.eulerAngles.y, fliparoo);
		playerRotation.eulerAngles += Vector3.up * ControlFreak2.CF2Input.GetAxis("Mouse X") * MobileInput.LookScale * mouseSensitivity * Time.timeScale * flipaturn;
		transform.rotation = playerRotation;
	}

	private void PlayerMove()
	{
		// Joystick'in kendi olu bolgesi var; burada kisa bir yumusatma, itme miktari hizi belirler.
		Vector2 stick = Vector2.ClampMagnitude(new Vector2(ControlFreak2.CF2Input.GetAxis("Strafe"), ControlFreak2.CF2Input.GetAxis("Forward")), 1f);
		smoothStick = Vector2.Lerp(smoothStick, stick, 1f - Mathf.Exp(-25f * Time.deltaTime));
		if (stick == Vector2.zero && smoothStick.sqrMagnitude < 0.001f)
		{
			smoothStick = Vector2.zero;
		}
		Vector3 movement = transform.right * smoothStick.x + transform.forward * smoothStick.y;
		if (stamina > 0f && Singleton<InputManager>.Instance.GetActionKey(InputAction.Run))
		{
			playerSpeed = runSpeed;
			if ((cc.velocity.magnitude > 0.1f) & !hugging & !sweeping & !isOutside)
			{
				ResetGuilt("running", 0.1f);
			}
		}
		else
		{
			playerSpeed = walkSpeed;
		}
		playerSpeed *= Time.deltaTime;
		moveDirection = movement * playerSpeed;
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
		if (cc.velocity.magnitude > 0.1f)
		{
			if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Run) & (stamina > 0f))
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
		staminaBar.value = stamina / maxStamina * 100f;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (((other.transform.name == "Baldi") & !gc.debugMode) && (!baldi.GetComponent<AmmoEffect>().isDead & canBeDamaged))
		{
			Die();
		}
		else if (other.tag == "OutsideTrigger")
		{
			isOutside = true;
		}
		else if (other.transform.name == "Gotta Sweep" && bootsActive && PlayerPrefs.GetInt("Objectasks") == 1 && PlayerPrefs.GetInt("MK187") == 0)
		{
			PlayerPrefs.SetInt("MK187", 1);
			TaskPointScript.Instance.AddPoint();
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
		else if (other.tag == "OutsideTrigger")
		{
			staminaRate *= 2f;
			if (stamina < staminaDoubleMax)
			{
				stamina += staminaRate * Time.deltaTime;
			}
			staminaBar.value = stamina / staminaDoubleMax * 200f;
		}
		else
		{
			staminaRate = 10f;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.transform.name == "Office Trigger")
		{
			ResetGuilt("escape", door.lockTime);
			if (PlayerPrefs.GetInt("Objectasks") == 1 && PlayerPrefs.GetInt("GamerFoxy") == 0 && guiltType == "escape" && door.lockTime > 0f)
			{
				PlayerPrefs.SetInt("GamerFoxy", 1);
				TaskPointScript.Instance.AddPoint();
			}
		}
		else if (other.transform.name == "Gotta Sweep")
		{
			sweeping = false;
		}
		else if (other.transform.name == "1st Prize")
		{
			hugging = false;
		}
		else if (other.tag == "OutsideTrigger")
		{
			isOutside = false;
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

	public void Die()
	{
		gameOver = true;
		RenderSettings.skybox = blackSky;
		StartCoroutine(KeepTheHudOff());
	}

	public void Heal(float amount)
	{
		currentHP += amount;
		if (currentHP >= maxHP)
		{
			currentHP = maxHP;
		}
		UpdateHealthBar();
	}

	public void Damage(float amount)
	{
		if (!canBeDamaged)
		{
			return;
		}
		float pitch = Random.Range(0.8f, 1.2f);
		healthAudio.pitch = pitch;
		if (shieldOn)
		{
			healthAudio.PlayOneShot(damageShield);
			currentShield -= amount;
			if (currentShield <= 0f)
			{
				shieldOn = false;
			}
		}
		else
		{
			healthAudio.PlayOneShot(damageHealth);
			currentHP -= amount;
			if (currentHP <= 0f)
			{
				Die();
			}
		}
		UpdateHealthBar();
	}

	public void GetShield(float amount)
	{
		if (shieldOn)
		{
			currentShield += amount;
			if (currentShield >= maxShield)
			{
				currentShield = maxShield;
			}
		}
		UpdateHealthBar();
	}

	public void UpdateHealthBar()
	{
		shieldBar.value = currentShield;
		healthBar.value = currentHP;
		if (shieldOn)
		{
			StartCoroutine(BarFlashShield());
		}
		else
		{
			StartCoroutine(BarFlashHealth());
		}
	}

	public IEnumerator BarFlashShield()
	{
		shieldFill.sprite = shieldFlash;
		yield return new WaitForSeconds(0.05f);
		shieldFill.sprite = shieldNormal;
	}

	public IEnumerator BarFlashHealth()
	{
		healthFill.sprite = healthFlash;
		yield return new WaitForSeconds(0.05f);
		healthFill.sprite = healthNormal;
	}

	public void OnSpeedChange(float multiply)
	{
		walkSpeed = baseWalkSpeed * multiply;
		runSpeed = baseRunSpeed * multiply;
	}
}
