using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CraftersScript : MonoBehaviour
{
	public bool db;

	public bool angry;

	public bool gettingAngry;

	public float anger;

	private float forceShowTime;

	public Transform player;

	public CharacterController cc;

	public Transform playerCamera;

	public Transform baldiTeleportPoint;

	public Transform playerTeleportPoint;

	public NavMeshAgent baldiAgent;

	public GameObject sprite;

	public GameControllerScript gc;

	[SerializeField]
	private NavMeshAgent agent;

	public Renderer craftersRenderer;

	public SpriteRenderer spriteImage;

	public Sprite normalSprite;

	public Sprite angrySprite;

	public Sprite eatingSprite;

	private AudioSource audioDevice;

	public AudioClip aud_Intro;

	public AudioClip aud_Loop;

	public float delayUntilRespawn;

	public Vector3 radicalDisappearPosition;

	public bool isDisappeared;

	public AudioClip teleport;

	public CraftersAttackerScript attackerScript;

	public AILocationSelectorScript aiLocationSelector;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	public float coolDown;

	public AudioClip aud_NomNom;

	private bool canAttack = true;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		audioDevice = GetComponent<AudioSource>();
		sprite.SetActive(value: false);
		spriteImage.sprite = normalSprite;
		attackerScript.enabled = false;
		attackerScript.canGetZestyBar = false;
	}

	private void Update()
	{
		if (forceShowTime > 0f)
		{
			forceShowTime -= Time.deltaTime;
		}
		if (gettingAngry)
		{
			anger += Time.deltaTime;
			if (((anger >= 1f) & !angry) && canAttack)
			{
				angry = true;
				audioDevice.PlayOneShot(aud_Intro);
				spriteImage.sprite = angrySprite;
			}
		}
		else if (anger > 0f)
		{
			anger -= Time.deltaTime;
		}
		sprite.SetActive(value: true);
		if (angry)
		{
			agent.speed += 100f * Time.deltaTime;
			TargetPlayer();
			if (!audioDevice.isPlaying && !isDisappeared)
			{
				audioDevice.PlayOneShot(aud_Loop);
			}
		}
		if (isDisappeared)
		{
			agent.speed = 0f;
			delayUntilRespawn -= 1f * Time.deltaTime;
			if (delayUntilRespawn <= 0f)
			{
				CalmDown();
			}
		}
	}

	private void FixedUpdate()
	{
		if (canAttack)
		{
			Vector3 direction = player.position - transform.position;
			if (Physics.Raycast(transform.position + Vector3.up * 2f, direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && (hitInfo.transform.tag == "Player") & craftersRenderer.isVisible & sprite.activeSelf)
			{
				gettingAngry = true;
			}
			else
			{
				gettingAngry = false;
			}
		}
	}

	public void GiveLocation(Vector3 location, bool flee)
	{
		if (!angry && agent.isActiveAndEnabled)
		{
			agent.SetDestination(location);
			if (flee)
			{
				forceShowTime = 3f;
			}
		}
	}

	private void TargetPlayer()
	{
		agent.SetDestination(player.position);
	}

	private void Wander()
	{
		wanderer.GetNewTarget();
		agent.SetDestination(wanderTarget.position);
		coolDown = 1f;
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((other.tag == "Player") & angry)
		{
			attackerScript.enabled = true;
			attackerScript.Attack();
		}
	}

	public void GiveConsequence()
	{
		attackerScript.canGetZestyBar = false;
		StartCoroutine(Wait());
		attackerScript.enabled = false;
		player.GetComponent<PlayerScript>();
		cc.enabled = false;
		aiLocationSelector.id = Mathf.RoundToInt(Random.Range(1f, 19f));
		player.position = aiLocationSelector.newLocation[aiLocationSelector.id].position;
		cc.enabled = true;
		gameObject.transform.position = radicalDisappearPosition;
		audioDevice.Stop();
		isDisappeared = true;
		agent.enabled = false;
		delayUntilRespawn = 10f;
		gc.audioDevice.PlayOneShot(teleport);
	}

	public void CalmDown()
	{
		canAttack = false;
		StartCoroutine(Eat());
		StartCoroutine(Wait());
		attackerScript.StopAllCoroutines();
		Wander();
		attackerScript.canGetZestyBar = false;
		isDisappeared = false;
		agent.enabled = true;
		agent.speed = 30f;
		angry = false;
		anger = 0f;
		gettingAngry = false;
	}

	public IEnumerator Eat()
	{
		audioDevice.Stop();
		attackerScript.enabled = false;
		audioDevice.PlayOneShot(aud_NomNom);
		spriteImage.sprite = eatingSprite;
		yield return new WaitForSeconds(2f);
		spriteImage.sprite = normalSprite;
	}

	public IEnumerator Wait()
	{
		canAttack = false;
		yield return new WaitForSeconds(60f);
		canAttack = true;
	}
}
