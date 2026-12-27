using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AlarmClockScript : MonoBehaviour
{
	public BaldiScript baldi;

	public BaldiScript baldiScr2;

	public List<BaldiScript> baldiList;

	[Header("Alarm Settings")]
	[Tooltip("How long the alarm rings before destroying itself")]
	public float alarmDuration = 5f;

	[Tooltip("The priority of the alarm sound (higher = more attention)")]
	public float alarmPriority = 100f;

	[Tooltip("Sound effect to play when alarm goes off")]
	public AudioClip alarmSound;

	private AudioSource audioSource;

	private void Start()
	{
		audioSource = GetComponent<AudioSource>();
		if (audioSource == null)
		{
			audioSource = gameObject.AddComponent<AudioSource>();
		}
		if (alarmSound != null)
		{
			audioSource.PlayOneShot(alarmSound);
		}
		if (baldi != null && (baldiList == null || baldiList.Count == 0))
		{
			baldiList = new List<BaldiScript> { baldi };
		}
		StartCoroutine(AlarmClockRoutine());
	}

	private IEnumerator AlarmClockRoutine()
	{
		Vector3 position = transform.position;
		if (baldiList != null && baldiList.Count > 0)
		{
			foreach (BaldiScript baldi in baldiList)
			{
				if (baldi != null)
				{
					baldi.Hear(position, alarmPriority);
				}
			}
		}
		else
		{
			Debug.LogWarning("AlarmClockScript: No Baldis assigned to hear the alarm!");
		}
		yield return new WaitForSeconds(alarmDuration);
		Object.Destroy(gameObject);
	}

	public void AddBaldi(BaldiScript newBaldi)
	{
		if (!(newBaldi == null))
		{
			if (baldiList == null)
			{
				baldiList = new List<BaldiScript>();
			}
			if (!baldiList.Contains(newBaldi))
			{
				baldiList.Add(newBaldi);
			}
		}
	}

	public void RemoveBaldi(BaldiScript baldiToRemove)
	{
		if (baldiList != null && baldiToRemove != null)
		{
			baldiList.Remove(baldiToRemove);
		}
	}

	public void TriggerAlarm()
	{
		StopAllCoroutines();
		StartCoroutine(AlarmClockRoutine());
	}
}
