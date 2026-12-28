using ControlFreak2;
using UnityEngine;

public class NotebookScript : MonoBehaviour
{
	public float openingDistance;

	public GameControllerScript gc;

	public BaldiScript bsc;

	public float respawnTime;

	public bool up;

	public Transform player;

	public GameObject learningGame;

	public AudioSource audioDevice;

	public AudioSource textSource;

	public MonoBehaviour fadeOut;

	public MonoBehaviour introController;

	private void Start()
	{
		up = true;
		if (gc == null)
		{
			gc = Object.FindObjectOfType<GameControllerScript>();
		}
		if (player == null && gc != null && gc.playerTransform != null)
		{
			player = gc.playerTransform;
		}
	}

	private void Update()
	{
		if (gc != null && gc.mode == "endless" && player != null)
		{
			if (respawnTime > 0f)
			{
				if ((base.transform.position - player.position).magnitude > 60f)
				{
					respawnTime -= Time.deltaTime;
				}
			}
			else if (!up)
			{
				base.transform.position = new Vector3(base.transform.position.x, 4f, base.transform.position.z);
				up = true;
				if (audioDevice != null)
				{
					audioDevice.Play();
				}
			}
		}
		if (!CF2Input.GetMouseButtonDown(0) || Time.timeScale == 0f || !(player != null) || !(Camera.main != null) || !Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3((float)Screen.width * 0.5f, (float)Screen.height * 0.5f, 0f)), out var hitInfo) || !hitInfo.transform.CompareTag("Notebook") || !(Vector3.Distance(player.position, base.transform.position) < openingDistance))
		{
			return;
		}
		base.transform.position = new Vector3(base.transform.position.x, -20f, base.transform.position.z);
		up = false;
		respawnTime = 120f;
		if (gc != null)
		{
			if (gc.notebooks >= 1 && gc.notebooks < 2 && introController != null)
			{
				introController.StartCoroutine("Intro");
			}
			gc.CollectNotebook();
		}
		if (learningGame != null)
		{
			MathGameScript component = Object.Instantiate(learningGame).GetComponent<MathGameScript>();
			if (component != null)
			{
				component.gc = gc;
				component.baldiScript = bsc;
				component.playerPosition = player.position;
			}
		}
		if (textSource != null)
		{
			textSource.Play();
		}
		if (fadeOut != null)
		{
			fadeOut.StartCoroutine("FadeOut");
		}
	}
}
