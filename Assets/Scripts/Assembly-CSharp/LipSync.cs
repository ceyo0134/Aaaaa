using UnityEngine;
using UnityEngine.UI;

public class LipSync : MonoBehaviour
{
	[Header("Settings")]
	public bool useSprites;

	public bool altSprites;

	public float volumeThreshold = 0.1f;

	public string animName;

	[Header("Sprites")]
	public Sprite[] syncedSprites;

	public Sprite[] syncedAltSprites;

	[Header("References")]
	public AudioSource audioDevice;

	private SpriteRenderer spriteRenderer;

	private Image image;

	private Animator animator;

	private int currentFrame;

	private float timer;

	private void Start()
	{
		if (useSprites)
		{
			spriteRenderer = GetComponent<SpriteRenderer>();
			image = GetComponent<Image>();
		}
		else
		{
			animator = GetComponent<Animator>();
		}
	}

	private void Update()
	{
		if (audioDevice == null || !audioDevice.isPlaying)
		{
			return;
		}
		float volumeLevel = GetVolumeLevel();
		if (useSprites)
		{
			if (volumeLevel <= 0f)
			{
				currentFrame = 0;
			}
			else
			{
				timer += Time.deltaTime;
				if (timer >= 0.1f)
				{
					Sprite[] array = (altSprites ? syncedAltSprites : syncedSprites);
					if (array != null && array.Length != 0)
					{
						currentFrame = (currentFrame + 1) % array.Length;
					}
					timer = 0f;
				}
			}
			Sprite sprite = ((!altSprites) ? ((syncedSprites.Length != 0) ? syncedSprites[Mathf.Clamp(currentFrame, 0, syncedSprites.Length - 1)] : null) : ((syncedAltSprites.Length != 0) ? syncedAltSprites[Mathf.Clamp(currentFrame, 0, syncedAltSprites.Length - 1)] : null));
			if (spriteRenderer != null)
			{
				spriteRenderer.sprite = sprite;
			}
			if (image != null)
			{
				image.sprite = sprite;
			}
		}
		else if (animator != null && !string.IsNullOrEmpty(animName))
		{
			float normalizedTime = Mathf.Clamp01(volumeLevel / volumeThreshold);
			animator.Play(animName, -1, normalizedTime);
			animator.speed = 0f;
		}
	}

	private float GetVolumeLevel()
	{
		float[] array = new float[256];
		audioDevice.GetOutputData(array, 0);
		float num = 0f;
		for (int i = 0; i < array.Length; i++)
		{
			num += Mathf.Abs(array[i]);
		}
		float num2 = num / (float)array.Length;
		if (num2 < volumeThreshold)
		{
			return 0f;
		}
		return Mathf.Clamp01(num2 / (volumeThreshold * 2f));
	}
}
