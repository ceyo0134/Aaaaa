using UnityEngine;

public class DancinToAudio : MonoBehaviour
{
	public GameObject[] targetObjects = new GameObject[2];

	public float minDance = 1f;

	public float minDance_Y = 1f;

	public float minDance_Z = 1f;

	public float maxDance = 1.5f;

	public float maxDanceY = 1.5f;

	public float maxDanceZ = 1.5f;

	public float zoomSpeed = 10f;

	public bool randomizeMaxDance;

	public bool noRandomizeMinAndMax = true;

	public bool x = true;

	public bool y = true;

	public bool z = true;

	public bool usingAllTransform = true;

	public bool useDifferentTransformes;

	private Vector3 normalScale;

	private bool is3D;

	private float scaleOfDancin;

	private float scaleOfDancinY;

	private float scaleOfDancinZ;

	private AudioSource[] audioSources;

	private float[] spectrumData;

	private float audioSync;

	public GameControllerScript gc;

	private void Start()
	{
		WhenStarts();
	}

	public void WhenStarts()
	{
		if (!noRandomizeMinAndMax)
		{
			float num = (minDance += Random.Range(0.01f, 0.1f));
			if (randomizeMaxDance)
			{
				float num2 = maxDance + Random.Range(num + 0.05f, 2.5f);
				maxDance = num2;
			}
		}
		if (!useDifferentTransformes)
		{
			minDance_Y = minDance;
			minDance_Z = minDance;
			maxDanceY = maxDance;
			maxDanceZ = maxDance;
		}
		if (GetComponent<SpriteRenderer>() != null || GetComponent<MeshRenderer>() != null)
		{
			is3D = true;
		}
		normalScale = transform.localScale;
		audioSources = new AudioSource[targetObjects.Length];
		spectrumData = new float[256];
		for (int i = 0; i < targetObjects.Length; i++)
		{
			audioSources[i] = targetObjects[i].GetComponent<AudioSource>();
		}
	}

	private void Update()
	{
		if (is3D || targetObjects == null)
		{
			return;
		}
		for (int i = 0; i < targetObjects.Length; i++)
		{
			if (targetObjects[i].activeSelf && audioSources[i].isPlaying)
			{
				audioSync = GetAudioLevel(audioSources[i]);
				scaleOfDancin = Mathf.Lerp(scaleOfDancin, GetNewFOV(minDance, maxDance, audioSync), zoomSpeed * Time.deltaTime);
				scaleOfDancinY = Mathf.Lerp(scaleOfDancinY, GetNewFOV(minDance_Y, maxDanceY, audioSync), zoomSpeed * Time.deltaTime);
				scaleOfDancinZ = Mathf.Lerp(scaleOfDancinZ, GetNewFOV(minDance_Z, maxDanceZ, audioSync), zoomSpeed * Time.deltaTime);
				if (usingAllTransform)
				{
					transform.localScale = new Vector3(scaleOfDancin, scaleOfDancinY, scaleOfDancinZ);
				}
				if (!usingAllTransform)
				{
					if (x)
					{
						transform.localScale = new Vector3(scaleOfDancin, transform.localScale.y, transform.localScale.z);
					}
					if (y)
					{
						transform.localScale = new Vector3(transform.localScale.x, scaleOfDancinY, transform.localScale.z);
					}
					if (z)
					{
						transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, scaleOfDancinZ);
					}
				}
			}
			else
			{
				transform.localScale = normalScale;
			}
		}
	}

	private void OnWillRenderObject()
	{
		if (!is3D)
		{
			return;
		}
		for (int i = 0; i < targetObjects.Length; i++)
		{
			if (targetObjects[i].activeSelf && audioSources[i].isPlaying)
			{
				audioSync = GetAudioLevel(audioSources[i]);
				scaleOfDancin = GetNewScale(scaleOfDancin, minDance, maxDance);
				scaleOfDancinY = GetNewScale(scaleOfDancinY, minDance_Y, maxDanceY);
				scaleOfDancinZ = GetNewScale(scaleOfDancinZ, minDance_Z, maxDanceZ);
				if (usingAllTransform)
				{
					transform.localScale = new Vector3(scaleOfDancin, scaleOfDancinY, scaleOfDancinZ);
				}
				if (!usingAllTransform)
				{
					if (x)
					{
						transform.localScale = new Vector3(scaleOfDancin, transform.localScale.y, transform.localScale.z);
					}
					if (y)
					{
						transform.localScale = new Vector3(transform.localScale.x, scaleOfDancinY, transform.localScale.z);
					}
					if (z)
					{
						transform.localScale = new Vector3(transform.localScale.x, transform.localScale.y, scaleOfDancinZ);
					}
				}
			}
			else
			{
				transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
	}

	private float GetNewScale(float scale, float min, float max)
	{
		return Mathf.Lerp(scale, GetNewFOV(min, max, audioSync), zoomSpeed * Time.deltaTime);
	}

	private float GetNewFOV(float min, float max, float audio)
	{
		return Mathf.Lerp(min, max, audio);
	}

	private float GetAudioLevel(AudioSource audioSource)
	{
		audioSource.GetSpectrumData(spectrumData, 0, FFTWindow.Rectangular);
		float num = 0f;
		for (int i = 0; i < spectrumData.Length; i++)
		{
			num += spectrumData[i];
		}
		return Mathf.Clamp01(Mathf.Sqrt(num / (float)spectrumData.Length) * 10f);
	}
}
