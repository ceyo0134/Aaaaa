using UnityEngine;

public class EndlessNotebookScript : MonoBehaviour
{
	public float openingDistance;

	public GameControllerScript gc;

	public Transform player;

	public GameObject learningGame;

	private void Start()
	{
		gc = GameObject.Find("Game Controller").GetComponent<GameControllerScript>();
		player = GameObject.Find("Player").GetComponent<Transform>();
	}

	private void Update()
	{
		if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) && Physics.Raycast(Camera.main.ScreenPointToRay(MobileInput.AimPoint), out var hitInfo) && ((hitInfo.transform.tag == "Notebook") & (Vector3.Distance(player.position, transform.position) < openingDistance)))
		{
			gameObject.SetActive(value: false);
			gc.CollectNotebook();
			learningGame.SetActive(value: true);
		}
	}
}
