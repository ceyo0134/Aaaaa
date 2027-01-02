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

	public Transform[] baldiTeleportPoint = new Transform[5];

	public Transform[] playerTeleportPoint = new Transform[5];

	public NavMeshAgent baldiAgent;

	public GameObject sprite;

	public GameControllerScript gc;

	[SerializeField]
	private NavMeshAgent agent;

	public Renderer craftersRenderer;

	public SpriteRenderer spriteImage;

	public Sprite normalSprite;

	public Sprite angrySprite;

	private AudioSource audioDevice;

	public AudioClip aud_Intro;

	public AudioClip aud_Loop;

	private int id;

	private int id2;

	private void Start()
	{
		agent = GetComponent<NavMeshAgent>();
		audioDevice = GetComponent<AudioSource>();
		sprite.SetActive(false);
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
			if ((anger >= 1f) & !angry)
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
		if (!angry)
		{
			if ((((transform.position - agent.destination).magnitude <= 20f) & ((transform.position - player.position).magnitude >= 60f)) || forceShowTime > 0f)
			{
				sprite.SetActive(true);
			}
			else
			{
				sprite.SetActive(false);
			}
			return;
		}
		agent.speed += 60f * Time.deltaTime;
		TargetPlayer();
		if (!audioDevice.isPlaying)
		{
			audioDevice.PlayOneShot(aud_Loop);
		}
	}

	private void FixedUpdate()
	{
		if (gc.notebooks >= 1)
		{
			Vector3 direction = player.position - transform.position;
			RaycastHit hitInfo;
			if (Physics.Raycast(transform.position + Vector3.up * 2f, direction, out hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && (hitInfo.transform.tag == "Player") & craftersRenderer.isVisible & sprite.activeSelf)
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

	private void OnTriggerEnter(Collider other)
	{
		if ((other.tag == "Player") & angry)
		{
			cc.enabled = false;
			Teleported();
			cc.enabled = true;
			Reset();
		}
	}

	public void Teleported()
	{
		id = Mathf.RoundToInt(Random.Range(0f, 4f));
		baldiAgent.Warp(baldiTeleportPoint[id].position);
		id2 = Mathf.RoundToInt(Random.Range(0f, 4f));
		player.transform.position = new Vector3(playerTeleportPoint[id2].position.x, 4f, playerTeleportPoint[id2].position.z);
	}

	private void Reset()
	{
		angry = false;
		anger = 0f;
		agent.speed = 60f;
		spriteImage.sprite = normalSprite;
		gameObject.SetActive(false);
		gameObject.SetActive(true);
	}
}
