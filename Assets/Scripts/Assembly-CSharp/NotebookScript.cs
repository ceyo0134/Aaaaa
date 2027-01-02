using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class NotebookScript : MonoBehaviour
{
	public PlayerScript plr;

	public Camera playerCam;

	public float openingDistance;

	public GameControllerScript gc;

	public BaldiScript bsc;

	public float respawnTime;

	public bool up;

	public Transform player;

	public GameObject learningGame;

	public GameObject mainUser;

	public AudioSource audioDevice;

	public AudioSource sevenSound;

	public GameObject sevenSoundObject;

	public GameObject sevenTextObject;

	public GameObject sevenSoundObject2;

	public GameObject sevenTextObject2;

	public GameObject sevenSoundObject3;

	public GameObject sevenTextObject3;

	public CanvasGroup textCanvasGroup;

	public CanvasGroup textCanvasGroup2;

	public CanvasGroup textCanvasGroup3;

	public AudioClip collectSound;

	public Image TextSprite;

	public Sprite Scary;

	public AudioClip everyone;

	private void Start()
	{
		up = true;
		plr = GameObject.Find("Player").GetComponent<PlayerScript>();
		playerCam = plr.GetComponentInChildren<Camera>();
		sevenSoundObject = GameObject.Find("Johnaldi");
		if (sevenSoundObject == null)
		{
			sevenSoundObject = GameObject.Find("Johnaldi");
		}
		if (sevenTextObject == null)
		{
			sevenTextObject = GameObject.Find("Johntext");
		}
		if (gc.mode == "triple")
		{
			if (sevenTextObject2 == null)
			{
				sevenTextObject2 = GameObject.Find("Hypertext");
			}
			if (sevenTextObject3 == null)
			{
				sevenTextObject3 = GameObject.Find("Pneumenotext");
			}
		}
		textCanvasGroup = sevenTextObject.GetComponent<CanvasGroup>();
		if (gc.mode == "triple")
		{
			textCanvasGroup2 = sevenTextObject2.GetComponent<CanvasGroup>();
			textCanvasGroup3 = sevenTextObject3.GetComponent<CanvasGroup>();
		}
		textCanvasGroup.alpha = 0f;
		if (gc.mode == "triple")
		{
			textCanvasGroup2.alpha = 0f;
			textCanvasGroup3.alpha = 0f;
		}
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
		RaycastHit hitInfo;
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.Interact) && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out hitInfo) && ((hitInfo.transform.tag == "Notebook") & (Vector3.Distance(player.position, transform.position) < 10f)))
		{
			transform.position = new Vector3(transform.position.x, -20f, transform.position.z);
			up = false;
			respawnTime = 120f;
			gc.CollectNotebook();
			sevenSoundObject.SetActive(true);
			AudioSource component = sevenSoundObject.GetComponent<AudioSource>();
			textCanvasGroup.alpha = 1f;
			if (gc.mode == "triple")
			{
				textCanvasGroup2.alpha = 1f;
				textCanvasGroup3.alpha = 1f;
				component.clip = everyone;
			}
			StartCoroutine(FadeTextOut());
			component.Play();
			if (GetComponent<MeshRenderer>() != null)
			{
				GetComponent<MeshRenderer>().enabled = false;
			}
			if (GetComponent<Collider>() != null)
			{
				GetComponent<Collider>().enabled = false;
			}
			if (gc.mode == "cubed")
			{
				component.pitch = 1.3f;
			}
			if (gc.mode == "round2")
			{
				component.pitch = 0.8f;
			}
			if (gc.notebooks <= 2)
			{
				plr.stamina += 150f;
			}
			if (gc.notebooks == 2)
			{
				bsc.GetAngry(5f);
				gc.ActivateSpoopMode();
			}
			if (gc.notebooks >= 3)
			{
				bsc.GetAngry(1.3f);
				plr.stamina += 50f;
			}
		}
	}

	private IEnumerator FadeTextOut()
	{
		float duration = 0.8f;
		float currentTime = 0f;
		textCanvasGroup.alpha = 1f;
		if (gc.mode == "triple")
		{
			textCanvasGroup2.alpha = 1f;
			textCanvasGroup3.alpha = 1f;
		}
		while (currentTime < duration)
		{
			currentTime += Time.deltaTime;
			textCanvasGroup.alpha = Mathf.Lerp(1f, 0f, currentTime / duration);
			if (gc.mode == "triple")
			{
				textCanvasGroup2.alpha = Mathf.Lerp(1f, 0f, currentTime / duration);
				textCanvasGroup3.alpha = Mathf.Lerp(1f, 0f, currentTime / duration);
			}
			yield return null;
		}
		textCanvasGroup.alpha = 0f;
		if (gc.mode == "triple")
		{
			textCanvasGroup2.alpha = 0f;
			textCanvasGroup3.alpha = 0f;
		}
		Object.Destroy(gameObject);
	}
}
