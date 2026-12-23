using UnityEngine;

public class DistanceBasedCameraShake : MonoBehaviour
{
	[Header("Target Settings")]
	[Tooltip("The GameObject that triggers the camera shake")]
	public Transform targetObject;

	[Header("Distance Settings")]
	[Tooltip("Maximum distance at which shaking starts (in units)")]
	public float maxShakeDistance = 10f;

	[Tooltip("Distance at which shaking is at its maximum (in units)")]
	public float minShakeDistance = 2f;

	[Header("Shake Settings")]
	[Tooltip("Maximum shake intensity at closest distance")]
	public float maxShakeIntensity = 0.5f;

	[Tooltip("How fast the camera shakes")]
	public float shakeSpeed = 25f;

	[Tooltip("Should shake affect X and Y axes?")]
	public bool shakeX = true;

	public bool shakeY = true;

	[Tooltip("Should shake affect Z axis (rotation)?")]
	public bool shakeZ;

	[Header("Optional Settings")]
	[Tooltip("Smooth the shake intensity changes")]
	public float intensitySmoothing = 5f;

	private Vector3 originalPosition;

	private Quaternion originalRotation;

	private float currentIntensity;

	private float timeCounter;

	private void Start()
	{
		originalPosition = base.transform.localPosition;
		originalRotation = base.transform.localRotation;
		if (targetObject == null)
		{
			Debug.LogWarning("DistanceBasedCameraShake: No target object assigned! Disabling script.");
			base.enabled = false;
		}
	}

	private void LateUpdate()
	{
		if (targetObject == null)
		{
			return;
		}
		if (!targetObject.gameObject.activeInHierarchy)
		{
			ResetShake();
			return;
		}
		float num = Vector3.Distance(base.transform.position, targetObject.position);
		float b = 0f;
		if (num <= maxShakeDistance)
		{
			if (num <= minShakeDistance)
			{
				b = maxShakeIntensity;
			}
			else
			{
				float t = 1f - (num - minShakeDistance) / (maxShakeDistance - minShakeDistance);
				b = Mathf.Lerp(0f, maxShakeIntensity, t);
			}
		}
		currentIntensity = Mathf.Lerp(currentIntensity, b, Time.deltaTime * intensitySmoothing);
		if (currentIntensity > 0.001f)
		{
			ApplyShake();
		}
		else
		{
			ResetShake();
		}
	}

	private void ApplyShake()
	{
		timeCounter += Time.deltaTime * shakeSpeed;
		float num = (Mathf.PerlinNoise(timeCounter, 0f) - 0.5f) * 2f;
		float num2 = (Mathf.PerlinNoise(0f, timeCounter) - 0.5f) * 2f;
		float num3 = (Mathf.PerlinNoise(timeCounter, timeCounter) - 0.5f) * 2f;
		Vector3 zero = Vector3.zero;
		if (shakeX)
		{
			zero.x = num * currentIntensity;
		}
		if (shakeY)
		{
			zero.y = num2 * currentIntensity;
		}
		base.transform.localPosition = originalPosition + zero;
		if (shakeZ)
		{
			float z = num3 * currentIntensity * 10f;
			base.transform.localRotation = originalRotation * Quaternion.Euler(0f, 0f, z);
		}
	}

	private void ResetShake()
	{
		currentIntensity = 0f;
		base.transform.localPosition = originalPosition;
		base.transform.localRotation = originalRotation;
	}
}
