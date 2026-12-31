using UnityEngine;

public class NotebookScript : MonoBehaviour
{
	public float openingDistance = 10f;

	public GameControllerScript gc;

	public BaldiScript bsc;

	public float respawnTime;

	public bool up;

	public Transform player;

	public AudioSource audioDevice;

	private void Start()
	{
		up = true;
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
				if (audioDevice != null)
				{
					audioDevice.Play();
				}
			}
		}
		RaycastHit hitInfo;
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact) && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f)), out hitInfo) && hitInfo.transform == transform && Vector3.Distance(player.position, transform.position) < openingDistance)
		{
			transform.position = new Vector3(transform.position.x, -20f, transform.position.z);
			up = false;
			respawnTime = 120f;
			gc.CollectNotebook();
			if (audioDevice != null)
			{
				audioDevice.Play();
			}
		}
	}
}
