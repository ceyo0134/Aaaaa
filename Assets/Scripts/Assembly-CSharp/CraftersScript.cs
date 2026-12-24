using UnityEngine;
using UnityEngine.AI;

public class CraftersScript : MonoBehaviour
{
	private NavMeshAgent agent;

	private AudioSource audioDevice;

	public float forceShowTime;

	public Transform player;

	public GameObject sprite;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		audioDevice = GetComponent<AudioSource>();
		sprite.SetActive(false);
	}

	private void Update()
	{
		if (((base.transform.position - agent.destination).magnitude <= 20f && (base.transform.position - player.position).magnitude >= 60f) || forceShowTime > 0f)
		{
			sprite.SetActive(true);
		}
		else
		{
			sprite.SetActive(false);
		}
		if (forceShowTime > 0f)
		{
			forceShowTime -= Time.deltaTime;
		}
	}

	public void GiveLocation(Vector3 location, bool flee)
	{
		if (agent.isActiveAndEnabled)
		{
			agent.SetDestination(location);
			if (flee)
			{
				forceShowTime = 3f;
			}
		}
	}
}
