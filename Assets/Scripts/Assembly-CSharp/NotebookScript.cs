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

	private Vector3 initialPosition;

	private void Start()
	{
		up = true;
		initialPosition = transform.position;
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
				transform.position = new Vector3(initialPosition.x, 4f, initialPosition.z);
				up = true;
				audioDevice.Play();
			}
		}
		if (!Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) || Time.timeScale == 0f || !Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) || !((hitInfo.transform.tag == "Notebook") & (Vector3.Distance(player.position, transform.position) < openingDistance)))
		{
			return;
		}
		transform.position = new Vector3(transform.position.x, -20f, transform.position.z);
		up = false;
		respawnTime = 120f;
		gc.CollectNotebook();
		if (gc.LoopingNotebooks)
		{
			for (int i = 0; i < gc.NotebooksLoops.Length; i++)
			{
				if (gc.notebooks == gc.NotebooksLoops[i])
				{
					RespawnAllNotebooks();
					break;
				}
			}
		}
		if (gc.notebooks == gc.SpoopNotebooksAmount)
		{
			gc.ActivateSpoopMode();
		}
		if (gc.player.stamina <= 100f)
		{
			gc.player.stamina = 100f;
		}
		if (bsc.baldiWait == 0f)
		{
			bsc.baldiWait = 3f;
		}
		bsc.baldiWait /= 1.15f;
	}

	private void RespawnAllNotebooks()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Notebook");
		for (int i = 0; i < array.Length; i++)
		{
			NotebookScript component = array[i].GetComponent<NotebookScript>();
			if (component != null && !component.up)
			{
				component.transform.position = new Vector3(component.initialPosition.x, 4f, component.initialPosition.z);
				component.up = true;
				component.respawnTime = 0f;
				if (component.audioDevice != null)
				{
					component.audioDevice.Play();
				}
			}
		}
	}
}
