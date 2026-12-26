using UnityEngine;

public class Billboard : MonoBehaviour
{
	[Header("Billboard Settings")]
	public bool doNotOptimize;

	[SerializeField]
	private bool shaking;

	[SerializeField]
	private bool billboardX;

	[SerializeField]
	private bool applyRandomZRotation;

	private const float UpdateFrequency = 400f;

	private float updateTimer;

	private float updateInterval;

	private float randomZRotation;

	private void Start()
	{
		doNotOptimize = true;
		GetComponent<SpriteRenderer>().flipX = false;
		if (applyRandomZRotation)
		{
			randomZRotation = (new float[4] { 0f, -90f, 180f, 90f })[Random.Range(0, 4)];
		}
	}

	private void OnWillRenderObject()
	{
		Camera current = Camera.current;
		if (current == null)
		{
			return;
		}
		if (!doNotOptimize)
		{
			updateTimer += Time.deltaTime;
			if (updateTimer < updateInterval)
			{
				return;
			}
			updateInterval = Vector3.Distance(transform.position, current.transform.position) / 400f;
			updateTimer = 0f;
		}
		Vector3 eulerAngles = current.transform.eulerAngles;
		float num = (billboardX ? eulerAngles.x : 0f);
		float num2 = eulerAngles.y;
		float num3 = (applyRandomZRotation ? randomZRotation : 0f);
		if (shaking && Time.timeScale != 0f)
		{
			num += Random.Range(-32f, 32f);
			num2 += Random.Range(-32f, 32f);
			num3 += Random.Range(-32f, 32f);
		}
		transform.rotation = Quaternion.Euler(num, num2, num3);
	}
}
