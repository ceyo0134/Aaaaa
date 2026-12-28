using UnityEngine;

public class PulsingScript : MonoBehaviour
{
	public Camera playerCamera;

	public GameControllerScript gc;

	public float defaultFOV = 60f;

	public float targetFOV = 120f;

	public float zoomSpeed = 5f;

	private bool initialized;

	private void Start()
	{
		if (playerCamera != null)
		{
			playerCamera.fieldOfView = defaultFOV;
		}
	}

	private void Update()
	{
		if (gc == null || playerCamera == null)
		{
			return;
		}
		if (gc.spoopMode)
		{
			if (playerCamera.fieldOfView != targetFOV)
			{
				playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, zoomSpeed * Time.deltaTime);
				if (Mathf.Abs(targetFOV - playerCamera.fieldOfView) < 0.05f)
				{
					playerCamera.fieldOfView = targetFOV;
				}
			}
		}
		else
		{
			playerCamera.fieldOfView = defaultFOV;
		}
	}
}
