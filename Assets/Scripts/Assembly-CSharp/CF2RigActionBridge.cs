using System.Collections;
using ControlFreak2;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CF2RigActionBridge : MonoBehaviour
{
	private sealed class RigBekcisi : MonoBehaviour
	{
		public GameObject hedefRig;

		public GameObject pauseMenu;

		public CF2RigActionBridge kopru;

		private void Update()
		{
			if (hedefRig == null)
			{
				return;
			}
			if (kopru != null)
			{
				kopru.RigDurumunuSenkronla();
				return;
			}
			bool flag = (!(pauseMenu != null) || !pauseMenu.activeInHierarchy) && Time.timeScale != 0f;
			if (hedefRig.activeSelf != flag)
			{
				hedefRig.SetActive(flag);
			}
		}
	}

	[Header("Pause Menü ve CF2 Rig")]
	[Tooltip("Duraklatma menüsü objesi (açılınca Rig kapanır, kapanınca Rig açılır).")]
	public GameObject pauseMenuObject;

	[Tooltip("Control Freak 2 Rig objesi (tik açılıp kapanacak obje).")]
	public GameObject cf2RigObject;

	[Header("Otomatik / Manuel Bağlantılar")]
	public GameControllerScript gameController;

	public PlayerScript player;

	[Header("UI / Mobil Butonlar (İsteğe Bağlı)")]
	public Button itemButton;

	public Button interactButton;

	[Header("CF2 Rig Altındaki Tuş Objeleri (İsteğe Bağlı)")]
	public GameObject itemRigObject;

	public GameObject interactRigObject;

	[Header("Etkileşim Ayarı")]
	public float etkilesimMesafesi = 10f;

	private Transform _playerTransform;

	private Camera _kamera;

	private RigBekcisi _bekci;

	private bool _sonPauseDurumu;

	private Coroutine _rigAcmaCoroutine;

	private void Awake()
	{
		ReferanslariTara();
		BekciyiKur();
		ButonlariBagla();
		RigObjelerineTiklamaEkle(itemRigObject, itemIcin: true);
		RigObjelerineTiklamaEkle(interactRigObject, itemIcin: false);
		RigDurumunuSenkronla(zorla: true);
	}

	private void OnEnable()
	{
		ReferanslariTara();
		BekciyiKur();
		ButonlariBagla();
		RigDurumunuSenkronla(zorla: true);
	}

	private void Update()
	{
		RigDurumunuSenkronla();
	}

	private void OnDestroy()
	{
		if (itemButton != null)
		{
			itemButton.onClick.RemoveListener(TriggerItem);
		}
		if (interactButton != null)
		{
			interactButton.onClick.RemoveListener(TriggerInteract);
		}
	}

	private void ReferanslariTara()
	{
		if (gameController == null)
		{
			gameController = Object.FindObjectOfType<GameControllerScript>(includeInactive: true);
		}
		if (pauseMenuObject == null && gameController != null)
		{
			pauseMenuObject = gameController.pauseMenu;
		}
		if (cf2RigObject == null)
		{
			cf2RigObject = base.gameObject;
		}
		if (player == null && gameController != null)
		{
			player = gameController.player;
		}
		if (player == null)
		{
			player = Object.FindObjectOfType<PlayerScript>(includeInactive: true);
		}
		if (gameController != null && gameController.playerTransform != null)
		{
			_playerTransform = gameController.playerTransform;
		}
		else if (player != null)
		{
			_playerTransform = player.transform;
		}
		if (gameController != null && gameController.camera != null)
		{
			_kamera = gameController.camera;
		}
		else
		{
			_kamera = Camera.main;
		}
	}

	private void BekciyiKur()
	{
		if (cf2RigObject == null || pauseMenuObject == null)
		{
			return;
		}
		GameObject gameObject = ((gameController != null) ? gameController.gameObject : pauseMenuObject);
		if (!(gameObject == cf2RigObject))
		{
			if (_bekci == null)
			{
				_bekci = gameObject.GetComponent<RigBekcisi>();
			}
			if (_bekci == null)
			{
				_bekci = gameObject.AddComponent<RigBekcisi>();
			}
			_bekci.hedefRig = cf2RigObject;
			_bekci.pauseMenu = pauseMenuObject;
			_bekci.kopru = this;
		}
	}

	private void RigGorunurlugunuZorlaAc()
	{
		if (cf2RigObject == null)
		{
			return;
		}
		CanvasGroup[] componentsInChildren = cf2RigObject.GetComponentsInChildren<CanvasGroup>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].alpha = 1f;
			componentsInChildren[i].interactable = true;
			componentsInChildren[i].blocksRaycasts = true;
		}
		Behaviour[] componentsInChildren2 = cf2RigObject.GetComponentsInChildren<Behaviour>(includeInactive: true);
		foreach (Behaviour behaviour in componentsInChildren2)
		{
			if (!(behaviour == null) && !(behaviour == this))
			{
				string text = behaviour.GetType().Name;
				if (text.Contains("Rig") || text.Contains("Touch") || text.Contains("Panel") || text.Contains("Canvas"))
				{
					behaviour.enabled = false;
					behaviour.enabled = true;
				}
			}
		}
		Canvas[] componentsInChildren3 = cf2RigObject.GetComponentsInChildren<Canvas>(includeInactive: true);
		for (int k = 0; k < componentsInChildren3.Length; k++)
		{
			componentsInChildren3[k].enabled = true;
		}
	}

	private IEnumerator RigGeriAcmaDuzeltmesi()
	{
		yield return null;
		if (cf2RigObject != null && !cf2RigObject.activeSelf)
		{
			cf2RigObject.SetActive(value: true);
		}
		RigGorunurlugunuZorlaAc();
		_rigAcmaCoroutine = null;
	}

	public void RigDurumunuSenkronla(bool zorla = false)
	{
		ReferanslariTara();
		if (cf2RigObject == null)
		{
			return;
		}
		bool flag = (pauseMenuObject != null && pauseMenuObject.activeInHierarchy) || Time.timeScale == 0f;
		bool flag2 = !flag;
		if (zorla || flag != _sonPauseDurumu || cf2RigObject.activeSelf != flag2)
		{
			_sonPauseDurumu = flag;
			if (cf2RigObject.activeSelf != flag2)
			{
				cf2RigObject.SetActive(flag2);
			}
			if (flag2)
			{
				RigGorunurlugunuZorlaAc();
				if (_bekci != null)
				{
					if (_rigAcmaCoroutine != null)
					{
						_bekci.StopCoroutine(_rigAcmaCoroutine);
					}
					_rigAcmaCoroutine = _bekci.StartCoroutine(RigGeriAcmaDuzeltmesi());
				}
			}
		}
		if (flag)
		{
			CFCursor.lockState = CursorLockMode.None;
			CFCursor.visible = true;
		}
	}

	public void DevamEtVeRigAc()
	{
		ReferanslariTara();
		if (pauseMenuObject != null)
		{
			pauseMenuObject.SetActive(value: false);
		}
		if (gameController != null)
		{
			gameController.UnpauseGame();
		}
		else
		{
			Time.timeScale = 1f;
		}
		_sonPauseDurumu = true;
		RigDurumunuSenkronla(zorla: true);
	}

	private void ButonlariBagla()
	{
		if (itemButton != null)
		{
			itemButton.onClick.RemoveListener(TriggerItem);
			itemButton.onClick.AddListener(TriggerItem);
		}
		if (interactButton != null)
		{
			interactButton.onClick.RemoveListener(TriggerInteract);
			interactButton.onClick.AddListener(TriggerInteract);
		}
	}

	private void RigObjelerineTiklamaEkle(GameObject hedef, bool itemIcin)
	{
		if (hedef == null)
		{
			return;
		}
		EventTrigger eventTrigger = hedef.GetComponent<EventTrigger>();
		if (eventTrigger == null)
		{
			eventTrigger = hedef.AddComponent<EventTrigger>();
		}
		EventTrigger.Entry entry = new EventTrigger.Entry
		{
			eventID = EventTriggerType.PointerDown
		};
		entry.callback.AddListener(delegate
		{
			if (itemIcin)
			{
				TriggerItem();
			}
			else
			{
				TriggerInteract();
			}
		});
		eventTrigger.triggers.Add(entry);
	}

	public void TriggerItem()
	{
		ReferanslariTara();
		if (gameController != null)
		{
			gameController.MobilItemKullan();
		}
		else if (player != null)
		{
			player.SendMessage("UseItem", SendMessageOptions.DontRequireReceiver);
		}
	}

	public void TriggerInteract()
	{
		ReferanslariTara();
		if (gameController != null)
		{
			gameController.MobilEtkilesim();
		}
		if (!PickupVeyaDefterTopla() && player != null)
		{
			player.SendMessage("Interact", SendMessageOptions.DontRequireReceiver);
		}
	}

	private bool PickupVeyaDefterTopla()
	{
		Camera camera = ((_kamera != null) ? _kamera : Camera.main);
		if (camera == null || gameController == null)
		{
			return false;
		}
		float num = ((gameController.etkilesimMesafesi > 0f) ? gameController.etkilesimMesafesi : etkilesimMesafesi);
		if (!Physics.Raycast(camera.ScreenPointToRay(new Vector3((float)Screen.width * 0.5f, (float)Screen.height * 0.5f, 0f)), out var hitInfo, num))
		{
			return false;
		}
		if (_playerTransform != null && Vector3.Distance(_playerTransform.position, hitInfo.transform.position) > num)
		{
			return false;
		}
		NotebookScript componentInParent = hitInfo.collider.GetComponentInParent<NotebookScript>();
		if (componentInParent != null || hitInfo.collider.CompareTag("Notebook"))
		{
			gameController.CollectNotebook();
			if (componentInParent != null)
			{
				componentInParent.gameObject.SetActive(value: false);
			}
			else
			{
				hitInfo.transform.gameObject.SetActive(value: false);
			}
			return true;
		}
		PickupScript componentInParent2 = hitInfo.collider.GetComponentInParent<PickupScript>();
		if (componentInParent2 != null)
		{
			int num2 = PickupAdindanId(hitInfo.transform.name);
			if (num2 == 0)
			{
				num2 = PickupAdindanId(componentInParent2.name);
			}
			if (num2 > 0)
			{
				hitInfo.transform.gameObject.SetActive(value: false);
				gameController.CollectItem(num2);
				return true;
			}
		}
		return false;
	}

	private int PickupAdindanId(string objeAdi)
	{
		return objeAdi switch
		{
			"Pickup_EnergyFlavoredZestyBar" => 1, 
			"Pickup_YellowDoorLock" => 2, 
			"Pickup_Key" => 3, 
			"Pickup_BSODA" => 4, 
			"Pickup_Quarter" => 5, 
			"Pickup_Tape" => 6, 
			"Pickup_AlarmClock" => 7, 
			"Pickup_WD-3D" => 8, 
			"Pickup_SafetyScissors" => 9, 
			"Pickup_BigBoots" => 10, 
			"Pickup_Teleporter" => 11, 
			_ => 0, 
		};
	}
}
