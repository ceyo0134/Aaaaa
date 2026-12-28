using System.Collections;
using ControlFreak2;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
	public AudioSource chaseMusic;

	public Animator baldiAnimator;

	public Sprite chaserSprite;

	public SpriteRenderer baldiSpriteRenderer;

	public bool hasSlowedDown;

	public CursorControllerScript cursorController;

	public PlayerScript player;

	public Transform playerTransform;

	public Transform cameraTransform;

	public Camera camera;

	private int cullingMask;

	public EntranceScript entrance_0;

	public EntranceScript entrance_1;

	public EntranceScript entrance_2;

	public EntranceScript entrance_3;

	public GameObject[] baldiTutor;

	public GameObject[] baldi;

	public BaldiScript baldiScrpt;

	public AudioClip aud_Prize;

	public AudioClip aud_PrizeMobile;

	public AudioClip aud_AllNotebooks;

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

	[Tooltip("İlk defterde Quarter'ın geleceği Empty objesini buraya sürükle.")]
	public GameObject quarterLocation;

	public AudioSource tutorBaldi;

	public RectTransform boots;

	public string mode;

	public int notebooks;

	public GameObject[] notebookPickups;

	public int failedNotebooks;

	public bool spoopMode;

	public bool finaleMode;

	public bool debugMode;

	public bool mouseLocked;

	public int exitsReached;

	public int itemSelected;

	public int[] item = new int[5];

	[Header("Baldi Hız ve Mesafe Senkronu")]
	public bool baldiHizKilidiAktif = true;

	public float hedefBaldiHizi = 120f;

	public float yakalamaMesafesi = 3.2f;

	public bool yakinMesafeYakalamaAktif = true;

	[Header("Mobil Kontroller ve Item Slot Ayarları")]
	public GameObject mobileControls;

	public bool slotTiklayincaItemKullan = true;

	public float etkilesimMesafesi = 10f;

	public string mobileItemButtonName = "Item";

	public string mobileInteractButtonName = "Interact";

	public string mobilePauseButtonName = "Pause";

	[Header("Item Slot Yeri")]
	public RawImage[] itemSlot = new RawImage[5];

	private string[] itemNames = new string[12]
	{
		"Nothing", "Energy flavored Zesty Bar", "Yellow Door Lock", "Principal's Keys", "BSODA", "Quarter", "Baldi Anti Hearing and Disorienting Tape", "Alarm Clock", "WD-NoSquee (Door Type)", "Safety Scissors",
		"Big Ol' Boots", "Teleporter"
	};

	public TMP_Text itemText;

	public Object[] items = new Object[10];

	public Texture[] itemTextures = new Texture[10];

	public GameObject bsodaSpray;

	public GameObject alarmClock;

	public TMP_Text notebookCount;

	public GameObject pauseMenu;

	public GameObject highScoreText;

	public GameObject warning;

	[Header("Stamina Ayarları ve Bitti Uyarı Yazısı")]
	[Min(1f)]
	public float maksStamina = 150f;

	public bool herDefterdeStaminaFullensin = true;

	public TMP_Text staminaUyariObjesi;

	public string staminaUyariMetni = "YAVAŞLA! ENERJİN BİTTİ!";

	public bool staminaUyarisiSallansin = true;

	public RectTransform reticle;

	public RectTransform itemSelect;

	private int[] itemSelectOffset;

	private bool gamePaused;

	private bool learningActive;

	private float gameOverDelay;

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

	[Header("Defter Sayacı ve Yazı Kutucuğu")]
	public bool storySayaciAktif = true;

	public string ilkDefterOncesiSayacMetni = "";

	public string ozelToplamDefterMetni = "";

	public int varsayilanToplamDefter = 11;

	public string sayacSonEki = " BununTadinaBakBooks";

	[Tooltip("Text objesi, Image objesi veya ikisini birden içeren UI GameObject atayabilirsin.")]
	public GameObject yaziObjesi;

	public string defterYazisi = "BUNUN TADINA BAK";

	public bool ikinciDefterdeYaziCiksin = true;

	public bool sonrakiDefterlerdeYaziCiksin = true;

	public float yaziGosterimSuresi = 1.6f;

	public float sallanmaHizi = 36f;

	public float sallanmaGenisligi = 14f;

	[Header("Sesler - Başlangıç Sesi ve Defter Sesleri")]
	public AudioClip baslangicSesiKlibi;

	[Range(0f, 1f)]
	public float baslangicSesiSeviyesi = 0.8f;

	public AudioClip tamamlananAskerSesKlibi;

	public AudioClip bununTadinaBakSesKlibi;

	[Range(0f, 1f)]
	public float ikinciDefterBununTadinaBakSeviyesi = 0.35f;

	public AudioClip tamamYeterSesKlibi;

	[Min(0f)]
	public float tamamYeterSesSeviyesi = 5f;

	public AudioClip sonrakiDefterSesKlibi;

	public float defterSesSeviyesi = 0.9f;

	[Header("Son Defter Toplama Sesi")]
	public AudioClip sonDefterSesKlibi;

	[Range(0f, 1f)]
	public float sonDefterSesSeviyesi = 1f;

	[Min(0f)]
	public float sonDefterSesGecikmesi = 0.35f;

	[Header("Baldi Kaçış Müziği (2. Defter Sonrası)")]
	public AudioSource kacisMuzigiKaynagi;

	[Range(0f, 1f)]
	public float kacisMuzigiSeviyesi = 0.85f;

	public bool kacisMuzigiLoop = true;

	[Header("Mod Akışı - Başlangıç ve 2. Defter")]
	public float baslangicYurumeHizi = 7f;

	public float baslangicKosmaHizi = 12f;

	public float ikinciDefterHizArtisi = 10f;

	public float sonrakiDefterHizArtisi = 2f;

	public GameObject baldiSinirlenmeKutucugu;

	public GameObject karakterResmiObjesi;

	public Image baldiImage;

	public float baldiFadeSuresi = 0.55f;

	public float resimGosterimSuresi = 1.5f;

	public Animator kameraAnimator;

	public string kameraSallantiStateAdi = "Camera Shaking";

	[Header("İlk Animasyon Sonrası Sürekli Loop HUD / Canvas")]
	public Animator hudTikTikAnimator;

	public string hudTikTikStateAdi = "";

	public RectTransform hudTikTikHedef;

	public float tikTikAraligi = 0.25f;

	public float tikTikDonusAcisi = 11f;

	public float tikTikKaymaGucu = 14f;

	public float ikinciDefterSinirArtisi = 6f;

	public float ikinciDefterBaldiHizi = 24f;

	public float kameraTitremeSuresi = 1.1f;

	public float kameraTitremeSiddeti = 0.35f;

	[Header("Mod Akışı - Final ve Çıkış")]
	public Sprite seytaniBaldiSprite;

	public float finalBaldiHizi = 28f;

	public float durgunMuzikPitch = 0.55f;

	public int hedefCikisSayisi = 3;

	[Tooltip("3. çıkış tamamlanınca geçilecek kazanma sahnesinin adı.")]
	public string win = "WinScene";

	public string oyunBittiSahneAdi = "GameOver";

	private int toplamDefterSayisi = 11;

	private int modDefterAsamasi;

	private bool ikinciDefterTetiklendi;

	private bool ikinciDefterBaldiAktif;

	private bool baldiTikKilidiAktif;

	private bool hudTikTikAktif;

	private bool hudTikTikKaliciKapali;

	private bool hudAnimBaslatildi;

	private bool sonDefterSesiCalindi;

	private bool finalSinirAktif;

	private bool ilkDefterParasiVerildi;

	private Vector3 staminaUyariIlkPos;

	private Quaternion staminaUyariIlkRot;

	private bool staminaUyariIlkDegerKaydedildi;

	private float tikTikZamanlayici;

	private int tikTikYon = 1;

	private Vector3 tikTikIlkPos;

	private Quaternion tikTikIlkRot;

	private bool tikTikIlkDegerKaydedildi;

	private AudioSource baslangicSesiKaynagi;

	private AudioSource tamamYeterBoostKaynagi;

	private Coroutine yaziCoroutine;

	private Coroutine ikinciDefterSekansCoroutine;

	private Coroutine kameraAnimCoroutine;

	private Coroutine kameraTitremeCoroutine;

	private Coroutine sonDefterSesCoroutine;

	public float baldiMesafe { get; private set; }

	public GameControllerScript()
	{
		itemSelectOffset = new int[5] { 107, 147, 187, 227, 267 };
	}

	public Transform AktifBaldiTransformunuAl()
	{
		if (baldiScrpt != null && baldiScrpt.gameObject.activeInHierarchy)
		{
			return baldiScrpt.transform;
		}
		if (baldi != null)
		{
			for (int i = 0; i < baldi.Length; i++)
			{
				if (baldi[i] != null && baldi[i].activeInHierarchy)
				{
					return baldi[i].transform;
				}
			}
		}
		BaldiScript baldiScript = Object.FindObjectOfType<BaldiScript>();
		if (!(baldiScript != null))
		{
			return null;
		}
		return baldiScript.transform;
	}

	public float BaldiMesafesiniGuncelle()
	{
		Transform transform = AktifBaldiTransformunuAl();
		if (transform == null || playerTransform == null)
		{
			return baldiMesafe;
		}
		baldiMesafe = Vector3.Distance(transform.position, playerTransform.position);
		return baldiMesafe;
	}

	private void BaldiHiziniUygula(BaldiScript b)
	{
		if (b == null || !baldiHizKilidiAktif)
		{
			return;
		}
		float num = (b.speed = Mathf.Max(0f, hedefBaldiHizi));
		b.angrySpeed = Mathf.Max(b.angrySpeed, num);
		NavMeshAgent component = b.GetComponent<NavMeshAgent>();
		if (!(component != null) || !component.enabled)
		{
			return;
		}
		component.speed = num;
		component.acceleration = Mathf.Max(component.acceleration, num * 4f);
		component.angularSpeed = Mathf.Max(component.angularSpeed, 720f);
		if (component.isOnNavMesh)
		{
			component.isStopped = false;
			if (playerTransform != null)
			{
				component.SetDestination(playerTransform.position);
			}
		}
	}

	private void YakinMesafeYakalamaKontrolu()
	{
		if (yakinMesafeYakalamaAktif && spoopMode && !(player == null) && !player.gameOver && BaldiMesafesiniGuncelle() <= yakalamaMesafesi)
		{
			player.gameOver = true;
		}
	}

	private void StaminaKapasitesiniUygula(bool fullDoldur)
	{
		if (!(player == null))
		{
			float num = Mathf.Max(1f, maksStamina);
			player.maxStamina = num;
			if (fullDoldur || player.stamina > num)
			{
				player.stamina = num;
			}
		}
	}

	private void StaminayiFulle()
	{
		if (herDefterdeStaminaFullensin && !(player == null))
		{
			float num = Mathf.Max(1f, maksStamina);
			player.maxStamina = num;
			player.stamina = num;
		}
	}

	private void TamamYeterSesiCal(AudioClip klip, float seviye)
	{
		if (!(klip == null))
		{
			if (tamamYeterBoostKaynagi == null)
			{
				tamamYeterBoostKaynagi = base.gameObject.AddComponent<AudioSource>();
				tamamYeterBoostKaynagi.playOnAwake = false;
				tamamYeterBoostKaynagi.spatialBlend = 0f;
			}
			float num = Mathf.Max(0f, seviye);
			tamamYeterBoostKaynagi.volume = Mathf.Clamp01(num);
			int num2 = Mathf.Clamp(Mathf.CeilToInt(num), 1, 6);
			for (int i = 0; i < num2; i++)
			{
				tamamYeterBoostKaynagi.PlayOneShot(klip, 1f);
			}
		}
	}

	private void SonDefterSesiniCal()
	{
		if (!sonDefterSesiCalindi && !(sonDefterSesKlibi == null))
		{
			sonDefterSesiCalindi = true;
			if (sonDefterSesCoroutine != null)
			{
				StopCoroutine(sonDefterSesCoroutine);
			}
			sonDefterSesCoroutine = StartCoroutine(SonDefterSesiniGecikmeliCal());
		}
	}

	private IEnumerator SonDefterSesiniGecikmeliCal()
	{
		float num = Mathf.Max(0f, sonDefterSesGecikmesi);
		if (num > 0f)
		{
			yield return new WaitForSecondsRealtime(num);
		}
		if (sonDefterSesKlibi != null)
		{
			if (audioDevice != null)
			{
				audioDevice.PlayOneShot(sonDefterSesKlibi, Mathf.Clamp01(sonDefterSesSeviyesi));
			}
			else
			{
				AudioSource.PlayClipAtPoint(sonDefterSesKlibi, (cameraTransform != null) ? cameraTransform.position : base.transform.position, Mathf.Clamp01(sonDefterSesSeviyesi));
			}
		}
		sonDefterSesCoroutine = null;
	}

	private void BaldiTikKilidiniAc()
	{
		if (!hudTikTikKaliciKapali)
		{
			baldiTikKilidiAktif = true;
			hudTikTikAktif = true;
		}
	}

	private void BaldiTikiniBeklet()
	{
		hudTikTikAktif = false;
		hudAnimBaslatildi = false;
		if (hudTikTikAnimator != null)
		{
			hudTikTikAnimator.speed = 0f;
		}
		BaldiScript[] array = Object.FindObjectsOfType<BaldiScript>(includeInactive: true);
		foreach (BaldiScript baldiScript in array)
		{
			if (!(baldiScript == null))
			{
				baldiScript.canChase = false;
				NavMeshAgent component = baldiScript.GetComponent<NavMeshAgent>();
				if (component != null && component.isActiveAndEnabled && component.isOnNavMesh)
				{
					component.isStopped = true;
				}
				AudioSource component2 = baldiScript.GetComponent<AudioSource>();
				if (component2 != null)
				{
					component2.mute = true;
				}
			}
		}
	}

	private void BaldiTikiniZorlaAcikTut()
	{
		if (hudTikTikKaliciKapali || !baldiTikKilidiAktif || !hudTikTikAktif)
		{
			return;
		}
		if (baldiScrpt == null)
		{
			baldiScrpt = Object.FindObjectOfType<BaldiScript>(includeInactive: true);
		}
		BaldiScript[] array = Object.FindObjectsOfType<BaldiScript>(includeInactive: true);
		foreach (BaldiScript baldiScript in array)
		{
			if (baldiScript == null)
			{
				continue;
			}
			if (!baldiScript.gameObject.activeSelf)
			{
				baldiScript.gameObject.SetActive(value: true);
			}
			if (!baldiScript.enabled)
			{
				baldiScript.enabled = true;
			}
			baldiScript.canChase = true;
			baldiScript.antiHearing = false;
			BaldiHiziniUygula(baldiScript);
			AudioSource component = baldiScript.GetComponent<AudioSource>();
			if (component != null)
			{
				if (!component.enabled)
				{
					component.enabled = true;
				}
				component.mute = false;
			}
		}
		if (baldiAnimator != null)
		{
			if (!baldiAnimator.gameObject.activeSelf)
			{
				baldiAnimator.gameObject.SetActive(value: true);
			}
			if (!baldiAnimator.enabled)
			{
				baldiAnimator.enabled = true;
			}
			if (baldiAnimator.speed <= 0f)
			{
				baldiAnimator.speed = 1f;
			}
		}
	}

	private bool BaldiNavMeshHazirMi(BaldiScript b)
	{
		if (b == null || !b.gameObject.activeInHierarchy)
		{
			return false;
		}
		NavMeshAgent component = b.GetComponent<NavMeshAgent>();
		if (component != null && component.isActiveAndEnabled)
		{
			return component.isOnNavMesh;
		}
		return false;
	}

	private void OyuncuHiziniArtir(float artis)
	{
		if (!(player == null))
		{
			player.walkSpeed += artis;
			player.runSpeed += artis;
		}
	}

	private bool MobilButonBasildiMi(string buttonName)
	{
		if (string.IsNullOrEmpty(buttonName))
		{
			return false;
		}
		try
		{
			return CF2Input.GetButtonDown(buttonName);
		}
		catch
		{
			return false;
		}
	}

	private float MobilEksenAl(string axisName)
	{
		if (string.IsNullOrEmpty(axisName))
		{
			return 0f;
		}
		try
		{
			return CF2Input.GetAxisRaw(axisName);
		}
		catch
		{
			return 0f;
		}
	}

	public void ItemSlotSec(int slotIndex)
	{
		int max = ((item != null && item.Length != 0) ? (item.Length - 1) : 4);
		itemSelected = Mathf.Clamp(slotIndex, 0, max);
		UpdateItemSelection();
	}

	public void ItemSlotSecVeKullan(int slotIndex)
	{
		ItemSlotSec(slotIndex);
		if (slotTiklayincaItemKullan && Time.timeScale != 0f && !learningActive)
		{
			UseItem();
		}
	}

	public void MobilItemKullan()
	{
		if (Time.timeScale != 0f && !learningActive)
		{
			UseItem();
		}
	}

	public void MobilEtkilesim()
	{
		if (Time.timeScale != 0f && !learningActive)
		{
			Interact();
		}
	}

	private int PickupAdindanItemIdBul(string objeAdi)
	{
		if (string.IsNullOrEmpty(objeAdi))
		{
			return 0;
		}
		string text = objeAdi.ToLowerInvariant();
		if (text.Contains("machine"))
		{
			return 0;
		}
		if (text.Contains("pickup_bsoda"))
		{
			return 4;
		}
		return objeAdi switch
		{
			"Pickup_EnergyFlavoredZestyBar" => 1, 
			"Pickup_YellowDoorLock" => 2, 
			"Pickup_Key" => 3, 
			"Pickup_Quarter" => 5, 
			"Pickup_Tape" => 6, 
			"Pickup_AlarmClock" => 7, 
			"Pickup_WD-3D" => 8, 
			"Pickup_SafetyScissors" => 9, 
			"Pickup_BigBoots" => 10, 
			"Pickup_Teleporter" => 11, 
			_ => 0, 
		};
	}

	public void Interact()
	{
		if (playerTransform == null)
		{
			return;
		}
		Camera camera = ((this.camera != null) ? this.camera : Camera.main);
		if (camera == null || !Physics.Raycast(camera.ScreenPointToRay(new Vector3((float)Screen.width * 0.5f, (float)Screen.height * 0.5f, 0f)), out var hitInfo, etkilesimMesafesi))
		{
			return;
		}
		Transform transform = hitInfo.transform;
		if (Vector3.Distance(playerTransform.position, transform.position) > etkilesimMesafesi)
		{
			return;
		}
		DoorScript componentInParent = hitInfo.collider.GetComponentInParent<DoorScript>();
		if (componentInParent != null)
		{
			if (!componentInParent.DoorLocked)
			{
				componentInParent.OpenDoor();
			}
			return;
		}
		NotebookScript componentInParent2 = hitInfo.collider.GetComponentInParent<NotebookScript>();
		if (componentInParent2 != null || hitInfo.collider.CompareTag("Notebook"))
		{
			CollectNotebook();
			if (componentInParent2 != null)
			{
				componentInParent2.gameObject.SetActive(value: false);
			}
			else
			{
				transform.gameObject.SetActive(value: false);
			}
			return;
		}
		PickupScript componentInParent3 = hitInfo.collider.GetComponentInParent<PickupScript>();
		if (componentInParent3 != null)
		{
			int num = PickupAdindanItemIdBul(transform.name);
			if (num == 0)
			{
				num = PickupAdindanItemIdBul(componentInParent3.name);
			}
			if (num > 0)
			{
				transform.gameObject.SetActive(value: false);
				CollectItem(num);
			}
		}
	}

	private void ReticleAktifliginiAyarla(bool aktif)
	{
		if (reticle == null)
		{
			return;
		}
		try
		{
			reticle.gameObject.SetActive(aktif);
		}
		catch
		{
			reticle = null;
		}
	}

	private void SeciciyiSlotaTasi()
	{
		if (itemSelect == null)
		{
			return;
		}
		try
		{
			itemSelect.gameObject.SetActive(value: true);
		}
		catch
		{
			itemSelect = null;
			return;
		}
		int max = ((itemSlot != null && itemSlot.Length != 0) ? (itemSlot.Length - 1) : 4);
		itemSelected = Mathf.Clamp(itemSelected, 0, max);
		if (itemSlot != null && itemSelected < itemSlot.Length && itemSlot[itemSelected] != null)
		{
			RectTransform rectTransform = itemSlot[itemSelected].rectTransform;
			if (rectTransform != null)
			{
				if (itemSelect.parent == rectTransform.parent)
				{
					itemSelect.anchoredPosition = rectTransform.anchoredPosition;
				}
				else
				{
					itemSelect.position = rectTransform.position;
				}
				return;
			}
		}
		int num = Mathf.Clamp(itemSelected, 0, itemSelectOffset.Length - 1);
		itemSelect.anchoredPosition = new Vector2(itemSelectOffset[num], itemSelect.anchoredPosition.y);
	}

	private void HesaplaToplamDefterSayisi()
	{
		if (!string.IsNullOrWhiteSpace(ozelToplamDefterMetni) && int.TryParse(ozelToplamDefterMetni.Trim(), out var result) && result > 0)
		{
			toplamDefterSayisi = result;
			return;
		}
		int num = 0;
		if (notebookPickups != null && notebookPickups.Length != 0)
		{
			for (int i = 0; i < notebookPickups.Length; i++)
			{
				if (notebookPickups[i] != null)
				{
					num++;
				}
			}
		}
		if (num == 0)
		{
			NotebookScript[] array = Object.FindObjectsOfType<NotebookScript>(includeInactive: true);
			if (array != null && array.Length != 0)
			{
				num = array.Length;
			}
		}
		if (num == 0)
		{
			GameObject[] array2 = GameObject.FindGameObjectsWithTag("Notebook");
			if (array2 != null && array2.Length != 0)
			{
				num = array2.Length;
			}
		}
		if (num <= 0)
		{
			num = Mathf.Max(1, varsayilanToplamDefter);
		}
		toplamDefterSayisi = num;
	}

	private void BaslangicSesiniCal()
	{
		if (!(baslangicSesiKlibi == null))
		{
			if (baslangicSesiKaynagi == null)
			{
				baslangicSesiKaynagi = base.gameObject.AddComponent<AudioSource>();
				baslangicSesiKaynagi.playOnAwake = false;
				baslangicSesiKaynagi.spatialBlend = 0f;
			}
			baslangicSesiKaynagi.clip = baslangicSesiKlibi;
			baslangicSesiKaynagi.volume = baslangicSesiSeviyesi;
			baslangicSesiKaynagi.loop = true;
			baslangicSesiKaynagi.Play();
		}
	}

	private void BaslangicSesiniKes()
	{
		if (baslangicSesiKaynagi != null)
		{
			baslangicSesiKaynagi.Stop();
			baslangicSesiKaynagi.clip = null;
		}
	}

	private void KacisMuziginiBaslat()
	{
		if (!(kacisMuzigiKaynagi == null))
		{
			if (!kacisMuzigiKaynagi.gameObject.activeSelf)
			{
				kacisMuzigiKaynagi.gameObject.SetActive(value: true);
			}
			if (!kacisMuzigiKaynagi.enabled)
			{
				kacisMuzigiKaynagi.enabled = true;
			}
			kacisMuzigiKaynagi.volume = Mathf.Clamp01(kacisMuzigiSeviyesi);
			kacisMuzigiKaynagi.loop = kacisMuzigiLoop;
			if (!kacisMuzigiKaynagi.isPlaying)
			{
				kacisMuzigiKaynagi.Play();
			}
		}
	}

	private void IlkDefterParasiniVer()
	{
		if (ilkDefterParasiVerildi)
		{
			return;
		}
		ilkDefterParasiVerildi = true;
		if (quarter != null)
		{
			if (quarterLocation != null)
			{
				quarter.transform.position = quarterLocation.transform.position;
			}
			quarter.SetActive(value: true);
		}
	}

	private void StaminaUyarisiniGuncelle()
	{
		bool flag = player != null && player.stamina <= 0f;
		if (warning != null && warning.activeSelf != flag)
		{
			warning.SetActive(flag);
		}
		if (staminaUyariObjesi == null)
		{
			return;
		}
		RectTransform rectTransform = staminaUyariObjesi.rectTransform;
		if (!staminaUyariIlkDegerKaydedildi && rectTransform != null)
		{
			staminaUyariIlkPos = rectTransform.anchoredPosition;
			staminaUyariIlkRot = rectTransform.localRotation;
			staminaUyariIlkDegerKaydedildi = true;
		}
		if (flag)
		{
			if (!staminaUyariObjesi.gameObject.activeSelf)
			{
				staminaUyariObjesi.gameObject.SetActive(value: true);
			}
			staminaUyariObjesi.transform.SetAsLastSibling();
			if (!string.IsNullOrEmpty(staminaUyariMetni) && staminaUyariObjesi.text != staminaUyariMetni)
			{
				staminaUyariObjesi.text = staminaUyariMetni;
			}
			if (staminaUyarisiSallansin && rectTransform != null && !gamePaused && !learningActive)
			{
				float num = Time.unscaledTime * sallanmaHizi;
				float x = Mathf.Sin(num) * (sallanmaGenisligi * 0.65f);
				float z = Mathf.Sin(num * 1.25f) * 4f;
				rectTransform.anchoredPosition = staminaUyariIlkPos + new Vector3(x, 0f, 0f);
				rectTransform.localRotation = staminaUyariIlkRot * Quaternion.Euler(0f, 0f, z);
			}
		}
		else
		{
			if (rectTransform != null && staminaUyariIlkDegerKaydedildi)
			{
				rectTransform.anchoredPosition = staminaUyariIlkPos;
				rectTransform.localRotation = staminaUyariIlkRot;
			}
			if (staminaUyariObjesi.gameObject.activeSelf)
			{
				staminaUyariObjesi.gameObject.SetActive(value: false);
			}
		}
	}

	private void Start()
	{
		if (camera == null)
		{
			camera = Camera.main;
		}
		if (cameraTransform == null && camera != null)
		{
			cameraTransform = camera.transform;
		}
		if (playerTransform == null && player != null)
		{
			playerTransform = player.transform;
		}
		if (baldiScrpt == null)
		{
			baldiScrpt = Object.FindObjectOfType<BaldiScript>(includeInactive: true);
		}
		if (kameraAnimator == null && cameraTransform != null)
		{
			kameraAnimator = cameraTransform.GetComponent<Animator>();
		}
		notebooks = Mathf.Max(0, notebooks);
		HesaplaToplamDefterSayisi();
		cullingMask = ((camera != null) ? camera.cullingMask : 0);
		audioDevice = GetComponent<AudioSource>();
		mode = PlayerPrefs.GetString("CurrentMode");
		if (string.IsNullOrEmpty(mode) && storySayaciAktif)
		{
			mode = "story";
		}
		if (player != null)
		{
			player.walkSpeed = baslangicYurumeHizi;
			player.runSpeed = baslangicKosmaHizi;
			StaminaKapasitesiniUygula(fullDoldur: true);
		}
		if (mode == "endless" && baldiScrpt != null)
		{
			baldiScrpt.endless = true;
		}
		if (yaziObjesi != null)
		{
			yaziObjesi.SetActive(value: false);
		}
		if (staminaUyariObjesi != null)
		{
			staminaUyariObjesi.gameObject.SetActive(value: false);
		}
		if (karakterResmiObjesi != null)
		{
			karakterResmiObjesi.SetActive(value: false);
		}
		if (baldiImage != null)
		{
			baldiImage.gameObject.SetActive(value: false);
		}
		if (baldiSinirlenmeKutucugu != null)
		{
			baldiSinirlenmeKutucugu.SetActive(value: false);
		}
		if (schoolMusic != null)
		{
			schoolMusic.Play();
		}
		BaslangicSesiniCal();
		LockMouse();
		itemSelected = 0;
		UpdateItemSelection();
		UpdateNotebookCount();
		BaldiMesafesiniGuncelle();
		gameOverDelay = 0.5f;
	}

	private void HudTikTikLoopAktiflestir()
	{
		if (hudTikTikKaliciKapali || !hudTikTikAktif || hudTikTikAnimator == null || hudTikTikAnimator.runtimeAnimatorController == null)
		{
			return;
		}
		if (!hudTikTikAnimator.gameObject.activeSelf)
		{
			hudTikTikAnimator.gameObject.SetActive(value: true);
		}
		if (!hudTikTikAnimator.enabled)
		{
			hudTikTikAnimator.enabled = true;
		}
		hudTikTikAnimator.speed = 1f;
		if (!hudAnimBaslatildi)
		{
			hudAnimBaslatildi = true;
			if (!string.IsNullOrEmpty(hudTikTikStateAdi) && hudTikTikAnimator.HasState(0, Animator.StringToHash(hudTikTikStateAdi)))
			{
				hudTikTikAnimator.Play(Animator.StringToHash(hudTikTikStateAdi), 0, 0f);
			}
			else
			{
				hudTikTikAnimator.Play(0, 0, 0f);
			}
		}
	}

	private void HudTikTikDurdurVeSifirla()
	{
		baldiTikKilidiAktif = false;
		hudTikTikKaliciKapali = true;
		hudTikTikAktif = false;
		hudAnimBaslatildi = false;
		tikTikZamanlayici = 0f;
		if (hudTikTikAnimator != null)
		{
			hudTikTikAnimator.speed = 0f;
			hudTikTikAnimator.enabled = false;
		}
		if (hudTikTikHedef != null && tikTikIlkDegerKaydedildi)
		{
			hudTikTikHedef.anchoredPosition = tikTikIlkPos;
			hudTikTikHedef.localRotation = tikTikIlkRot;
		}
	}

	private void Update()
	{
		if (camera == null)
		{
			camera = Camera.main;
		}
		if (playerTransform == null && player != null)
		{
			playerTransform = player.transform;
		}
		BaldiTikiniZorlaAcikTut();
		BaldiMesafesiniGuncelle();
		YakinMesafeYakalamaKontrolu();
		if (!learningActive)
		{
			if (CF2Input.GetButtonDown("Pause") || MobilButonBasildiMi(mobilePauseButtonName))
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
			if (CF2Input.GetKeyDown(KeyCode.Y) & gamePaused)
			{
				ExitGame();
			}
			else if (CF2Input.GetKeyDown(KeyCode.N) & gamePaused)
			{
				UnpauseGame();
			}
			if (!gamePaused & (Time.timeScale != 1f))
			{
				Time.timeScale = 1f;
			}
			if (Time.timeScale != 0f)
			{
				if (CF2Input.GetMouseButtonDown(0) || CF2Input.GetKeyDown(KeyCode.E) || MobilButonBasildiMi(mobileInteractButtonName))
				{
					Interact();
				}
				if (CF2Input.GetMouseButtonDown(1) || CF2Input.GetKeyDown(KeyCode.Q) || MobilButonBasildiMi(mobileItemButtonName))
				{
					UseItem();
				}
			}
			if (CF2Input.GetAxis("Mouse ScrollWheel") > 0f && Time.timeScale != 0f)
			{
				DecreaseItemSelection();
			}
			else if (CF2Input.GetAxis("Mouse ScrollWheel") < 0f && Time.timeScale != 0f)
			{
				IncreaseItemSelection();
			}
			if (Time.timeScale != 0f)
			{
				if (CF2Input.GetKeyDown(KeyCode.Alpha1))
				{
					itemSelected = 0;
					UpdateItemSelection();
				}
				else if (CF2Input.GetKeyDown(KeyCode.Alpha2))
				{
					itemSelected = 1;
					UpdateItemSelection();
				}
				else if (CF2Input.GetKeyDown(KeyCode.Alpha3))
				{
					itemSelected = 2;
					UpdateItemSelection();
				}
				else if (CF2Input.GetKeyDown(KeyCode.Alpha4))
				{
					itemSelected = 3;
					UpdateItemSelection();
				}
				else if (CF2Input.GetKeyDown(KeyCode.Alpha5))
				{
					itemSelected = 4;
					UpdateItemSelection();
				}
			}
		}
		else if (Time.timeScale != 0f)
		{
			Time.timeScale = 0f;
		}
		StaminaUyarisiniGuncelle();
		if (player != null && player.gameOver)
		{
			if (mode == "endless" && notebooks > PlayerPrefs.GetInt("HighBooks") && highScoreText != null && !highScoreText.activeSelf)
			{
				highScoreText.SetActive(value: true);
			}
			Time.timeScale = 0f;
			gameOverDelay -= Time.unscaledDeltaTime * 0.5f;
			if (camera != null)
			{
				camera.farClipPlane = gameOverDelay * 400f;
			}
			if (audioDevice != null && aud_buzz != null)
			{
				audioDevice.PlayOneShot(aud_buzz);
			}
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
				SceneManager.LoadScene("GameOver");
			}
		}
		if (finaleMode && audioDevice != null && !audioDevice.isPlaying && exitsReached >= hedefCikisSayisi && aud_MachineLoop != null)
		{
			audioDevice.clip = aud_MachineLoop;
			audioDevice.loop = true;
			audioDevice.Play();
		}
	}

	private void LateUpdate()
	{
		SeciciyiSlotaTasi();
		BaldiTikiniZorlaAcikTut();
		BaldiMesafesiniGuncelle();
		if (hudTikTikKaliciKapali || !hudTikTikAktif || gamePaused || learningActive)
		{
			return;
		}
		if (hudTikTikAnimator != null && hudTikTikAnimator.runtimeAnimatorController != null)
		{
			if (!hudTikTikAnimator.gameObject.activeSelf)
			{
				hudTikTikAnimator.gameObject.SetActive(value: true);
			}
			if (!hudTikTikAnimator.enabled)
			{
				hudTikTikAnimator.enabled = true;
			}
			hudTikTikAnimator.speed = 1f;
			return;
		}
		float num = CF2Input.GetAxisRaw("Horizontal");
		float num2 = CF2Input.GetAxisRaw("Vertical");
		if (Mathf.Approximately(num, 0f))
		{
			num = MobilEksenAl("Horizontal");
		}
		if (Mathf.Approximately(num2, 0f))
		{
			num2 = MobilEksenAl("Vertical");
		}
		if ((Mathf.Abs(num) > 0.01f || Mathf.Abs(num2) > 0.01f) && !(hudTikTikHedef == null))
		{
			if (!hudTikTikHedef.gameObject.activeSelf)
			{
				hudTikTikHedef.gameObject.SetActive(value: true);
			}
			hudTikTikHedef.SetAsLastSibling();
			if (!tikTikIlkDegerKaydedildi)
			{
				tikTikIlkPos = hudTikTikHedef.anchoredPosition;
				tikTikIlkRot = hudTikTikHedef.localRotation;
				tikTikIlkDegerKaydedildi = true;
			}
			float num3 = Mathf.Max(0.05f, tikTikAraligi);
			tikTikZamanlayici += Time.unscaledDeltaTime;
			if (tikTikZamanlayici >= num3)
			{
				tikTikZamanlayici = 0f;
				tikTikYon *= -1;
			}
			float num4 = Mathf.Clamp01(tikTikZamanlayici / num3);
			float num5 = Mathf.Pow(1f - num4, 2.2f);
			float z = (float)tikTikYon * tikTikDonusAcisi * num5;
			float x = (float)tikTikYon * tikTikKaymaGucu * num5;
			hudTikTikHedef.anchoredPosition = tikTikIlkPos + new Vector3(x, 0f, 0f);
			hudTikTikHedef.localRotation = tikTikIlkRot * Quaternion.Euler(0f, 0f, z);
		}
	}

	private void UpdateNotebookCount()
	{
		HesaplaToplamDefterSayisi();
		int num = Mathf.Max(0, notebooks);
		string text = sayacSonEki ?? string.Empty;
		if (notebookCount != null)
		{
			if (num == 0 && !string.IsNullOrEmpty(ilkDefterOncesiSayacMetni))
			{
				notebookCount.text = ilkDefterOncesiSayacMetni;
			}
			else if (mode == "story" || storySayaciAktif)
			{
				notebookCount.text = num + "/" + toplamDefterSayisi + text;
			}
			else
			{
				notebookCount.text = num + text;
			}
		}
		if (num > 0 && ((num >= toplamDefterSayisi) & (mode == "story" || storySayaciAktif)))
		{
			ActivateFinaleMode();
		}
	}

	private void YaziObjesiniKapatVeSifirla()
	{
		if (yaziCoroutine != null)
		{
			StopCoroutine(yaziCoroutine);
			yaziCoroutine = null;
		}
		if (yaziObjesi != null)
		{
			yaziObjesi.SetActive(value: false);
		}
	}

	private void DefterSesiCal(AudioClip ozelKlip, AudioClip yedekKlip, float seviye)
	{
		if (!(audioDevice == null))
		{
			AudioClip audioClip = ((ozelKlip != null) ? ozelKlip : yedekKlip);
			if (audioClip != null)
			{
				audioDevice.PlayOneShot(audioClip, Mathf.Clamp01(seviye));
			}
		}
	}

	public void CollectNotebook()
	{
		notebooks = Mathf.Max(0, notebooks) + 1;
		modDefterAsamasi++;
		StaminayiFulle();
		UpdateNotebookCount();
		if (notebooks == 1 || modDefterAsamasi == 1)
		{
			IlkDefterParasiniVer();
		}
		bool num = notebooks >= toplamDefterSayisi;
		bool flag = notebooks == 2 || modDefterAsamasi == 2;
		if (num)
		{
			if (baldiSinirlenmeKutucugu != null)
			{
				baldiSinirlenmeKutucugu.SetActive(value: false);
			}
			if (sonrakiDefterlerdeYaziCiksin)
			{
				TetikleDefterYazisi();
			}
			else
			{
				YaziObjesiniKapatVeSifirla();
			}
			DefterSesiCal(bununTadinaBakSesKlibi, sonrakiDefterSesKlibi, defterSesSeviyesi);
			SonDefterSesiniCal();
			BaldiTikKilidiniAc();
			BaldiTikiniZorlaAcikTut();
			hudTikTikAktif = true;
			HudTikTikLoopAktiflestir();
		}
		else if (flag && !ikinciDefterTetiklendi)
		{
			BaslangicSesiniKes();
			if (baldiSinirlenmeKutucugu != null)
			{
				baldiSinirlenmeKutucugu.SetActive(value: false);
			}
			TetikleIkinciDefterKizmaVeGorsel();
		}
		else if (modDefterAsamasi == 1)
		{
			if (baldiSinirlenmeKutucugu != null)
			{
				baldiSinirlenmeKutucugu.SetActive(value: false);
			}
			TetikleDefterYazisi();
			DefterSesiCal(tamamlananAskerSesKlibi, bununTadinaBakSesKlibi, defterSesSeviyesi);
		}
		else
		{
			BaldiTikKilidiniAc();
			if (baldiSinirlenmeKutucugu != null)
			{
				baldiSinirlenmeKutucugu.SetActive(value: false);
			}
			if (sonrakiDefterlerdeYaziCiksin)
			{
				TetikleDefterYazisi();
			}
			else
			{
				YaziObjesiniKapatVeSifirla();
			}
			DefterSesiCal(sonrakiDefterSesKlibi, (tamamlananAskerSesKlibi != null) ? tamamlananAskerSesKlibi : bununTadinaBakSesKlibi, defterSesSeviyesi);
			BaldiTikiniZorlaAcikTut();
			hudTikTikAktif = true;
			HudTikTikLoopAktiflestir();
		}
	}

	public void TetikleDefterYazisi()
	{
		if (!(yaziObjesi == null))
		{
			YaziObjesiniKapatVeSifirla();
			yaziCoroutine = StartCoroutine(SallananYaziKutucuguGoster());
		}
	}

	private IEnumerator SallananYaziKutucuguGoster()
	{
		if (yaziObjesi == null)
		{
			yaziCoroutine = null;
			yield break;
		}
		GameObject kutucukObjesi = yaziObjesi;
		RectTransform rt = yaziObjesi.GetComponent<RectTransform>();
		if (rt == null)
		{
			yaziCoroutine = null;
			yield break;
		}
		Vector3 basePos = rt.anchoredPosition;
		Quaternion baseRot = rt.localRotation;
		kutucukObjesi.SetActive(value: true);
		yaziObjesi.transform.SetAsLastSibling();
		if (!string.IsNullOrEmpty(defterYazisi))
		{
			TMP_Text tMP_Text = yaziObjesi.GetComponent<TMP_Text>();
			if (tMP_Text == null)
			{
				tMP_Text = yaziObjesi.GetComponentInChildren<TMP_Text>();
			}
			if (tMP_Text != null)
			{
				tMP_Text.text = defterYazisi;
			}
		}
		float sure = Mathf.Max(0.1f, yaziGosterimSuresi);
		float elapsed = 0f;
		try
		{
			while (elapsed < sure && rt != null)
			{
				elapsed += Time.unscaledDeltaTime;
				float x = Mathf.Sin(elapsed * sallanmaHizi) * sallanmaGenisligi;
				float y = Mathf.Cos(elapsed * (sallanmaHizi * 0.85f)) * (sallanmaGenisligi * 0.5f);
				float z = Mathf.Sin(elapsed * (sallanmaHizi * 1.2f)) * 7f;
				rt.anchoredPosition = basePos + new Vector3(x, y, 0f);
				rt.localRotation = baseRot * Quaternion.Euler(0f, 0f, z);
				yield return null;
			}
		}
		finally
		{
			GameControllerScript gameControllerScript = this;
			if (rt != null)
			{
				rt.anchoredPosition = basePos;
				rt.localRotation = baseRot;
			}
			if (kutucukObjesi != null)
			{
				kutucukObjesi.SetActive(value: false);
			}
			gameControllerScript.yaziCoroutine = null;
		}
	}

	private IEnumerator BaldiGorseliYaziSuresindeSoldur(float sure)
	{
		if (baldiImage == null)
		{
			if (sure > 0f)
			{
				yield return new WaitForSecondsRealtime(sure);
			}
			if (karakterResmiObjesi != null)
			{
				karakterResmiObjesi.SetActive(value: false);
			}
			yield break;
		}
		baldiImage.gameObject.SetActive(value: true);
		Color color = baldiImage.color;
		color.a = 1f;
		baldiImage.color = color;
		float hedefSure = Mathf.Max(0.05f, sure);
		float gecen = 0f;
		while (gecen < hedefSure && baldiImage != null)
		{
			gecen += Time.unscaledDeltaTime;
			Color color2 = baldiImage.color;
			color2.a = Mathf.Lerp(1f, 0f, Mathf.Clamp01(gecen / hedefSure));
			baldiImage.color = color2;
			yield return null;
		}
		if (baldiImage != null)
		{
			Color color3 = baldiImage.color;
			color3.a = 0f;
			baldiImage.color = color3;
			baldiImage.gameObject.SetActive(value: false);
		}
		if (karakterResmiObjesi != null)
		{
			karakterResmiObjesi.SetActive(value: false);
		}
	}

	public void TetikleIkinciDefterKizmaVeGorsel()
	{
		ikinciDefterTetiklendi = true;
		hudTikTikKaliciKapali = false;
		BaldiTikiniBeklet();
		BaslangicSesiniKes();
		YaziObjesiniKapatVeSifirla();
		if (baldiSinirlenmeKutucugu != null)
		{
			baldiSinirlenmeKutucugu.SetActive(value: false);
		}
		if (karakterResmiObjesi != null)
		{
			karakterResmiObjesi.SetActive(value: false);
		}
		if (baldiImage != null)
		{
			baldiImage.gameObject.SetActive(value: false);
		}
		if (ikinciDefterSekansCoroutine != null)
		{
			StopCoroutine(ikinciDefterSekansCoroutine);
		}
		ikinciDefterSekansCoroutine = StartCoroutine(IkinciDefterSekansi());
	}

	private IEnumerator IkinciDefterSekansi()
	{
		BaldiTikiniBeklet();
		DefterSesiCal(bununTadinaBakSesKlibi, tamamlananAskerSesKlibi, ikinciDefterBununTadinaBakSeviyesi);
		float sure = Mathf.Max(0.1f, yaziGosterimSuresi);
		if (ikinciDefterdeYaziCiksin)
		{
			TetikleDefterYazisi();
		}
		if (karakterResmiObjesi != null)
		{
			karakterResmiObjesi.SetActive(value: true);
			karakterResmiObjesi.transform.SetAsLastSibling();
		}
		Coroutine baldiFadeCoroutine = StartCoroutine(BaldiGorseliYaziSuresindeSoldur(sure));
		if (tamamYeterSesKlibi != null)
		{
			TamamYeterSesiCal(tamamYeterSesKlibi, tamamYeterSesSeviyesi);
			yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, tamamYeterSesKlibi.length));
		}
		if (baldiFadeCoroutine != null)
		{
			yield return baldiFadeCoroutine;
		}
		if (yaziCoroutine != null)
		{
			yield return yaziCoroutine;
		}
		ikinciDefterBaldiAktif = true;
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		if (baldiScrpt == null)
		{
			baldiScrpt = Object.FindObjectOfType<BaldiScript>(includeInactive: true);
		}
		if (baldiScrpt != null && !baldiScrpt.gameObject.activeSelf)
		{
			baldiScrpt.gameObject.SetActive(value: true);
		}
		OyuncuHiziniArtir(ikinciDefterHizArtisi);
		KacisMuziginiBaslat();
		yield return StartCoroutine(TetikleVeBekleIlkAnimasyonu());
		BaldiTikKilidiniAc();
		BaldiyiOyuncuyaYonlendir();
		BaldiTikiniZorlaAcikTut();
		HudTikTikLoopAktiflestir();
		ikinciDefterSekansCoroutine = null;
	}

	private IEnumerator TetikleVeBekleIlkAnimasyonu()
	{
		if (kameraAnimator != null && kameraAnimator.runtimeAnimatorController != null)
		{
			if (kameraAnimCoroutine != null)
			{
				StopCoroutine(kameraAnimCoroutine);
			}
			kameraAnimCoroutine = StartCoroutine(KameraSallantiAnimatorOynat());
			yield return kameraAnimCoroutine;
		}
		else
		{
			if (kameraTitremeCoroutine != null)
			{
				StopCoroutine(kameraTitremeCoroutine);
			}
			kameraTitremeCoroutine = StartCoroutine(KameraTitremeDongusu(kameraTitremeSuresi, kameraTitremeSiddeti));
			yield return kameraTitremeCoroutine;
		}
	}

	private IEnumerator KameraSallantiAnimatorOynat()
	{
		if (kameraAnimator == null)
		{
			kameraAnimCoroutine = null;
			yield break;
		}
		CameraScript camScript = kameraAnimator.GetComponent<CameraScript>();
		if (camScript == null && camera != null)
		{
			camScript = camera.GetComponent<CameraScript>();
		}
		bool oncekiDurum = camScript != null && camScript.enabled;
		if (camScript != null)
		{
			camScript.enabled = false;
		}
		if (!kameraAnimator.gameObject.activeSelf)
		{
			kameraAnimator.gameObject.SetActive(value: true);
		}
		if (!kameraAnimator.enabled)
		{
			kameraAnimator.enabled = true;
		}
		kameraAnimator.speed = 1f;
		kameraAnimator.Rebind();
		if (!string.IsNullOrEmpty(kameraSallantiStateAdi) && kameraAnimator.HasState(0, Animator.StringToHash(kameraSallantiStateAdi)))
		{
			kameraAnimator.Play(Animator.StringToHash(kameraSallantiStateAdi), 0, 0f);
		}
		else
		{
			kameraAnimator.Play(0, 0, 0f);
		}
		kameraAnimator.Update(0f);
		yield return null;
		float sure = kameraTitremeSuresi;
		AnimatorStateInfo currentAnimatorStateInfo = kameraAnimator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.length > 0f)
		{
			sure = currentAnimatorStateInfo.length;
		}
		float gecen = 0f;
		while (gecen < sure && kameraAnimator != null)
		{
			gecen += Time.unscaledDeltaTime;
			kameraAnimator.Update(Time.unscaledDeltaTime);
			yield return null;
		}
		if (camScript != null)
		{
			camScript.enabled = oncekiDurum;
		}
		kameraAnimCoroutine = null;
	}

	private void BaldiyiOyuncuyaYonlendir()
	{
		if (playerTransform == null)
		{
			return;
		}
		BaldiScript[] array = Object.FindObjectsOfType<BaldiScript>(includeInactive: true);
		foreach (BaldiScript baldiScript in array)
		{
			if (BaldiNavMeshHazirMi(baldiScript))
			{
				baldiScript.canChase = true;
				baldiScript.coolDown = 0f;
				baldiScript.antiHearing = false;
				BaldiHiziniUygula(baldiScript);
				try
				{
					baldiScript.Hear(playerTransform.position, 999f);
					baldiScript.TargetPlayer();
				}
				catch
				{
				}
			}
		}
	}

	private void BaldiyiKizdir(float sinirPuan, float hedefHiz)
	{
		if (!spoopMode)
		{
			ActivateSpoopMode();
		}
		if (baldiScrpt == null)
		{
			baldiScrpt = Object.FindObjectOfType<BaldiScript>(includeInactive: true);
		}
		BaldiScript[] array = Object.FindObjectsOfType<BaldiScript>(includeInactive: true);
		foreach (BaldiScript baldiScript in array)
		{
			if (baldiScript == null || !baldiScript.gameObject.activeInHierarchy)
			{
				continue;
			}
			BaldiHiziniUygula(baldiScript);
			if (playerTransform != null && BaldiNavMeshHazirMi(baldiScript))
			{
				try
				{
					baldiScript.Hear(playerTransform.position, 999f);
					baldiScript.TargetPlayer();
				}
				catch
				{
				}
			}
		}
	}

	public void TetikleKameraTitremesi(float sure, float siddet)
	{
		if (!(cameraTransform == null))
		{
			if (kameraTitremeCoroutine != null)
			{
				StopCoroutine(kameraTitremeCoroutine);
			}
			kameraTitremeCoroutine = StartCoroutine(KameraTitremeDongusu(sure, siddet));
		}
	}

	private IEnumerator KameraTitremeDongusu(float sure, float siddet)
	{
		if (cameraTransform == null)
		{
			kameraTitremeCoroutine = null;
			yield break;
		}
		Vector3 ilkYerelKonum = cameraTransform.localPosition;
		float gecen = 0f;
		while (gecen < sure && cameraTransform != null)
		{
			gecen += Time.unscaledDeltaTime;
			float num = siddet * (1f - Mathf.Clamp01(gecen / sure));
			cameraTransform.localPosition = ilkYerelKonum + new Vector3(Random.Range(-1f, 1f) * num, Random.Range(-1f, 1f) * num, 0f);
			yield return null;
		}
		if (cameraTransform != null)
		{
			cameraTransform.localPosition = ilkYerelKonum;
		}
		kameraTitremeCoroutine = null;
	}

	public void TumDefterlerToplandi()
	{
		finalSinirAktif = true;
		RenderSettings.fog = true;
		if (baldiAnimator != null)
		{
			baldiAnimator.enabled = false;
		}
		if (baldiSpriteRenderer != null && seytaniBaldiSprite != null)
		{
			baldiSpriteRenderer.sprite = seytaniBaldiSprite;
		}
		if (schoolMusic != null)
		{
			schoolMusic.pitch = durgunMuzikPitch;
		}
		if (chaseMusic != null)
		{
			chaseMusic.pitch = durgunMuzikPitch;
		}
		if (learnMusic != null)
		{
			learnMusic.pitch = durgunMuzikPitch;
		}
		if (kacisMuzigiKaynagi != null)
		{
			kacisMuzigiKaynagi.pitch = durgunMuzikPitch;
		}
	}

	public void LockMouse()
	{
		if (!learningActive && cursorController != null)
		{
			cursorController.LockCursor();
			mouseLocked = true;
			ReticleAktifliginiAyarla(aktif: true);
		}
	}

	public void UnlockMouse()
	{
		if (cursorController != null)
		{
			cursorController.UnlockCursor();
		}
		mouseLocked = false;
		ReticleAktifliginiAyarla(aktif: false);
	}

	public void PauseGame()
	{
		if (learningActive)
		{
			return;
		}
		UnlockMouse();
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		Time.timeScale = 0f;
		gamePaused = true;
		if (pauseMenu != null)
		{
			pauseMenu.SetActive(value: true);
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array[i].Pause();
			}
		}
	}

	public void ExitGame()
	{
		Time.timeScale = 1f;
		gamePaused = false;
		learningActive = false;
		CFCursor.lockState = CursorLockMode.None;
		CFCursor.visible = true;
		SceneManager.LoadScene("MainMenu");
	}

	public void UnpauseGame()
	{
		AudioSource[] array = Object.FindObjectsOfType<AudioSource>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null)
			{
				array[i].UnPause();
			}
		}
		Time.timeScale = 1f;
		gamePaused = false;
		if (pauseMenu != null)
		{
			pauseMenu.SetActive(value: false);
		}
		LockMouse();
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
			for (int i = 0; i < baldiTutor.Length; i++)
			{
				if (baldiTutor[i] != null)
				{
					baldiTutor[i].SetActive(value: false);
				}
			}
		}
		if (baldi != null)
		{
			for (int j = 0; j < baldi.Length; j++)
			{
				if (baldi[j] != null)
				{
					baldi[j].SetActive(value: true);
				}
			}
		}
		if (baldiScrpt != null && !baldiScrpt.gameObject.activeSelf)
		{
			baldiScrpt.gameObject.SetActive(value: true);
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
		BaldiTikKilidiniAc();
		BaldiTikiniZorlaAcikTut();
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
		if (baldiScrpt == null)
		{
			baldiScrpt = Object.FindObjectOfType<BaldiScript>(includeInactive: true);
		}
		if (baldiScrpt != null)
		{
			baldiScrpt.GetAngry(value);
			BaldiHiziniUygula(baldiScrpt);
		}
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
			if (schoolMusic != null)
			{
				schoolMusic.Stop();
			}
			if (learnMusic != null)
			{
				learnMusic.Play();
			}
		}
	}

	public void DeactivateLearningGame(GameObject subject)
	{
		if (camera != null)
		{
			camera.cullingMask = cullingMask;
		}
		learningActive = false;
		if (subject != null)
		{
			Object.Destroy(subject);
		}
		LockMouse();
		StaminaKapasitesiniUygula(fullDoldur: true);
		if (!spoopMode)
		{
			if (schoolMusic != null)
			{
				schoolMusic.Play();
			}
			if (learnMusic != null)
			{
				learnMusic.Stop();
			}
		}
		if ((notebooks == 1) & !spoopMode)
		{
			IlkDefterParasiniVer();
			if (tutorBaldi != null && aud_Prize != null)
			{
				tutorBaldi.PlayOneShot(aud_Prize);
			}
		}
		else if (((notebooks >= toplamDefterSayisi) & (mode == "story" || storySayaciAktif)) && audioDevice != null && aud_AllNotebooks != null)
		{
			audioDevice.PlayOneShot(aud_AllNotebooks, 0.8f);
		}
	}

	private void IncreaseItemSelection()
	{
		itemSelected = (itemSelected + 1) % 5;
		UpdateItemSelection();
	}

	private void DecreaseItemSelection()
	{
		itemSelected = (itemSelected + 4) % 5;
		UpdateItemSelection();
	}

	private void UpdateItemSelection()
	{
		SeciciyiSlotaTasi();
		UpdateItemName();
	}

	private void SlotDokusuAta(int slotIndex, int itemId)
	{
		if (itemSlot != null && slotIndex >= 0 && slotIndex < itemSlot.Length && itemSlot[slotIndex] != null && itemTextures != null && itemId >= 0 && itemId < itemTextures.Length)
		{
			itemSlot[slotIndex].texture = itemTextures[itemId];
		}
	}

	public void CollectItem(int item_ID)
	{
		for (int i = 0; i < 5; i++)
		{
			if (item[i] == 0)
			{
				item[i] = item_ID;
				SlotDokusuAta(i, item_ID);
				UpdateItemName();
				return;
			}
		}
		item[itemSelected] = item_ID;
		SlotDokusuAta(itemSelected, item_ID);
		UpdateItemName();
	}

	private void UseItem()
	{
		if (player == null || playerTransform == null)
		{
			return;
		}
		Camera camera = ((this.camera != null) ? this.camera : Camera.main);
		if (camera == null || item[itemSelected] == 0)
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
			if (Physics.Raycast(camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) && hitInfo.collider.tag == "SwingingDoor" && Vector3.Distance(playerTransform.position, hitInfo.transform.position) <= etkilesimMesafesi)
			{
				SwingingDoorScript component = hitInfo.collider.gameObject.GetComponent<SwingingDoorScript>();
				if (component != null)
				{
					component.LockDoor(15f);
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 3)
		{
			if (Physics.Raycast(camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo2) && hitInfo2.collider.tag == "Door" && Vector3.Distance(playerTransform.position, hitInfo2.transform.position) <= etkilesimMesafesi)
			{
				DoorScript component2 = hitInfo2.collider.gameObject.GetComponent<DoorScript>();
				if (component2 != null && component2.DoorLocked)
				{
					component2.UnlockDoor();
					component2.OpenDoor();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 4)
		{
			if (bsodaSpray != null && cameraTransform != null)
			{
				Object.Instantiate(bsodaSpray, playerTransform.position, cameraTransform.rotation);
			}
			ResetItem();
			player.ResetGuilt("drink", 1f);
			if (audioDevice != null && aud_Soda != null)
			{
				audioDevice.PlayOneShot(aud_Soda);
			}
		}
		else if (item[itemSelected] == 5)
		{
			if (!Physics.Raycast(camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo3))
			{
				return;
			}
			if (hitInfo3.collider.name == "BSODAMachine" && Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= etkilesimMesafesi)
			{
				ResetItem();
				CollectItem(4);
			}
			else if (hitInfo3.collider.name == "ZestyMachine" && Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= etkilesimMesafesi)
			{
				ResetItem();
				CollectItem(1);
			}
			else if (hitInfo3.collider.name == "PayPhone" && Vector3.Distance(playerTransform.position, hitInfo3.transform.position) <= etkilesimMesafesi)
			{
				TapePlayerScript component3 = hitInfo3.collider.gameObject.GetComponent<TapePlayerScript>();
				if (component3 != null)
				{
					component3.Play();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 6)
		{
			if (Physics.Raycast(camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo4) && hitInfo4.collider.name == "TapePlayer" && Vector3.Distance(playerTransform.position, hitInfo4.transform.position) <= etkilesimMesafesi)
			{
				TapePlayerScript component4 = hitInfo4.collider.gameObject.GetComponent<TapePlayerScript>();
				if (component4 != null)
				{
					component4.Play();
					ResetItem();
				}
			}
		}
		else if (item[itemSelected] == 7)
		{
			if (alarmClock != null && cameraTransform != null)
			{
				GameObject gameObject = Object.Instantiate(alarmClock, playerTransform.position, cameraTransform.rotation);
				AlarmClockScript alarmClockScript = ((gameObject != null) ? gameObject.GetComponent<AlarmClockScript>() : null);
				if (alarmClockScript != null && baldiScrpt != null)
				{
					alarmClockScript.baldi = baldiScrpt;
				}
				ResetItem();
			}
		}
		else if (item[itemSelected] == 8)
		{
			if (!Physics.Raycast(camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo5) || !(hitInfo5.collider.tag == "Door") || !(Vector3.Distance(playerTransform.position, hitInfo5.transform.position) <= etkilesimMesafesi))
			{
				return;
			}
			DoorScript component5 = hitInfo5.collider.gameObject.GetComponent<DoorScript>();
			if (component5 != null)
			{
				component5.SilenceDoor();
				ResetItem();
				if (audioDevice != null && aud_Spray != null)
				{
					audioDevice.PlayOneShot(aud_Spray);
				}
			}
		}
		else if (item[itemSelected] == 9)
		{
			Ray ray = camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f));
			RaycastHit hitInfo6;
			if (player.jumpRope)
			{
				player.DeactivateJumpRope();
				if (playtimeScript != null)
				{
					playtimeScript.Disappoint();
				}
				ResetItem();
			}
			else if (Physics.Raycast(ray, out hitInfo6) && hitInfo6.collider.name == "1st Prize")
			{
				if (firstPrizeScript != null)
				{
					firstPrizeScript.GoCrazy();
				}
				ResetItem();
			}
		}
		else if (item[itemSelected] == 10)
		{
			player.ActivateBoots();
			StartCoroutine(BootAnimation());
			ResetItem();
		}
	}

	private IEnumerator BootAnimation()
	{
		if (!(boots == null))
		{
			float time = 15f;
			float height = 375f;
			boots.gameObject.SetActive(value: true);
			while (height > -375f && boots != null)
			{
				height -= 375f * Time.deltaTime;
				time -= Time.deltaTime;
				boots.localPosition = new Vector3(boots.localPosition.x, height, boots.localPosition.z);
				yield return null;
			}
			if (boots != null)
			{
				boots.localPosition = new Vector3(boots.localPosition.x, -375f, boots.localPosition.z);
				boots.gameObject.SetActive(value: false);
			}
			while (time > 0f)
			{
				time -= Time.deltaTime;
				yield return null;
			}
			if (boots != null)
			{
				boots.gameObject.SetActive(value: true);
			}
			while (height < 375f && boots != null)
			{
				height += 375f * Time.deltaTime;
				boots.localPosition = new Vector3(boots.localPosition.x, height, boots.localPosition.z);
				yield return null;
			}
			if (boots != null)
			{
				boots.localPosition = new Vector3(boots.localPosition.x, 375f, boots.localPosition.z);
				boots.gameObject.SetActive(value: false);
			}
		}
	}

	private void ResetItem()
	{
		item[itemSelected] = 0;
		SlotDokusuAta(itemSelected, 0);
		UpdateItemName();
	}

	public void LoseItem(int id)
	{
		if (item != null && id >= 0 && id < item.Length)
		{
			item[id] = 0;
			SlotDokusuAta(id, 0);
			UpdateItemName();
		}
	}

	private void UpdateItemName()
	{
		if (!(itemText == null) && itemNames != null && item != null)
		{
			int num = Mathf.Clamp(itemSelected, 0, item.Length - 1);
			int num2 = Mathf.Clamp(item[num], 0, itemNames.Length - 1);
			itemText.text = itemNames[num2];
		}
	}

	public void ExitReached()
	{
		exitsReached++;
		if (audioDevice != null && aud_Switch != null)
		{
			audioDevice.PlayOneShot(aud_Switch, 0.8f);
			audioDevice.Play();
		}
		if (exitsReached >= 1)
		{
			HudTikTikDurdurVeSifirla();
			if (!finalSinirAktif)
			{
				TumDefterlerToplandi();
			}
		}
		if (!hasSlowedDown)
		{
			StartCoroutine(Anger());
		}
		if (exitsReached >= hedefCikisSayisi)
		{
			Time.timeScale = 1f;
			CFCursor.lockState = CursorLockMode.None;
			CFCursor.visible = true;
			string text = ((!string.IsNullOrWhiteSpace(win)) ? win.Trim() : oyunBittiSahneAdi);
			if (!string.IsNullOrEmpty(text))
			{
				SceneManager.LoadScene(text);
			}
		}
	}

	public void DespawnCrafters()
	{
		if (crafters != null)
		{
			crafters.SetActive(value: false);
		}
	}

	private IEnumerator Anger()
	{
		hasSlowedDown = true;
		float targetPitch = 1f;
		RenderSettings.fog = true;
		if (baldiAnimator != null)
		{
			baldiAnimator.enabled = false;
		}
		if (baldiScrpt != null)
		{
			baldiScrpt.speed = (baldiHizKilidiAktif ? Mathf.Max(baldiScrpt.angrySpeed, hedefBaldiHizi) : baldiScrpt.angrySpeed);
		}
		if (camera != null)
		{
			camera.fieldOfView = 90f;
		}
		if (baldiSpriteRenderer != null && chaserSprite != null)
		{
			baldiSpriteRenderer.sprite = chaserSprite;
		}
		for (int i = 0; i < 356; i++)
		{
			if (chaseMusic != null)
			{
				chaseMusic.pitch = targetPitch;
			}
			targetPitch -= 0.0025f;
			yield return new WaitForSeconds(0.01f);
		}
	}

	public void Fliparoo()
	{
		if (player != null)
		{
			player.height = 6f;
			player.fliparoo = 180f;
			player.flipaturn = -1f;
		}
		if (Camera.main != null)
		{
			CameraScript component = Camera.main.GetComponent<CameraScript>();
			if (component != null)
			{
				component.offset = new Vector3(0f, -1f, 0f);
			}
		}
	}
}
