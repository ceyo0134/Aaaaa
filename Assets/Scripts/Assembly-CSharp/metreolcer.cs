using TMPro;
using UnityEngine;

public class metreolcer : MonoBehaviour
{
	[Header("Ölçüm")]
	[Tooltip("Boş bırakılırsa bu scriptin bulunduğu obje ölçüm başlangıcı olur.")]
	public Transform measuringObject;

	[Tooltip("Mesafesi gösterilecek hedef. Hedef kapalıyken yazı bozuk görünür.")]
	public GameObject targetObject;

	[Header("Yazı")]
	[Tooltip("Boş bırakılırsa bu objede veya çocuklarında TMP yazısı aranır.")]
	public TMP_Text displayText;

	public string targetDisplayName = "BAY SUCUK";

	[TextArea]
	public string activeMessageFormat = "{name} SANA {distance} METRE UZAKTADIR";

	[Min(0.01f)]
	public float updateInterval = 0.1f;

	[Min(0.01f)]
	public float glitchInterval = 0.07f;

	private const string GlitchCharacters = "#%&!?/\\@$*+=<>AZXCVBNM";

	private float nextUpdateTime;

	private void Awake()
	{
		if (displayText == null)
		{
			displayText = GetComponent<TMP_Text>();
			if (displayText == null)
			{
				displayText = GetComponentInChildren<TMP_Text>(includeInactive: true);
			}
		}
	}

	private void Update()
	{
		if (!(displayText == null) && !(Time.unscaledTime < nextUpdateTime))
		{
			bool num = targetObject == null || targetObject.activeInHierarchy;
			string text = CreateDistanceMessage();
			if (num)
			{
				displayText.text = text;
				nextUpdateTime = Time.unscaledTime + Mathf.Max(0.01f, updateInterval);
			}
			else
			{
				displayText.text = CreateGlitchedMessage(text);
				nextUpdateTime = Time.unscaledTime + Mathf.Max(0.01f, glitchInterval);
			}
		}
	}

	private string CreateDistanceMessage()
	{
		if (targetObject == null)
		{
			return "HEDEF SEÇİLMEDİ";
		}
		int num = Mathf.RoundToInt(Vector3.Distance(((measuringObject != null) ? measuringObject : transform).position, targetObject.transform.position));
		return activeMessageFormat.Replace("{name}", targetDisplayName).Replace("{distance}", num.ToString());
	}

	private string CreateGlitchedMessage(string message)
	{
		if (message.Length == 0)
		{
			return message;
		}
		char[] array = message.ToCharArray();
		int num = Mathf.Max(1, array.Length / 3);
		for (int i = 0; i < num; i++)
		{
			int num2 = Random.Range(0, array.Length);
			if (!char.IsWhiteSpace(array[num2]))
			{
				array[num2] = "#%&!?/\\@$*+=<>AZXCVBNM"[Random.Range(0, "#%&!?/\\@$*+=<>AZXCVBNM".Length)];
			}
		}
		return new string(array);
	}
}
