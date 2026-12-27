using UnityEngine;

public class NotebookFOV : MonoBehaviour
{
	[Header("FOV Ayarı")]
	public float targetFOV = 120f;

	private Camera cam;

	private void Start()
	{
		cam = GetComponent<Camera>();
		if (cam != null)
		{
			cam.fieldOfView = targetFOV;
		}
	}

	private void LateUpdate()
	{
		if (cam != null)
		{
			cam.fieldOfView = targetFOV;
		}
	}
}
