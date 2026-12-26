using UnityEngine;

public class TaskPointScript : MonoBehaviour
{
	public int taskCompleted;

	public AudioSource taskAudio;

	public AudioClip sfx_Complete;

	public AudioClip sfx_AllDone;

	private string[] taskKeys = new string[6] { "VacantGuy", "GamerFoxy", "CrystalPrize", "Theodore", "Balderson", "MK187" };

	public static TaskPointScript Instance { get; private set; }

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
		}
		else
		{
			Object.Destroy(gameObject);
		}
	}

	private void Start()
	{
		CheckInitialTasks();
	}

	private void CheckInitialTasks()
	{
		taskCompleted = 0;
		string[] array = taskKeys;
		for (int i = 0; i < array.Length; i++)
		{
			if (PlayerPrefs.GetInt(array[i], 0) == 1)
			{
				taskCompleted++;
			}
		}
		if (taskCompleted >= 6 && PlayerPrefs.GetInt("AllDone", 0) == 0)
		{
			PlayerPrefs.SetInt("AllDone", 1);
		}
	}

	public void AddPoint()
	{
		taskCompleted++;
		if (taskCompleted >= 6)
		{
			if (PlayerPrefs.GetInt("AllDone", 0) == 0)
			{
				PlayerPrefs.SetInt("AllDone", 1);
			}
			if ((bool)taskAudio && (bool)sfx_AllDone)
			{
				taskAudio.PlayOneShot(sfx_AllDone);
			}
		}
		else if ((bool)taskAudio && (bool)sfx_Complete)
		{
			taskAudio.PlayOneShot(sfx_Complete);
		}
		Debug.Log($"Görev tamamlandı! Toplam puan: {taskCompleted}");
	}
}
