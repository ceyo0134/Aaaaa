using UnityEngine;

public class ClickableTest : MonoBehaviour
{
	private Transform player;

	public AudioSource test;

	public AudioClip testHit;

	private void Start()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
		if (gameObject != null)
		{
			player = gameObject.transform;
		}
	}

	private void Update()
	{
		if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) && Physics.Raycast(Camera.main.ScreenPointToRay(MobileInput.AimPoint), out var hitInfo) && ((hitInfo.transform.tag == "Notebook") & (Vector3.Distance(player.position, transform.position) < 10f)))
		{
			test.PlayOneShot(testHit);
			gameObject.SetActive(value: false);
		}
	}
}
