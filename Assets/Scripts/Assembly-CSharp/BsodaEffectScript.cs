using UnityEngine;
using UnityEngine.AI;

public class BsodaEffectScript : MonoBehaviour
{
	private NavMeshAgent agent;

	private Vector3 otherVelocity;

	private Vector3 previousPosition;

	private float failSave;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		previousPosition = base.transform.position;
	}

	private void Update()
	{
		if ((base.transform.position - previousPosition).sqrMagnitude > 0f)
		{
			Collider[] array = Physics.OverlapCapsule(previousPosition, base.transform.position, Mathf.Max(agent.radius, 0.1f), -1, QueryTriggerInteraction.Collide);
			foreach (Collider other in array)
			{
				ApplyTriggerEffect(other);
			}
		}
		previousPosition = base.transform.position;
		if (failSave > 0f)
		{
			agent.isStopped = true;
			agent.velocity = otherVelocity;
			failSave -= Time.deltaTime;
		}
		else
		{
			agent.isStopped = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		ApplyTriggerEffect(other);
	}

	private void OnTriggerStay(Collider other)
	{
		ApplyTriggerEffect(other);
	}

	private void ApplyTriggerEffect(Collider other)
	{
		if (other.tag == "BSODA")
		{
			Rigidbody attachedRigidbody = other.attachedRigidbody;
			if (attachedRigidbody != null)
			{
				otherVelocity = attachedRigidbody.velocity;
			}
			failSave = 1f;
		}
		else if (other.transform.name == "Gotta Sweep")
		{
			otherVelocity = base.transform.forward * agent.speed * 0.1f + other.GetComponent<NavMeshAgent>().velocity;
			failSave = 1f;
		}
	}
}
