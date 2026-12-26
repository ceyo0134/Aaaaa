using UnityEngine;
using UnityEngine.Audio;

public class VolumeSetting : MonoBehaviour
{
	[Header("Audio References")]
	public AudioMixer volumeMaster;

	[Header("Settings")]
	[SerializeField]
	private string exposedParamName = "MasterVolume";

	[SerializeField]
	private string saveKey = "VolumeLevel";

	private void Start()
	{
		LoadVolume();
	}

	public void LoadVolume()
	{
		if (!(volumeMaster == null))
		{
			float linearVolume = PlayerPrefs.GetFloat(saveKey, 1f);
			ApplyVolumeToMixer(linearVolume);
		}
	}

	public void SetVolume(float linearVolume)
	{
		ApplyVolumeToMixer(linearVolume);
		PlayerPrefs.SetFloat(saveKey, linearVolume);
		PlayerPrefs.Save();
	}

	private void ApplyVolumeToMixer(float linearVolume)
	{
		linearVolume = Mathf.Clamp(linearVolume, 0.0001f, 1f);
		float value = Mathf.Log10(linearVolume) * 20f;
		volumeMaster.SetFloat(exposedParamName, value);
	}
}
