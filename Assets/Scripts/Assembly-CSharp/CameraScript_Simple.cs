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

	private void LateUpdate()
	{
		transform.position = player.transform.position + offset;
		transform.rotation = player.transform.rotation * Quaternion.Euler(0f, lookBehind, 0f);
	}
}
