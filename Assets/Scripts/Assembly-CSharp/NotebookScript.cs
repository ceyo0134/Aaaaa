using UnityEngine;
using UnityEngine.SceneManagement;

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
				if ((base.transform.position - player.position).magnitude > 60f)
				{
					respawnTime -= Time.deltaTime;
				}
			}
			else if (!up)
			{
				base.transform.position = new Vector3(base.transform.position.x, 4f, base.transform.position.z);
				up = true;
				audioDevice.Play();
			}
		}
		RaycastHit hitInfo;
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact) && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hitInfo) && hitInfo.transform.tag == "Notebook" && Vector3.Distance(player.position, base.transform.position) < openingDistance)
		{
			base.transform.position = new Vector3(base.transform.position.x, -20f, base.transform.position.z);
			up = false;
			respawnTime = 120f;
			string text = SceneManager.GetActiveScene().name;
			string message = "NEE DIYO OLMM";
			switch (text)
			{
			case "School":
				message = "NEE DIYO OLMM";
				break;
			case "pembemod":
				message = "BEN BIR ARIYIMM";
				break;
			case "2libela":
				message = "NEEDIYBENBIRARIYIMM";
				break;
			case "gor":
				message = "Bunlari GORR!";
				break;
			}
			Object.FindObjectOfType<NotebookPopup>().ShowMessage(message);
			gc.CollectNotebook();
			gc.GetAngry(1f);
		}
	}
}
