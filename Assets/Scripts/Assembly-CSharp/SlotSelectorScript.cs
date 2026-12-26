using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SlotSelectorScript : MonoBehaviour
{
	public enum SlotType
	{
		Center = 0,
		Left = 1,
		Right = 2,
		TopLeft = 3,
		TopRight = 4,
		BottomLeft = 5,
		BottomRight = 6
	}

	[Serializable]
	public struct SlotData
	{
		public SlotType type;

		public Transform transform;

		[TextArea(1, 2)]
		public string slotTitle;

		[TextArea(3, 5)]
		public string slotDescription;
	}

	[Header("Slot Referansları")]
	[SerializeField]
	private SlotData[] slots;

	[SerializeField]
	private SlotType currentSlot = SlotType.Left;

	[Header("Task Panel UI Referansları")]
	[SerializeField]
	private GameObject taskPanel;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text descriptionText;

	[Header("Gerekli Görev Sayısı")]
	[SerializeField]
	private int requiredTasksToUnlockCenter = 6;

	public bool objectasksIsActive;

	[Header("Ses Oynatıcıları")]
	public AudioSource soundPlayer;

	[Header("Ses Oynatıcıları")]
	public AudioSource obtMusic;

	public AudioClip sfx_Scroll;

	public AudioClip sfx_Select;

	public AudioClip sfx_Transition;

	[Header("Özel")]
	private BlackFader blackScreen;

	public GameObject ObjectasksUI;

	public Image Static;

	public GameControllerScript gc;

	private void Start()
	{
		if (taskPanel != null)
		{
			taskPanel.SetActive(value: false);
		}
		objectasksIsActive = true;
		gc = GameObject.FindWithTag("GameController").GetComponent<GameControllerScript>();
		blackScreen = UnityEngine.Object.FindObjectOfType<BlackFader>();
		MoveToSlot(currentSlot);
		AddExitLabel();
	}

	private RectTransform exitLabel;

	private Vector2 touchPosition;

	private void OnEnable()
	{
		MobileInput.menuOpen = true;
	}

	private void OnDisable()
	{
		MobileInput.menuOpen = false;
	}

	private void AddExitLabel()
	{
		if (titleText == null)
		{
			return;
		}
		TextMeshProUGUI label = new GameObject("Cikis", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
		label.transform.SetParent(GetComponentInParent<Canvas>().rootCanvas.transform, false);
		label.font = titleText.font;
		label.text = "ÇIKIŞ";
		label.fontSize = 28f;
		label.color = Color.white;
		label.alignment = TextAlignmentOptions.Center;
		exitLabel = label.rectTransform;
		exitLabel.anchorMin = exitLabel.anchorMax = exitLabel.pivot = Vector2.one;
		exitLabel.sizeDelta = new Vector2(150f, 60f);
		exitLabel.anchoredPosition = new Vector2(-15f, -10f);
	}

	private void Quit()
	{
		if ((bool)soundPlayer && (bool)sfx_Select)
		{
			soundPlayer.PlayOneShot(sfx_Select);
		}
		objectasksIsActive = false;
		StartCoroutine(ObtQuit());
	}

	// Yuvaya dokun: sec ve ac. Gorev acikken herhangi bir yere dokun: kapat.
	private void HandleTouch(Vector2 position)
	{
		if (exitLabel != null && RectTransformUtility.RectangleContainsScreenPoint(exitLabel, position))
		{
			Quit();
			return;
		}
		float best = Screen.height * 0.07f;
		int found = -1;
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i].transform == null)
			{
				continue;
			}
			float distance = Vector2.Distance(position, slots[i].transform.position);
			if (distance < best)
			{
				best = distance;
				found = i;
			}
		}
		if (found < 0 || (slots[found].type == SlotType.Center && !IsCenterUnlocked()))
		{
			return;
		}
		MoveToSlot(slots[found].type);
		OnSlotSelected();
	}

	private void Update()
	{
		bool touched = objectasksIsActive && MobileInput.TouchBegan(out touchPosition);
		if (taskPanel != null && taskPanel.activeSelf)
		{
			if (touched || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
			{
				taskPanel.SetActive(value: false);
				if ((bool)soundPlayer && (bool)sfx_Select)
				{
					soundPlayer.PlayOneShot(sfx_Select);
				}
			}
			return;
		}
		if (Input.GetKeyDown(KeyCode.L) && objectasksIsActive)
		{
			if ((bool)soundPlayer && (bool)sfx_Select)
			{
				soundPlayer.PlayOneShot(sfx_Select);
			}
			objectasksIsActive = false;
			StartCoroutine(ObtQuit());
		}
		if (touched)
		{
			HandleTouch(touchPosition);
			return;
		}
		HandleInput();
	}

	private IEnumerator Transition()
	{
		if ((bool)soundPlayer && (bool)sfx_Transition)
		{
			soundPlayer.PlayOneShot(sfx_Transition);
		}
		obtMusic.Stop();
		for (int i = 0; i < 16; i++)
		{
			if (Static != null)
			{
				Static.enabled = true;
			}
			yield return new WaitForSeconds(0.02f);
			if (Static != null)
			{
				Static.enabled = false;
			}
			yield return new WaitForSeconds(0.02f);
		}
		if (Static != null)
		{
			Static.enabled = false;
		}
		if (blackScreen != null)
		{
			yield return blackScreen.StartCoroutine(blackScreen.FadeIn());
		}
		SceneManager.LoadScene("Secret");
	}

	private IEnumerator ObtQuit()
	{
		if (blackScreen != null)
		{
			yield return blackScreen.StartCoroutine(blackScreen.FadeIn());
		}
		if (ObjectasksUI != null)
		{
			UnityEngine.Object.Destroy(ObjectasksUI);
		}
		if (blackScreen != null)
		{
			yield return blackScreen.StartCoroutine(blackScreen.FadeOut());
		}
		Time.timeScale = 1f;
	}

	private void HandleInput()
	{
		if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			OnSlotSelected();
		}
		else if (Input.GetKeyDown(KeyCode.W))
		{
			Navigate(Vector2.up);
		}
		else if (Input.GetKeyDown(KeyCode.S))
		{
			Navigate(Vector2.down);
		}
		else if (Input.GetKeyDown(KeyCode.A))
		{
			Navigate(Vector2.left);
		}
		else if (Input.GetKeyDown(KeyCode.D))
		{
			Navigate(Vector2.right);
		}
	}

	private bool IsCenterUnlocked()
	{
		if (TaskPointScript.Instance != null)
		{
			return TaskPointScript.Instance.taskCompleted >= requiredTasksToUnlockCenter;
		}
		return false;
	}

	private void OnSlotSelected()
	{
		if ((bool)soundPlayer && (bool)sfx_Select)
		{
			soundPlayer.PlayOneShot(sfx_Select);
		}
		if (currentSlot == SlotType.Center)
		{
			if (!IsCenterUnlocked())
			{
				Debug.LogWarning("Orta slot henüz kilitli!");
			}
			else
			{
				TriggerCenterSpecialEvent();
			}
			return;
		}
		SlotData[] array = slots;
		for (int i = 0; i < array.Length; i++)
		{
			SlotData slotData = array[i];
			if (slotData.type == currentSlot)
			{
				if (titleText != null)
				{
					titleText.text = slotData.slotTitle;
				}
				if (descriptionText != null)
				{
					descriptionText.text = slotData.slotDescription;
				}
				if (taskPanel != null)
				{
					taskPanel.SetActive(value: true);
				}
				break;
			}
		}
	}

	private void TriggerCenterSpecialEvent()
	{
		Debug.Log("Orta slota basıldı! Özel etkinlik başlatılıyor...");
		StartCoroutine(Transition());
	}

	private void Navigate(Vector2 direction)
	{
		SlotType slotType = currentSlot;
		bool flag = IsCenterUnlocked();
		if (direction == Vector2.up)
		{
			switch (currentSlot)
			{
			case SlotType.Center:
				slotType = ((UnityEngine.Random.value < 0.5f) ? SlotType.TopLeft : SlotType.TopRight);
				break;
			case SlotType.Left:
				slotType = SlotType.TopLeft;
				break;
			case SlotType.Right:
				slotType = SlotType.TopRight;
				break;
			case SlotType.BottomLeft:
				slotType = ((!flag) ? SlotType.Left : SlotType.Center);
				break;
			case SlotType.BottomRight:
				slotType = ((!flag) ? SlotType.Right : SlotType.Center);
				break;
			}
		}
		else if (direction == Vector2.down)
		{
			switch (currentSlot)
			{
			case SlotType.Center:
				slotType = ((UnityEngine.Random.value < 0.5f) ? SlotType.BottomLeft : SlotType.BottomRight);
				break;
			case SlotType.Left:
				slotType = SlotType.BottomLeft;
				break;
			case SlotType.Right:
				slotType = SlotType.BottomRight;
				break;
			case SlotType.TopLeft:
				slotType = ((!flag) ? SlotType.Left : SlotType.Center);
				break;
			case SlotType.TopRight:
				slotType = ((!flag) ? SlotType.Right : SlotType.Center);
				break;
			}
		}
		else if (direction == Vector2.left)
		{
			switch (currentSlot)
			{
			case SlotType.Center:
				slotType = SlotType.Left;
				break;
			case SlotType.Right:
				slotType = ((!flag) ? SlotType.Left : SlotType.Center);
				break;
			case SlotType.TopRight:
				slotType = ((!flag) ? SlotType.TopLeft : SlotType.Center);
				break;
			case SlotType.BottomRight:
				slotType = ((!flag) ? SlotType.BottomLeft : SlotType.Center);
				break;
			}
		}
		else if (direction == Vector2.right)
		{
			switch (currentSlot)
			{
			case SlotType.Center:
				slotType = SlotType.Right;
				break;
			case SlotType.Left:
				slotType = ((!flag) ? SlotType.Right : SlotType.Center);
				break;
			case SlotType.TopLeft:
				slotType = ((!flag) ? SlotType.TopRight : SlotType.Center);
				break;
			case SlotType.BottomLeft:
				slotType = ((!flag) ? SlotType.BottomRight : SlotType.Center);
				break;
			}
		}
		if (slotType != currentSlot)
		{
			MoveToSlot(slotType);
		}
	}

	private void MoveToSlot(SlotType targetSlot)
	{
		SlotData[] array = slots;
		for (int i = 0; i < array.Length; i++)
		{
			SlotData slotData = array[i];
			if (slotData.type == targetSlot && slotData.transform != null)
			{
				if ((bool)soundPlayer && (bool)sfx_Scroll)
				{
					soundPlayer.PlayOneShot(sfx_Scroll);
				}
				transform.position = slotData.transform.position;
				currentSlot = targetSlot;
				break;
			}
		}
	}
}
