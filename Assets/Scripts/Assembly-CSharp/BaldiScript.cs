using UnityEngine;
using UnityEngine.AI;

public class BaldiScript : MonoBehaviour
{
	[Header("Chase Başlangıç ve Müzik")]
	public AudioSource chaseAudioSource;

	public AudioClip chaseIntroMusic;

	public AudioClip chaseLoopMusic;

	[Tooltip("Başlangıç müziği çalarken Baldi'nin hızı")]
	public float baslangicHizi = 5f;

	[Tooltip("Chase music başladığında Baldi'nin çıkacağı normal hız")]
	public float normalHiz = 12f;

	[Header("Doğrudan Takip ve Animasyon")]
	public bool direktOyuncuyaGel = true;

	public bool kesintisizAnimasyon = true;

	public float animasyonHizi = 1f;

	public string hareketBoolParametresi = "";

	public bool cetvelSesiCal = true;

	public float cetvelSesiAraligi = 0.8f;

	public bool cetvelAnimasyonuTetikle;

	public bool db;

	public float baseTime;

	public float speed = 12f;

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

	public AudioClip slap;

	public Animator baldiAnimator;

	public float coolDown;

	private Vector3 previous;

	private bool rumble;

	private NavMeshAgent agent;

	private bool introBitti;

	private bool introBasladi;

	private bool gercekKovalamacaAktif;

	private float introGecenSure;

	private float cetvelSayaci;

	private void Start()
	{
		baldiAudio = GetComponent<AudioSource>();
		agent = GetComponent<NavMeshAgent>();
		timeToMove = baseTime;
		cetvelSayaci = cetvelSesiAraligi;
		if (normalHiz <= 0f)
		{
			normalHiz = ((speed > 0f) ? speed : 12f);
		}
		speed = normalHiz;
		if (player == null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if (gameObject != null)
			{
				player = gameObject.transform;
			}
		}
		if (chaseAudioSource == null)
		{
			chaseAudioSource = base.gameObject.AddComponent<AudioSource>();
			chaseAudioSource.playOnAwake = false;
			chaseAudioSource.spatialBlend = 0f;
		}
		chaseAudioSource.loop = false;
		if (baldiAnimator == null)
		{
			baldiAnimator = GetComponentInChildren<Animator>();
		}
		if (baldiAnimator != null)
		{
			baldiAnimator.enabled = true;
			baldiAnimator.speed = animasyonHizi;
			UygulaHareketAnimasyonu(hareketEdiyor: true);
		}
		if (PlayerPrefs.GetInt("Rumble") == 1)
		{
			rumble = true;
		}
		BaslatOyunBasiChaseAkisi();
	}

	private void BaslatOyunBasiChaseAkisi()
	{
		gercekKovalamacaAktif = false;
		introBitti = false;
		introBasladi = false;
		introGecenSure = 0f;
		if (agent != null && agent.enabled && agent.isOnNavMesh)
		{
			agent.isStopped = false;
			agent.speed = baslangicHizi;
		}
		if (direktOyuncuyaGel && !antiHearing)
		{
			TargetPlayer();
		}
		else
		{
			Wander();
		}
		if (chaseAudioSource != null && chaseIntroMusic != null)
		{
			chaseAudioSource.Stop();
			chaseAudioSource.loop = false;
			chaseAudioSource.clip = chaseIntroMusic;
			chaseAudioSource.Play();
			introBasladi = true;
		}
		else
		{
			GecisYapGercekKovalamacaya();
		}
	}

	private void GecisYapGercekKovalamacaya()
	{
		if (!gercekKovalamacaAktif)
		{
			introBitti = true;
			gercekKovalamacaAktif = true;
			if (normalHiz <= 0f)
			{
				normalHiz = 12f;
			}
			speed = normalHiz;
			if (agent != null && agent.enabled && agent.isOnNavMesh)
			{
				agent.isStopped = false;
				agent.speed = normalHiz;
			}
			if (chaseAudioSource != null && chaseLoopMusic != null)
			{
				chaseAudioSource.Stop();
				chaseAudioSource.loop = true;
				chaseAudioSource.clip = chaseLoopMusic;
				chaseAudioSource.Play();
			}
		}
	}

