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

	public TextFadeOut fadeOut;

	public IntroController introController;

	private void Start()
	{
		up = true;
		AntigravityMod.OnNotebookStart(this);
	}

	private void Update()
	{
		if (gc.mode == "endless")
		{
			if (respawnTime > 0f)
			{
				if ((transform.position - player.position).magnitude > 60f)
				{
					respawnTime -= Time.deltaTime;
				}
			}
			else if (!up)
			{
				transform.position = new Vector3(transform.position.x, 4f, transform.position.z);
				up = true;
				audioDevice.Play();
			}
		}
		if (ControlFreak2.CF2Input.GetMouseButtonDown(0) && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) && ((hitInfo.transform.tag == "Notebook") & (Vector3.Distance(player.position, transform.position) < openingDistance)))
		{
			transform.position = new Vector3(transform.position.x, -20f, transform.position.z);
			up = false;
			respawnTime = 120f;
			if (gc.notebooks >= 1 && gc.notebooks < 2)
			{
				introController.StartCoroutine(introController.Intro());
			}
			gc.CollectNotebook();
			GameObject gameObject = Object.Instantiate(learningGame);
			gameObject.GetComponent<MathGameScript>().gc = gc;
			gameObject.GetComponent<MathGameScript>().baldiScript = bsc;
			gameObject.GetComponent<MathGameScript>().playerPosition = player.position;
			textSource.Play();
			fadeOut.StartCoroutine(fadeOut.FadeOut());
		}
	}
}
