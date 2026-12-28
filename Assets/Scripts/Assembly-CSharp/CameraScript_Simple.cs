using UnityEngine;

public class CameraScript_Simple : MonoBehaviour
{
	public GameObject player;

	private int lookBehind;

	private Vector3 offset;

	private void Start()
	{
		offset = transform.position - player.transform.position;
	}

	private void Update()
	{
		if (Singleton<InputManager>.Instance.GetActionKey(InputAction.LookBehind))
		{
			Debug.Log("[DEBUG] CameraScript_Simple: LookBehind aktif, 180 uygulanıyor");
			lookBehind = 180;
		}
		else
		{
			lookBehind = 0;
		}
	}

	private void LateUpdate()
	{
		transform.position = player.transform.position + offset;
		transform.rotation = player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f);
	}
}
