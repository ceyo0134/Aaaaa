using UnityEngine;
using UnityEngine.AI;

public class BaldiScript : MonoBehaviour
{
	public bool db;

	public float baseTime;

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

	public AudioClip slap;

	public Animator baldiAnimator;

	public float coolDown;

	private Vector3 previous;

	private bool rumble;

	public NavMeshAgent agent;

	public GameObject nullSprite;

	public GameObject baldiSprite;

	public GameControllerScript gc;

	public Animator baldicator;

	public GameObject ruler;

	public float coolDownRulerSpawn = 45f;

	private void Start()
	{
		baldiAudio = GetComponent<AudioSource>();
		agent = GetComponent<NavMeshAgent>();
		timeToMove = baseTime;
		Wander();
		baldicator.enabled = false;
		if (PlayerPrefs.GetInt("Rumble") == 1)
		{
			rumble = true;
		}
		if (gc.mode == "null")
		{
			nullSprite.SetActive(value: true);
			baldiSprite.SetActive(value: false);
			baldiWait = 2f;
		}
		else
		{
			baldiSprite.SetActive(value: true);
			nullSprite.SetActive(value: false);
			baldiWait = 3f;
		}
	}

	private void Update()
	{
		coolDownRulerSpawn -= 1f * Time.deltaTime;
		if (coolDownRulerSpawn <= 0f)
		{
			Object.Instantiate(ruler, transform.position, transform.rotation);
			coolDownRulerSpawn = 45f;
		}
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
		if (moveFrames > 0f)
		{
			moveFrames--;
			agent.speed = speed;
		}
		else
		{
			agent.speed = 0f;
		}
		Vector3 direction = player.position - transform.position;
		if (Physics.Raycast(transform.position + Vector3.up * 2f, direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && (hitInfo.transform.tag == "Player"))
		{
			db = true;
			TargetPlayer();
		}
		else
		{
			db = false;
		}
	}

	private void Wander()
	{
		wanderer.GetNewTarget();
		agent.SetDestination(wanderTarget.position);
		coolDown = 1f;
		currentPriority = 0f;
	}

	public void TargetPlayer()
	{
		agent.SetDestination(player.position);
		coolDown = 1f;
		currentPriority = 0f;
	}

	private void Move()
	{
		if ((transform.position == previous) & (coolDown < 0f))
		{
			Wander();
		}
		moveFrames = 10f;
		timeToMove = baldiWait - baldiTempAnger;
		previous = transform.position;
		if (gc.mode != "null")
		{
			baldiAudio.PlayOneShot(slap);
			baldiAnimator.SetTrigger("slap");
		}
		if (rumble)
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
		baldicator.enabled = true;
		if (!antiHearing && priority >= currentPriority)
		{
			agent.SetDestination(soundLocation);
			currentPriority = priority;
			if (baldicator != null && gc.spoopMode)
			{
				baldicator.Play("Vacanticator_Hear", 0, 0f);
			}
		}
		else
		{
			baldicator.Play("Vacanticator_Confused", 0, 0f);
		}
	}

	public void ActivateAntiHearing(float t)
	{
		Wander();
		antiHearing = true;
		antiHearingTime = t;
	}
}
