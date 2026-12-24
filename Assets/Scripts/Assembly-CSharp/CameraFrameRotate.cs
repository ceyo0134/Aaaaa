using UnityEngine;

public class CameraFrameRotate : MonoBehaviour
{
	[Header("Camera")]
	public Camera targetCamera;

	[Header("Frame")]
	public int startFrame = 26;

	public int endFrame = 60;

	[Header("Animation FPS")]
	public float frameRate = 60f;

	[Header("Rotation")]
	public float rotationAmount = 180f;

	[Header("FOV")]
	public float startFOV = 100f;

	public float endFOV = 57f;

	private Quaternion startRotation;

	private float timer;

	private float startTime;

	private float endTime;

	private void Awake()
	{
		if (targetCamera == null)
		{
			targetCamera = GetComponent<Camera>();
		}
		startRotation = base.transform.localRotation;
		startTime = (float)startFrame / frameRate;
		endTime = (float)endFrame / frameRate;
		if (targetCamera != null)
		{
			targetCamera.fieldOfView = startFOV;
		}
		else
		{
			Debug.LogError("CameraFrameRotate: Target Camera atanmadı!");
		}
	}

	private void Update()
	{
		timer += Time.deltaTime;
		if (timer < startTime)
		{
			base.transform.localRotation = startRotation;
			if (targetCamera != null)
			{
				targetCamera.fieldOfView = startFOV;
			}
			return;
		}
		float value = Mathf.InverseLerp(startTime, endTime, timer);
		value = Mathf.Clamp01(value);
		float num = Mathf.SmoothStep(0f, 1f, value);
		base.transform.localRotation = startRotation * Quaternion.Euler(0f, rotationAmount * num, 0f);
		if (targetCamera != null)
		{
			float fieldOfView = Mathf.Lerp(startFOV, endFOV, num);
			targetCamera.fieldOfView = fieldOfView;
		}
		if (timer >= endTime)
		{
			base.transform.localRotation = startRotation * Quaternion.Euler(0f, rotationAmount, 0f);
			if (targetCamera != null)
			{
				targetCamera.fieldOfView = endFOV;
			}
		}
	}
}