	private void Update()
	{
		if (baldiAnimator != null)
		{
			if (!baldiAnimator.enabled)
			{
				baldiAnimator.enabled = true;
			}
			baldiAnimator.speed = (kesintisizAnimasyon ? animasyonHizi : baldiAnimator.speed);
			bool hareketEdiyor = (agent != null && agent.enabled && agent.isOnNavMesh && agent.velocity.sqrMagnitude > 0.01f) || (direktOyuncuyaGel && player != null);
			UygulaHareketAnimasyonu(hareketEdiyor);
		}
		if (!introBitti)
		{
			introGecenSure += Time.deltaTime;
			float num = ((chaseIntroMusic != null) ? chaseIntroMusic.length : 0f);
			bool num2 = num > 0f && introGecenSure >= num;
			bool flag = chaseIntroMusic != null && introBasladi && introGecenSure > 0.25f && chaseAudioSource != null && !chaseAudioSource.isPlaying;
			bool flag2 = chaseIntroMusic == null;
			if (num2 | flag | flag2)
			{
				GecisYapGercekKovalamacaya();
			}
		}
		if (cetvelSesiCal)
		{
			cetvelSayaci += Time.deltaTime;
			if (cetvelSayaci >= cetvelSesiAraligi)
			{
				cetvelSayaci = 0f;
				CetvelSesiVeEfektiCal();
			}
		}
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
		if (baldiTempAnger > 0f)
		{
			baldiTempAnger -= 0.02f * Time.deltaTime;
		}
		else
		{
			baldiTempAnger = 0f;
		}
		if (antiHearingTime > 0f)
		{
			antiHearingTime -= Time.deltaTime;
		}
		else
		{
			antiHearing = false;
		}
		if (endless)
		{
			if (timeToAnger > 0f)
			{
				timeToAnger -= 1f * Time.deltaTime;
				return;
			}
			timeToAnger = angerFrequency;
			GetAngry(angerRate);
			angerRate += angerRateRate;
		}
	}

	private void FixedUpdate()
	{
		float num = (gercekKovalamacaAktif ? normalHiz : baslangicHizi);
		if (agent != null && agent.enabled && agent.isOnNavMesh)
		{
			agent.isStopped = false;
			agent.speed = num;
			if (direktOyuncuyaGel && !antiHearing && player != null)
			{
				agent.SetDestination(player.position);
			}
		}
		else if (direktOyuncuyaGel && !antiHearing && player != null)
		{
			Vector3 vector = player.position - transform.position;
			vector.y = 0f;
			if (vector.sqrMagnitude > 0.001f)
			{
				transform.position += vector.normalized * num * Time.fixedDeltaTime;
			}
		}
		if (player != null)
		{
			Vector3 direction = player.position - transform.position;
			if (Physics.Raycast(transform.position + Vector3.up * 2f, direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && hitInfo.transform.CompareTag("Player"))
			{
				db = true;
				TargetPlayer();
			}
			else
			{
				db = false;
			}
		}
	}

	private void CetvelSesiVeEfektiCal()
	{
		if (cetvelSesiCal && baldiAudio != null && slap != null)
		{
			baldiAudio.PlayOneShot(slap);
		}
		if (cetvelAnimasyonuTetikle && baldiAnimator != null)
		{
			baldiAnimator.SetTrigger("slap");
		}
	}

	private void UygulaHareketAnimasyonu(bool hareketEdiyor)
	{
		if (baldiAnimator == null || string.IsNullOrEmpty(hareketBoolParametresi))
		{
			return;
		}
		AnimatorControllerParameter[] parameters = baldiAnimator.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.name == hareketBoolParametresi && animatorControllerParameter.type == AnimatorControllerParameterType.Bool)
			{
				baldiAnimator.SetBool(hareketBoolParametresi, hareketEdiyor);
				break;
			}
		}
	}

	private void Wander()
	{
		if (wanderer != null && wanderTarget != null && agent != null && agent.enabled && agent.isOnNavMesh)
		{
			wanderer.GetNewTarget();
			agent.SetDestination(wanderTarget.position);
		}
		coolDown = 1f;
		currentPriority = 0f;
	}

	public void TargetPlayer()
	{
		if (player != null && agent != null && agent.enabled && agent.isOnNavMesh)
		{
			agent.SetDestination(player.position);
		}
		coolDown = 1f;
		currentPriority = 0f;
	}

	private void Move()
	{
		if (direktOyuncuyaGel && !antiHearing)
		{
			TargetPlayer();
		}
		else if (transform.position == previous && coolDown < 0f)
		{
			Wander();
		}
		timeToMove = Mathf.Max(0.05f, baldiWait - baldiTempAnger);
		previous = transform.position;
		CetvelSesiVeEfektiCal();
		if (rumble && player != null)
		{
			float num = Vector3.Distance(transform.position, player.position);
			if (num < vibrationDistance)
			{
				_ = num / vibrationDistance;
			}
		}
	}

	public void GetAngry(float value)
	{
		baldiAnger += value;
		if (baldiAnger < 0.5f)
		{
			baldiAnger = 0.5f;
		}
		baldiWait = -3f * baldiAnger / (baldiAnger + 2f / baldiSpeedScale) + 3f;
	}

	public void GetTempAngry(float value)
	{
		baldiTempAnger += value;
	}

	public void Hear(Vector3 soundLocation, float priority)
	{
		if (!antiHearing && priority >= currentPriority && agent != null && agent.enabled && agent.isOnNavMesh)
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
}
