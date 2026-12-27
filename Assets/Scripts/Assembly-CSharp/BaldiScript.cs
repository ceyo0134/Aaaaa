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

	public float baldiSpeedScale = 1f;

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

	public GameControllerScript gc;

	public float baldiSpeed = 35f;

	private bool hasStartedChasing;

	private void Start()
	{
		baldiAudio = GetComponent<AudioSource>();
		agent = GetComponent<NavMeshAgent>();
		if (gc != null && gc.baldiSettingsList != null)
		{
			foreach (BaldiSettings baldiSettings in gc.baldiSettingsList)
			{
				if (baldiSettings.baldiObject == gameObject)
				{
					baldiSpeed = baldiSettings.baldiSpeed;
					baseTime = baldiSettings.baldiWaitTime;
					baldiWait = baseTime;
					break;
				}
			}
		}
		if (baldiWait == 0f)
		{
			baldiWait = baseTime;
		}
		timeToMove = baldiWait;
		hasStartedChasing = false;
		Wander();
		if (PlayerPrefs.GetInt("Rumble") == 1)
		{
			rumble = true;
		}
	}

	private void Update()
	{
		if (timeToMove > 0f)
		{
			timeToMove -= 1f * Time.deltaTime;
		}
		else
		{
			if (!hasStartedChasing)
			{
				hasStartedChasing = true;
				baldiWait = 0.03f;
				timeToMove = baldiWait;
			}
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
			agent.speed = baldiSpeed;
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
		if (timeToMove < 0f)
		{
			timeToMove = 0f;
		}
		previous = transform.position;
		AudioClip baldiSound = slap;
		if (gc != null && gc.baldiSettingsList != null)
		{
			foreach (BaldiSettings baldiSettings in gc.baldiSettingsList)
			{
				if (baldiSettings.baldiObject == gameObject && baldiSettings.baldiSound != null)
				{
					baldiSound = baldiSettings.baldiSound;
					break;
				}
			}
		}
		baldiAudio.PlayOneShot(baldiSound);
		baldiAnimator.SetTrigger("slap");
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
		if (hasStartedChasing)
		{
			baldiWait = -3f * baldiAnger / (baldiAnger + 2f / baldiSpeedScale) + 3f;
			if (baldiWait < 0.03f)
			{
				baldiWait = 0.03f;
			}
			if (baldiWait > 3f)
			{
				baldiWait = 3f;
			}
		}
	}

	public void GetTempAngry(float value)
	{
		baldiTempAnger += value;
		if (baldiTempAnger > baldiWait * 0.8f)
		{
			baldiTempAnger = baldiWait * 0.8f;
		}
	}

	public void Hear(Vector3 soundLocation, float priority)
	{
		if (!antiHearing && priority >= currentPriority)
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
