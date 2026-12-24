using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class T : MonoBehaviour
{
	public enum Direction
	{
		LeftToRight = 0,
		RightToLeft = 1
	}

	[Header("Yön")]
	public Direction direction;

	[Header("Toplam Animasyon Süresi")]
	[Tooltip("Tüm harflerin animasyonunun tamamlanacağı toplam süre.")]
	public float totalDuration = 0.3f;

	[Header("Harf Büyüklüğü")]
	[Tooltip("Harf animasyon sırasında kaç kat büyüsün.")]
	public float punchScale = 1.25f;

	[Header("Harf Efekti Süresi")]
	[Tooltip("Tek bir harfin büyüyüp normale dönme süresi.")]
	public float characterScaleDuration = 0.1f;

	private TMP_Text tmp;

	private Coroutine animationCoroutine;

	private List<int> visibleCharacters = new List<int>();

	private void Awake()
	{
		tmp = GetComponent<TMP_Text>();
	}

	private void OnEnable()
	{
		animationCoroutine = StartCoroutine(PlayIntro());
	}

	private void OnDisable()
	{
		if (animationCoroutine != null)
		{
			StopCoroutine(animationCoroutine);
			animationCoroutine = null;
		}
		if (tmp != null)
		{
			tmp.ForceMeshUpdate();
		}
	}

	private IEnumerator PlayIntro()
	{
		yield return null;
		tmp.ForceMeshUpdate();
		visibleCharacters.Clear();
		int characterCount = tmp.textInfo.characterCount;
		for (int i = 0; i < characterCount; i++)
		{
			if (tmp.textInfo.characterInfo[i].isVisible)
			{
				visibleCharacters.Add(i);
			}
		}
		if (visibleCharacters.Count == 0)
		{
			yield break;
		}
		float delayBetweenCharacters = 0f;
		if (visibleCharacters.Count > 1)
		{
			delayBetweenCharacters = (totalDuration - characterScaleDuration) / (float)(visibleCharacters.Count - 1);
			delayBetweenCharacters = Mathf.Max(0f, delayBetweenCharacters);
		}
		if (direction == Direction.LeftToRight)
		{
			for (int j = 0; j < visibleCharacters.Count; j++)
			{
				StartCoroutine(AnimateCharacter(visibleCharacters[j]));
				yield return new WaitForSeconds(delayBetweenCharacters);
			}
		}
		else
		{
			for (int j = visibleCharacters.Count - 1; j >= 0; j--)
			{
				StartCoroutine(AnimateCharacter(visibleCharacters[j]));
				yield return new WaitForSeconds(delayBetweenCharacters);
			}
		}
		yield return new WaitForSeconds(characterScaleDuration);
		tmp.ForceMeshUpdate();
		animationCoroutine = null;
	}

	private IEnumerator AnimateCharacter(int characterIndex)
	{
		tmp.ForceMeshUpdate();
		TMP_CharacterInfo tMP_CharacterInfo = tmp.textInfo.characterInfo[characterIndex];
		if (tMP_CharacterInfo.isVisible)
		{
			int materialReferenceIndex = tMP_CharacterInfo.materialReferenceIndex;
			int vertexIndex = tMP_CharacterInfo.vertexIndex;
			Vector3[] vertices = tmp.textInfo.meshInfo[materialReferenceIndex].vertices;
			Vector3 original0 = vertices[vertexIndex];
			Vector3 original1 = vertices[vertexIndex + 1];
			Vector3 original2 = vertices[vertexIndex + 2];
			Vector3 original3 = vertices[vertexIndex + 3];
			Vector3 center = (original0 + original2) * 0.5f;
			float timer = 0f;
			while (timer < characterScaleDuration)
			{
				timer += Time.deltaTime;
				float t = Mathf.Sin(Mathf.Clamp01(timer / characterScaleDuration) * (float)Math.PI);
				float num = Mathf.Lerp(1f, punchScale, t);
				vertices[vertexIndex] = center + (original0 - center) * num;
				vertices[vertexIndex + 1] = center + (original1 - center) * num;
				vertices[vertexIndex + 2] = center + (original2 - center) * num;
				vertices[vertexIndex + 3] = center + (original3 - center) * num;
				tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
				yield return null;
			}
			vertices[vertexIndex] = original0;
			vertices[vertexIndex + 1] = original1;
			vertices[vertexIndex + 2] = original2;
			vertices[vertexIndex + 3] = original3;
			tmp.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
		}
	}
}
