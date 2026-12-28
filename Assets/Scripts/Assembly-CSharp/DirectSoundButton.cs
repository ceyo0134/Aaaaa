using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class DirectSoundButton : MonoBehaviour
{
	[Header("Çalınacak Ses Dosyası")]
	public AudioClip soundClip;

	[Header("Ses Seviyesi (0 ile 1 arası)")]
	[Range(0f, 1f)]
	public float volume = 1f;

	private Button targetButton;

	private bool isGameStarted;

	private void Awake()
	{
		targetButton = GetComponent<Button>();
		targetButton.onClick.AddListener(PlaySoundDirectly);
	}

	private void Start()
	{
		isGameStarted = true;
	}

	private void PlaySoundDirectly()
	{
		if (isGameStarted && !(soundClip == null))
		{
			AudioSource.PlayClipAtPoint(soundClip, Camera.main.transform.position, volume);
		}
	}
}
