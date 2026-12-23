using System.Collections;
using TMPro;
using UnityEngine;

public class objetitreme : MonoBehaviour
{
	[Header("UI Titreme Ayarları")]
	public bool acilincaTitret = true;

	public float acilmaSuresi = 0.6f;

	public bool surekliTitresim;

	public float titremeSiddeti = 8f;

	private RectTransform rectTransform;

	private TMP_Text tmpText;

	private Vector2 baslangicPozisyonu;

	private float kalanSure;

	private bool konumKaydedildi;

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
		tmpText = GetComponent<TMP_Text>();
	}

	private void OnEnable()
	{
		StartCoroutine(AcilistaBaslat());
	}

	private IEnumerator AcilistaBaslat()
	{
		konumKaydedildi = false;
		yield return null;
		baslangicPozisyonu = rectTransform.anchoredPosition;
		konumKaydedildi = true;
		if (acilincaTitret)
		{
			kalanSure = acilmaSuresi;
		}
	}

	private void LateUpdate()
	{
		if (!konumKaydedildi || (!surekliTitresim && !(kalanSure > 0f) && (!acilincaTitret || !(acilmaSuresi <= 0f))))
		{
			return;
		}
		Vector2 vector = Random.insideUnitCircle * titremeSiddeti;
		rectTransform.anchoredPosition = baslangicPozisyonu + vector;
		if (tmpText != null)
		{
			tmpText.ForceMeshUpdate();
			TMP_TextInfo textInfo = tmpText.textInfo;
			Vector3 vector2 = new Vector3(vector.x, vector.y, 0f);
			for (int i = 0; i < textInfo.characterCount; i++)
			{
				if (textInfo.characterInfo[i].isVisible)
				{
					int materialReferenceIndex = textInfo.characterInfo[i].materialReferenceIndex;
					int vertexIndex = textInfo.characterInfo[i].vertexIndex;
					Vector3[] vertices = textInfo.meshInfo[materialReferenceIndex].vertices;
					vertices[vertexIndex] += vector2;
					vertices[vertexIndex + 1] += vector2;
					vertices[vertexIndex + 2] += vector2;
					vertices[vertexIndex + 3] += vector2;
				}
			}
			tmpText.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
		}
		if (!(kalanSure > 0f))
		{
			return;
		}
		kalanSure -= Time.deltaTime;
		if (kalanSure <= 0f)
		{
			rectTransform.anchoredPosition = baslangicPozisyonu;
			if (tmpText != null)
			{
				tmpText.ForceMeshUpdate();
			}
		}
	}

	public void Titret(float sure, float siddet)
	{
		baslangicPozisyonu = rectTransform.anchoredPosition;
		konumKaydedildi = true;
		kalanSure = sure;
		titremeSiddeti = siddet;
	}
}
