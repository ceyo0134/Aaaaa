using UnityEngine;
using UnityEngine.SceneManagement;

public class PickupScript : MonoBehaviour
{
	public GameControllerScript gc;

	public Transform player;

	public float pickupRange = 10f;

	private void Start()
	{
		if (SceneManager.GetActiveScene().name == "SismanModu")
		{
			pickupRange = 25f;
		}
	}

	private void Update()
	{
		if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0f)), out var hitInfo) && Vector3.Distance(player.position, base.transform.position) < pickupRange)
		{
			switch (hitInfo.transform.name)
			{
			case "Pickup_EnergyFlavoredZestyBar":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(1);
				break;
			case "Pickup_YellowDoorLock":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(2);
				break;
			case "Pickup_Key":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(3);
				break;
			case "Pickup_BSODA":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(4);
				break;
			case "Pickup_Quarter":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(5);
				break;
			case "Pickup_Tape":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(6);
				break;
			case "Pickup_AlarmClock":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(7);
				break;
			case "Pickup_WD-3D":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(8);
				break;
			case "Pickup_SafetyScissors":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(9);
				break;
			case "Pickup_BigBoots":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(10);
				break;
			case "Pickup_Teleporter":
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(11);
				break;
			}
		}
	}
}
