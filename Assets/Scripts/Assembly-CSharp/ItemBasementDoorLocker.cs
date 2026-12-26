using UnityEngine;

public class ItemBasementDoorLocker : MonoBehaviour
{
	public DoorScript door;

	[SerializeField]
	private float doorlockTime;

	public GameObject lockObject;

	private void Start()
	{
		door.LockDoor(doorlockTime);
	}

	private void Update()
	{
		if (!door.bDoorLocked)
		{
			lockObject.SetActive(value: false);
		}
	}
}
