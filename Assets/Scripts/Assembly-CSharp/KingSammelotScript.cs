using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class KingSammelotScript : MonoBehaviour
{
	[Header("Set this please!")]
	public Transform AI_LocationSelector;

	[Header("Customisable Parts!")]
	[Tooltip("How long the cooldown is between times it can give items")]
	public float CooldownDuration = 40f;

	[Tooltip("Whether there is a sound when you recieve an item")]
	public bool Sound;

	[Tooltip("(REQUIRES SOUND TO BE TOGGLED) The sound played when recieving an item")]
	public AudioClip SoundPlayed;

	[Tooltip("Follows the player once they can recieve an item")]
	public bool ChasePlayer;

	[Header("Other Stuff (Not recommended to interfere)")]
	public bool db;

	public bool IsAvailable = true;

	private Transform player;

	private AILocationSelectorScript wanderer;

	private NavMeshAgent agent;

	private GameControllerScript gc;

	private AudioSource audiosource;

	private float coolDown;

	private bool playerSeen;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		gc = Object.FindObjectOfType<GameControllerScript>();
		player = Object.FindObjectOfType<PlayerScript>().transform;
		wanderer = Object.FindObjectOfType<AILocationSelectorScript>();
		if (Sound)
		{
			audiosource = GetComponent<AudioSource>();
		}
		Wander();
	}

	private void Update()
	{
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
	}

	private void FixedUpdate()
	{
		if (!ChasePlayer)
		{
			db = false;
			if ((agent.velocity.magnitude <= 1f) & (coolDown <= 0f))
			{
				Wander();
			}
			return;
		}
		Vector3 direction = player.position - transform.position;
		if (Physics.Raycast(transform.position, direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && (hitInfo.transform.tag == "Player") & ((transform.position - player.position).magnitude <= 80f) & IsAvailable)
		{
			playerSeen = true;
			TargetPlayer();
		}
		else if (playerSeen & (coolDown <= 0f))
		{
			playerSeen = false;
			Wander();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (IsAvailable && other.transform.tag == "Player")
		{
			if (Sound)
			{
				audiosource.PlayOneShot(SoundPlayed);
			}
			gc.CollectItem(16);
			StartCoroutine(StartCooldown());
		}
	}

	private void Wander()
	{
		wanderer.GetNewTarget();
		agent.SetDestination(AI_LocationSelector.position);
		coolDown = 1f;
	}

	private void TargetPlayer()
	{
		agent.SetDestination(player.position);
		coolDown = 1f;
	}

	public IEnumerator StartCooldown()
	{
		IsAvailable = false;
		yield return new WaitForSeconds(CooldownDuration);
		IsAvailable = true;
	}
}
