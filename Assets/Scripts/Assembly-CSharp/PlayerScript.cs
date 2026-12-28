using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
	[Header("Baslangic Hizlari")]
	public float baslangicWalkSpeed = 12f;

	public float baslangicRunSpeed = 18f;

	[Header("Kovalamaca Hiz Ayari")]
	public float chaseHizCarpani = 1f;

	[Header("Kovalamaca Hareket Dongu Sesi")]
	public AudioSource chaseHareketAudioSource;

	public AudioClip chaseMusicClip;

	public AudioClip yurumeDonguSesi;

	public AudioClip kosmaDonguSesi;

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

	public float walkSpeed = 12f;

	public float runSpeed = 18f;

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

	private void Start()
	{
		walkSpeed = baslangicWalkSpeed;
		runSpeed = baslangicRunSpeed;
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
		if (chaseHareketAudioSource == null)
		{
			chaseHareketAudioSource = GetComponent<AudioSource>();
		}
		if (chaseHareketAudioSource == null)
		{
			chaseHareketAudioSource = gameObject.AddComponent<AudioSource>();
		}
		chaseHareketAudioSource.playOnAwake = false;
		chaseHareketAudioSource.loop = true;
		chaseHareketAudioSource.spatialBlend = 0f;
	}

	private void Update()
	{
		transform.position = new Vector3(transform.position.x, height, transform.position.z);
		MouseMove();
		PlayerMove();
		StaminaCheck();
		GuiltCheck();
		ChaseHareketSesiKontrol();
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
			return;
		}
		sweeping = false;
		hugging = false;
	}

	private bool ChaseMusicClipOynuyorMu()
	{
		if (gc == null || gc.chaseMusic == null || !gc.chaseMusic.isPlaying || gc.chaseMusic.clip == null)
		{
			return false;
		}
		if (chaseMusicClip != null)
		{
			return gc.chaseMusic.clip == chaseMusicClip;
		}
		return gc.chaseMusic.clip.name == "ChaseMusic";
	}

	private void ChaseHareketSesiKontrol()
	{
		if (chaseHareketAudioSource == null)
		{
			return;
		}
		bool flag = ChaseMusicClipOynuyorMu();
		bool flag2 = Time.timeScale > 0f && !gameOver && !jumpRope && (gc == null || !gc.learningActive);
		bool flag3 = cc != null && cc.velocity.magnitude > 0.1f;
		bool flag4 = flag3 && stamina > 0f && Singleton<InputManager>.Instance.GetActionKey(InputAction.Run);
		if (!flag || !flag2 || !flag3)
		{
			if (chaseHareketAudioSource.isPlaying)
			{
				chaseHareketAudioSource.Stop();
			}
			return;
		}
		AudioClip audioClip;
		if (flag4)
		{
			audioClip = ((kosmaDonguSesi != null) ? kosmaDonguSesi : yurumeDonguSesi);
		}
		else
		{
			audioClip = ((yurumeDonguSesi != null) ? yurumeDonguSesi : kosmaDonguSesi);
		}
		if (audioClip == null)
		{
			if (chaseHareketAudioSource.isPlaying)
			{
				chaseHareketAudioSource.Stop();
			}
			return;
		}
		chaseHareketAudioSource.loop = true;
		if (chaseHareketAudioSource.clip != audioClip)
		{
			chaseHareketAudioSource.clip = audioClip;
			chaseHareketAudioSource.Play();
		}
		else if (!chaseHareketAudioSource.isPlaying)
		{
			chaseHareketAudioSource.Play();
		}
	}

	private void MouseMove()
	{
		playerRotation.eulerAngles = new Vector3(playerRotation.eulerAngles.x, playerRotation.eulerAngles.y, fliparoo);
		playerRotation.eulerAngles += Vector3.up * ControlFreak2.CF2Input.GetAxis("Mouse X") * mouseSensitivity * Time.timeScale * flipaturn;
		transform.rotation = playerRotation;
	}

	private void PlayerMove()
	{
		// Joystick: kendi olu bolgesi var; burada sadece kisa bir yumusatma, itme miktari hizi belirler.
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
			if ((cc.velocity.magnitude > 0.1f) & !hugging & !sweeping)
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

	public void SetHizlar(float yeniWalkSpeed, float yeniRunSpeed)
	{
		walkSpeed = yeniWalkSpeed;
		runSpeed = yeniRunSpeed;
	}

	public void KovalamacaHizlariniUygula(float hedefWalkSpeed, float hedefRunSpeed)
	{
		walkSpeed = hedefWalkSpeed * chaseHizCarpani;
		runSpeed = hedefRunSpeed * chaseHizCarpani;
	}
}
