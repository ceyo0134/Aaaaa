using UnityEngine;

public class PickupScript : MonoBehaviour
{
	public GameControllerScript gc;

	public Transform player;

	private void Update()
	{
		if (Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) && Time.timeScale != 0f && Physics.Raycast(Camera.main.ScreenPointToRay(MobileInput.AimPoint), out var hitInfo))
		{
			if ((hitInfo.transform.name == "Pickup_EnergyFlavoredZestyBar") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(1);
			}
			else if ((hitInfo.transform.name == "Pickup_YellowDoorLock") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(2);
			}
			else if ((hitInfo.transform.name == "Pickup_Key") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(3);
			}
			else if ((hitInfo.transform.name == "Pickup_BSODA") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(4);
			}
			else if ((hitInfo.transform.name == "Pickup_Quarter") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(5);
			}
			else if ((hitInfo.transform.name == "Pickup_Tape") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(6);
			}
			else if ((hitInfo.transform.name == "Pickup_AlarmClock") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(7);
			}
			else if ((hitInfo.transform.name == "Pickup_WD-3D") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(8);
			}
			else if ((hitInfo.transform.name == "Pickup_SafetyScissors") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(9);
			}
			else if ((hitInfo.transform.name == "Pickup_BigBoots") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(10);
			}
			else if ((hitInfo.transform.name == "Pickup_Teleporter") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(11);
			}
			else if ((hitInfo.transform.name == "Pickup_ShieldPotion") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(12);
			}
			else if ((hitInfo.transform.name == "Pickup_InvincibilityTag") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(13);
			}
			else if ((hitInfo.transform.name == "Pickup_NerfGun") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(14);
			}
			else if ((hitInfo.transform.name == "Pickup_MagentaKey") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(15);
			}
			else if ((hitInfo.transform.name == "Pickup_EmptyZB") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(16);
			}
			else if ((hitInfo.transform.name == "Pickup_EmptyBSODA") & (Vector3.Distance(player.position, transform.position) < 15f))
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gc.CollectItem(17);
			}
		}
	}
}
