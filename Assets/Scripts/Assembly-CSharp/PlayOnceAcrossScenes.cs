using System.Collections;
using UnityEngine;

public class PlayOnceAcrossScenes : MonoBehaviour
{
	[Tooltip("Bu animasyon için benzersiz bir anahtar adı")]
	public string saveKey = "FallingInfoAnimation_Played";

	[Tooltip("Animasyon klibinin adı")]
	public string clipName = "Falling Info Animation";

	private Animator animator;

	private void Awake()
	{
		animator = GetComponent<Animator>();
	}

	private IEnumerator Start()
	{
		if (animator == null)
		{
			yield break;
		}
		if (PlayerPrefs.GetInt(saveKey, 0) == 1)
		{
			JumpToEndAndDisable();
			yield break;
		}
		PlayerPrefs.SetInt(saveKey, 1);
		PlayerPrefs.Save();
		float clipDuration = GetClipDuration(clipName);
		if (clipDuration > 0f)
		{
			yield return new WaitForSeconds(clipDuration);
		}
		JumpToEndAndDisable();
	}

	private float GetClipDuration(string targetClipName)
	{
		if (animator.runtimeAnimatorController == null)
		{
			return 0f;
		}
		AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (animationClip != null && animationClip.name == targetClipName)
			{
				return animationClip.length;
			}
		}
		return 0f;
	}

	private void JumpToEndAndDisable()
	{
		if (!string.IsNullOrEmpty(clipName) && animator.HasState(0, Animator.StringToHash(clipName)))
		{
			animator.Play(clipName, 0, 1f);
			animator.Update(0f);
		}
		animator.enabled = false;
	}
}
