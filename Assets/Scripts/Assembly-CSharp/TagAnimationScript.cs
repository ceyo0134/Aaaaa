using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TagAnimationScript : MonoBehaviour
{
	public new Image tag;

	public Image invinciFill;

	private Vector2 startPos = new Vector2(-60f, -36f);

	private Vector2 targetPos = new Vector2(-60f, 65f);

	private float moveDuration = 0.5f;

	private float holdDuration = 10f;

	public GameControllerScript gc;

	private bool hasStarted;

	public Image invincibilityHUD;

	private void Start()
	{
		invinciFill.color = new Color(1f, 1f, 1f, 0f);
	}

	private void Update()
	{
		if (gc.hasTag && !hasStarted)
		{
			hasStarted = true;
			StartCoroutine(AnimateTagSequence());
		}
	}

	public IEnumerator AnimateTagSequence()
	{
		yield return StartCoroutine(MoveTag(startPos, targetPos, moveDuration));
		invinciFill.color = new Color(1f, 1f, 1f, 1f);
		gc.player.canBeDamaged = false;
		invincibilityHUD.enabled = true;
		yield return new WaitForSeconds(holdDuration);
		gc.player.canBeDamaged = true;
		invincibilityHUD.enabled = false;
		invinciFill.color = new Color(1f, 1f, 1f, 0f);
		yield return StartCoroutine(MoveTag(targetPos, startPos, moveDuration));
	}

	private IEnumerator MoveTag(Vector2 fromPos, Vector2 toPos, float duration)
	{
		RectTransform rectTransform = tag.rectTransform;
		float elapsedTime = 0f;
		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;
			float t = elapsedTime / duration;
			t = Mathf.SmoothStep(0f, 1f, t);
			rectTransform.anchoredPosition = Vector2.Lerp(fromPos, toPos, t);
			yield return null;
		}
		rectTransform.anchoredPosition = toPos;
		gc.hasTag = false;
	}
}
