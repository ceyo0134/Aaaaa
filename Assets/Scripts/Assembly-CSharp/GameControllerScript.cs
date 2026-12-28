using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
	private Coroutine chaseSequenceCoroutine;

	private Coroutine fogTransitionCoroutine;

	private Coroutine exitFogTransitionCoroutine;

	private Coroutine chaseImageCoroutine;

	private Coroutine whiteFlashCoroutine;

	private Coroutine cameraBurstCoroutine;

	private Coroutine serbestDiyalogCoroutine;

	private bool chaseHizlariKaliciAktif;

	private float normalFov = 60f;

	private bool zoomAktif;

	private bool oncekiFogDurumu;

	private bool serbestIkinciDefterTetiklendi;

	private bool serbestDiyalogAktif;

	private bool serbestDiyalogIlerlet;

	private float oncekiWalkSpeed;

	private float oncekiRunSpeed;

	private float oncekiFlipaturn;

	private readonly (string konusmaci, string satir)[] serbestDiyalogSatirlari = new (string, string)[7]
	{
		("Oyuncu", "Ogrenci: Noluyor lan?"),
		("Oyuncu", "Ogrenci: Neden etraf karardi?"),
		("Oyuncu", "Ogrenci: Bugun okullarin tatil olmasi gerekiyordu?"),
		("Dış Ses", "Dis Ses: Okulda guvenliklerinde oldugunu fark ettin"),
		("Dış Ses", "Dis Ses: Onlardan kacman lazim yoksa seni okuldan atarlar"),
		("Dış Ses", "Dis Ses: Bu guvenlikler seni gorunce dahada hizlaniyor."),
		("Dış Ses", "Dis Ses: Yani demem o ki dikkatli olman lazım")
	};

	[Header("Controllers & Player")]
	public CursorControllerScript cursorController;

	public PlayerScript player;

	public Transform playerTransform;

	public CharacterController playerCharacter;

	public Collider playerCollider;

	public AILocationSelectorScript AILocationSelector;

	public Transform cameraTransform;

	public Camera playerCamera;

	private int cullingMask;

	[Header("Exits & GameObjects")]
	public EntranceScript entrance_0;

	public EntranceScript entrance_1;

	public EntranceScript entrance_2;

	public EntranceScript entrance_3;

	public GameObject baldiTutor;

	public GameObject baldi;

	public BaldiScript baldiScrpt;

	[Header("Audio Clips")]
	public AudioClip aud_Prize;

	public AudioClip aud_PrizeMobile;

	public AudioClip aud_AllNotebooks;

	public AudioClip aud_Teleport;

	public AudioClip aud_Soda;

	public AudioClip aud_Spray;

	public AudioClip aud_buzz;

	public AudioClip aud_Hang;

	public AudioClip aud_MachineQuiet;

	public AudioClip aud_MachineStart;

	public AudioClip aud_MachineRev;

	public AudioClip aud_MachineLoop;

	public AudioClip aud_Switch;

	private bool flipped;

	[Header("Entities")]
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

	[Header("Audio Sources")]
	public AudioSource tutorBaldi;

	public AudioSource schoolMusic;

	public AudioSource learnMusic;

	public AudioSource chaseBaslangic;

	public AudioSource chaseMusic;

	private AudioSource audioDevice;

	[Header("2. Defter Görsel Efekt")]
	public Image chaseGorsel;

	public float gorselFadeSuresi = 0.75f;

	public float gorselBeklemeSuresi = 1.5f;

	[Header("Fog, Hız & Burst Effects")]
	public bool fogSistemiAktif = true;

	public KeyCode fogDegistirTusu;

	public float chaseWalkSpeed = 50f;

	public float chaseRunSpeed = 100f;

	public float fogTransitionDuration = 3f;

	public Image beyazEkran;

	public float beyazEkranBelirmeSuresi = 0.08f;

	public float beyazEkranSonmeSuresi = 0.45f;

	public float kameraAnimasyonSuresi = 0.45f;

	public float kameraSarsintiGucu = 0.18f;

	public float kameraEgimDerecesi = 4.5f;

	[Header("Serbest Sahne Siyah Fog & Diyalog")]
	public float serbestSiyahFogSuresi = 3f;

	public float diyalogHarfHizi = 0.035f;

	public GameObject diyalogPaneli;

	public TMP_Text konusmaciYazisi;

	public TMP_Text diyalogYazisi;

	public AudioSource diyalogAudioSource;

	public AudioClip diyalogSesi;

	[Header("Zom Zom Zoom Ayarı")]
	public float zoomFov = 30f;

	public float zoomHizi = 10f;

	[Header("YouTube Kanal Butonu")]
	public string youtubeKanalUrl = "https://www.youtube.com/";

	[Header("UI & Items")]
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

	public TMP_Text Yazi;

	public Texture[] itemTextures = new Texture[10];

	public GameObject bsodaSpray;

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

	public bool learningActive;

	private float gameOverDelay;

	public string GameOverScene;

	public GameObject baldi2;

	public GameObject baldi3;

	public GameObject baldi4;

	public GameObject baldi5;

	public GameObject baldi6;

	public GameObject baldi7;

	public GameObject baldi8;

	public GameObject baldi9;

	public GameObject baldi10;

	private void Start()
	{
		if (player == null)
		{
			player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
		}
		cullingMask = playerCamera.cullingMask;
		audioDevice = GetComponent<AudioSource>();
		mode = PlayerPrefs.GetString("CurrentMode");
		if (diyalogAudioSource == null)
		{
			diyalogAudioSource = gameObject.AddComponent<AudioSource>();
		}
		diyalogAudioSource.playOnAwake = false;
		diyalogAudioSource.loop = true;
		diyalogAudioSource.spatialBlend = 0f;
		if (player != null)
		{
			player.walkSpeed = player.baslangicWalkSpeed;
			player.runSpeed = player.baslangicRunSpeed;
		}
		if (playerCamera != null)
		{
			playerCamera.fieldOfView = 60f;
			normalFov = playerCamera.fieldOfView;
		}
		if (chaseGorsel != null)
		{
			Color color = chaseGorsel.color;
			color.a = 0f;
			chaseGorsel.color = color;
			chaseGorsel.gameObject.SetActive(value: false);
		}
		if (beyazEkran != null)
		{
			Color color2 = beyazEkran.color;
			color2.r = 1f;
			color2.g = 1f;
			color2.b = 1f;
			color2.a = 0f;
			beyazEkran.color = color2;
			beyazEkran.gameObject.SetActive(value: false);
		}
		if (diyalogPaneli != null)
		{
			diyalogPaneli.SetActive(value: false);
		}
		if (mode == "endless")
		{
			baldiScrpt.endless = true;
		}
		if (Yazi != null)
		{
			Yazi.gameObject.SetActive(value: false);
		}
		oncekiFogDurumu = fogSistemiAktif;
		if (!fogSistemiAktif)
		{
			RenderSettings.fog = false;
		}
		schoolMusic.Play();
		LockMouse();
		UpdateNotebookCount();
		itemSelected = 0;
		gameOverDelay = 0.5f;
	}

	private void Update()
	{
		if (player == null)
		{
			player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
		}
		if (serbestDiyalogAktif)
		{
			OyuncuHareketiniKilitle();
			if (SceneManager.GetActiveScene().name == "Serbest" && ControlFreak2.CF2Input.GetKeyDown(KeyCode.E))
			{
				serbestDiyalogIlerlet = true;
			}
		}
		if (fogDegistirTusu != KeyCode.None && !learningActive && Time.timeScale > 0f && ControlFreak2.CF2Input.GetKeyDown(fogDegistirTusu))
		{
			FogSisteminiDegistir();
		}
		if (oncekiFogDurumu != fogSistemiAktif)
		{
			oncekiFogDurumu = fogSistemiAktif;
			if (!fogSistemiAktif)
			{
				if (fogTransitionCoroutine != null)
				{
					StopCoroutine(fogTransitionCoroutine);
					fogTransitionCoroutine = null;
				}
				if (exitFogTransitionCoroutine != null)
				{
					StopCoroutine(exitFogTransitionCoroutine);
					exitFogTransitionCoroutine = null;
				}
				RenderSettings.fog = false;
			}
			else if (chaseMusic != null && chaseMusic.isPlaying)
			{
				StartFogTransition();
			}
		}
		if (player != null && !serbestDiyalogAktif)
		{
			bool flag = chaseMusic != null && chaseMusic.isPlaying;
			bool flag2 = !fogSistemiAktif || FogBeyazMi();
			if (!chaseHizlariKaliciAktif & flag & flag2)
			{
				chaseHizlariKaliciAktif = true;
			}
			if (chaseHizlariKaliciAktif)
			{
				player.KovalamacaHizlariniUygula(chaseWalkSpeed, chaseRunSpeed);
			}
			else
			{
				player.walkSpeed = player.baslangicWalkSpeed;
				player.runSpeed = player.baslangicRunSpeed;
			}
		}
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
			if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.Y) && gamePaused)
			{
				ExitGame();
			}
			else if (ControlFreak2.CF2Input.GetKeyDown(KeyCode.N) && gamePaused)
			{
				UnpauseGame();
			}
			if (!gamePaused && Time.timeScale != 1f)
			{
				Time.timeScale = 1f;
			}
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.UseItem) && Time.timeScale != 0f)
			{
				UseItem();
			}
			float axis = ControlFreak2.CF2Input.GetAxis("Mouse ScrollWheel");
			if (axis > 0f && Time.timeScale != 0f)
			{
				DecreaseItemSelection();
			}
			else if (axis < 0f && Time.timeScale != 0f)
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
		ZomZomZoomKontrol();
		if (player.stamina < 0f && !warning.activeSelf)
		{
			warning.SetActive(value: true);
		}
		else if (player.stamina > 0f && warning.activeSelf)
		{
			warning.SetActive(value: false);
		}
		if (player.gameOver)
		{
			if (mode == "endless" && notebooks > PlayerPrefs.GetInt("HighBooks") && !highScoreText.activeSelf)
			{
				highScoreText.SetActive(value: true);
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
		if (finaleMode && !audioDevice.isPlaying && exitsReached == 3)
		{
			audioDevice.clip = aud_MachineLoop;
			audioDevice.loop = true;
			audioDevice.Play();
		}
	}

	private void OyuncuHareketiniKilitle()
	{
		if (player == null)
		{
			player = UnityEngine.Object.FindFirstObjectByType<PlayerScript>();
		}
		if (!(player == null))
		{
			oncekiWalkSpeed = player.walkSpeed;
			oncekiRunSpeed = player.runSpeed;
			oncekiFlipaturn = player.flipaturn;
			player.walkSpeed = 0f;
			player.runSpeed = 0f;
			player.flipaturn = 0f;
		}
	}

	private void OyuncuHareketiniAc()
	{
		if (!(player == null))
		{
			player.flipaturn = ((oncekiFlipaturn != 0f) ? oncekiFlipaturn : 1f);
			if (chaseHizlariKaliciAktif)
			{
				player.KovalamacaHizlariniUygula(chaseWalkSpeed, chaseRunSpeed);
				return;
			}
			player.walkSpeed = ((oncekiWalkSpeed > 0f) ? oncekiWalkSpeed : player.baslangicWalkSpeed);
			player.runSpeed = ((oncekiRunSpeed > 0f) ? oncekiRunSpeed : player.baslangicRunSpeed);
		}
	}

	private void SiyahFogMesafesiniAyarla()
	{
		RenderSettings.fog = true;
		if (RenderSettings.fogMode == FogMode.Linear)
		{
			if (RenderSettings.fogEndDistance <= 5f)
			{
				RenderSettings.fogStartDistance = 1f;
				RenderSettings.fogEndDistance = 28f;
			}
		}
		else if (RenderSettings.fogDensity <= 0.001f)
		{
			RenderSettings.fogDensity = 0.08f;
		}
	}

	public void FogSisteminiAc()
	{
		fogSistemiAktif = true;
		oncekiFogDurumu = true;
		if (chaseMusic != null && chaseMusic.isPlaying)
		{
			StartFogTransition();
		}
	}

	public void FogSisteminiKapat()
	{
		fogSistemiAktif = false;
		oncekiFogDurumu = false;
		if (fogTransitionCoroutine != null)
		{
			StopCoroutine(fogTransitionCoroutine);
			fogTransitionCoroutine = null;
		}
		if (exitFogTransitionCoroutine != null)
		{
			StopCoroutine(exitFogTransitionCoroutine);
			exitFogTransitionCoroutine = null;
		}
		RenderSettings.fog = false;
	}

	public void FogSisteminiDegistir()
	{
		if (fogSistemiAktif)
		{
			FogSisteminiKapat();
		}
		else
		{
			FogSisteminiAc();
		}
	}

	public void YouTubeKanaliniAc()
	{
		if (!string.IsNullOrWhiteSpace(youtubeKanalUrl))
		{
			string text = youtubeKanalUrl.Trim();
			if (!text.StartsWith("http://") && !text.StartsWith("https://"))
			{
				text = "https://" + text;
			}
			Application.OpenURL(text);
		}
	}

	private void ZomZomZoomKontrol()
	{
		if (playerCamera == null)
		{
			return;
		}
		if (SceneManager.GetActiveScene().name == "Zom Zom" && !learningActive && Time.timeScale > 0f && (MobileZoom.Held || ControlFreak2.CF2Input.GetKey(KeyCode.E)))
		{
			if (!zoomAktif)
			{
				normalFov = playerCamera.fieldOfView;
				zoomAktif = true;
			}
			float b = Mathf.Clamp(zoomFov, 10f, normalFov);
			playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, b, Time.unscaledDeltaTime * zoomHizi);
		}
		else if (zoomAktif)
		{
			playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, normalFov, Time.unscaledDeltaTime * zoomHizi);
			if (Mathf.Abs(playerCamera.fieldOfView - normalFov) < 0.05f)
			{
				playerCamera.fieldOfView = normalFov;
				zoomAktif = false;
			}
		}
	}

	private bool FogBeyazMi()
	{
		if (!fogSistemiAktif)
		{
			return true;
		}
		if (!RenderSettings.fog)
		{
			return false;
		}
		Color fogColor = RenderSettings.fogColor;
		if (fogColor.r >= 0.99f && fogColor.g >= 0.99f)
		{
			return fogColor.b >= 0.99f;
		}
		return false;
	}

	public void CollectNotebook()
	{
		notebooks++;
		UpdateNotebookCount();
		if (Yazi != null)
		{
			StopCoroutine("YaziyiGosterCoroutine");
			StartCoroutine("YaziyiGosterCoroutine");
		}
		if (player != null && player.stamina < 100f)
		{
			player.stamina = 100f;
		}
		if (notebooks == 2 && SceneManager.GetActiveScene().name == "Serbest" && !serbestIkinciDefterTetiklendi)
		{
			serbestIkinciDefterTetiklendi = true;
			if (baldi != null)
			{
				baldi.SetActive(value: false);
			}
			if (baldi2 != null)
			{
				baldi2.SetActive(value: false);
			}
			if (serbestDiyalogCoroutine != null)
			{
				StopCoroutine(serbestDiyalogCoroutine);
			}
			serbestDiyalogCoroutine = StartCoroutine(SerbestSiyahFogVeDiyalogSekansi());
			return;
		}
		if (notebooks == 1)
		{
			if (quarter != null)
			{
				quarter.SetActive(value: true);
			}
			if (tutorBaldi != null && aud_Prize != null)
			{
				tutorBaldi.PlayOneShot(aud_Prize);
			}
			return;
		}
		if (notebooks == 2 && chaseGorsel != null)
		{
			if (chaseImageCoroutine != null)
			{
				StopCoroutine(chaseImageCoroutine);
			}
			chaseImageCoroutine = StartCoroutine(ShowFadeImageCoroutine());
		}
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		if (baldiScrpt != null)
		{
			if (!baldi.activeSelf)
			{
				baldi.SetActive(value: true);
			}
			baldiScrpt.GetAngry(1f);
		}
	}

	private void DiyalogSesiniBaslat()
	{
		if (!(diyalogAudioSource == null) && !(diyalogSesi == null))
		{
			diyalogAudioSource.clip = diyalogSesi;
			diyalogAudioSource.loop = true;
			if (!diyalogAudioSource.isPlaying)
			{
				diyalogAudioSource.Play();
			}
		}
	}

	private void DiyalogSesiniDurdur()
	{
		if (diyalogAudioSource != null && diyalogAudioSource.isPlaying)
		{
			diyalogAudioSource.Stop();
		}
	}

	private IEnumerator SerbestSiyahFogVeDiyalogSekansi()
	{
		serbestDiyalogAktif = true;
		OyuncuHareketiniKilitle();
		if (baldi != null)
		{
			baldi.SetActive(value: false);
		}
		if (baldi2 != null)
		{
			baldi2.SetActive(value: false);
		}
		if (fogTransitionCoroutine != null)
		{
			StopCoroutine(fogTransitionCoroutine);
			fogTransitionCoroutine = null;
		}
		SiyahFogMesafesiniAyarla();
		Color baslangicFog = RenderSettings.fogColor;
		float sure = Mathf.Max(0.1f, serbestSiyahFogSuresi);
		float gecen = 0f;
		while (gecen < sure)
		{
			if (SceneManager.GetActiveScene().name != "Serbest")
			{
				DiyalogSesiniDurdur();
				serbestDiyalogAktif = false;
				OyuncuHareketiniAc();
				yield break;
			}
			gecen += Time.deltaTime;
			float t = Mathf.Clamp01(gecen / sure);
			RenderSettings.fogColor = Color.Lerp(baslangicFog, Color.black, t);
			yield return null;
		}
		RenderSettings.fogColor = Color.black;
		yield return StartCoroutine(SerbestDiyalogAkisiniCalistir());
		serbestDiyalogAktif = false;
		OyuncuHareketiniAc();
		if (SceneManager.GetActiveScene().name == "Serbest")
		{
			if (fogSistemiAktif)
			{
				RenderSettings.fog = true;
				RenderSettings.fogColor = Color.white;
				chaseHizlariKaliciAktif = true;
			}
			if (!spoopMode)
			{
				ActivateSpoopMode();
			}
			if (baldi != null)
			{
				baldi.SetActive(value: true);
			}
			if (baldi2 != null)
			{
				baldi2.SetActive(value: true);
			}
			if (baldiScrpt != null)
			{
				baldiScrpt.GetAngry(1f);
			}
			if (chaseMusic != null && !chaseMusic.isPlaying)
			{
				chaseMusic.Play();
			}
		}
	}

	private IEnumerator SerbestDiyalogAkisiniCalistir()
	{
		if (SceneManager.GetActiveScene().name != "Serbest")
		{
			DiyalogSesiniDurdur();
			yield break;
		}
		serbestDiyalogAktif = true;
		serbestDiyalogIlerlet = false;
		if (diyalogPaneli != null)
		{
			diyalogPaneli.SetActive(value: true);
		}
		float harfSuresi = Mathf.Max(0.005f, diyalogHarfHizi);
		for (int i = 0; i < serbestDiyalogSatirlari.Length; i++)
		{
			if (SceneManager.GetActiveScene().name != "Serbest")
			{
				break;
			}
			string item = serbestDiyalogSatirlari[i].konusmaci;
			string item2 = serbestDiyalogSatirlari[i].satir;
			string tamMetin = ((konusmaciYazisi != null) ? item2 : (item + ": " + item2));
			if (konusmaciYazisi != null)
			{
				konusmaciYazisi.text = item + ":";
			}
			if (diyalogYazisi != null)
			{
				diyalogYazisi.text = "";
			}
			while (ControlFreak2.CF2Input.GetKey(KeyCode.E))
			{
				yield return null;
			}
			serbestDiyalogIlerlet = false;
			DiyalogSesiniBaslat();
			if (diyalogYazisi != null)
			{
				for (int c = 0; c < tamMetin.Length; c++)
				{
					if (SceneManager.GetActiveScene().name != "Serbest")
					{
						break;
					}
					if (serbestDiyalogIlerlet)
					{
						serbestDiyalogIlerlet = false;
						diyalogYazisi.text = tamMetin;
						break;
					}
					diyalogYazisi.text += tamMetin[c];
					yield return new WaitForSeconds(harfSuresi);
				}
				diyalogYazisi.text = tamMetin;
			}
			DiyalogSesiniDurdur();
			serbestDiyalogIlerlet = false;
			while (!serbestDiyalogIlerlet && !(SceneManager.GetActiveScene().name != "Serbest"))
			{
				yield return null;
			}
		}
		DiyalogSesiniDurdur();
		if (diyalogPaneli != null)
		{
			diyalogPaneli.SetActive(value: false);
		}
		serbestDiyalogIlerlet = false;
		serbestDiyalogCoroutine = null;
	}

	private IEnumerator YaziyiGosterCoroutine()
	{
		Yazi.gameObject.SetActive(value: true);
		yield return new WaitForSeconds(2.5f);
		Yazi.gameObject.SetActive(value: false);
	}

	private IEnumerator ShowFadeImageCoroutine()
	{
		chaseGorsel.gameObject.SetActive(value: true);
		Color col = chaseGorsel.color;
		col.a = 0f;
		chaseGorsel.color = col;
		float fadeDuration = Mathf.Max(0.01f, gorselFadeSuresi);
		float timer = 0f;
		while (timer < fadeDuration)
		{
			timer += Time.deltaTime;
			col.a = Mathf.Clamp01(timer / fadeDuration);
			chaseGorsel.color = col;
			yield return null;
		}
		col.a = 1f;
		chaseGorsel.color = col;
		yield return new WaitForSeconds(gorselBeklemeSuresi);
		timer = 0f;
		while (timer < fadeDuration)
		{
			timer += Time.deltaTime;
			col.a = 1f - Mathf.Clamp01(timer / fadeDuration);
			chaseGorsel.color = col;
			yield return null;
		}
		col.a = 0f;
		chaseGorsel.color = col;
		chaseGorsel.gameObject.SetActive(value: false);
	}

	public void ActivateSpoopMode()
	{
		spoopMode = true;
		if (entrance_0 != null)
		{
			entrance_0.Lower();
		}
		if (entrance_1 != null)
		{
			entrance_1.Lower();
		}
		if (entrance_2 != null)
		{
			entrance_2.Lower();
		}
		if (entrance_3 != null)
		{
			entrance_3.Lower();
		}
		if (baldiTutor != null)
		{
			baldiTutor.SetActive(value: false);
		}
		if (baldi != null)
		{
			baldi.SetActive(value: true);
		}
		if (principal != null)
		{
			principal.SetActive(value: true);
		}
		if (crafters != null)
		{
			crafters.SetActive(value: true);
		}
		if (playtime != null)
		{
			playtime.SetActive(value: true);
		}
		if (gottaSweep != null)
		{
			gottaSweep.SetActive(value: true);
		}
		if (bully != null)
		{
			bully.SetActive(value: true);
		}
		if (firstPrize != null)
		{
			firstPrize.SetActive(value: true);
		}
		if (audioDevice != null && aud_Hang != null)
		{
			audioDevice.PlayOneShot(aud_Hang);
		}
		if (learnMusic != null)
		{
			learnMusic.Stop();
		}
		if (schoolMusic != null)
		{
			schoolMusic.Stop();
		}
		if (chaseSequenceCoroutine != null)
		{
			StopCoroutine(chaseSequenceCoroutine);
		}
		chaseSequenceCoroutine = StartCoroutine(PlayChaseIntroThenMusic());
		if (baldi2 != null)
		{
			baldi2.SetActive(value: true);
		}
		if (baldi3 != null)
		{
			baldi3.SetActive(value: true);
		}
		if (baldi4 != null)
		{
			baldi4.SetActive(value: true);
		}
		if (baldi5 != null)
		{
			baldi5.SetActive(value: true);
		}
		if (baldi6 != null)
		{
			baldi6.SetActive(value: true);
		}
		if (baldi7 != null)
		{
			baldi7.SetActive(value: true);
		}
		if (baldi8 != null)
		{
			baldi8.SetActive(value: true);
		}
		if (baldi9 != null)
		{
			baldi9.SetActive(value: true);
		}
		if (baldi10 != null)
		{
			baldi10.SetActive(value: true);
		}
	}

	private IEnumerator PlayChaseIntroThenMusic()
	{
		if (chaseMusic != null)
		{
			chaseMusic.Stop();
		}
		if (chaseBaslangic != null)
		{
			chaseBaslangic.Play();
			while (chaseBaslangic.isPlaying)
			{
				yield return null;
			}
		}
		StartChaseMusicAndFogSequence();
	}

	private void StartChaseMusicAndFogSequence()
	{
		if (chaseMusic != null && !chaseMusic.isPlaying)
		{
			chaseMusic.Play();
		}
		StartFogTransition();
	}

	private void StartFogTransition()
	{
		if (!fogSistemiAktif)
		{
			RenderSettings.fog = false;
			return;
		}
		if (fogTransitionCoroutine != null)
		{
			StopCoroutine(fogTransitionCoroutine);
		}
		fogTransitionCoroutine = StartCoroutine(TransitionFogBlackToWhiteThenBurst());
	}

	private IEnumerator TransitionFogBlackToWhiteThenBurst()
	{
		if (!fogSistemiAktif)
		{
			RenderSettings.fog = false;
			yield break;
		}
		RenderSettings.fog = true;
		RenderSettings.fogColor = Color.black;
		float elapsed = 0f;
		float duration = Mathf.Max(0.01f, fogTransitionDuration);
		while (elapsed < duration)
		{
			if (!fogSistemiAktif)
			{
				RenderSettings.fog = false;
				yield break;
			}
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / duration);
			RenderSettings.fogColor = Color.Lerp(Color.black, Color.white, t);
			yield return null;
		}
		if (!fogSistemiAktif)
		{
			RenderSettings.fog = false;
			yield break;
		}
		RenderSettings.fogColor = Color.white;
		chaseHizlariKaliciAktif = true;
		if (playerCamera != null)
		{
			playerCamera.fieldOfView = 82f;
		}
		if (beyazEkran != null)
		{
			if (whiteFlashCoroutine != null)
			{
				StopCoroutine(whiteFlashCoroutine);
			}
			whiteFlashCoroutine = StartCoroutine(QuickWhiteScreenFlashCoroutine());
		}
		if (playerCamera != null)
		{
			if (cameraBurstCoroutine != null)
			{
				StopCoroutine(cameraBurstCoroutine);
			}
			cameraBurstCoroutine = StartCoroutine(CameraBurstAnimationCoroutine());
		}
	}

	private IEnumerator QuickWhiteScreenFlashCoroutine()
	{
		beyazEkran.gameObject.SetActive(value: true);
		Color col = beyazEkran.color;
		col.r = 1f;
		col.g = 1f;
		col.b = 1f;
		col.a = 0f;
		beyazEkran.color = col;
		float inTime = Mathf.Max(0.01f, beyazEkranBelirmeSuresi);
		float outTime = Mathf.Max(0.01f, beyazEkranSonmeSuresi);
		float t = 0f;
		while (t < inTime)
		{
			t += Time.deltaTime;
			col.a = Mathf.Clamp01(t / inTime);
			beyazEkran.color = col;
			yield return null;
		}
		col.a = 1f;
		beyazEkran.color = col;
		t = 0f;
		while (t < outTime)
		{
			t += Time.deltaTime;
			col.a = 1f - Mathf.Clamp01(t / outTime);
			beyazEkran.color = col;
			yield return null;
		}
		col.a = 0f;
		beyazEkran.color = col;
		beyazEkran.gameObject.SetActive(value: false);
	}

	private IEnumerator CameraBurstAnimationCoroutine()
	{
		Transform camTrans = playerCamera.transform;
		Vector3 baseLocalPos = camTrans.localPosition;
		Quaternion baseLocalRot = camTrans.localRotation;
		float animDuration = Mathf.Max(0.05f, kameraAnimasyonSuresi);
		float elapsed = 0f;
		while (elapsed < animDuration)
		{
			elapsed += Time.deltaTime;
			float num = Mathf.Clamp01(elapsed / animDuration);
			float num2 = 1f - num;
			float num3 = Mathf.Sin(num * MathF.PI) * kameraSarsintiGucu * 1.4f;
			float num4 = UnityEngine.Random.Range(-1f, 1f) * kameraSarsintiGucu * num2;
			float y = UnityEngine.Random.Range(-1f, 1f) * kameraSarsintiGucu * num2;
			camTrans.localPosition = baseLocalPos + new Vector3(num4, y, 0f - num3);
			float z = Mathf.Sin(num * MathF.PI * 2f) * kameraEgimDerecesi * num2;
			float x = Mathf.Sin(num * MathF.PI) * (kameraEgimDerecesi * 0.6f) * num2;
			camTrans.localRotation = baseLocalRot * Quaternion.Euler(x, num4 * 25f, z);
			yield return null;
		}
		camTrans.localPosition = baseLocalPos;
		camTrans.localRotation = baseLocalRot;
	}

	public void ActivateLearningGame()
	{
		learningActive = true;
		UnlockMouse();
		if (tutorBaldi != null)
		{
			tutorBaldi.Stop();
		}
		if (!spoopMode)
		{
			schoolMusic.Stop();
			learnMusic.Play();
			return;
		}
		if (chaseBaslangic != null)
		{
			chaseBaslangic.Stop();
		}
		if (chaseMusic != null)
		{
			chaseMusic.Stop();
		}
	}

	public void DeactivateLearningGame(GameObject subject)
	{
		playerCamera.cullingMask = cullingMask;
		learningActive = false;
		if (subject != null)
		{
			UnityEngine.Object.Destroy(subject);
		}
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
		else if (exitsReached == 0 && chaseMusic != null && !chaseMusic.isPlaying)
		{
			chaseMusic.Play();
		}
		if (notebooks == 1 && !spoopMode)
		{
			quarter.SetActive(value: true);
			if (tutorBaldi != null)
			{
				tutorBaldi.PlayOneShot(aud_Prize);
			}
		}
		else if (notebooks == 20 && mode == "story")
		{
			audioDevice.PlayOneShot(aud_AllNotebooks, 0.8f);
		}
	}

	private void UpdateNotebookCount()
	{
		if (mode == "story")
		{
			notebookCount.text = notebooks + "/20 Eyemegbooks";
		}
		else
		{
			notebookCount.text = notebooks + " Eyemegbooks";
		}
		if (notebooks == 20 && mode == "story")
		{
			ActivateFinaleMode();
		}
	}

	public void LockMouse()
	{
		if (!learningActive)
		{
			cursorController.LockCursor();
			mouseLocked = true;
			reticle.SetActive(value: true);
		}
	}

	public void UnlockMouse()
	{
		cursorController.UnlockCursor();
		mouseLocked = false;
		reticle.SetActive(value: false);
	}

	public void PauseGame()
	{
		if (!learningActive)
		{
			UnlockMouse();
			Time.timeScale = 0f;
			gamePaused = true;
			pauseMenu.SetActive(value: true);
		}
	}

	public void ExitGame()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene(ExitGameScene);
	}

	public void UnpauseGame()
	{
		Time.timeScale = 1f;
		gamePaused = false;
		pauseMenu.SetActive(value: false);
		LockMouse();
	}

	private void ActivateFinaleMode()
	{
		finaleMode = true;
		if (entrance_0 != null)
		{
			entrance_0.Raise();
		}
		if (entrance_1 != null)
		{
			entrance_1.Raise();
		}
		if (entrance_2 != null)
		{
			entrance_2.Raise();
		}
		if (entrance_3 != null)
		{
			entrance_3.Raise();
		}
	}

	public void GetAngry(float value)
	{
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		if (baldiScrpt != null)
		{
			baldiScrpt.GetAngry(value);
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
		RaycastHit hitInfo;
		if (item[itemSelected] == 1)
		{
			player.stamina = player.maxStamina * 2f;
			ResetItem();
		}
		else if (item[itemSelected] == 2)
		{
			if (Physics.Raycast(playerCamera.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f)), out hitInfo) && hitInfo.collider.CompareTag("SwingingDoor") && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)
			{
				hitInfo.collider.gameObject.GetComponent<SwingingDoorScript>().LockDoor(15f);
				ResetItem();
			}
		}
		else if (item[itemSelected] == 3)
		{
			if (Physics.Raycast(playerCamera.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f)), out hitInfo) && hitInfo.collider.CompareTag("Door") && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)
			{
				DoorScript component = hitInfo.collider.gameObject.GetComponent<DoorScript>();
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
			UnityEngine.Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
			ResetItem();
			player.ResetGuilt("drink", 1f);
			audioDevice.PlayOneShot(aud_Soda);
		}
		else if (item[itemSelected] == 5)
		{
			if (Physics.Raycast(playerCamera.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f)), out hitInfo))
			{
				if (hitInfo.collider.name == "BSODAMachine" && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)
				{
					ResetItem();
					CollectItem(4);
				}
				else if (hitInfo.collider.name == "ZestyMachine" && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)
				{
					ResetItem();
					CollectItem(1);
				}
				else if (hitInfo.collider.name == "PayPhone" && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)
				{
					hitInfo.collider.gameObject.GetComponent<TapePlayerScript>().Play();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 6)
		{
			if (Physics.Raycast(playerCamera.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f)), out hitInfo) && hitInfo.collider.name == "TapePlayer" && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)
			{
				hitInfo.collider.gameObject.GetComponent<TapePlayerScript>().Play();
				ResetItem();
			}
		}
		else if (item[itemSelected] == 7)
		{
			UnityEngine.Object.Instantiate(alarmClock, playerTransform.position, cameraTransform.rotation).GetComponent<AlarmClockScript>().baldi = baldiScrpt;
			ResetItem();
		}
		else if (item[itemSelected] == 8)
		{
			if (Physics.Raycast(playerCamera.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f)), out hitInfo) && hitInfo.collider.CompareTag("Door") && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= 10f)
			{
				hitInfo.collider.gameObject.GetComponent<DoorScript>().SilenceDoor();
				ResetItem();
				audioDevice.PlayOneShot(aud_Spray);
			}
		}
		else if (item[itemSelected] == 9)
		{
			Ray ray = playerCamera.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f));
			if (player.jumpRope)
			{
				player.DeactivateJumpRope();
				playtimeScript.Disappoint();
				ResetItem();
			}
			else if (Physics.Raycast(ray, out hitInfo) && hitInfo.collider.name == "1st Prize")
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
		boots.gameObject.SetActive(value: true);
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
		boots.gameObject.SetActive(value: false);
		while (time > 0f)
		{
			time -= Time.deltaTime;
			yield return null;
		}
		boots.gameObject.SetActive(value: true);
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
		boots.gameObject.SetActive(value: false);
	}

	private IEnumerator Teleporter()
	{
		playerCharacter.enabled = false;
		playerCollider.enabled = false;
		int teleports = UnityEngine.Random.Range(12, 16);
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
			player.height = (flipped ? 6f : 4f);
			yield return null;
		}
		playerCharacter.enabled = true;
		playerCollider.enabled = true;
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
			if (chaseSequenceCoroutine != null)
			{
				StopCoroutine(chaseSequenceCoroutine);
			}
			if (chaseBaslangic != null)
			{
				chaseBaslangic.Stop();
			}
			if (chaseMusic != null)
			{
				chaseMusic.loop = false;
				chaseMusic.Stop();
			}
			if (fogTransitionCoroutine != null)
			{
				StopCoroutine(fogTransitionCoroutine);
			}
			if (exitFogTransitionCoroutine != null)
			{
				StopCoroutine(exitFogTransitionCoroutine);
			}
			RenderSettings.fog = fogSistemiAktif;
			RenderSettings.ambientLight = Color.white;
			RenderSettings.fogColor = Color.black;
			audioDevice.PlayOneShot(aud_Switch, 0.8f);
			audioDevice.clip = aud_MachineQuiet;
			audioDevice.loop = true;
			audioDevice.Play();
		}
		else if (exitsReached == 2)
		{
			audioDevice.volume = 0.8f;
			audioDevice.clip = aud_MachineStart;
			audioDevice.loop = true;
			audioDevice.Play();
		}
		else if (exitsReached == 3)
		{
			audioDevice.clip = aud_MachineRev;
			audioDevice.loop = false;
			audioDevice.Play();
		}
	}

	public void Fliparoo()
	{
		flipped = true;
		player.height = 6f;
		player.fliparoo = 180f;
		player.flipaturn = -1f;
		CameraScript component = playerCamera.GetComponent<CameraScript>();
		if (component != null)
		{
			component.offset = new Vector3(0f, -1f, 0f);
		}
	}
}
