using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
	private sealed class _003CKeepTheHudOff_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerScript _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CKeepTheHudOff_003Ed__7(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PlayerScript playerScript = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (playerScript.gameOver)
			{
				playerScript.hud.enabled = false;
				playerScript.jumpRopeScreen.SetActive(false);
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private sealed class _003CBootTimer_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerScript _003C_003E4__this;

		private float _003Ctime_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CBootTimer_003Ed__15(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PlayerScript playerScript = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctime_003E5__2 = 15f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctime_003E5__2 > 0f)
			{
				_003Ctime_003E5__2 -= Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			playerScript.bootsActive = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private sealed class _003CNoSqueesTimer_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerScript _003C_003E4__this;

		private float _003Ctime_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CNoSqueesTimer_003Ed__17(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			PlayerScript playerScript = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctime_003E5__2 = 35f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctime_003E5__2 > 0f)
			{
				_003Ctime_003E5__2 -= Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			UnityEngine.Object.Destroy(GameObject.Find("DustCloudPlayer(Clone)"));
			playerScript.invisible = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public GameControllerScript gc;

	public BaldiScript baldi;

	public DoorScript door;

	public PlaytimeScript playtime;

	private CameraScript cs;

	public bool invisible;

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

	public Transform deadTrans;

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
		cs = Camera.main.GetComponent<CameraScript>();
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
	}

	private void Update()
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
			return;
		}
		sweeping = false;
		hugging = false;
	}

	private void MouseMove()
	{
		playerRotation.eulerAngles = new Vector3(playerRotation.eulerAngles.x, playerRotation.eulerAngles.y, fliparoo);
		playerRotation.eulerAngles += Vector3.up * ControlFreak2.CF2Input.GetAxis("Mouse X") * mouseSensitivity * Time.timeScale * flipaturn;
		transform.rotation = playerRotation;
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
		if (cc.velocity.magnitude > 0.1f)
		{
			if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Run) & (stamina > 0f))
			{
				stamina -= staminaRate * Time.deltaTime;
			}
			else if (stamina < maxStamina)
			{
				stamina += staminaRate * Time.deltaTime;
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
		if ((bool)other.GetComponent<BaldiScript>() & !gc.debugMode)
		{
			SetCameraPosition(other.gameObject);
			deadTrans = other.transform;
			gameOver = true;
			RenderSettings.skybox = blackSky;
			StartCoroutine(KeepTheHudOff());
		}
		else if ((other.transform.name == "Playtime") & !jumpRope & (playtime.playCool <= 0f))
		{
			ActivateJumpRope();
		}
	}

	private void SetCameraPosition(GameObject other)
	{
		if (other.name.Contains("HyperDeath"))
		{
			cs.BaldiOffset = new Vector3(1f, 5f, 2f);
		}
		else if (other.name.Contains("Pnuemeno"))
		{
			cs.BaldiOffset = new Vector3(0f, 5f, 2f);
		}
		else if (other.name.Contains("JohnCubed"))
		{
			cs.BaldiOffset = new Vector3(0f, 2f, 2f);
		}
		else if (other.name.Contains("John33"))
		{
			cs.BaldiOffset = new Vector3(0f, 1.5f, 5f);
		}
		else if (other.name.Contains("TwoPlush"))
		{
			cs.BaldiOffset = new Vector3(0f, 2f, 2f);
		}
	}

	public IEnumerator KeepTheHudOff()
	{
		return new _003CKeepTheHudOff_003Ed__7(0)
		{
			_003C_003E4__this = this
		};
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
		jumpRopeScreen.SetActive(true);
		jumpRope = true;
		frozenPosition = transform.position;
	}

	public void DeactivateJumpRope()
	{
		jumpRopeScreen.SetActive(false);
		jumpRope = false;
	}

	public void ActivateBoots()
	{
		bootsActive = true;
		StartCoroutine(BootTimer());
	}

	private IEnumerator BootTimer()
	{
		return new _003CBootTimer_003Ed__15(0)
		{
			_003C_003E4__this = this
		};
	}

	public void ActivateNoSquees()
	{
		invisible = true;
		StartCoroutine(NoSqueesTimer());
	}

	private IEnumerator NoSqueesTimer()
	{
		return new _003CNoSqueesTimer_003Ed__17(0)
		{
			_003C_003E4__this = this
		};
	}
}
