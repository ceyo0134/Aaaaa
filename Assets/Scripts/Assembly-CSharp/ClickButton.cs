using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public Camera playerCamera;

	public PlayerScript player;

	public float interactDistance = 15f;

	private Vector3 originalScale;

	private Coroutine animCoroutine;

	private void Start()
	{
		originalScale = transform.localScale;
		if (playerCamera == null)
		{
			playerCamera = Camera.main;
		}
		if (player == null)
		{
			player = Object.FindObjectOfType<PlayerScript>();
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (player != null && player.jumpRope)
		{
			player.SetMobileJump(held: true);
		}
		else
		{
			Interact();
		}
		if (animCoroutine != null)
		{
			StopCoroutine(animCoroutine);
		}
		animCoroutine = StartCoroutine(PlayScaleAnimation(0.85f));
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (player != null)
		{
			player.SetMobileJump(held: false);
		}
		if (animCoroutine != null)
		{
			StopCoroutine(animCoroutine);
		}
		animCoroutine = StartCoroutine(PlayScaleAnimation(1f));
	}

	private void Interact()
	{
		if (playerCamera == null)
		{
			playerCamera = Camera.main;
		}
		if (playerCamera == null || !Physics.Raycast(playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), out var hitInfo, interactDistance))
		{
			return;
		}
		GameObject gameObject = hitInfo.transform.gameObject;
		DoorScript componentInParent = gameObject.GetComponentInParent<DoorScript>();
		if (componentInParent != null && !componentInParent.DoorLocked)
		{
			componentInParent.OpenDoor();
			return;
		}
		NotebookScript notebookScript = gameObject.GetComponentInParent<NotebookScript>();
		if (notebookScript == null && gameObject.CompareTag("Notebook"))
		{
			notebookScript = gameObject.GetComponent<NotebookScript>();
		}
		if (notebookScript != null)
		{
			if (Vector3.Distance(notebookScript.player.position, notebookScript.transform.position) < notebookScript.openingDistance)
			{
				notebookScript.transform.position = new Vector3(notebookScript.transform.position.x, -20f, notebookScript.transform.position.z);
				notebookScript.up = false;
				notebookScript.respawnTime = 120f;
				notebookScript.gc.CollectNotebook();
			}
			return;
		}
		PickupScript componentInParent2 = gameObject.GetComponentInParent<PickupScript>();
		if (componentInParent2 != null && Vector3.Distance(componentInParent2.player.position, gameObject.transform.position) < 10f)
		{
			switch (gameObject.name)
			{
			case "Pickup_EnergyFlavoredZestyBar":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(1);
				break;
			case "Pickup_YellowDoorLock":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(2);
				break;
			case "Pickup_Key":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(3);
				break;
			case "Pickup_BSODA":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(4);
				break;
			case "Pickup_Quarter":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(5);
				break;
			case "Pickup_Tape":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(6);
				break;
			case "Pickup_AlarmClock":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(7);
				break;
			case "Pickup_WD-3D":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(8);
				break;
			case "Pickup_SafetyScissors":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(9);
				break;
			case "Pickup_BigBoots":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(10);
				break;
			case "Pickup_Teleporter":
				gameObject.SetActive(value: false);
				componentInParent2.gc.CollectItem(11);
				break;
			}
		}
	}

	private IEnumerator PlayScaleAnimation(float targetScaleFactor)
	{
		float duration = 0.05f;
		float elapsed = 0f;
		Vector3 initialScale = transform.localScale;
		Vector3 targetScale = originalScale * targetScaleFactor;
		while (elapsed < duration)
		{
			elapsed += Time.unscaledDeltaTime;
			transform.localScale = Vector3.Lerp(initialScale, targetScale, elapsed / duration);
			yield return null;
		}
		transform.localScale = targetScale;
	}
}
