using UnityEngine;

public class DoorScript : MonoBehaviour
{
	public float openingDistance;

	public Transform player;

	public BaldiScript baldi;

	public MeshCollider barrier;

	public MeshCollider trigger;

	public MeshCollider invisibleBarrier;

	public MeshRenderer inside;

	public MeshRenderer outside;

	public AudioClip doorOpen;

	public AudioClip doorClose;

	public Material closed;

	public Material open;

	public Material closedOutside;

	public Material openOutside;

	private bool bDoorOpen;

	public bool bDoorLocked;

	public int silentOpens;

	private float openTime;

	public float lockTime;

	private AudioSource myAudio;

	public AudioClip LockSound;

	public AudioClip Rattling;

	public AudioClip Unlocked;

	public bool DoorLocked => bDoorLocked;

	private void Start()
	{
		myAudio = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (lockTime > 0f)
		{
			lockTime -= 1f * Time.deltaTime;
		}
		else if (bDoorLocked)
		{
			UnlockDoor();
		}
		if (openTime > 0f)
		{
			openTime -= 1f * Time.deltaTime;
		}
		if ((openTime <= 0f) & bDoorOpen)
		{
			barrier.enabled = true;
			invisibleBarrier.enabled = true;
			bDoorOpen = false;
			inside.material = closed;
			outside.material = closedOutside;
			if (silentOpens <= 0)
			{
				myAudio.PlayOneShot(doorClose, 1f);
			}
		}
		if (!Singleton<InputManager>.Instance.GetActionKeyDown(InputAction.Interact) || Time.timeScale == 0f)
		{
			return;
		}
		Ray ray = Camera.main.ScreenPointToRay(MobileInput.AimPoint);
		if (Physics.Raycast(ray, out var hitInfo) && ((hitInfo.collider == trigger) & (Vector3.Distance(player.position, transform.position) < openingDistance) & !bDoorLocked))
		{
			if (baldi.isActiveAndEnabled & (silentOpens <= 0))
			{
				baldi.Hear(transform.position, 1f);
			}
			OpenDoor();
			if (silentOpens > 0)
			{
				silentOpens--;
			}
		}
		else if (Physics.Raycast(ray, out hitInfo) && ((hitInfo.collider == trigger) & (Vector3.Distance(player.position, transform.position) < openingDistance) & bDoorLocked))
		{
			myAudio.PlayOneShot(Rattling, 1f);
		}
	}

	public void OpenDoor()
	{
		if (silentOpens <= 0 && !bDoorOpen)
		{
			myAudio.PlayOneShot(doorOpen, 1f);
		}
		barrier.enabled = false;
		invisibleBarrier.enabled = false;
		bDoorOpen = true;
		inside.material = open;
		outside.material = openOutside;
		openTime = 3f;
	}

	private void OnTriggerStay(Collider other)
	{
		if (!bDoorLocked & other.CompareTag("NPC"))
		{
			OpenDoor();
		}
	}

	public void LockDoor(float time)
	{
		bDoorLocked = true;
		myAudio.PlayOneShot(LockSound, 1f);
		lockTime = time;
	}

	public void UnlockDoor()
	{
		bDoorLocked = false;
		myAudio.PlayOneShot(Unlocked, 1f);
	}

	public void SilenceDoor()
	{
		silentOpens = 4;
	}
}
