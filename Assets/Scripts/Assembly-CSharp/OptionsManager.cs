using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
	[Header("Audio Settings")]
	public AudioMixer masterMixer;

	public string exposedParamName = "MasterVolume";

	[Header("UI Elements")]
	public Slider turnSlider;

	public Slider volumeSlider;

	public Toggle rumble;

	public Toggle analog;

	public TMP_Text percentage;

	public Slider fovSlider;

	public TMP_Text fovText;

	private const float DEFAULT_VOLUME = 1f;

	private const float DEFAULT_SENSITIVITY = 1f;

	private const float DEFAULT_FOV = 60f;

	private const bool DEFAULT_RUMBLE = true;

	private const bool DEFAULT_ANALOG = true;

	private void Start()
	{
		volumeSlider.minValue = 0.01f;
		volumeSlider.maxValue = 1f;
		float num = PlayerPrefs.GetFloat("VolumeLevel", 1f);
		float value = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
		float num2 = PlayerPrefs.GetFloat("FOV", 60f);
		if (num2 < 30f)
		{
			num2 = 60f;
		}
		bool isOn = PlayerPrefs.GetInt("Rumble", 1) == 1;
		bool isOn2 = PlayerPrefs.GetInt("AnalogMove", 1) == 1;
		volumeSlider.value = num;
		turnSlider.value = value;
		fovSlider.value = num2;
		rumble.isOn = isOn;
		analog.isOn = isOn2;
		ApplyVolume(num);
		UpdateVolumeText(num);
		UpdateFOVText(num2);
		PlayerPrefs.SetInt("OptionsSet", 1);
		volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
		turnSlider.onValueChanged.AddListener(OnSensitivityChanged);
		fovSlider.onValueChanged.AddListener(OnFOVChanged);
		rumble.onValueChanged.AddListener(OnRumbleChanged);
		analog.onValueChanged.AddListener(OnAnalogChanged);
	}

	public void OnVolumeChanged(float value)
	{
		ApplyVolume(value);
		UpdateVolumeText(value);
		PlayerPrefs.SetFloat("VolumeLevel", value);
	}

	public void OnSensitivityChanged(float value)
	{
		PlayerPrefs.SetFloat("MouseSensitivity", value);
	}

	public void OnFOVChanged(float value)
	{
		UpdateFOVText(value);
		PlayerPrefs.SetFloat("FOV", value);
	}

	public void OnRumbleChanged(bool isOn)
	{
		PlayerPrefs.SetInt("Rumble", isOn ? 1 : 0);
	}

	public void OnAnalogChanged(bool isOn)
	{
		PlayerPrefs.SetInt("AnalogMove", isOn ? 1 : 0);
	}

	private void ApplyVolume(float linearVolume)
	{
		if (masterMixer == null)
		{
			Debug.LogWarning("Master Mixer reference is missing on " + gameObject.name);
			return;
		}
		float value = Mathf.Log10(Mathf.Clamp(linearVolume, 0.0001f, 1f)) * 20f;
		if (!masterMixer.SetFloat(exposedParamName, value))
		{
			Debug.LogError("Failed to set '" + exposedParamName + "' on AudioMixer. Check exposed parameter name!");
		}
	}

	private void UpdateVolumeText(float value)
	{
		if (percentage != null)
		{
			percentage.text = "%" + Mathf.CeilToInt(value * 100f);
		}
	}

	private void UpdateFOVText(float value)
	{
		if (fovText != null)
		{
			fovText.text = Mathf.RoundToInt(value).ToString();
		}
	}

	private void OnDestroy()
	{
		volumeSlider.onValueChanged.RemoveAllListeners();
		turnSlider.onValueChanged.RemoveAllListeners();
		fovSlider.onValueChanged.RemoveAllListeners();
		rumble.onValueChanged.RemoveAllListeners();
		analog.onValueChanged.RemoveAllListeners();
	}
}
