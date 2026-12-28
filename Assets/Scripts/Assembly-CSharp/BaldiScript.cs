using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class BaldiScript : MonoBehaviour
{
	public bool db;

	public float baseTime;

	[Header("Hız Ayarı")]
	[Tooltip("Baldi speed ayarı: Inspector'da ne yazıyorsa oyun içinde aynen korunur.")]
	public float baldiSpeedAyari = 150f;

	[Header("Koşarken Hıza Bağlı Ses")]
	[Tooltip("Baldi koşarken/hareket ederken hıza bağlı sürekli çalacak AudioClip.")]
	public AudioClip kosarkenSesKlibi;

	[Range(0f, 1f)]
	public float kosarkenSesSeviyesi = 0.8f;

	[Tooltip("Hız 100 civarındayken baz ses aralığı (saniye).")]
	public float kosarkenBazAralik = 0.45f;

	[Tooltip("Hız arttıkça ses aralığının inebileceği en kısa süre (motor sesi için küçük tut).")]
	public float kosarkenMinAralik = 0.015f;

	[Tooltip("Hız arttıkça ses aralığının çıkabileceği en uzun süre.")]
	public float kosarkenMaxAralik = 0.8f;

	[Tooltip("Hızın ses sıklığına etkisi.")]
	public float kosarkenHizCarpani = 0.015f;

	[Header("Ayak / Yükseklik Kilidi")]
	[Tooltip("Açık olursa Baldi'nin sahnedeki başlangıç Y yüksekliği ve NavMesh baseOffset korunur.")]
	public bool ayakYuksekliginiKoru = true;

	[Tooltip("Sahnedeki zemine göre ince Y kaydırma (0 bırakırsan sahnede nasıl duruyorsa öyle kalır).")]
	public float ayakYOfseti;

	[Header("Idle / Aşağı-Yukarı Hareket")]
	[Tooltip("BaldiAnimator yoksa veya kapalıysa çalışacak hafif aşağı-yukarı bobbing.")]
	public bool idleBobAktif = true;

	public float idleBobGenisligi = 0.12f;

	public float idleBobHizi = 4f;

	[HideInInspector]
	public float speed;

	public float timeToMove;

	public float baldiAnger;

	public float baldiTempAnger;

	public float baldiWait;

	public float baldiSpeedScale;

	private float moveFrames;

	private float currentPriority;

	public bool antiHearing;

	public float antiHearingTime;

	public float vibrationDistance;

	public float angerRate;

	public float angerRateRate;

	public float angerFrequency;

	public float timeToAnger;

	public bool endless;

	public Transform player;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	private AudioSource baldiAudio;

	private AudioSource kosarkenAudioSource;

	private float kosarkenSesSayaci;

	public AudioClip slap;

	public Animator baldiAnimator;

	public float coolDown;

	private Vector3 previous;

	private bool rumble;

	private NavMeshAgent agent;

	private float baslangicY;

	private float baslangicBaseOffset;

	private bool yukseklikKaydedildi;

	public bool canChase;

	public AudioSource music;

	public float waitTime;

	public Image flash;

	public Animator cameraAnimator;

	private GameObject hudAnimator;

	public float BPM = 120f;

	private Coroutine hudPulseCoroutine;

	private Coroutine fovCoroutine;

	[HideInInspector]
	public float angrySpeed = 150f;

	public float playerRunSpeed = 75f;

	public float playerWalkSpeed = 55f;

	public AudioClip chase;

	public AudioSource localSource;

	private float AktifHiz()
	{
		return Mathf.Max(0f, baldiSpeedAyari);
	}

	private void KosarkenSesKaynaginiHazirla()
	{
		if (!(kosarkenAudioSource != null))
		{
			kosarkenAudioSource = base.gameObject.AddComponent<AudioSource>();
			kosarkenAudioSource.playOnAwake = false;
			kosarkenAudioSource.loop = false;
			kosarkenAudioSource.spatialBlend = ((baldiAudio != null) ? baldiAudio.spatialBlend : 1f);
			kosarkenAudioSource.minDistance = ((baldiAudio != null) ? baldiAudio.minDistance : 1f);
			kosarkenAudioSource.maxDistance = ((baldiAudio != null) ? baldiAudio.maxDistance : 40f);
			kosarkenAudioSource.rolloffMode = ((baldiAudio != null) ? baldiAudio.rolloffMode : AudioRolloffMode.Logarithmic);
		}
	}

	private void KosarkenSesiGuncelle()
	{
		if (kosarkenSesKlibi == null || !canChase)
		{
			return;
		}
		float num = AktifHiz();
		if (agent != null && agent.isActiveAndEnabled && agent.velocity.sqrMagnitude > 0.01f)
		{
			num = Mathf.Max(num, agent.velocity.magnitude);
		}
		if (!(num <= 0.01f) || !(moveFrames <= 0f))
		{
			KosarkenSesKaynaginiHazirla();
			float num2 = Mathf.Max(0.05f, num * Mathf.Max(0.0001f, kosarkenHizCarpani));
			float num3 = Mathf.Clamp(kosarkenBazAralik / num2, Mathf.Max(0.005f, kosarkenMinAralik), Mathf.Max(kosarkenMinAralik, kosarkenMaxAralik));
			kosarkenSesSayaci -= Time.deltaTime;
			if (kosarkenSesSayaci <= 0f)
			{
				kosarkenSesSayaci = num3;
				kosarkenAudioSource.pitch = Mathf.Clamp(0.8f + num / 250f, 0.8f, 3f);
				kosarkenAudioSource.PlayOneShot(kosarkenSesKlibi, Mathf.Clamp01(kosarkenSesSeviyesi));
			}
		}
	}

	private void YuksekligiKaydet()
	{
		if (!yukseklikKaydedildi)
		{
			baslangicY = base.transform.position.y;
			if (agent == null)
			{
				agent = GetComponent<NavMeshAgent>();
			}
			if (agent != null)
			{
				baslangicBaseOffset = agent.baseOffset;
			}
			yukseklikKaydedildi = true;
		}
	}

	private void AyakYuksekliginiUygula()
	{
		if (ayakYuksekliginiKoru)
		{
			YuksekligiKaydet();
			float num = 0f;
			bool flag = baldiAnimator != null && baldiAnimator.enabled && baldiAnimator.runtimeAnimatorController != null;
			if (idleBobAktif && !flag)
			{
				num = Mathf.Sin(Time.time * idleBobHizi) * idleBobGenisligi;
			}
			if (agent != null && agent.isActiveAndEnabled)
			{
				agent.baseOffset = baslangicBaseOffset + ayakYOfseti + num;
			}
			Vector3 position = base.transform.position;
			float num2 = baslangicY + ayakYOfseti + num;
			if (!Mathf.Approximately(position.y, num2))
			{
				position.y = num2;
				base.transform.position = position;
			}
		}
	}

	private void HiziInspectoraEsitle()
	{
		float num = (angrySpeed = (speed = AktifHiz()));
		if (agent != null && agent.isActiveAndEnabled && moveFrames > 0f)
		{
			agent.speed = num;
		}
	}

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
		YuksekligiKaydet();
		HiziInspectoraEsitle();
	}

	private void Start()
	{
		if (player == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				player = gameObject.transform;
			}
		}
		if (hudAnimator == null)
		{
			hudAnimator = GameObject.Find("HUDRotator");
		}
		if (cameraAnimator != null)
		{
			cameraAnimator.enabled = false;
		}
		StartCoroutine(wait());
		baldiAudio = GetComponent<AudioSource>();
		KosarkenSesKaynaginiHazirla();
		if (agent == null)
		{
			agent = GetComponent<NavMeshAgent>();
		}
		baseTime = 1f;
		baldiWait = 0.025f;
		baldiSpeedScale = 0.2f;
		vibrationDistance = 50f;
		timeToMove = baseTime;
		YuksekligiKaydet();
		HiziInspectoraEsitle();
		Wander();
		AyakYuksekliginiUygula();
		if (PlayerPrefs.GetInt("Rumble") == 1)
		{
			rumble = true;
		}
	}

	private IEnumerator AnimateFOV(Camera cam, float from, float to, float duration)
	{
		if (!(cam == null))
		{
			float elapsed = 0f;
			while (elapsed < duration)
			{
				elapsed += Time.deltaTime;
				float t = Mathf.Sin(Mathf.Clamp01(elapsed / duration) * (MathF.PI / 2f));
				cam.fieldOfView = Mathf.Lerp(from, to, t);
				yield return null;
			}
			cam.fieldOfView = to;
			fovCoroutine = null;
		}
	}

	private IEnumerator wait()
	{
		yield return new WaitForSeconds(waitTime);
		canChase = true;
		if (music != null)
		{
			music.Play();
		}
		PlayerScript playerScript = ((player != null) ? player.gameObject.GetComponent<PlayerScript>() : null);
		if (playerScript != null)
		{
			playerScript.walkSpeed = playerWalkSpeed;
			playerScript.runSpeed = playerRunSpeed;
		}
		if (cameraAnimator != null)
		{
			cameraAnimator.enabled = true;
			cameraAnimator.Play("CameraWobble", 0, 0f);
		}
		if (hudAnimator != null)
		{
			hudAnimator.SetActive(value: true);
			if (hudPulseCoroutine != null)
			{
				StopCoroutine(hudPulseCoroutine);
			}
			hudPulseCoroutine = StartCoroutine(HudPulse());
		}
		if (localSource != null && chase != null)
		{
			localSource.PlayOneShot(chase);
		}
		if (playerScript != null && playerScript.gc != null && playerScript.gc.camera != null)
		{
			float b = 60f / Mathf.Max(1f, BPM);
			float duration = Mathf.Max(0.05f, b);
			playerScript.gc.camera.fieldOfView = 110f;
			if (fovCoroutine != null)
			{
				StopCoroutine(fovCoroutine);
			}
			fovCoroutine = StartCoroutine(AnimateFOV(playerScript.gc.camera, 110f, 120f, duration));
		}
		RenderSettings.fog = false;
		if (flash != null)
		{
			float alpha = 1f;
			for (int i = 0; i < 20; i++)
			{
				flash.color = new Color(1f, 1f, 1f, alpha);
				alpha -= 0.05f;
				yield return new WaitForSeconds(0.05f);
			}
		}
	}

	private void Update()
	{
		HiziInspectoraEsitle();
		KosarkenSesiGuncelle();
		if (timeToMove > 0f)
		{
			timeToMove -= 1f * Time.deltaTime;
		}
		else
		{
			Move();
		}
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
		if (antiHearingTime > 0f)
		{
			antiHearingTime -= Time.deltaTime;
		}
		else
		{
			antiHearing = false;
		}
	}

	private void FixedUpdate()
	{
		float num = (angrySpeed = (speed = AktifHiz()));
		if (agent != null)
		{
			if (moveFrames > 0f)
			{
				moveFrames -= 1f;
				agent.speed = num;
			}
			else
			{
				agent.speed = 0f;
			}
		}
		if (player != null)
		{
			Vector3 direction = player.position - base.transform.position;
			if (Physics.Raycast(base.transform.position + Vector3.up * 2f, direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) & (hitInfo.transform.tag == "Player"))
			{
				db = true;
				TargetPlayer();
			}
			else
			{
				db = false;
			}
		}
		AyakYuksekliginiUygula();
	}

	private void LateUpdate()
	{
		AyakYuksekliginiUygula();
	}

	private void Move()
	{
		if (canChase)
		{
			if (base.transform.position == previous && coolDown < 0f)
			{
				Wander();
			}
			moveFrames = 10f;
			timeToMove = baldiWait;
			previous = base.transform.position;
			if (baldiAudio != null && slap != null)
			{
				baldiAudio.PlayOneShot(slap);
			}
		}
	}

	private void Wander()
	{
		if (wanderer != null)
		{
			wanderer.GetNewTarget();
		}
		if (wanderTarget != null && agent != null)
		{
			agent.SetDestination(wanderTarget.position);
		}
		coolDown = 1f;
		currentPriority = 0f;
	}

	public void TargetPlayer()
	{
		if (player != null && agent != null)
		{
			agent.SetDestination(player.position);
		}
		coolDown = 1f;
		currentPriority = 0f;
	}

	public void HizAyarla(float yeniHiz)
	{
		HiziInspectoraEsitle();
	}

	public void GetAngry(float value)
	{
		canChase = true;
		HiziInspectoraEsitle();
		TargetPlayer();
	}

	public void GetTempAngry(float value)
	{
		canChase = true;
		TargetPlayer();
	}

	public void Hear(Vector3 soundLocation, float priority)
	{
		if (!antiHearing && priority >= currentPriority && agent != null)
		{
			agent.SetDestination(soundLocation);
			currentPriority = priority;
		}
	}

	public void ActivateAntiHearing(float t)
	{
		Wander();
		antiHearing = true;
		antiHearingTime = t;
	}

	private IEnumerator HudPulse()
	{
		if (hudAnimator == null)
		{
			yield break;
		}
		Transform ht = hudAnimator.transform;
		float num = 60f / Mathf.Max(1f, BPM);
		float half = num / 2f;
		Vector3 baseScale = Vector3.one;
		Vector3 peakScale = Vector3.one * 1.1f;
		int sign = 1;
		while (!(agent != null) || !(agent.speed >= angrySpeed))
		{
			ht.localScale = peakScale;
			ht.localRotation = Quaternion.Euler(0f, 0f, (float)sign * 2f);
			float elapsed = 0f;
			while (elapsed < half)
			{
				float t = Mathf.Sin(elapsed / half * (MathF.PI / 2f));
				ht.localScale = Vector3.Lerp(peakScale, baseScale, t);
				float z = Mathf.Lerp((float)sign * 2f, 0f, t);
				ht.localRotation = Quaternion.Euler(0f, 0f, z);
				elapsed += Time.deltaTime;
				yield return null;
			}
			ht.localScale = baseScale;
			ht.localRotation = Quaternion.Euler(0f, 0f, 0f);
			yield return new WaitForSeconds(half);
			sign = -sign;
		}
		ht.localScale = baseScale;
		ht.localRotation = Quaternion.identity;
		hudPulseCoroutine = null;
	}
}
