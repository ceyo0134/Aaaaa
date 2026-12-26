using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NullScript : MonoBehaviour
{
	public NavMeshAgent agent;

	public Transform target;

	public AudioClip[] Aud_Hit;

	public AudioSource audioMachine;

	public bool Hit;

	public GameControllerScript gc;

	public Collider collider;

	private void Start()
	{
		audioMachine = GetComponent<AudioSource>();
	}

	private void Update()
	{
		agent.SetDestination(target.position);
	}

	private void LateUpdate()
	{
		if (Hit)
		{
			gc.bossController.HitNullSprite.GetComponent<SpriteRenderer>().color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
			gc.bossController.HitNullSprite.SetActive(value: true);
			gc.baldiScrpt.nullSprite.SetActive(value: false);
			collider.enabled = false;
		}
		else
		{
			gc.bossController.HitNullSprite.SetActive(value: false);
			gc.baldiScrpt.nullSprite.SetActive(value: true);
			gc.baldiScrpt.nullSprite.GetComponent<SpriteRenderer>().color = Color.white;
			collider.enabled = true;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.tag == "Projectile" && other.GetComponent<ProjectileScript>() != null)
		{
			if (other.GetComponent<ProjectileScript>().Thrown)
			{
				Object.Destroy(other.gameObject);
				gc.debugMode = true;
				Hit = true;
				audioMachine.Stop();
				audioMachine.PlayOneShot(Aud_Hit[0]);
				agent.isStopped = true;
				StartCoroutine(gc.bossController.Hit());
			}
		}
		else if (other.tag == "Player")
		{
			PlayerScript component = target.GetComponent<PlayerScript>();
			if (gc.bossController.bossStarted)
			{
				component.Die();
			}
		}
	}

	public IEnumerator AfterHit()
	{
		yield return new WaitForSeconds(Aud_Hit[0].length);
		if (!gc.bossController.AntiDisable_Debug)
		{
			gc.debugMode = false;
		}
		Hit = false;
		agent.isStopped = false;
		agent.speed = gc.player.walkSpeed + 1f;
	}
}
