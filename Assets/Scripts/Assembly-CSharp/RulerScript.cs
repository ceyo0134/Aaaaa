using UnityEngine;
using UnityEngine.AI;

public class RulerScript : MonoBehaviour
{
	public Transform targetObject;

	public NavMeshAgent agent;

	private float coolDown;

	private bool db;

	private void Start()
	{
		targetObject = GameObject.FindWithTag("Player").transform;
		TargetPlayer();
	}

	private void Update()
	{
		if (coolDown > 0f)
		{
			coolDown -= 1f * Time.deltaTime;
		}
		TargetPlayer();
	}

	private void FixedUpdate()
	{
		Vector3 direction = targetObject.position - transform.position;
		if (Physics.Raycast(transform.position, direction, out var hitInfo, float.PositiveInfinity, 3, QueryTriggerInteraction.Ignore) && (hitInfo.transform.tag == "Player"))
		{
			db = true;
			TargetPlayer();
		}
		else
		{
			db = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.transform.tag == "Player")
		{
			targetObject.GetComponent<PlayerScript>().Damage(1f);
			Object.Destroy(gameObject, 0f);
		}
		else if (other.transform.tag == "BSODA")
		{
			Object.Destroy(gameObject, 0f);
		}
	}

	private void TargetPlayer()
	{
		agent.SetDestination(targetObject.position);
		coolDown = 1f;
	}
}
