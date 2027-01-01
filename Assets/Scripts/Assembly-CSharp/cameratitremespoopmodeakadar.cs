using UnityEngine;

[DefaultExecutionOrder(1000)]
public class cameratitremespoopmodeakadar : MonoBehaviour
{
	[Tooltip("Camera to shake. If empty, this object is used, then Camera.main.")]
	public Transform cameraTransform;

	[Min(0f)]
	public float positionShake = 0.025f;

	[Min(0f)]
	public float rotationShake = 0.3f;

	[Min(0.1f)]
	public float shakeSpeed = 1.5f;

	private GameControllerScript gameController;

	private float noiseSeedX;

	private float noiseSeedY;

	private float noiseSeedZ;

	private void Awake()
	{
		gameController = Object.FindObjectOfType<GameControllerScript>();
		if (cameraTransform == null)
		{
			cameraTransform = ((GetComponent<Camera>() != null) ? transform : null);
			if (cameraTransform == null && Camera.main != null)
			{
				cameraTransform = Camera.main.transform;
			}
			if (cameraTransform == null)
			{
				cameraTransform = transform;
			}
		}
		noiseSeedX = Random.value * 100f;
		noiseSeedY = Random.value * 100f;
		noiseSeedZ = Random.value * 100f;
	}

	private void LateUpdate()
	{
		if (gameController == null)
		{
			gameController = Object.FindObjectOfType<GameControllerScript>();
		}
		if (!(cameraTransform == null) && !(gameController == null) && !gameController.spoopMode)
		{
			float num = Time.unscaledTime * shakeSpeed;
			Vector3 vector = new Vector3((Mathf.PerlinNoise(noiseSeedX, num) - 0.5f) * 2f, (Mathf.PerlinNoise(noiseSeedY, num) - 0.5f) * 2f, (Mathf.PerlinNoise(noiseSeedZ, num) - 0.5f) * 2f) * positionShake;
			Vector3 euler = new Vector3((Mathf.PerlinNoise(noiseSeedY, num + 13f) - 0.5f) * 2f, (Mathf.PerlinNoise(noiseSeedZ, num + 13f) - 0.5f) * 2f, (Mathf.PerlinNoise(noiseSeedX, num + 13f) - 0.5f) * 2f) * rotationShake;
			cameraTransform.position += vector;
			cameraTransform.rotation *= Quaternion.Euler(euler);
		}
	}
}
