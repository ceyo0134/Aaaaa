using System.Collections;
using UnityEngine;

public class BaldiAnimationScript : MonoBehaviour
{
	[Header("Sprite / Frame Ayarları")]
	public SpriteRenderer spriteRenderer;

	public Sprite[] waveFrames;

	[Header("Önceki Animator Bekleme")]
	public Animator oncekiAnimator;

	public string beklenecekStateAdi = "";

	public float ekstraBeklemeSuresi;

	public bool animatorBitinceDevamEt = true;

	[Header("Scale Sabitleme")]
	public bool sahnedekiScaleiKoru = true;

	public bool pikselBoyutunuEşitle = true;

	[Header("Animasyon Zamanlaması")]
	public float frameRate = 0.1f;

	public bool loopAnimation = true;

	private Coroutine animationCoroutine;

	private Vector3 sabitScale;

	private float referansDunyaGenisligi;

	private bool referansAlindi;

	private void Awake()
	{
		if (spriteRenderer == null)
		{
			spriteRenderer = GetComponent<SpriteRenderer>();
		}
		sabitScale = base.transform.localScale;
		ReferansBoyutuKaydet();
	}

	private void OnEnable()
	{
		StartWaveAnimation();
	}

	private void ReferansBoyutuKaydet()
	{
		if (!referansAlindi && !(spriteRenderer == null))
		{
			Sprite sprite = spriteRenderer.sprite;
			if (sprite == null && waveFrames != null && waveFrames.Length != 0)
			{
				sprite = waveFrames[0];
			}
			if (sprite != null && sprite.pixelsPerUnit > 0f)
			{
				float b = sprite.rect.width / sprite.pixelsPerUnit * Mathf.Abs(sabitScale.x);
				referansDunyaGenisligi = Mathf.Max(0.0001f, b);
				referansAlindi = true;
			}
		}
	}

	public void StartWaveAnimation()
	{
		if (animationCoroutine != null)
		{
			StopCoroutine(animationCoroutine);
		}
		if (waveFrames != null && waveFrames.Length != 0)
		{
			animationCoroutine = StartCoroutine(AnimateAndWaveSequence());
		}
	}

	private IEnumerator AnimateAndWaveSequence()
	{
		if (animatorBitinceDevamEt && oncekiAnimator != null)
		{
			yield return StartCoroutine(AnimatorBitmesiniBekle());
		}
		if (ekstraBeklemeSuresi > 0f)
		{
			yield return new WaitForSeconds(ekstraBeklemeSuresi);
		}
		int currentFrameIndex = 0;
		while (true)
		{
			Sprite sprite = waveFrames[currentFrameIndex];
			if (sprite != null && spriteRenderer != null)
			{
				spriteRenderer.sprite = sprite;
				ScaleUygula(sprite);
			}
			currentFrameIndex++;
			if (currentFrameIndex >= waveFrames.Length)
			{
				if (!loopAnimation)
				{
					break;
				}
				currentFrameIndex = 0;
			}
			yield return new WaitForSeconds(frameRate);
		}
	}

	private IEnumerator AnimatorBitmesiniBekle()
	{
		yield return null;
		while (oncekiAnimator != null && oncekiAnimator.enabled)
		{
			AnimatorStateInfo currentAnimatorStateInfo = oncekiAnimator.GetCurrentAnimatorStateInfo(0);
			bool num = string.IsNullOrEmpty(beklenecekStateAdi) || currentAnimatorStateInfo.IsName(beklenecekStateAdi);
			bool flag = !oncekiAnimator.IsInTransition(0);
			if (num && flag && !currentAnimatorStateInfo.loop && currentAnimatorStateInfo.normalizedTime >= 1f)
			{
				break;
			}
			yield return null;
		}
		if (oncekiAnimator != null)
		{
			oncekiAnimator.enabled = false;
		}
	}

	private void ScaleUygula(Sprite frame)
	{
		if (!sahnedekiScaleiKoru)
		{
			return;
		}
		ReferansBoyutuKaydet();
		if (!pikselBoyutunuEşitle || !referansAlindi || frame.pixelsPerUnit <= 0f)
		{
			base.transform.localScale = sabitScale;
			return;
		}
		float num = frame.rect.width / frame.pixelsPerUnit;
		if (num <= 0.0001f)
		{
			base.transform.localScale = sabitScale;
			return;
		}
		float num2 = referansDunyaGenisligi / num;
		float num3 = Mathf.Sign((sabitScale.x == 0f) ? 1f : sabitScale.x);
		float num4 = Mathf.Sign((sabitScale.y == 0f) ? 1f : sabitScale.y);
		base.transform.localScale = new Vector3(Mathf.Abs(sabitScale.x) * num2 * num3, Mathf.Abs(sabitScale.y) * num2 * num4, sabitScale.z);
	}

	public void StopAnimation()
	{
		if (animationCoroutine != null)
		{
			StopCoroutine(animationCoroutine);
		}
	}
}
