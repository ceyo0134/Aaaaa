using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ends : MonoBehaviour
{
	[Header("Aktif Edilecek Canvas")]
	public GameObject targetCanvas;

	[Header("Canvas Açılma Süresi")]
	public float canvasDelay = 2f;

	[Header("Canvas Açılınca Ses")]
	public AudioSource audioSource;

	public AudioClip audioClip;

	[Header("Scene Ayarları")]
	public string sceneName = "Results";

	[Header("Scene Geçiş Bekleme")]
	public float sceneDelay = 3f;

	[Header("Başlangıçta Canvas Kapalı Olsun")]
	public bool disableCanvasOnStart = true;

	private void Start()
	{
		if (targetCanvas != null && disableCanvasOnStart)
		{
			targetCanvas.SetActive(false);
		}
		StartCoroutine(EndSequence());
	}

	private IEnumerator EndSequence()
	{
		yield return new WaitForSeconds(canvasDelay);
		if (targetCanvas != null)
		{
			targetCanvas.SetActive(true);
		}
		if (audioSource != null && audioClip != null)
		{
			audioSource.PlayOneShot(audioClip);
		}
		yield return new WaitForSeconds(sceneDelay);
		if (!string.IsNullOrEmpty(sceneName))
		{
			SceneManager.LoadScene(sceneName);
		}
		else
		{
			Debug.LogWarning("Ends: Scene Name boş!");
		}
	}
}
