using System.Collections;
using UnityEngine;

public class OneShotSceneAnim : MonoBehaviour
{
	[Tooltip("Her obje/animasyon için farklı bir isim yaz (ör: FallingInfo_Done)")]
	public string saveKey = "FallingInfo_PlayedOnce";

	[Tooltip("Oynatılacak animasyon klibinin adı")]
	public string clipName = "Falling Info Animation";

	[Tooltip("Animasyon bitince geçilecek boş durumun adı")]
	public string finishedStateName = "New State";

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
		animator.enabled = true;
		if (PlayerPrefs.GetInt(saveKey, 0) == 1)
		{
			MoveToFinishedState();
			yield break;
		}
		PlayerPrefs.SetInt(saveKey, 1);
		PlayerPrefs.Save();
		float clipLength = GetClipLength(clipName);
		if (clipLength > 0f)
		{
			yield return new WaitForSeconds(clipLength);
		}
		MoveToFinishedState();
	}

	private float GetClipLength(string targetName)
	{
		if (animator.runtimeAnimatorController == null)
		{
			return 0f;
		}
		AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (animationClip != null && animationClip.name == targetName)
			{
				return animationClip.length;
			}
		}
		return 0f;
	}

	private void MoveToFinishedState()
	{
		if (!string.IsNullOrEmpty(finishedStateName) && animator.HasState(0, Animator.StringToHash(finishedStateName)))
		{
			animator.Play(finishedStateName, 0, 0f);
			animator.Update(0f);
		}
		else if (!string.IsNullOrEmpty(clipName) && animator.HasState(0, Animator.StringToHash(clipName)))
		{
			animator.Play(clipName, 0, 1f);
			animator.Update(0f);
		}
	}
}
