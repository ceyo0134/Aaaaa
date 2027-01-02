using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
	public CursorControllerScript cursorController;

	public PlayerScript player;

	public Transform playerTransform;

	public CharacterController playerCharacter;

	public Collider playerCollider;

	public AILocationSelectorScript AILocationSelector;

	public Transform cameraTransform;

	public Camera playerCamera;

	private int cullingMask;

	public EntranceScript entrance_0;

	public EntranceScript entrance_1;

	public EntranceScript entrance_2;

	public EntranceScript entrance_3;

	public GameObject baldiTutor;

	public GameObject baldiCutscene;

	public GameObject baldi;

	public GameObject baldiTutor2;

	public GameObject baldiCutscene2;

	public GameObject baldi2;

	public GameObject baldiTutor3;

	public GameObject baldiCutscene3;

	public GameObject baldi3;

	public GameObject baldiTutorCubed;

	public GameObject baldiCutsceneCubed;

	public GameObject baldiCubed;

	public GameObject baldiSymbol;

	public GameObject baldiCutscenePISSED;

	public GameObject baldiPISSED;

	public GameObject twoplush;

	public BaldiScript baldiScrpt;

	public AudioClip aud_Prize;

	public AudioClip aud_PrizeMobile;

	public AudioClip aud_AllNotebooks;

	public AudioClip aud_Teleport;

	private bool flipped;

	public GameObject principal;

	public GameObject crafters;

	public GameObject playtime;

	public PlaytimeScript playtimeScript;

	public GameObject gottaSweep;

	public GameObject bully;

	public GameObject firstPrize;

	public GameObject TestEnemy;

	public FirstPrizeScript firstPrizeScript;

	public GameObject quarter;

	public AudioSource tutorBaldi;

	public RectTransform boots;

	public string mode;

	public int notebooks;

	public int failedNotebooks;

	public bool spoopMode;

	public bool finaleMode;

	public bool debugMode;

	public bool mouseLocked;

	public int exitsReached;

	public int itemSelected;

	public int[] item = new int[3];

	public RawImage[] itemSlot = new RawImage[3];

	private string[] itemNames = new string[12]
	{
		"Nothing", "Energy flavored Zesty Bar", "Yellow Door Lock", "Principal's Keys", "BSODA", "Quarter", "Baldi Anti Hearing and Disorienting Tape", "Alarm Clock", "WD-NoSquee (Door Type)", "Safety Scissors",
		"Big Ol' Boots", "Teleportation Teleporter"
	};

	public TMP_Text itemText;

	public Texture[] itemTextures = new Texture[10];

	public GameObject bsodaSpray;

	public GameObject bsodaSprayBUFFED;

	public GameObject alarmClock;

	public TMP_Text notebookCount;

	public GameObject pauseMenu;

	public string ExitGameScene;

	public GameObject highScoreText;

	public GameObject warning;

	public GameObject reticle;

	public RectTransform itemSelect;

	public int[] itemSelectOffset;

	public int itemSelectPosition;

	private bool gamePaused;

	private bool learningActive;

	private float gameOverDelay;

	public string GameOverScene;

	private AudioSource audioDevice;

	public AudioClip aud_Soda;

	public AudioClip aud_Spray;

	public AudioClip aud_buzz;

	public AudioClip aud_Hang;

	public AudioClip aud_MachineQuiet;

	public AudioClip aud_MachineStart;

	public AudioClip aud_MachineRev;

	public AudioClip aud_MachineLoop;

	public AudioClip aud_Switch;

	public AudioSource schoolMusic;

	public AudioSource learnMusic;

	public AudioSource chaseMusic;

	public AudioSource pauseMusic;

	public AudioClip mus_Chase;

	public AudioClip mus_introChase;

	public AudioClip mus_Chase2;

	public AudioClip mus_introChase2;

	public AudioClip mus_Chase3;

	public AudioClip mus_introChase3;

	public float waitTime;

	public bool ActiveWait;

	public GameObject distanceText;

	public GameObject distanceText1;

	public GameObject distanceText2;

	public GameObject distanceText3;

	public GameObject distanceText4;

	public TMP_Text sevenTextObject;

	public NavMeshAgent PRIagent;

	public NavMeshAgent PTagent;

	public NavMeshAgent AnCagent;

	public NavMeshAgent BALagent;

	public GameObject notebooksround2;

	public SpriteRenderer BALsprite;

	public Sprite phase2;

	public GameObject ceiling;

	public BaldiScript baldiScrptround2;

	public GameObject fakefog;

	private void Start()
	{
		cullingMask = playerCamera.cullingMask;
		audioDevice = GetComponent<AudioSource>();
		mode = PlayerPrefs.GetString("CurrentMode");
		if (mode == "endless")
		{
			baldiScrpt.endless = true;
		}
		if (mode == "easy")
		{
			baldiScrpt.speed = 90f;
		}
		if (mode == "baby")
		{
			twoplush.SetActive(true);
			baldiTutor.SetActive(false);
		}
		if (mode == "triple")
		{
			baldiTutor2.SetActive(true);
			baldiTutor3.SetActive(true);
		}
		if (mode == "cubed")
		{
			player.walkSpeed += 60f;
			player.runSpeed += 75f;
			baldiTutor.SetActive(false);
			baldiTutorCubed.SetActive(true);
			sevenTextObject.text = "JohnDoesRandomStuff Cubed";
			PTagent.speed += 50f;
			AnCagent.speed += 30f;
			firstPrizeScript.normSpeed += 50f;
			firstPrizeScript.runSpeed += 150f;
			firstPrizeScript.turnSpeed += 100f;
			PRIagent.speed += 75f;
		}
		if (mode == "33")
		{
			player.walkSpeed += 20f;
			player.runSpeed += 20f;
			baldiTutor.SetActive(false);
			sevenTextObject.text = "J o h n D o e s R a n d o m S t u f f";
			fakefog.SetActive(true);
		}
		if (mode == "round2")
		{
			baldiTutor.SetActive(false);
			player.walkSpeed += 20f;
			player.runSpeed += 20f;
			sevenTextObject.text = "JohnDoesRandomStuff ROUND 2";
			baldiScrptround2.speed += 1000f;
			BALagent.acceleration += 1250f;
			baldiCutscenePISSED.SetActive(true);
			notebooksround2.SetActive(true);
		}
		if (mode != "33")
		{
			schoolMusic.Play();
			if (mode == "round2")
			{
				schoolMusic.pitch = 0.85f;
			}
		}
		LockMouse();
		UpdateNotebookCount();
		itemSelected = 0;
		gameOverDelay = 0.5f;
		RenderSettings.ambientLight = Color.gray;
	}

	private void Update()
	{
		if (!learningActive)
		{
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.PauseOrCancel) && !player.gameOver)
			{
				if (!gamePaused)
				{
					PauseGame();
				}
				else
				{
					UnpauseGame();
				}
			}
			if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.Y) & gamePaused)
			{
				ExitGame();
			}
			else if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.N) & gamePaused)
			{
				UnpauseGame();
			}
			if (!gamePaused & (Time.timeScale != 1f))
			{
				Time.timeScale = 1f;
			}
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.UseItem) && Time.timeScale != 0f)
			{
				UseItem();
			}
			if (ControlFreak2.CF2Input.GetAxis("Mouse ScrollWheel") > 0f && Time.timeScale != 0f)
			{
				DecreaseItemSelection();
			}
			else if (ControlFreak2.CF2Input.GetAxis("Mouse ScrollWheel") < 0f && Time.timeScale != 0f)
			{
				IncreaseItemSelection();
			}
			if (Time.timeScale != 0f)
			{
				if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot0))
				{
					itemSelected = 0;
					UpdateItemSelection();
				}
				else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot1))
				{
					itemSelected = 1;
					UpdateItemSelection();
				}
				else if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Slot2))
				{
					itemSelected = 2;
					UpdateItemSelection();
				}
			}
		}
		else if (Time.timeScale != 0f)
		{
			Time.timeScale = 0f;
		}
		if ((player.stamina < 0f) & !warning.activeSelf)
		{
			warning.SetActive(true);
		}
		else if ((player.stamina > 0f) & warning.activeSelf)
		{
			warning.SetActive(false);
		}
		if (player.gameOver)
		{
			if (mode == "endless" && notebooks > PlayerPrefs.GetInt("HighBooks") && !highScoreText.activeSelf)
			{
				highScoreText.SetActive(true);
			}
			Time.timeScale = 0f;
			gameOverDelay -= Time.unscaledDeltaTime * 0.5f;
			playerCamera.farClipPlane = gameOverDelay * 400f;
			audioDevice.PlayOneShot(aud_buzz);
			if (gameOverDelay <= 0f)
			{
				if (mode == "endless")
				{
					if (notebooks > PlayerPrefs.GetInt("HighBooks"))
					{
						PlayerPrefs.SetInt("HighBooks", notebooks);
					}
					PlayerPrefs.SetInt("CurrentBooks", notebooks);
				}
				Time.timeScale = 1f;
				SceneManager.LoadScene(GameOverScene);
			}
		}
		if ((waitTime <= 22f) & ActiveWait)
		{
			waitTime += 1f * Time.deltaTime;
		}
		if ((waitTime >= 22f) & ActiveWait)
		{
			baldi.SetActive(true);
			baldiCutscene.SetActive(false);
			baldiCutscene2.SetActive(false);
			baldiCutscene3.SetActive(false);
			baldiCutsceneCubed.SetActive(false);
			baldiCutscenePISSED.SetActive(false);
			ActiveWait = false;
			if (mode == "triple")
			{
				baldi2.SetActive(true);
				baldi3.SetActive(true);
			}
			if (mode == "cubed")
			{
				baldi.SetActive(false);
				baldiCubed.SetActive(true);
			}
			if (mode == "33")
			{
				baldi.SetActive(false);
				baldiSymbol.SetActive(true);
			}
			if (mode == "round2")
			{
				baldi.SetActive(false);
				baldiPISSED.SetActive(true);
			}
			if (mode == "baby")
			{
				baldi.SetActive(false);
			}
		}
	}

	private void UpdateNotebookCount()
	{
		if (mode == "story" || mode == "easy" || mode == "triple" || mode == "cubed" || mode == "33" || mode == "baby")
		{
			notebookCount.text = notebooks + "/35 Demonlist Mods";
		}
		if (mode != "round2" && notebooks == 35)
		{
			ActivateFinaleMode();
			if (mode != "33")
			{
				if (mode == "cubed")
				{
					audioDevice.pitch = 1.3f;
				}
				audioDevice.PlayOneShot(aud_AllNotebooks, 0.8f);
			}
		}
		if (mode == "round2")
		{
			notebookCount.text = notebooks + "/70 Demonlist Mods";
			if (notebooks == 35)
			{
				StartCoroutine(RainbowLighting());
				ceiling.SetActive(false);
				baldiScrptround2.speed += 1000f;
				BALagent.acceleration += 1250f;
				BALsprite.sprite = phase2;
			}
			if (notebooks == 70)
			{
				ActivateFinaleMode();
				audioDevice.PlayOneShot(aud_AllNotebooks, 0.8f);
			}
		}
		if ((notebooks == 1) & !spoopMode)
		{
			quarter.SetActive(true);
			tutorBaldi.PlayOneShot(aud_Prize);
		}
	}

	public void CollectNotebook()
	{
		notebooks++;
		UpdateNotebookCount();
	}

	public void LockMouse()
	{
		if (!learningActive)
		{
			cursorController.LockCursor();
			mouseLocked = true;
			reticle.SetActive(true);
		}
	}

	public void UnlockMouse()
	{
		cursorController.UnlockCursor();
		mouseLocked = false;
		reticle.SetActive(false);
	}

	public void PauseGame()
	{
		if (learningActive)
		{
			return;
		}
		UnlockMouse();
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		foreach (AudioSource audioSource in array)
		{
			if (audioSource != pauseMusic)
			{
				audioSource.Pause();
			}
		}
		pauseMusic.Play();
		Time.timeScale = 0f;
		gamePaused = true;
		pauseMenu.SetActive(true);
	}

	public void ExitGame()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(ExitGameScene);
	}

	public void UnpauseGame()
	{
		pauseMusic.Stop();
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		foreach (AudioSource audioSource in array)
		{
			if (audioSource != pauseMusic)
			{
				audioSource.UnPause();
			}
		}
		Time.timeScale = 1f;
		gamePaused = false;
		pauseMenu.SetActive(false);
		LockMouse();
	}

	public void ActivateSpoopMode()
	{
		spoopMode = true;
		entrance_0.Lower();
		entrance_1.Lower();
		entrance_2.Lower();
		entrance_3.Lower();
		baldiTutor.SetActive(false);
		baldiTutor2.SetActive(false);
		baldiTutor3.SetActive(false);
		baldiTutorCubed.SetActive(false);
		baldiCutscene.SetActive(true);
		principal.SetActive(true);
		crafters.SetActive(true);
		playtime.SetActive(true);
		gottaSweep.SetActive(false);
		bully.SetActive(false);
		firstPrize.SetActive(true);
		TestEnemy.SetActive(true);
		audioDevice.PlayOneShot(aud_Hang);
		learnMusic.Stop();
		schoolMusic.Stop();
		if (mode != "33")
		{
			StartCoroutine(ChaseIntro());
		}
		distanceText.SetActive(true);
		ActiveWait = true;
		if (mode == "triple")
		{
			baldiCutscene2.SetActive(true);
			baldiCutscene3.SetActive(true);
			distanceText2.SetActive(true);
			principal.SetActive(false);
		}
		if (mode == "cubed")
		{
			baldiCutscene.SetActive(false);
			baldiCutsceneCubed.SetActive(true);
			distanceText1.SetActive(true);
			distanceText.SetActive(false);
		}
		if (mode == "33")
		{
			baldiCutscene.SetActive(false);
			distanceText3.SetActive(true);
			distanceText.SetActive(false);
			principal.SetActive(false);
			crafters.SetActive(false);
			playtime.SetActive(false);
			firstPrize.SetActive(false);
			TestEnemy.SetActive(false);
		}
		if (mode == "round2")
		{
			distanceText4.SetActive(true);
			distanceText.SetActive(false);
			baldiCutscene.SetActive(false);
			baldiCutscenePISSED.transform.position = new Vector3(5f, 0.25f, 5f);
		}
		if (mode == "baby")
		{
			distanceText.SetActive(false);
			baldiCutscene.SetActive(false);
		}
	}

	private void ActivateFinaleMode()
	{
		finaleMode = true;
		entrance_0.Raise();
		entrance_1.Raise();
		entrance_2.Raise();
		entrance_3.Raise();
	}

	public void GetAngry(float value)
	{
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		baldiScrpt.GetAngry(value);
	}

	public void ActivateLearningGame()
	{
		learningActive = true;
		UnlockMouse();
		tutorBaldi.Stop();
		if (!spoopMode)
		{
			schoolMusic.Stop();
			learnMusic.Play();
		}
	}

	public void DeactivateLearningGame(GameObject subject)
	{
		playerCamera.cullingMask = cullingMask;
		learningActive = false;
		Object.Destroy(subject);
		LockMouse();
		if (player.stamina < 100f)
		{
			player.stamina = 100f;
		}
		if (!spoopMode)
		{
			schoolMusic.Play();
			learnMusic.Stop();
		}
	}

	private void IncreaseItemSelection()
	{
		itemSelected++;
		if (itemSelected > 2)
		{
			itemSelected = 0;
		}
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	private void DecreaseItemSelection()
	{
		itemSelected--;
		if (itemSelected < 0)
		{
			itemSelected = 2;
		}
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	public void UpdateItemSelection()
	{
		itemSelect.anchoredPosition = new Vector3(itemSelectOffset[itemSelected], itemSelectPosition);
		UpdateItemName();
	}

	public void CollectItem(int item_ID)
	{
		if (item[0] == 0)
		{
			item[0] = item_ID;
			itemSlot[0].texture = itemTextures[item_ID];
		}
		else if (item[1] == 0)
		{
			item[1] = item_ID;
			itemSlot[1].texture = itemTextures[item_ID];
		}
		else if (item[2] == 0)
		{
			item[2] = item_ID;
			itemSlot[2].texture = itemTextures[item_ID];
		}
		else
		{
			item[itemSelected] = item_ID;
			itemSlot[itemSelected].texture = itemTextures[item_ID];
		}
		UpdateItemName();
	}

	public void UseItem()
	{
		if (item[itemSelected] == 0)
		{
			return;
		}
		if (item[itemSelected] == 1)
		{
			player.stamina = player.maxStamina * 2f;
			ResetItem();
		}
		else if (item[itemSelected] == 2)
		{
			RaycastHit hitInfo;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hitInfo) && ((hitInfo.collider.tag == "SwingingDoor") & (Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)))
			{
				hitInfo.collider.gameObject.GetComponent<SwingingDoorScript>().LockDoor(15f);
				ResetItem();
			}
		}
		else if (item[itemSelected] == 3)
		{
			RaycastHit hitInfo2;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hitInfo2) && ((hitInfo2.collider.tag == "Door") & (Vector3.Distance(playerTransform.position, hitInfo2.transform.position) <= 10f)))
			{
				DoorScript component = hitInfo2.collider.gameObject.GetComponent<DoorScript>();
				if (component.DoorLocked)
				{
					component.UnlockDoor();
					component.OpenDoor();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 4)
		{
			if (mode != "round2")
			{
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
			}
			if ((mode == "round2") & (notebooks <= 35))
			{
				Object.Instantiate(bsodaSprayBUFFED, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSprayBUFFED, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSprayBUFFED, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSprayBUFFED, playerTransform.position, cameraTransform.rotation);
			}
			if ((mode == "round2") & (notebooks >= 35))
			{
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
			}
			ResetItem();
			player.ResetGuilt("drink", 1f);
			audioDevice.PlayOneShot(aud_Soda);
			audioDevice.PlayOneShot(aud_Soda);
		}
		else if (item[itemSelected] == 5)
		{
			RaycastHit hitInfo3;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hitInfo3))
			{
				if ((hitInfo3.collider.name == "BSODAMachine") & (Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= 10f))
				{
					ResetItem();
					CollectItem(4);
				}
				else if ((hitInfo3.collider.name == "ZestyMachine") & (Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= 10f))
				{
					ResetItem();
					CollectItem(1);
				}
				else if ((hitInfo3.collider.name == "PayPhone") & (Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= 10f))
				{
					hitInfo3.collider.gameObject.GetComponent<TapePlayerScript>().Play();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 6)
		{
			RaycastHit hitInfo4;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hitInfo4) && ((hitInfo4.collider.name == "TapePlayer") & (Vector3.Distance(playerTransform.position, hitInfo4.transform.position) <= 10f)))
			{
				hitInfo4.collider.gameObject.GetComponent<TapePlayerScript>().Play();
				ResetItem();
			}
		}
		else if (item[itemSelected] == 7)
		{
			Object.Instantiate(alarmClock, playerTransform.position, cameraTransform.rotation).GetComponent<AlarmClockScript>().baldi = baldiScrpt;
			ResetItem();
		}
		else if (item[itemSelected] == 8)
		{
			RaycastHit hitInfo5;
			if (Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hitInfo5) && ((hitInfo5.collider.tag == "Door") & (Vector3.Distance(playerTransform.position, hitInfo5.transform.position) <= 10f)))
			{
				hitInfo5.collider.gameObject.GetComponent<DoorScript>().SilenceDoor();
				ResetItem();
				audioDevice.PlayOneShot(aud_Spray);
			}
		}
		else if (item[itemSelected] == 9)
		{
			Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f));
			RaycastHit hitInfo6;
			if (player.jumpRope)
			{
				player.DeactivateJumpRope();
				playtimeScript.Disappoint();
				ResetItem();
			}
			else if (Physics.Raycast(ray, out hitInfo6) && hitInfo6.collider.name == "1st Prize")
			{
				firstPrizeScript.GoCrazy();
				ResetItem();
			}
		}
		else if (item[itemSelected] == 10)
		{
			player.ActivateBoots();
			StartCoroutine(BootAnimation());
			ResetItem();
		}
		else if (item[itemSelected] == 11)
		{
			StartCoroutine(Teleporter());
			ResetItem();
		}
	}

	private IEnumerator BootAnimation()
	{
		float time = 15f;
		float height = 375f;
		boots.gameObject.SetActive(true);
		Vector3 localPosition;
		while (height > -375f)
		{
			height -= 375f * Time.deltaTime;
			time -= Time.deltaTime;
			localPosition = boots.localPosition;
			localPosition.y = height;
			boots.localPosition = localPosition;
			yield return null;
		}
		localPosition = boots.localPosition;
		localPosition.y = -375f;
		boots.localPosition = localPosition;
		boots.gameObject.SetActive(false);
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		boots.gameObject.SetActive(true);
		while (height < 375f)
		{
			height += 375f * Time.deltaTime;
			localPosition = boots.localPosition;
			localPosition.y = height;
			boots.localPosition = localPosition;
			yield return null;
		}
		localPosition = boots.localPosition;
		localPosition.y = 375f;
		boots.localPosition = localPosition;
		boots.gameObject.SetActive(false);
	}

	private IEnumerator Teleporter()
	{
		playerCharacter.enabled = false;
		playerCollider.enabled = false;
		int teleports = Random.Range(12, 16);
		int teleportCount = 0;
		float baseTime = 0.2f;
		float currentTime = baseTime;
		float increaseFactor = 1.1f;
		while (teleportCount < teleports)
		{
			currentTime -= Time.deltaTime;
			if (currentTime < 0f)
			{
				Teleport();
				teleportCount++;
				baseTime *= increaseFactor;
				currentTime = baseTime;
			}
			if (flipped)
			{
				player.height = 6f;
			}
			else
			{
				player.height = 4f;
			}
			yield return null;
		}
		playerCharacter.enabled = true;
		playerCollider.enabled = true;
	}

	private IEnumerator ChaseIntro()
	{
		chaseMusic.clip = mus_introChase;
		if (mode == "triple")
		{
			chaseMusic.clip = mus_introChase2;
		}
		if (mode == "round2")
		{
			chaseMusic.clip = mus_introChase3;
		}
		chaseMusic.Play();
		yield return new WaitForSeconds(chaseMusic.clip.length);
		chaseMusic.clip = mus_Chase;
		chaseMusic.loop = true;
		if (mode == "triple")
		{
			chaseMusic.clip = mus_Chase2;
		}
		if (mode == "round2")
		{
			chaseMusic.clip = mus_Chase3;
		}
		chaseMusic.Play();
	}

	public IEnumerator RainbowLighting()
	{
		float hue = 0f;
		float speed = 0.25f;
		while (spoopMode)
		{
			hue += Time.deltaTime * speed;
			if (hue > 1f)
			{
				hue--;
			}
			RenderSettings.ambientLight = Color.HSVToRGB(hue, 1f, 1f);
			yield return null;
		}
	}

	private void Teleport()
	{
		AILocationSelector.GetNewTarget();
		player.transform.position = AILocationSelector.transform.position + Vector3.up * player.height;
		audioDevice.PlayOneShot(aud_Teleport);
	}

	private void ResetItem()
	{
		item[itemSelected] = 0;
		itemSlot[itemSelected].texture = itemTextures[0];
		UpdateItemName();
	}

	public void LoseItem(int id)
	{
		item[id] = 0;
		itemSlot[id].texture = itemTextures[0];
		UpdateItemName();
	}

	private void UpdateItemName()
	{
		itemText.text = itemNames[item[itemSelected]];
	}

	public void ExitReached()
	{
		exitsReached++;
		if (exitsReached == 1)
		{
			if (mode != "33")
			{
				RenderSettings.ambientLight = Color.red;
			}
			chaseMusic.pitch = 1.1f;
			audioDevice.pitch = 1f;
		}
		if (exitsReached == 2)
		{
			chaseMusic.pitch = 1.2f;
			audioDevice.pitch = 1f;
		}
		if (exitsReached == 3)
		{
			chaseMusic.pitch = 1.3f;
			audioDevice.pitch = 1f;
		}
	}

	public void Fliparoo()
	{
		flipped = true;
		player.height = 6f;
		player.fliparoo = 180f;
		player.flipaturn = -1f;
		Camera.main.GetComponent<CameraScript>().offset = new Vector3(0f, -1f, 0f);
	}
}
