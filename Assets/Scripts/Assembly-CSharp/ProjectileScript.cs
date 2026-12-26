using UnityEngine;

public class ProjectileScript : MonoBehaviour
{
	private GameObject cm;

	private bool pickedUp;

	public bool Thrown;

	private GameControllerScript gc;

	[SerializeField]
	private Rigidbody rb;

	public int spawnID;

	private static int nextID;

	private AudioSource audiosource;

	public AudioClip click;

	public SpriteRenderer spriteRenderer;

	public Color holdingColor = new Color(1f, 1f, 1f, 39f / 255f);

	public Color normalColor = Color.white;

	private void Start()
	{
		audiosource = GetComponent<AudioSource>();
		rb = GetComponent<Rigidbody>();
		cm = GameObject.FindWithTag("MainCamera");
		gc = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
		GetComponent<BsodaSparyScript>().enabled = false;
		spawnID = nextID++;
	}

	private void Update()
	{
		if (pickedUp)
		{
			if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) && Time.timeScale != 0f)
			{
				audiosource.PlayOneShot(click);
				pickedUp = false;
				Thrown = true;
				gc.bossController.currentProjectile = null;
				gc.bossController.objects--;
				spriteRenderer.color = normalColor;
			}
			if (Thrown)
			{
				GetComponent<BsodaSparyScript>().enabled = true;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && (!pickedUp & !Thrown) && gc.bossController.currentProjectile == null)
		{
			gc.bossController.currentProjectile = gameObject;
			pickedUp = true;
			spriteRenderer.color = holdingColor;
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.tag == "Projectile" && !other.GetComponent<ProjectileScript>().pickedUp && !other.GetComponent<ProjectileScript>().Thrown && !pickedUp && !Thrown && gc.bossController.currentProjectile != other.gameObject && other.GetComponent<ProjectileScript>().spawnID > spawnID)
		{
			Object.Destroy(other.gameObject, 0f);
			gc.bossController.objects--;
		}
	}

	private void LateUpdate()
	{
		if (pickedUp && !Thrown)
		{
			if (!ControlFreak2.CF2Input.GetButton("Look Behind"))
			{
				transform.position = gc.player.transform.position + gc.player.transform.forward * 9f + Vector3.up * -1f;
				transform.rotation = cm.transform.rotation;
			}
			else
			{
				transform.position = gc.player.transform.position + gc.player.transform.forward * -9f + Vector3.up * -1f;
				transform.rotation = cm.transform.rotation;
			}
		}
	}
}
