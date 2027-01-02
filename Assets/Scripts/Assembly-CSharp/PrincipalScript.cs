using UnityEngine;
using UnityEngine.AI;

public class PrincipalScript : MonoBehaviour
{
	public bool seesRuleBreak;

	public Transform player;

	public Transform bully;

	public bool bullySeen;

	public PlayerScript playerScript;

	public BullyScript bullyScript;

	public BaldiScript baldiScript;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	public DoorScript[] officeDoor = new DoorScript[5];

	public Transform[] principalDetentionPoint = new Transform[5];

	public Transform[] playerDetentionPoint = new Transform[5];

	public float coolDown;

	public float timeSeenRuleBreak;

	public bool angry;

	public bool inOffice;

	private int detentions;

	public int[] lockTime = new int[5] { 15, 30, 45, 60, 99 };

	public AudioClip[] audTimes = new AudioClip[5];

	public AudioClip[] audScolds = new AudioClip[3];

	public AudioClip audDetention;

	public AudioClip audNoDrinking;

	public AudioClip audNoEating;

	public AudioClip audNoBullying;

	public AudioClip audNoFaculty;

	public AudioClip audNoLockers;

	public AudioClip audNoRunning;

	public AudioClip audNoStabbing;

	public AudioClip audNoEscaping;

	public AudioClip aud_Whistle;

	public AudioClip aud_Delay;

	private NavMeshAgent agent;

	private AudioQueueScript audioQueue;

	private AudioSource audioDevice;

	public AudioSource quietAudioDevice;

	private RaycastHit hit;

	private Vector3 aim;

	public CharacterController cc;

	private int id;

	private int id2;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		audioQueue = GetComponent<AudioQueueScript>();
		audioDevice = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (seesRuleBreak)
		{
			timeSeenRuleBreak += 1f * Time.deltaTime;
			if (((double)timeSeenRuleBreak >= 0.5) & !angry)
			{
				angry = true;
				seesRuleBreak = false;
				timeSeenRuleBreak = 0f;
				TargetPlayer();
				CorrectPlayer();
			}
		}
		else
		{
			timeSeenRuleBreak = 0f;
		}
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
	}

	private void FixedUpdate()
	{
		if (!angry)
		{
			aim = player.position - transform.position;
			if (Physics.Raycast(transform.position, aim, out hit, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && (hit.transform.tag == "Player") & (playerScript.guilt > 0f) & !inOffice & !angry)
			{
				seesRuleBreak = true;
			}
			else
			{
				seesRuleBreak = false;
				if ((agent.velocity.magnitude <= 1f) & (coolDown <= 0f))
				{
					Wander();
				}
			}
			aim = bully.position - transform.position;
			if (Physics.Raycast(transform.position, aim, out hit, float.PositiveInfinity, 769) && (hit.transform.name == "Its a Bully") & (bullyScript.guilt > 0f) & !inOffice & !angry)
			{
				TargetBully();
			}
		}
		else
		{
			TargetPlayer();
		}
	}

	private void Wander()
	{
		playerScript.principalBugFixer = 1;
		wanderer.GetNewTarget();
		agent.SetDestination(wanderTarget.position);
		if (agent.isStopped)
		{
			agent.isStopped = false;
		}
		coolDown = 1f;
		if (Random.Range(0f, 10f) <= 1f)
		{
			quietAudioDevice.PlayOneShot(aud_Whistle);
		}
	}

	private void TargetPlayer()
	{
		agent.SetDestination(player.position);
		coolDown = 1f;
	}

	private void TargetBully()
	{
		if (!bullySeen)
		{
			agent.SetDestination(bully.position);
			audioQueue.QueueAudio(audNoBullying);
			bullySeen = true;
		}
	}

	private void CorrectPlayer()
	{
		audioQueue.ClearAudioQueue();
		if (playerScript.guiltType == "faculty")
		{
			audioQueue.QueueAudio(audNoFaculty);
		}
		else if (playerScript.guiltType == "running")
		{
			audioQueue.QueueAudio(audNoRunning);
		}
		else if (playerScript.guiltType == "drink")
		{
			audioQueue.QueueAudio(audNoDrinking);
		}
		else if (playerScript.guiltType == "escape")
		{
			audioQueue.QueueAudio(audNoEscaping);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.name == "Office Trigger")
		{
			inOffice = true;
		}
		if ((other.tag == "Player") & angry)
		{
			inOffice = true;
			playerScript.principalBugFixer = 0;
			Teleported();
			agent.isStopped = true;
			audioQueue.QueueAudio(aud_Delay);
			audioQueue.QueueAudio(audTimes[detentions]);
			audioQueue.QueueAudio(audDetention);
			int num = Mathf.RoundToInt(Random.Range(0f, 2f));
			audioQueue.QueueAudio(audScolds[num]);
			DetentionStart();
			if (baldiScript.isActiveAndEnabled)
			{
				baldiScript.Hear(transform.position, 8f);
			}
			coolDown = 5f;
			angry = false;
			detentions++;
			if (detentions > 4)
			{
				detentions = 4;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.name == "Office Trigger")
		{
			inOffice = false;
		}
		if (other.name == "Its a Bully")
		{
			bullySeen = false;
		}
	}

	public void Teleported()
	{
		id = Mathf.RoundToInt(Random.Range(0f, 4f));
		agent.Warp(principalDetentionPoint[id].position);
		id2 = Mathf.RoundToInt(Random.Range(0f, 4f));
		player.transform.position = new Vector3(playerDetentionPoint[id2].position.x, 4f, playerDetentionPoint[id2].position.z);
	}

	public void DetentionStart()
	{
		DoorScript[] array = officeDoor;
		foreach (DoorScript doorScript in array)
		{
			if (doorScript != null)
			{
				doorScript.LockDoor(lockTime[detentions]);
			}
		}
	}
}
