using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class AktiflikSayaciV1 : MonoBehaviour
{
	[Serializable]
	private class HeartbeatPayload
	{
		public string sessionId;

		public string version;
	}

	[Serializable]
	private class OnlineResponse
	{
		public int count;
	}

	[Header("UI")]
	public TMP_Text aktifSayaciText;

	public string etiket = "Aktif Kişi: ";

	[Header("Gökkuşağı Renk Geçişi")]
	public bool gokkusagiAktif = true;

	[Range(0.01f, 1f)]
	public float renkGecisHizi = 0.12f;

	[Range(0f, 1f)]
	public float doygunluk = 0.9f;

	[Range(0f, 1f)]
	public float parlaklik = 1f;

	[Header("Sunucu Ayarları")]
	[Tooltip("Örn: https://senin-api.example.com")]
	public string apiBaseUrl = "";

	public string oyunSurumu = "V1";

	public float yenilemeSuresi = 20f;

	private string oturumId;

	private float hue;

	private void Awake()
	{
		oturumId = Guid.NewGuid().ToString("N");
	}

	private void OnEnable()
	{
		StartCoroutine(Dongu());
	}

	private void Update()
	{
		if (gokkusagiAktif && !(aktifSayaciText == null))
		{
			hue += Time.unscaledDeltaTime * renkGecisHizi;
			if (hue > 1f)
			{
				hue -= 1f;
			}
			aktifSayaciText.color = Color.HSVToRGB(hue, doygunluk, parlaklik);
		}
	}

	private IEnumerator Dongu()
	{
		while (true)
		{
			if (string.IsNullOrWhiteSpace(apiBaseUrl))
			{
				if (aktifSayaciText != null)
				{
					aktifSayaciText.text = etiket + "-";
				}
			}
			else
			{
				yield return StartCoroutine(HeartbeatGonder());
				yield return StartCoroutine(SayiyiCek());
			}
			yield return new WaitForSecondsRealtime(Mathf.Max(5f, yenilemeSuresi));
		}
	}

	private IEnumerator HeartbeatGonder()
	{
		string s = JsonUtility.ToJson(new HeartbeatPayload
		{
			sessionId = oturumId,
			version = oyunSurumu
		});
		using UnityWebRequest req = new UnityWebRequest(apiBaseUrl.TrimEnd('/') + "/heartbeat", "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		req.uploadHandler = new UploadHandlerRaw(bytes);
		req.downloadHandler = new DownloadHandlerBuffer();
		req.SetRequestHeader("Content-Type", "application/json");
		req.timeout = 8;
		yield return req.SendWebRequest();
	}

	private IEnumerator SayiyiCek()
	{
		string uri = apiBaseUrl.TrimEnd('/') + "/online?version=" + UnityWebRequest.EscapeURL(oyunSurumu);
		using UnityWebRequest req = UnityWebRequest.Get(uri);
		req.timeout = 8;
		yield return req.SendWebRequest();
		if (req.result == UnityWebRequest.Result.Success && aktifSayaciText != null)
		{
			OnlineResponse onlineResponse = JsonUtility.FromJson<OnlineResponse>(req.downloadHandler.text);
			if (onlineResponse != null)
			{
				aktifSayaciText.text = etiket + onlineResponse.count;
			}
		}
	}
}
