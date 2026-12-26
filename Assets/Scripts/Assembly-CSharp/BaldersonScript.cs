using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BaldersonScript : MonoBehaviour
{
	public bool db;

	public Transform player;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	public float coolDown;

	public float screamCoolDown = 30f;

	private NavMeshAgent agent;

	public AudioSource audioDevice;

	public bool isStunning;

	public GameObject alarm;

	public AudioClip silence;

	public AudioClip scream;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		Wander();
	}

	private void Update()
	{
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
		if (screamCoolDown > 0f)
		{
			screamCoolDown -= 1f * Time.deltaTime;
		}
		if (player.GetComponent<PlayerScript>().isPunched && isStunning)
		{
			StopScreaming();
		}
	}

	private void FixedUpdate()
	{
		Vector3 direction = player.position - transform.position;
		if (Physics.Raycast(transform.position, direction, out var hitInfo, float.PositiveInfinity, 3, QueryTriggerInteraction.Ignore) && (hitInfo.transform.tag == "Player"))
		{
			db = true;
			TargetPlayer();
			return;
		}
		db = false;
		if ((agent.velocity.magnitude <= 1f) & (coolDown <= 0f))
		{
			Wander();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && screamCoolDown <= 0f)
		{
			StartCoroutine(Scream());
		}
	}

	private IEnumerator Scream()
	{
		screamCoolDown = 30f;
		audioDevice.PlayOneShot(scream);
		StartScreaming();
		yield return new WaitForSeconds(5f);
		StopScreaming();
	}

	public void StartScreaming()
	{
		alarm.SetActive(value: true);
		player.GetComponent<PlayerScript>().OnSpeedChange(0f);
		isStunning = true;
		agent.isStopped = true;
	}

	public void StopScreaming()
	{
		alarm.SetActive(value: false);
		if (player.GetComponent<PlayerScript>().gc.isJazzy)
		{
			player.GetComponent<PlayerScript>().OnSpeedChange(2f);
		}
		else
		{
			player.GetComponent<PlayerScript>().OnSpeedChange(1f);
		}
		StopCoroutine(Scream());
		player.GetComponent<PlayerScript>().isPunched = false;
		audioDevice.Stop();
		audioDevice.PlayOneShot(silence);
		agent.isStopped = false;
		isStunning = false;
	}

	private void Wander()
	{
		wanderer.GetNewTarget();
		agent.SetDestination(wanderTarget.position);
		coolDown = 1f;
	}

	private void TargetPlayer()
	{
		agent.SetDestination(player.position);
		coolDown = 1f;
	}
}
