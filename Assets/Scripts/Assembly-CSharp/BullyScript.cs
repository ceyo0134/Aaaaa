using System.Collections;
using UnityEngine;

public class BullyScript : MonoBehaviour
{
	public Transform player;

	public GameControllerScript gc;

	public Renderer bullyRenderer;

	public Transform wanderTarget;

	public AILocationSelectorScript wanderer;

	public float waitTime;

	public float activeTime;

	public float guilt;

	public bool active;

	public bool spoken;

	private AudioSource audioDevice;

	public AudioClip[] aud_Taunts = new AudioClip[2];

	public AudioClip[] aud_Thanks = new AudioClip[2];

	public AudioClip aud_Denied;

	private void Start()
	{
		audioDevice = GetComponent<AudioSource>();
		waitTime = Random.Range(20f, 40f);
	}

	private void Update()
	{
		if (waitTime > 0f)
		{
			waitTime -= Time.deltaTime;
		}
		else if (!active)
		{
			Activate();
		}
		if (active)
		{
			activeTime += Time.deltaTime;
			if ((activeTime >= 180f) & ((transform.position - player.position).magnitude >= 120f))
			{
				Reset();
			}
		}
		if (guilt > 0f)
		{
			guilt -= Time.deltaTime;
		}
	}

	private void FixedUpdate()
	{
		Vector3 direction = player.position - transform.position;
		if (Physics.Raycast(transform.position + new Vector3(0f, 4f, 0f), direction, out var hitInfo, float.PositiveInfinity, 769, QueryTriggerInteraction.Ignore) && (hitInfo.transform.tag == "Player") & ((transform.position - player.position).magnitude <= 30f) & active)
		{
			if (!spoken)
			{
				int num = Mathf.RoundToInt(Random.Range(0f, 1f));
				audioDevice.PlayOneShot(aud_Taunts[num]);
				spoken = true;
			}
			guilt = 10f;
		}
	}

	private void Activate()
	{
		wanderer.GetNewTargetHallway();
		transform.position = wanderTarget.position + new Vector3(0f, 5f, 0f);
		while ((transform.position - player.position).magnitude < 20f)
		{
			wanderer.GetNewTargetHallway();
			transform.position = wanderTarget.position + new Vector3(0f, 5f, 0f);
		}
		active = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.transform.tag == "Player"))
		{
			return;
		}
		if ((gc.item[0] == 0) & (gc.item[1] == 0) & (gc.item[2] == 0) & (gc.item[3] == 0) & (gc.item[4] == 0) & (gc.item[5] == 0) & (gc.item[6] == 0) & (gc.item[7] == 0) & (gc.item[8] == 0))
		{
			audioDevice.PlayOneShot(aud_Denied);
			return;
		}
		int num = Mathf.RoundToInt(Random.Range(0f, 8f));
		int num2 = Mathf.RoundToInt(Random.Range(0f, 8f));
		while (gc.item[num] == 0 && gc.item[num2] == 0)
		{
			num = Mathf.RoundToInt(Random.Range(0f, 8f));
			num2 = Mathf.RoundToInt(Random.Range(0f, 8f));
		}
		gc.LoseItem(num);
		gc.LoseItem(num2);
		StartCoroutine(PlayerStun());
		int num3 = Mathf.RoundToInt(Random.Range(0f, 1f));
		audioDevice.PlayOneShot(aud_Thanks[num3]);
		Reset();
	}

	private void OnTriggerStay(Collider other)
	{
		if ((other.transform.name == "Principal of the Thing") & (guilt > 0f))
		{
			Reset();
		}
	}

	private void Reset()
	{
		transform.position -= new Vector3(0f, 20f, 0f);
		waitTime = Random.Range(20f, 40f);
		active = false;
		activeTime = 0f;
		spoken = false;
	}

	public IEnumerator PlayerStun()
	{
		gc.player.Damage(4f);
		gc.player.walkSpeed /= 2f;
		gc.player.runSpeed /= 2f;
		yield return new WaitForSeconds(5f);
		gc.player.walkSpeed *= 2f;
		gc.player.runSpeed *= 2f;
	}
}
