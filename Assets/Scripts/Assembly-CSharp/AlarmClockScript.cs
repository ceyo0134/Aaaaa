using UnityEngine;

public class AlarmClockScript : MonoBehaviour
{
	private SpriteRenderer sr;

	private Transform player;

	[SerializeField]
	private float timeLeft;

	private bool rang;

	public BaldiScript baldi;

	[SerializeField]
	private AudioClip ring;

	[SerializeField]
	private AudioClip wind;

	private AudioSource audioDevice;

	[SerializeField]
	private Sprite minTime;

	[SerializeField]
	private Sprite med1Time;

	[SerializeField]
	private Sprite med2Time;

	[SerializeField]
	private Sprite maxTime;

	private void Start()
	{
		timeLeft = 30f;
		sr = GetComponent<SpriteRenderer>();
		player = GameObject.Find("Player").transform;
		audioDevice = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (timeLeft > 45f)
		{
			sr.sprite = maxTime;
		}
		else if (timeLeft > 30f)
		{
			sr.sprite = med2Time;
		}
		else if (timeLeft > 15f)
		{
			sr.sprite = med1Time;
		}
		else
		{
			sr.sprite = minTime;
		}
		if (timeLeft >= 0f)
		{
			timeLeft -= Time.deltaTime;
		}
		else if (!rang)
		{
			Alarm();
		}
		if (!Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact))
		{
			return;
		}
		Ray ray = Camera.main.ScreenPointToRay(MobileInput.AimPoint);
		int num = 512;
		num = ~num;
		if (Physics.Raycast(ray, out var hitInfo, 10f, num) && hitInfo.transform.gameObject == transform.gameObject && !rang)
		{
			if (timeLeft > 45f)
			{
				timeLeft = 15f;
			}
			else if (timeLeft > 30f)
			{
				timeLeft = 60f;
			}
			else if (timeLeft > 15f)
			{
				timeLeft = 45f;
			}
			else
			{
				timeLeft = 30f;
			}
			audioDevice.PlayOneShot(wind);
		}
	}

	private void Alarm()
	{
		rang = true;
		if (baldi.isActiveAndEnabled)
		{
			baldi.Hear(transform.position, 8f);
		}
		audioDevice.clip = ring;
		audioDevice.loop = false;
		audioDevice.Play();
		Object.Destroy(gameObject, ring.length);
	}
}
