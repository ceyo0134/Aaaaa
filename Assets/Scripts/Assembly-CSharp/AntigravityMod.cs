using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class AntigravityMod
{
	public static int hoveredMode = 0;

	public static AudioClip clipAntigravity = null;

	public static AudioClip clipEvilAntigravity = null;

	public static AudioClip clipYemicem = null;

	public static AudioClip clipKongo = null;

	public static AudioClip clipAyoChill = null;

	public static AudioClip clipLanBolYagli = null;

	public static AudioClip clipRansom = null;

	public static AudioClip clipEgeMode1 = null;

	public static AudioClip clipAmbiance1 = null;

	public static AudioClip clipAmbiance2 = null;

	public static AudioClip clipUnknownTransform = null;

	public static AudioClip clipUnknownWin = null;

	public static bool sceneHookRegistered = false;

	public static Sprite baldiCustomSprite = null;

	public static Sprite spHaste1 = null;

	public static Sprite spHaste2 = null;

	public static Sprite spLG = null;

	public static Sprite spCongo = null;

	public static Sprite spBody = null;

	public static Sprite spVenom = null;

	public static Sprite spA90 = null;

	public static Sprite spRansomStop = null;

	public static Sprite spUnknown1 = null;

	public static Sprite spUnknown2 = null;

	public static TextFadeOut activeTfo = null;

	public static Vector2 activeTfoBasePos = Vector2.zero;

	public static bool activeTfoPosSaved = false;

	public static float hasteTimer = 300f;

	public static float hasteSwitchTimer = 0f;

	public static bool hasteShowing2 = false;

	public static bool hasteRedTriggered = false;

	public static float hasteWarningPopupTimer = 0f;

	public static bool rebootTriggered = false;

	private static GameObject hasteTimerGO = null;

	private static TMP_Text hasteTimerTxt = null;

	private static GameObject hasteOverlayGO = null;

	private static GameObject hasteWarningPanelGO = null;

	public static int nescafeExtraBsodas = 0;

	public static bool multiChasersSpawned = false;

	public static BaldiScript[] extraChasers = null;

	public static NotebookScript[] ransomNotebooks = null;

	public static Sprite[] ransomOrigSprites = null;

	public static bool[] ransomWasUp = null;

	public static bool[] ransomIsGlitched = null;

	public static float[] ransomGlitchTimeLeft = null;

	public static float ransomCycleTimer = 0f;

	public static bool ransomGlitchActive = false;

	public static bool ransomSpeedDoubled = false;

	public static float ransomSpeedBoostTimer = 0f;

	public static bool unknownTxtTriggered = false;

	public static bool unknownPhase2Triggered = false;

	public static bool unknownNextIsAmb2 = false;

	public static AudioSource unknownAmbienceSource = null;

	public static int optionsPage = 1;

	public static Sprite spNextPage = null;

	public static Sprite spPrevPage = null;

	public static Sprite spBookSoundOn = null;

	public static Sprite spBookSoundOff = null;

	public static Sprite spTitleSayfa2 = null;

	public static void OnMenuEnable(MenuController mc)
	{
		if (mc == null || mc.gameObject == null)
		{
			return;
		}
		string name = mc.gameObject.name;
		GameObject gameObject = FindTemplateBttn1();
		CleanStrayButtons(mc.transform);
		ReplaceCreditsText((mc.transform.parent != null) ? mc.transform.parent : mc.transform);
		if (name == "OptionsMenu" || name == "UISizeMenu")
		{
			optionsPage = 1;
			SetupOptionsScreen(mc.transform);
			return;
		}
		if (name == "MainMenu")
		{
			Transform transform = mc.transform.Find("Text (TMP) (1)");
			if (transform != null)
			{
				TMP_Text component = transform.GetComponent<TMP_Text>();
				if (component != null)
				{
					component.text = "V2.1";
				}
			}
			Transform transform2 = mc.transform.Find("Text (TMP) (2)");
			if (transform2 != null)
			{
				TMP_Text component2 = transform2.GetComponent<TMP_Text>();
				if (component2 != null)
				{
					component2.text = "Vacant Guy ve TGR yapımı bir mod";
				}
			}
			TMP_Text[] componentsInChildren = mc.GetComponentsInChildren<TMP_Text>(includeInactive: true);
			if (componentsInChildren == null)
			{
				return;
			}
			foreach (TMP_Text tMP_Text in componentsInChildren)
			{
				if (tMP_Text != null && !string.IsNullOrEmpty(tMP_Text.text))
				{
					if (tMP_Text.text.IndexOf("Vacant Guy", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						tMP_Text.text = "Vacant Guy ve TGR yapımı bir mod";
					}
					if (tMP_Text.text.IndexOf("v2.5", StringComparison.OrdinalIgnoreCase) >= 0 || tMP_Text.text == "2.5")
					{
						tMP_Text.text = "V2.1";
					}
				}
			}
			return;
		}
		if (name == "PlayMenu")
		{
			Transform transform3 = mc.transform.Find("Bttn1");
			if (transform3 != null)
			{
				Vector3 scale = new Vector3(0.55f, 0.6555f, 1f);
				Vector3 scale2 = new Vector3(0.777f, 0.777f, 0.777f);
				SetupSlotButton(mc.transform, transform3.gameObject, "BttnAntigravity", "Antigravity", "ANTIGRAVITY YAPIŞTIR Modu", new Color(0.2f, 1f, 1f, 1f), Color.white, new Vector2(-359f, 69.192f), scale);
				SetupSlotButton(mc.transform, transform3.gameObject, "BttnEvilAntigravity", "EvilAntigravity", "Evil Antigravity Modu", new Color(1f, 0.15f, 0.15f, 1f), new Color(1f, 0.35f, 0.35f, 1f), new Vector2(-212f, 69.192f), scale);
				SetupSlotButton(mc.transform, transform3.gameObject, "BttnHaste", "Haste", "ACELE ETMEN GEREK!", new Color(1f, 0.75f, 0.1f, 1f), new Color(0.45f, 0.25f, 0.05f, 1f), new Vector2(-65f, 69.192f), scale);
				SetupSlotButton(mc.transform, transform3.gameObject, "BttnYemicem", "Yemicem", "YA YEMİCEM Modu", new Color(1f, 0.25f, 0.35f, 1f), new Color(0.75f, 0.1f, 0.2f, 1f), new Vector2(82f, 69.192f), scale);
				SetupSlotButton(mc.transform, transform3.gameObject, "BttnKongo", "Kongo", "DEMOKRATİK KONGO MODU", new Color(0.25f, 0.85f, 1f, 1f), new Color(0f, 0.45f, 0.95f, 1f), new Vector2(229f, 69.192f), scale);
				transform3.gameObject.SetActive(value: false);
				Transform transform4 = mc.transform.Find("Bttn2");
				if (transform4 != null)
				{
					transform4.gameObject.SetActive(value: false);
				}
				Transform transform5 = mc.transform.Find("Bttn3");
				if (transform5 != null)
				{
					transform5.gameObject.SetActive(value: false);
				}
				Transform transform6 = mc.transform.Find("Bttn3 (1)");
				if (transform6 != null)
				{
					transform6.gameObject.SetActive(value: false);
				}
				Transform transform7 = mc.transform.Find("Image (5)");
				if (transform7 != null)
				{
					transform7.gameObject.SetActive(value: false);
				}
				Transform transform8 = mc.transform.Find("Button");
				if (transform8 != null)
				{
					transform8.gameObject.SetActive(value: true);
				}
				Sprite baldiSprite = GetBaldiSprite();
				SetupSlotImage(mc.transform, "Image", baldiSprite, Color.white, new Vector2(-293.15f, 125f), new Vector2(150f, 150f), scale2);
				SetupSlotImage(mc.transform, "Image (1)", baldiSprite, new Color(1f, 0.35f, 0.35f, 1f), new Vector2(-146.15f, 125f), new Vector2(150f, 150f), scale2);
				SetupSlotImage(mc.transform, "Image (2)", GetHasteSprite(useHaste2: false), Color.white, new Vector2(0.85f, 125f), new Vector2(130f, 130f), scale2);
				SetupSlotImage(mc.transform, "Image (3)", GetLGSprite(), Color.white, new Vector2(147.85f, 125f), new Vector2(130f, 130f), scale2);
				SetupSlotImage(mc.transform, "Image (4)", GetCongoSprite(), Color.white, new Vector2(294.85f, 125f), new Vector2(145f, 130f), scale2);
			}
		}
		if (name == "PlayMenu2")
		{
			Transform transform9 = mc.transform.Find("Bttn1");
			if (transform9 != null)
			{
				transform9.gameObject.SetActive(value: false);
			}
			Transform transform4 = mc.transform.Find("Bttn2");
			if (transform4 != null)
			{
				transform4.gameObject.SetActive(value: false);
			}
			Transform transform10 = mc.transform.Find("Bttn1 (1)");
			if (transform10 != null)
			{
				transform10.gameObject.SetActive(value: false);
			}
			Transform transform11 = mc.transform.Find("Bttn2 (1)");
			if (transform11 != null)
			{
				transform11.gameObject.SetActive(value: false);
			}
			GameObject gameObject2 = ((transform9 != null) ? transform9.gameObject : gameObject);
			if (gameObject2 != null)
			{
				Vector3 scale = new Vector3(0.48f, 0.62f, 1f);
				Vector3 scale2 = new Vector3(0.75f, 0.75f, 0.75f);
				SetupSlotButton(mc.transform, gameObject2, "BttnExtra1", "ExtraFreeRoam", "1. SERBEST GEZİM", new Color(0.3f, 1f, 0.5f, 1f), new Color(0.05f, 0.45f, 0.2f, 1f), new Vector2(-380f, 69.192f), scale);
				SetupSlotButton(mc.transform, gameObject2, "BttnExtra2", "ExtraNescafe", "2. 3'Ü NESCAFE Modu", new Color(1f, 0.85f, 0.3f, 1f), new Color(0.55f, 0.25f, 0.05f, 1f), new Vector2(-254f, 69.192f), scale);
				SetupSlotButton(mc.transform, gameObject2, "BttnExtra3", "ExtraAyoChill", "3. AYO CHILL MODU", new Color(0.2f, 0.95f, 1f, 1f), new Color(0.1f, 0.35f, 0.7f, 1f), new Vector2(-128f, 69.192f), scale);
				SetupSlotButton(mc.transform, gameObject2, "BttnExtra4", "ExtraTost", "4. LAN BOL YAĞLI TOST", new Color(1f, 0.75f, 0.2f, 1f), new Color(0.6f, 0.3f, 0.05f, 1f), new Vector2(-2f, 69.192f), scale);
				SetupSlotButton(mc.transform, gameObject2, "BttnExtra5", "ExtraRansom", "5. RANSOM MODU", new Color(1f, 0.1f, 0.1f, 1f), new Color(0.45f, 0f, 0f, 1f), new Vector2(124f, 69.192f), scale);
				SetupSlotButton(mc.transform, gameObject2, "BttnExtra6", "ExtraUnknown", "6. UNKNOWN...", new Color(0.85f, 0.85f, 0.95f, 1f), new Color(0.12f, 0.12f, 0.18f, 1f), new Vector2(250f, 69.192f), scale);
				SetupSlotImage(mc.transform, "Image", GetBaldiSprite(), new Color(0.3f, 1f, 0.5f, 1f), new Vector2(-322f, 125f), new Vector2(128f, 128f), scale2);
				SetupSlotImage(mc.transform, "Image (1)", GetCongoSprite(), Color.white, new Vector2(-196f, 125f), new Vector2(128f, 120f), scale2);
				SetupSlotImage(mc.transform, "Image (2)", GetBodySprite(), Color.white, new Vector2(-70f, 125f), new Vector2(125f, 125f), scale2);
				SetupSlotImage(mc.transform, "Image (3)", GetVenomSprite(), Color.white, new Vector2(56f, 125f), new Vector2(125f, 135f), scale2);
				SetupSlotImage(mc.transform, "Image (4)", GetA90Sprite(), Color.white, new Vector2(182f, 125f), new Vector2(125f, 125f), scale2);
				SetupSlotImage(mc.transform, "Image (5)", GetUnknown1Sprite(), Color.white, new Vector2(308f, 125f), new Vector2(125f, 135f), scale2);
			}
		}
	}

	public static bool OnMouseEnter(MouseoverScript ms)
	{
		if (ms != null && ms.gameObject != null)
		{
			string name = ms.gameObject.name;
			int modeFromButtonName = GetModeFromButtonName(name, string.Empty);
			if (modeFromButtonName >= 1 && modeFromButtonName <= 11)
			{
				hoveredMode = modeFromButtonName;
				TMP_Text componentInChildren = ms.GetComponentInChildren<TMP_Text>();
				if (componentInChildren != null)
				{
					componentInChildren.fontStyle = FontStyles.Underline;
				}
				if (ms.transform.parent != null)
				{
					Transform transform = ms.transform.parent.Find("StoryText");
					if (transform != null)
					{
						TMP_Text component = transform.GetComponent<TMP_Text>();
						if (component != null)
						{
							if (hoveredMode == 1)
							{
								component.text = "ANTIGRAVITY YAPIŞTIR! Baldi'den bir tık hızlısın ve 1 BSODA ile başlarsın!";
							}
							else if (hoveredMode == 2)
							{
								component.text = "EVIL ANTIGRAVITY! Baldi senden daha hızlı! 1 BSODA ile başlarsın!";
							}
							else if (hoveredMode == 3)
							{
								component.text = "ACELE ETMEN GEREK! 5 dakikada 10 kitap topla! Hızın Baldi ile eşit! Süre biterse kırmızı kaos! Ölürsen telefon yeniden başlar (şaka)!";
							}
							else if (hoveredMode == 4)
							{
								component.text = "YA YEMİCEM MODU! LG peşinde ama hızı senden biraz daha yavaş! Her kitapta YA YEMİCEM sesi ve kırmızı titreyen yazı!";
							}
							else if (hoveredMode == 5)
							{
								component.text = "DEMOKRATİK KONGO MODU! Hızlı Kongo bayrağı peşinde! Her kitapta Kongo müziği ve mavi DEMOKRATIK KONGO yazısı!";
							}
							else if (hoveredMode == 6)
							{
								component.text = "SERBEST GEZİM! Kimse seni kovalamaz! Haritada hızlıca serbest gez, kitapları topla (yazı ve ses çıkmaz)!";
							}
							else if (hoveredMode == 7)
							{
								component.text = "3'Ü NESCAFE MODU! Antigravity Yapıştır, Evil Antigravity ve Demokratik Kongo dahil 5'i aynı anda peşinde! 5 BSODA ile başlarsın!";
							}
							else if (hoveredMode == 8)
							{
								component.text = "AYO CHILL MODU! Senin hızın da Baldi'nin hızı da AŞIRI HIZLI! body.png seni ayo-chill sesiyle kovalıyor!";
							}
							else if (hoveredMode == 9)
							{
								component.text = "LAN BOL YAĞLI TOST MODU! Venom peşinde! Her kitapta Lan Bol Yağlı Ekmek sesi çalar!";
							}
							else if (hoveredMode == 10)
							{
								component.text = "RANSOM MODU! A90 peşinde, hızınız eşit! Bazı kitaplar 5 saniye bozulup Ransomstop olur; bozuk kitabı alırsan 10sn hızı 2 KATINA çıkar!";
							}
							else if (hoveredMode == 11)
							{
								component.text = "UNKNOWN... İlk 20 kitap aşırı yavaş, 20 kitaptan sonra dönüşüp AŞIRI HIZLANIR! Ölürsen UNKNOWN ekranı açılır!";
							}
						}
					}
				}
				return true;
			}
			if (name == "BttnOpenExtras" || name == "BttnCloseExtras")
			{
				hoveredMode = 0;
				TMP_Text componentInChildren = ms.GetComponentInChildren<TMP_Text>();
				if (componentInChildren != null)
				{
					componentInChildren.fontStyle = FontStyles.Underline;
				}
				return true;
			}
		}
		hoveredMode = 0;
		return false;
	}

	public static bool OnMouseLeave(MouseoverScript ms)
	{
		if (Input.touchCount > 0 && ms != null && GetModeFromButtonName(ms.gameObject.name, string.Empty) > 0)
		{
			return true;
		}
		if (ms != null && ms.gameObject != null)
		{
			string name = ms.gameObject.name;
			int modeFromButtonName = GetModeFromButtonName(name, string.Empty);
			if ((modeFromButtonName >= 1 && modeFromButtonName <= 11) || name == "BttnOpenExtras" || name == "BttnCloseExtras")
			{
				hoveredMode = 0;
				TMP_Text componentInChildren = ms.GetComponentInChildren<TMP_Text>();
				if (componentInChildren != null)
				{
					componentInChildren.fontStyle = FontStyles.Normal;
				}
				if (ms.transform.parent != null)
				{
					Transform transform = ms.transform.parent.Find("StoryText");
					if (transform != null)
					{
						TMP_Text component = transform.GetComponent<TMP_Text>();
						if (component != null)
						{
							component.text = string.Empty;
						}
					}
				}
				return true;
			}
		}
		return false;
	}

	public static bool OnStartGame(StartButton sb)
	{
		if (sb != null && sb.gameObject != null)
		{
			if (sb.TargetScene == "OpenExtras" || sb.gameObject.name == "BttnOpenExtras")
			{
				GameObject gameObject = FindMenuByName("PlayMenu2");
				if (gameObject != null)
				{
					GameObject gameObject2 = FindMenuByName("MainMenu");
					GameObject gameObject3 = FindMenuByName("MenuMenu");
					GameObject gameObject4 = FindMenuByName("PlayMenu");
					if (gameObject2 != null)
					{
						gameObject2.SetActive(value: false);
					}
					if (gameObject3 != null)
					{
						gameObject3.SetActive(value: false);
					}
					if (gameObject4 != null)
					{
						gameObject4.SetActive(value: false);
					}
					gameObject.SetActive(value: true);
					MenuController component = gameObject.GetComponent<MenuController>();
					if (component != null)
					{
						OnMenuEnable(component);
					}
				}
				return true;
			}
			if (sb.TargetScene == "CloseExtras" || sb.gameObject.name == "BttnCloseExtras")
			{
				GameObject gameObject2 = FindMenuByName("MainMenu");
				GameObject gameObject = FindMenuByName("PlayMenu2");
				if (gameObject2 != null)
				{
					gameObject2.SetActive(value: true);
				}
				if (gameObject != null)
				{
					gameObject.SetActive(value: false);
				}
				return true;
			}
		}
		int modeFromButtonName = sb != null ? GetModeFromButtonName(sb.gameObject.name, sb.TargetScene) : 0;
		if (modeFromButtonName == 0)
		{
			modeFromButtonName = hoveredMode;
		}
		if (modeFromButtonName == 0 && EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
		{
			string name = EventSystem.current.currentSelectedGameObject.name;
			modeFromButtonName = GetModeFromButtonName(name, string.Empty);
		}
		if (modeFromButtonName >= 1 && modeFromButtonName <= 11)
		{
			PlayerPrefs.SetInt("AntigravityMode", modeFromButtonName);
			PlayerPrefs.SetString("CurrentMode", "story");
			SceneManager.LoadSceneAsync("School");
			return true;
		}
		PlayerPrefs.SetInt("AntigravityMode", 0);
		return false;
	}

	public static void OnGameStart(GameControllerScript gc)
	{
		EnsureSceneHook();
		int num = PlayerPrefs.GetInt("AntigravityMode");
		hasteTimer = 300f;
		hasteSwitchTimer = 0f;
		hasteShowing2 = false;
		hasteRedTriggered = false;
		hasteWarningPopupTimer = 0f;
		rebootTriggered = false;
		hasteTimerGO = null;
		hasteTimerTxt = null;
		hasteOverlayGO = null;
		hasteWarningPanelGO = null;
		activeTfo = null;
		activeTfoPosSaved = false;
		nescafeExtraBsodas = 0;
		multiChasersSpawned = false;
		extraChasers = null;
		ransomNotebooks = null;
		ransomOrigSprites = null;
		ransomWasUp = null;
		ransomIsGlitched = null;
		ransomGlitchTimeLeft = null;
		ransomCycleTimer = 0f;
		ransomGlitchActive = false;
		ransomSpeedDoubled = false;
		ransomSpeedBoostTimer = 0f;
		unknownTxtTriggered = false;
		unknownPhase2Triggered = false;
		unknownNextIsAmb2 = false;
		unknownAmbienceSource = null;
		switch (num)
		{
		case 6:
			if (!(gc != null))
			{
				break;
			}
			if (gc.baldiTutor != null)
			{
				for (int i = 0; i < gc.baldiTutor.Length; i++)
				{
					if (gc.baldiTutor[i] != null)
					{
						gc.baldiTutor[i].SetActive(value: false);
					}
				}
			}
			if (gc.baldi != null)
			{
				for (int i = 0; i < gc.baldi.Length; i++)
				{
					if (gc.baldi[i] != null)
					{
						gc.baldi[i].SetActive(value: false);
					}
				}
			}
			if (gc.principal != null)
			{
				gc.principal.SetActive(value: false);
			}
			if (gc.crafters != null)
			{
				gc.crafters.SetActive(value: false);
			}
			if (gc.playtime != null)
			{
				gc.playtime.SetActive(value: false);
			}
			if (gc.gottaSweep != null)
			{
				gc.gottaSweep.SetActive(value: false);
			}
			if (gc.bully != null)
			{
				gc.bully.SetActive(value: false);
			}
			if (gc.firstPrize != null)
			{
				gc.firstPrize.SetActive(value: false);
			}
			break;
		case 7:
			if (gc != null)
			{
				gc.CollectItem(4);
				gc.CollectItem(4);
				gc.CollectItem(4);
				nescafeExtraBsodas = 2;
			}
			ApplyBaldiVisuals((gc != null) ? gc.baldiScrpt : null, gc, num);
			break;
		case 11:
			if (gc != null)
			{
				gc.CollectItem(4);
				AudioClip ambiance1Clip = GetAmbiance1Clip();
				AudioClip ambiance2Clip = GetAmbiance2Clip();
				AudioClip unknownTransformClip = GetUnknownTransformClip();
				if (unknownTransformClip != null)
				{
					gc.aud_AllNotebooks = unknownTransformClip;
				}
				AmbienceScript ambienceScript = UnityEngine.Object.FindObjectOfType<AmbienceScript>();
				if (ambienceScript != null && ambiance1Clip != null && ambiance2Clip != null)
				{
					ambienceScript.sounds = new AudioClip[2] { ambiance1Clip, ambiance2Clip };
				}
				if (gc.schoolMusic != null)
				{
					gc.schoolMusic.Stop();
					gc.schoolMusic.volume = 0f;
				}
				if (gc.chaseMusic != null)
				{
					gc.chaseMusic.Stop();
					gc.chaseMusic.volume = 0f;
				}
				unknownAmbienceSource = gc.gameObject.AddComponent<AudioSource>();
				unknownAmbienceSource.spatialBlend = 0f;
				unknownAmbienceSource.volume = 0.9f;
				unknownAmbienceSource.loop = false;
				if (ambiance1Clip != null)
				{
					unknownAmbienceSource.clip = ambiance1Clip;
					unknownAmbienceSource.Play();
					unknownNextIsAmb2 = true;
				}
			}
			ApplyBaldiVisuals((gc != null) ? gc.baldiScrpt : null, gc, num);
			break;
		default:
			if (num != 10)
			{
				if (num == 3)
				{
					ApplyBaldiVisuals((gc != null) ? gc.baldiScrpt : null, gc, num);
				}
				break;
			}
			goto case 1;
		case 1:
		case 2:
		case 4:
		case 5:
		case 8:
		case 9:
			if (gc != null)
			{
				gc.CollectItem(4);
			}
			ApplyBaldiVisuals((gc != null) ? gc.baldiScrpt : null, gc, num);
			break;
		}
	}

	public static void ApplyAntigravityText(TextFadeOut tfo)
	{
		int num = PlayerPrefs.GetInt("AntigravityMode");
		if (!(tfo != null))
		{
			return;
		}
		if (tfo.text == null)
		{
			tfo.text = tfo.GetComponent<TMP_Text>();
		}
		if (!(tfo.text != null))
		{
			return;
		}
		switch (num)
		{
		case 1:
			tfo.text.text = "ANTIGRAVITY YAPIŞTIR";
			break;
		case 2:
			tfo.text.text = "EVIL ANTIGRAVITY";
			SetTfoColor(tfo, new Color(1f, 0.1f, 0.1f, 1f));
			break;
		case 3:
			tfo.text.text = "ACELE ET!";
			SetTfoColor(tfo, new Color(1f, 0.6f, 0f, 1f));
			break;
		case 4:
			tfo.text.text = "YA YEMICEM";
			SetTfoColor(tfo, new Color(1f, 0.05f, 0.05f, 1f));
			activeTfo = tfo;
			if (tfo.text.rectTransform != null && !activeTfoPosSaved)
			{
				activeTfoBasePos = tfo.text.rectTransform.anchoredPosition;
				activeTfoPosSaved = true;
			}
			break;
		case 5:
			tfo.text.text = "DEMOKRATIK KONGO";
			SetTfoColor(tfo, new Color(0f, 0.5f, 1f, 1f));
			activeTfo = tfo;
			break;
		case 6:
			tfo.text.text = string.Empty;
			tfo.text.color = new Color(0f, 0f, 0f, 0f);
			activeTfo = tfo;
			break;
		case 7:
			tfo.text.text = "3'Ü 1 ARADA NESCAFE!";
			SetTfoColor(tfo, new Color(1f, 0.85f, 0.2f, 1f));
			activeTfo = tfo;
			break;
		case 8:
			tfo.text.text = "AYO CHILL!";
			SetTfoColor(tfo, new Color(0.2f, 0.95f, 1f, 1f));
			activeTfo = tfo;
			break;
		case 9:
			tfo.text.text = "LAN BOL YAĞLI TOST!";
			SetTfoColor(tfo, new Color(1f, 0.75f, 0.15f, 1f));
			activeTfo = tfo;
			break;
		case 10:
			tfo.text.text = "RANSOM";
			SetTfoColor(tfo, new Color(1f, 0f, 0f, 1f));
			activeTfo = tfo;
			break;
		case 11:
			tfo.text.text = "UNKNOWN...";
			SetTfoColor(tfo, new Color(0.85f, 0.85f, 0.95f, 1f));
			activeTfo = tfo;
			break;
		}
	}

	public static void OnPlayerUpdate(PlayerScript ps)
	{
		int num = PlayerPrefs.GetInt("AntigravityMode");
		if (num < 1 || num > 11 || !(ps != null))
		{
			return;
		}
		if (PlayerPrefs.GetInt("BookSoundEnabled", 1) != 1)
		{
			try
			{
				NotebookScript[] array = Resources.FindObjectsOfTypeAll<NotebookScript>();
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] != null)
						{
							if (array[i].textSource != null)
							{
								array[i].textSource.mute = true;
								array[i].textSource.volume = 0f;
								array[i].textSource.clip = null;
							}
							if (array[i].audioDevice != null)
							{
								array[i].audioDevice.mute = true;
								array[i].audioDevice.volume = 0f;
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}
		BaldiScript baldiScript = null;
		if (ps.gc != null && ps.gc.baldiScrpt != null)
		{
			baldiScript = ps.gc.baldiScrpt;
		}
		else if (ps.baldi != null)
		{
			baldiScript = ps.baldi;
		}
		if (num == 3 && ps.gameOver)
		{
			TriggerPcRestart();
			return;
		}
		if (num == 11 && ps.gameOver)
		{
			TriggerUnknownDesktopTxt();
			return;
		}
		switch (num)
		{
		case 1:
		{
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			float num3 = ((baldiScript != null && baldiScript.speed > 0f) ? baldiScript.speed : 80f);
			ps.walkSpeed = num3 + 5f;
			ps.runSpeed = num3 + 15f;
			break;
		}
		case 2:
		{
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			if (baldiScript != null && baldiScript.speed < 120f)
			{
				baldiScript.speed = 120f;
			}
			float num3 = ((baldiScript != null && baldiScript.speed > 0f) ? baldiScript.speed : 120f);
			ps.walkSpeed = num3 - 25f;
			ps.runSpeed = num3 - 12f;
			break;
		}
		case 3:
			hasteSwitchTimer += Time.deltaTime;
			if (!hasteShowing2)
			{
				if (hasteSwitchTimer >= 3.5f)
				{
					hasteShowing2 = true;
					hasteSwitchTimer = 0f;
				}
			}
			else if (hasteSwitchTimer >= 1.2f)
			{
				hasteShowing2 = false;
				hasteSwitchTimer = 0f;
			}
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			ps.runSpeed = (ps.walkSpeed = ((baldiScript != null && baldiScript.speed > 0f) ? baldiScript.speed : 80f));
			if (ps.gc != null && ps.gc.notebookCount != null)
			{
				ps.gc.notebookCount.text = ps.gc.notebooks + "/10 KahretsinBooks";
				if (ps.gc.notebooks >= 10 && !ps.gc.finaleMode)
				{
					ps.gc.ActivateFinaleMode();
				}
			}
			SetupHasteTimerUI(ps.gc);
			if (hasteTimer > 0f)
			{
				hasteTimer -= Time.deltaTime;
				if (hasteTimer < 0f)
				{
					hasteTimer = 0f;
				}
			}
			if (hasteTimerTxt != null)
			{
				int num4 = Mathf.FloorToInt(hasteTimer / 60f);
				int num5 = Mathf.FloorToInt(hasteTimer % 60f);
				hasteTimerTxt.text = $"SÜRE: {num4:D2}:{num5:D2}";
				if (hasteTimer > 120f)
				{
					hasteTimerTxt.color = Color.green;
				}
				else if (hasteTimer > 60f)
				{
					hasteTimerTxt.color = Color.yellow;
				}
				else
				{
					float t = Mathf.PingPong(Time.time * 3f, 1f);
					hasteTimerTxt.color = Color.Lerp(Color.red, Color.white, t);
				}
			}
			if (!(hasteTimer <= 0f))
			{
				break;
			}
			if (!hasteRedTriggered)
			{
				hasteRedTriggered = true;
				RenderSettings.ambientLight = Color.red;
				RenderSettings.fog = true;
				RenderSettings.fogColor = Color.red;
				RenderSettings.fogDensity = 0.07f;
				if (Camera.main != null)
				{
					Camera.main.backgroundColor = Color.red;
				}
				SetupHasteRedOverlay(ps.gc);
				SetupHasteWarningPanel(ps.gc);
				SpawnNativeWarningBox("SÜRE DOLDU! ACELE ETMEDİN!\n\nBALDİ KAÇMANA İZİN VERMEYECEK!", "ACELE ETMEN GEREK!");
			}
			if (baldiScript != null && baldiScript.speed < 130f)
			{
				baldiScript.speed = 130f;
			}
			hasteWarningPopupTimer += Time.deltaTime;
			if (hasteWarningPopupTimer >= 4.5f)
			{
				hasteWarningPopupTimer = 0f;
				SpawnNativeWarningBox("UYARI: SİSTEM ÇÖKÜYOR!\n\nBALDİ YAKLAŞTI! ÖLÜRSEN TELEFON KAPANACAK!", "KRİTİK HATA");
			}
			break;
		case 4:
		{
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			if (baldiScript != null && baldiScript.canChase)
			{
				ps.walkSpeed = 55f;
				ps.runSpeed = 75f;
				if (baldiScript.speed > 45f)
				{
					baldiScript.speed = 45f;
				}
			}
			if (!(activeTfo != null) || !(activeTfo.text != null))
			{
				break;
			}
			activeTfo.text.text = "YA YEMICEM";
			activeTfo.text.color = new Color(1f, 0.05f, 0.05f, activeTfo.text.color.a);
			RectTransform rectTransform = activeTfo.text.rectTransform;
			if (rectTransform != null)
			{
				if (!activeTfoPosSaved)
				{
					activeTfoBasePos = rectTransform.anchoredPosition;
					activeTfoPosSaved = true;
				}
				if (activeTfo.text.color.a > 0.01f)
				{
					rectTransform.anchoredPosition = activeTfoBasePos + new Vector2(UnityEngine.Random.Range(-12f, 12f), UnityEngine.Random.Range(-12f, 12f));
				}
				else
				{
					rectTransform.anchoredPosition = activeTfoBasePos;
				}
			}
			break;
		}
		case 5:
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			if (baldiScript != null && baldiScript.speed < 120f)
			{
				baldiScript.speed = 120f;
			}
			ps.walkSpeed = 95f;
			ps.runSpeed = 112f;
			if (activeTfo != null && activeTfo.text != null)
			{
				activeTfo.text.text = "DEMOKRATIK KONGO";
				activeTfo.text.color = new Color(0f, 0.5f, 1f, activeTfo.text.color.a);
			}
			break;
		case 6:
			ps.walkSpeed = 110f;
			ps.runSpeed = 145f;
			if (baldiScript != null)
			{
				baldiScript.canChase = false;
				baldiScript.speed = 0f;
				if (baldiScript.gameObject.activeSelf)
				{
					baldiScript.gameObject.SetActive(value: false);
				}
			}
			if (ps.gc != null)
			{
				if (ps.gc.baldiTutor != null)
				{
					for (int j = 0; j < ps.gc.baldiTutor.Length; j++)
					{
						if (ps.gc.baldiTutor[j] != null && ps.gc.baldiTutor[j].activeSelf)
						{
							ps.gc.baldiTutor[j].SetActive(value: false);
						}
					}
				}
				if (ps.gc.chaseMusic != null && ps.gc.chaseMusic.isPlaying)
				{
					ps.gc.chaseMusic.Stop();
				}
			}
			if (activeTfo != null && activeTfo.text != null)
			{
				activeTfo.text.text = string.Empty;
				activeTfo.text.color = new Color(0f, 0f, 0f, 0f);
			}
			break;
		case 7:
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			ps.walkSpeed = 96f;
			ps.runSpeed = 115f;
			if (nescafeExtraBsodas > 0 && ps.gc != null && ps.gc.item != null)
			{
				for (int j = 0; j < ps.gc.item.Length; j++)
				{
					if (ps.gc.item[j] == 0 && nescafeExtraBsodas > 0)
					{
						ps.gc.CollectItem(4);
						nescafeExtraBsodas--;
						break;
					}
				}
			}
			if (!(baldiScript != null) || !baldiScript.gameObject.activeInHierarchy || !baldiScript.canChase)
			{
				break;
			}
			if (!multiChasersSpawned)
			{
				multiChasersSpawned = true;
				extraChasers = new BaldiScript[4];
				Vector3[] array2 = new Vector3[4]
				{
					new Vector3(6f, 0f, 0f),
					new Vector3(-6f, 0f, 0f),
					new Vector3(0f, 0f, 6f),
					new Vector3(0f, 0f, -6f)
				};
				for (int j = 0; j < 4; j++)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(baldiScript.gameObject, baldiScript.transform.parent);
					gameObject.name = "ExtraBaldi_" + j;
					gameObject.transform.position = baldiScript.transform.position + array2[j];
					BaldiScript component = gameObject.GetComponent<BaldiScript>();
					if (component != null)
					{
						component.canChase = true;
						component.speed = 80f + (float)j * 4f;
						extraChasers[j] = component;
					}
				}
			}
			if (extraChasers == null)
			{
				break;
			}
			if (extraChasers.Length > 0 && extraChasers[0] != null)
			{
				extraChasers[0].canChase = true;
				if (extraChasers[0].speed < 88f)
				{
					extraChasers[0].speed = 88f;
				}
				ApplySpriteToBaldiInstance(extraChasers[0], GetBaldiSprite(), new Color(1f, 0.25f, 0.25f, 1f));
			}
			if (extraChasers.Length > 1 && extraChasers[1] != null)
			{
				extraChasers[1].canChase = true;
				if (extraChasers[1].speed < 92f)
				{
					extraChasers[1].speed = 92f;
				}
				ApplySpriteToBaldiInstance(extraChasers[1], GetCongoSprite(), Color.white);
			}
			if (extraChasers.Length > 2 && extraChasers[2] != null)
			{
				extraChasers[2].canChase = true;
				if (extraChasers[2].speed < 75f)
				{
					extraChasers[2].speed = 75f;
				}
				ApplySpriteToBaldiInstance(extraChasers[2], GetLGSprite(), Color.white);
			}
			if (extraChasers.Length > 3 && extraChasers[3] != null)
			{
				extraChasers[3].canChase = true;
				if (extraChasers[3].speed < 84f)
				{
					extraChasers[3].speed = 84f;
				}
				ApplySpriteToBaldiInstance(extraChasers[3], GetHasteSprite(useHaste2: false), Color.white);
			}
			break;
		case 8:
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			if (baldiScript != null && baldiScript.speed < 165f)
			{
				baldiScript.speed = 165f;
			}
			ps.walkSpeed = 160f;
			ps.runSpeed = 190f;
			break;
		case 9:
		{
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			float num3 = ((baldiScript != null && baldiScript.speed > 0f) ? baldiScript.speed : 80f);
			ps.walkSpeed = num3 + 5f;
			ps.runSpeed = num3 + 15f;
			break;
		}
		case 10:
		{
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			if (activeTfo != null && activeTfo.text != null)
			{
				activeTfo.text.color = new Color(1f, 0f, 0f, activeTfo.text.color.a);
			}
			if (ransomSpeedDoubled)
			{
				ransomSpeedBoostTimer -= Time.deltaTime;
				if (ransomSpeedBoostTimer <= 0f)
				{
					ransomSpeedBoostTimer = 0f;
					ransomSpeedDoubled = false;
				}
			}
			ps.walkSpeed = 80f;
			ps.runSpeed = 80f;
			if (baldiScript != null)
			{
				baldiScript.speed = (ransomSpeedDoubled ? 160f : 80f);
			}
			if (ransomNotebooks == null)
			{
				ransomNotebooks = UnityEngine.Object.FindObjectsOfType<NotebookScript>();
				if (ransomNotebooks != null)
				{
					int i = ransomNotebooks.Length;
					ransomOrigSprites = new Sprite[i];
					ransomWasUp = new bool[i];
					ransomIsGlitched = new bool[i];
					ransomGlitchTimeLeft = new float[i];
					for (int j = 0; j < i; j++)
					{
						if (ransomNotebooks[j] != null)
						{
							ransomWasUp[j] = ransomNotebooks[j].up;
							SpriteRenderer componentInChildren = ransomNotebooks[j].GetComponentInChildren<SpriteRenderer>(includeInactive: true);
							if (componentInChildren != null)
							{
								ransomOrigSprites[j] = componentInChildren.sprite;
							}
						}
					}
				}
			}
			if (ransomNotebooks == null)
			{
				break;
			}
			Sprite ransomStopSprite = GetRansomStopSprite();
			for (int j = 0; j < ransomNotebooks.Length; j++)
			{
				NotebookScript notebookScript = ransomNotebooks[j];
				if (!(notebookScript != null))
				{
					continue;
				}
				if (ransomWasUp[j] && !notebookScript.up)
				{
					ransomWasUp[j] = false;
					if (ransomIsGlitched[j])
					{
						ransomSpeedDoubled = true;
						ransomSpeedBoostTimer = 10f;
						if (baldiScript != null)
						{
							baldiScript.speed = 160f;
						}
						if (activeTfo != null && activeTfo.text != null)
						{
							activeTfo.text.text = "RANSOM (2X HIZ - 10SN!)";
						}
					}
				}
				else
				{
					ransomWasUp[j] = notebookScript.up;
				}
			}
			ransomCycleTimer += Time.deltaTime;
			if (!ransomGlitchActive)
			{
				if (!(ransomCycleTimer >= 4f))
				{
					break;
				}
				ransomGlitchActive = true;
				ransomCycleTimer = 0f;
				for (int j = 0; j < ransomNotebooks.Length; j++)
				{
					NotebookScript notebookScript = ransomNotebooks[j];
					if (!(notebookScript != null) || !notebookScript.up)
					{
						continue;
					}
					bool flag = UnityEngine.Random.Range(0, 100) < 55 || j % 2 == 0;
					ransomIsGlitched[j] = flag;
					if (flag)
					{
						bool flag2 = UnityEngine.Random.Range(0, 100) < 50;
						ransomGlitchTimeLeft[j] = (flag2 ? UnityEngine.Random.Range(2f, 3f) : 5f);
						if (ransomStopSprite != null)
						{
							SpriteRenderer componentInChildren = notebookScript.GetComponentInChildren<SpriteRenderer>(includeInactive: true);
							if (componentInChildren != null)
							{
								componentInChildren.sprite = ransomStopSprite;
							}
						}
					}
					else
					{
						ransomGlitchTimeLeft[j] = 0f;
					}
				}
				break;
			}
			if (ransomCycleTimer < 5f)
			{
				for (int j = 0; j < ransomNotebooks.Length; j++)
				{
					if (!ransomIsGlitched[j] || !(ransomNotebooks[j] != null) || !ransomNotebooks[j].up)
					{
						continue;
					}
					ransomGlitchTimeLeft[j] -= Time.deltaTime;
					if (ransomGlitchTimeLeft[j] <= 0f)
					{
						ransomIsGlitched[j] = false;
						if (ransomOrigSprites[j] != null)
						{
							SpriteRenderer componentInChildren = ransomNotebooks[j].GetComponentInChildren<SpriteRenderer>(includeInactive: true);
							if (componentInChildren != null)
							{
								componentInChildren.sprite = ransomOrigSprites[j];
							}
						}
					}
					else if (ransomStopSprite != null)
					{
						SpriteRenderer componentInChildren = ransomNotebooks[j].GetComponentInChildren<SpriteRenderer>(includeInactive: true);
						if (componentInChildren != null)
						{
							componentInChildren.sprite = ransomStopSprite;
						}
					}
				}
				break;
			}
			ransomGlitchActive = false;
			ransomCycleTimer = 0f;
			for (int j = 0; j < ransomNotebooks.Length; j++)
			{
				ransomIsGlitched[j] = false;
				ransomGlitchTimeLeft[j] = 0f;
				if (ransomNotebooks[j] != null && ransomOrigSprites[j] != null)
				{
					SpriteRenderer componentInChildren = ransomNotebooks[j].GetComponentInChildren<SpriteRenderer>(includeInactive: true);
					if (componentInChildren != null)
					{
						componentInChildren.sprite = ransomOrigSprites[j];
					}
				}
			}
			break;
		}
		case 11:
		{
			ApplyBaldiVisuals(baldiScript, ps.gc, num);
			int num2 = ((ps.gc != null) ? ps.gc.notebooks : 0);
			ps.walkSpeed = 80f;
			ps.runSpeed = 100f;
			if (num2 < 20)
			{
				if (baldiScript != null)
				{
					baldiScript.speed = 15f;
				}
			}
			else
			{
				if (baldiScript != null)
				{
					baldiScript.speed = 185f;
				}
				if (!unknownPhase2Triggered)
				{
					unknownPhase2Triggered = true;
					AudioClip unknownTransformClip = GetUnknownTransformClip();
					if (unknownAmbienceSource != null && unknownTransformClip != null)
					{
						unknownAmbienceSource.Stop();
						unknownAmbienceSource.volume = 1f;
						unknownAmbienceSource.clip = unknownTransformClip;
						unknownAmbienceSource.Play();
						unknownNextIsAmb2 = true;
					}
				}
			}
			if (!(ps.gc != null))
			{
				break;
			}
			if (ps.gc.schoolMusic != null && ps.gc.schoolMusic.isPlaying)
			{
				ps.gc.schoolMusic.Stop();
			}
			if (ps.gc.chaseMusic != null && ps.gc.chaseMusic.isPlaying)
			{
				ps.gc.chaseMusic.Stop();
			}
			if (unknownAmbienceSource == null)
			{
				unknownAmbienceSource = ps.gc.gameObject.AddComponent<AudioSource>();
				unknownAmbienceSource.spatialBlend = 0f;
				unknownAmbienceSource.volume = 0.9f;
				unknownAmbienceSource.loop = false;
			}
			if (!unknownAmbienceSource.isPlaying)
			{
				AudioClip audioClip = (unknownNextIsAmb2 ? GetAmbiance2Clip() : GetAmbiance1Clip());
				if (audioClip != null)
				{
					unknownAmbienceSource.clip = audioClip;
					unknownAmbienceSource.Play();
					unknownNextIsAmb2 = !unknownNextIsAmb2;
				}
			}
			break;
		}
		}
	}

	public static void OnNotebookStart(NotebookScript ns)
	{
		if (ns == null)
		{
			return;
		}
		if (PlayerPrefs.GetInt("BookSoundEnabled", 1) != 1)
		{
			if (ns.textSource != null)
			{
				ns.textSource.clip = null;
				ns.textSource.volume = 0f;
				ns.textSource.mute = true;
			}
			if (ns.audioDevice != null)
			{
				ns.audioDevice.mute = true;
				ns.audioDevice.volume = 0f;
			}
			return;
		}
		int num = PlayerPrefs.GetInt("AntigravityMode");
		if (num == 6)
		{
			if (ns.textSource != null)
			{
				ns.textSource.clip = null;
				ns.textSource.volume = 0f;
				ns.textSource.mute = true;
			}
			if (ns.introController != null && ns.introController.chaser != null)
			{
				ns.introController.chaser.color = new Color(1f, 1f, 1f, 0f);
			}
		}
		else
		{
			if (num < 1 || num > 11)
			{
				return;
			}
			if (ns.textSource != null)
			{
				AudioClip modeClip = GetModeClip(num);
				if (modeClip != null)
				{
					ns.textSource.clip = modeClip;
				}
			}
			if (!(ns.introController != null) || !(ns.introController.chaser != null))
			{
				return;
			}
			Sprite sprite = null;
			if (num == 1 || num == 2 || num == 7)
			{
				sprite = GetBaldiSprite();
			}
			else
			{
				switch (num)
				{
				case 3:
					sprite = GetHasteSprite(useHaste2: false);
					break;
				case 4:
					sprite = GetLGSprite();
					break;
				case 5:
					sprite = GetCongoSprite();
					break;
				case 8:
					sprite = GetBodySprite();
					break;
				case 9:
					sprite = GetVenomSprite();
					break;
				case 10:
					sprite = GetA90Sprite();
					break;
				case 11:
					sprite = GetUnknown1Sprite();
					break;
				}
			}
			if (sprite != null)
			{
				ns.introController.chaser.sprite = sprite;
				ns.introController.chaser.color = new Color(1f, 1f, 1f, 0f);
			}
		}
	}

	public static AudioClip LoadWavFile(string fileName, string clipName)
	{
		return Resources.Load<AudioClip>("Nescafe/" + fileName.Replace(".wav", ""));
	}

	public static AudioClip GetModeClip(int mode)
	{
		if (mode == 1 || mode == 7)
		{
			if (clipAntigravity == null)
			{
				clipAntigravity = LoadWavFile("recording1 (1).wav", "recording1_1");
			}
			return clipAntigravity;
		}
		switch (mode)
		{
		case 2:
			if (clipEvilAntigravity == null)
			{
				clipEvilAntigravity = LoadWavFile("recording1 (2).wav", "recording1_2");
			}
			return clipEvilAntigravity;
		case 4:
			if (clipYemicem == null)
			{
				clipYemicem = LoadWavFile("YA_YEMICEM.wav", "ya_yemicem");
			}
			return clipYemicem;
		case 5:
			if (clipKongo == null)
			{
				clipKongo = LoadWavFile("kongo.wav", "kongo");
			}
			return clipKongo;
		case 8:
			if (clipAyoChill == null)
			{
				clipAyoChill = LoadWavFile("ayo_chill.wav", "ayo_chill");
			}
			return clipAyoChill;
		case 9:
			if (clipLanBolYagli == null)
			{
				clipLanBolYagli = LoadWavFile("lanbolyagli.wav", "lanbolyagli");
			}
			return clipLanBolYagli;
		case 10:
			if (clipRansom == null)
			{
				clipRansom = LoadWavFile("ransom.wav", "ransom");
			}
			return clipRansom;
		case 11:
			if (clipEgeMode1 == null)
			{
				clipEgeMode1 = LoadWavFile("ege_mode1.wav", "ege_mode1");
			}
			return clipEgeMode1;
		default:
			return null;
		}
	}

	public static Sprite GetBaldiSprite()
	{
		if (baldiCustomSprite == null)
		{
			baldiCustomSprite = LoadPngSprite("Telefragger.png", 2.56f);
		}
		return baldiCustomSprite;
	}

	public static Sprite LoadPngSprite(string fileName, float targetWorldHeight)
	{
		Texture2D texture = Resources.Load<Texture2D>("Nescafe/" + fileName.Replace(".png", ""));
		if (texture == null)
		{
			Debug.LogError("Resim yok: " + fileName);
			return null;
		}
		float pixelsPerUnit = targetWorldHeight > 0f ? texture.height / targetWorldHeight : 100f;
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), pixelsPerUnit, 0, SpriteMeshType.FullRect);
		sprite.name = fileName;
		return sprite;
	}

	public static Sprite GetHasteSprite(bool useHaste2)
	{
		if (useHaste2)
		{
			if (spHaste2 == null)
			{
				spHaste2 = LoadPngSprite("Haste2.png", 2.56f);
			}
			if (spHaste2 != null)
			{
				return spHaste2;
			}
		}
		if (spHaste1 == null)
		{
			spHaste1 = LoadPngSprite("HASTE1.png", 2.56f);
		}
		return spHaste1;
	}

	public static void ApplyBaldiVisuals(BaldiScript b, GameControllerScript gc, int mode)
	{
		Sprite sprite = null;
		if (mode == 1 || mode == 2 || mode == 7)
		{
			sprite = GetBaldiSprite();
		}
		else
		{
			switch (mode)
			{
			case 3:
				sprite = GetHasteSprite(hasteShowing2);
				break;
			case 4:
				sprite = GetLGSprite();
				break;
			case 5:
				sprite = GetCongoSprite();
				break;
			case 8:
				sprite = GetBodySprite();
				break;
			case 9:
				sprite = GetVenomSprite();
				break;
			case 10:
				sprite = GetA90Sprite();
				break;
			case 11:
				if (gc != null && gc.notebooks >= 20)
				{
					sprite = GetUnknown2Sprite();
				}
				if (sprite == null)
				{
					sprite = GetUnknown1Sprite();
				}
				break;
			}
		}
		if (sprite == null)
		{
			return;
		}
		Color color = ((mode == 2) ? new Color(1f, 0.35f, 0.35f, 1f) : Color.white);
		if (gc != null)
		{
			gc.chaserSprite = sprite;
			if (gc.baldiSpriteRenderer != null)
			{
				gc.baldiSpriteRenderer.sprite = sprite;
				gc.baldiSpriteRenderer.color = color;
			}
			if (gc.baldiAnimator != null)
			{
				gc.baldiAnimator.enabled = false;
			}
			if (gc.baldiTutor != null)
			{
				for (int i = 0; i < gc.baldiTutor.Length; i++)
				{
					GameObject gameObject = gc.baldiTutor[i];
					if (!(gameObject != null))
					{
						continue;
					}
					Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
					if (componentInChildren != null)
					{
						componentInChildren.enabled = false;
					}
					SpriteRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						if (componentsInChildren[j] != null)
						{
							componentsInChildren[j].sprite = sprite;
							componentsInChildren[j].color = color;
						}
					}
				}
			}
			if (gc.baldi != null)
			{
				for (int i = 0; i < gc.baldi.Length; i++)
				{
					GameObject gameObject2 = gc.baldi[i];
					if (!(gameObject2 != null))
					{
						continue;
					}
					Animator componentInChildren = gameObject2.GetComponentInChildren<Animator>();
					if (componentInChildren != null)
					{
						componentInChildren.enabled = false;
					}
					SpriteRenderer[] componentsInChildren = gameObject2.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						if (componentsInChildren[j] != null)
						{
							componentsInChildren[j].sprite = sprite;
							componentsInChildren[j].color = color;
						}
					}
				}
			}
		}
		ApplySpriteToBaldiInstance(b, sprite, color);
	}

	public static void TriggerPcRestart()
	{
		if (rebootTriggered)
		{
			return;
		}
		rebootTriggered = true;
		// Telefon yeniden baslatilmaz, sadece yazisi cikar.
		NescafeScreen.Show("ACELE ETMEDİN!\n\nTELEFON 5 SANİYE İÇİNDE YENİDEN BAŞLATILIYOR...", 30f, Color.white, new Color(0f, 0.25f, 0.75f, 1f), 5f, false, null);
	}

	private static void SpawnNativeWarningBox(string text, string title)
	{
		NescafeScreen.Show("<b>" + title + "</b>\n" + text.Replace("\n\n", "\n"), 17f, Color.white, new Color(0.35f, 0f, 0f, 0.8f), 2f, true, null);
	}

	private static void SetupHasteTimerUI(GameControllerScript gc)
	{
		if (hasteTimerGO != null || gc == null || gc.notebookCount == null)
		{
			return;
		}
		try
		{
			hasteTimerGO = UnityEngine.Object.Instantiate(gc.notebookCount.gameObject, gc.notebookCount.transform.parent);
			hasteTimerGO.name = "HasteTimerText";
			hasteTimerTxt = hasteTimerGO.GetComponent<TMP_Text>();
			RectTransform component = hasteTimerGO.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchorMin = new Vector2(0.5f, 1f);
				component.anchorMax = new Vector2(0.5f, 1f);
				component.pivot = new Vector2(0.5f, 1f);
				component.anchoredPosition = new Vector2(125f, 48f);
				component.sizeDelta = new Vector2(300f, 60f);
			}
			if (hasteTimerTxt != null)
			{
				hasteTimerTxt.alignment = TextAlignmentOptions.Center;
				hasteTimerTxt.fontSize = 32f;
				hasteTimerTxt.color = Color.white;
			}
		}
		catch (Exception)
		{
		}
	}

	private static void SetupHasteRedOverlay(GameControllerScript gc)
	{
		if (hasteOverlayGO != null || gc == null || gc.notebookCount == null)
		{
			return;
		}
		try
		{
			Canvas componentInParent = gc.notebookCount.GetComponentInParent<Canvas>();
			if (componentInParent != null)
			{
				hasteOverlayGO = new GameObject("HasteRedOverlay");
				hasteOverlayGO.transform.SetParent(componentInParent.transform, worldPositionStays: false);
				hasteOverlayGO.transform.SetAsFirstSibling();
				RectTransform rectTransform = hasteOverlayGO.AddComponent<RectTransform>();
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.sizeDelta = Vector2.zero;
				Image image = hasteOverlayGO.AddComponent<Image>();
				image.color = new Color(1f, 0f, 0f, 0.42f);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void SetupHasteWarningPanel(GameControllerScript gc)
	{
		if (hasteWarningPanelGO != null || gc == null || gc.notebookCount == null)
		{
			return;
		}
		try
		{
			Canvas componentInParent = gc.notebookCount.GetComponentInParent<Canvas>();
			if (componentInParent != null)
			{
				hasteWarningPanelGO = new GameObject("HasteWarningPanel");
				hasteWarningPanelGO.transform.SetParent(componentInParent.transform, worldPositionStays: false);
				hasteWarningPanelGO.transform.SetAsLastSibling();
				RectTransform rectTransform = hasteWarningPanelGO.AddComponent<RectTransform>();
				rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
				rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				rectTransform.anchoredPosition = new Vector2(0f, 60f);
				rectTransform.sizeDelta = new Vector2(520f, 160f);
				Image image = hasteWarningPanelGO.AddComponent<Image>();
				image.color = new Color(0.1f, 0f, 0f, 0.88f);
				GameObject gameObject = new GameObject("WarningText");
				gameObject.transform.SetParent(hasteWarningPanelGO.transform, worldPositionStays: false);
				RectTransform rectTransform2 = gameObject.AddComponent<RectTransform>();
				rectTransform2.anchorMin = Vector2.zero;
				rectTransform2.anchorMax = Vector2.one;
				rectTransform2.sizeDelta = Vector2.zero;
				TMP_Text tMP_Text = gameObject.AddComponent<TextMeshProUGUI>();
				tMP_Text.text = "KRİTİK UYARI!\nSÜRE DOLDU! ACELE ETMEDİN!\nBALDİ ÇILDIRDI - KAÇAMAZSIN!";
				tMP_Text.fontSize = 26f;
				tMP_Text.color = Color.red;
				tMP_Text.fontStyle = FontStyles.Bold;
				tMP_Text.alignment = TextAlignmentOptions.Center;
			}
		}
		catch (Exception)
		{
		}
	}

	public static Sprite GetLGSprite()
	{
		if (spLG == null)
		{
			spLG = LoadPngSprite("LG.png", 2.56f);
		}
		return spLG;
	}

	public static Sprite GetCongoSprite()
	{
		if (spCongo == null)
		{
			spCongo = LoadPngSprite("Congo.png", 2.56f);
		}
		return spCongo;
	}

	public static Sprite GetBodySprite()
	{
		if (spBody == null)
		{
			spBody = LoadPngSprite("body.png", 2.56f);
		}
		return spBody;
	}

	public static Sprite GetVenomSprite()
	{
		if (spVenom == null)
		{
			spVenom = LoadPngSprite("Venom.png", 2.56f);
		}
		return spVenom;
	}

	public static Sprite GetA90Sprite()
	{
		if (spA90 == null)
		{
			spA90 = LoadPngSprite("A90Crucifixion.png", 2.56f);
		}
		return spA90;
	}

	public static Sprite GetRansomStopSprite()
	{
		if (spRansomStop == null)
		{
			spRansomStop = LoadPngSprite("Ransomstop.png", 1.25f);
		}
		return spRansomStop;
	}

	public static void ApplySpriteToBaldiInstance(BaldiScript b, Sprite sp, Color tint)
	{
		if (b == null || sp == null)
		{
			return;
		}
		if (b.baldiAnimator != null)
		{
			b.baldiAnimator.enabled = false;
		}
		Animator componentInChildren = b.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
		}
		SpriteRenderer[] componentsInChildren = b.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null)
			{
				componentsInChildren[i].sprite = sp;
				componentsInChildren[i].color = tint;
			}
		}
		if (b.flash != null)
		{
			b.flash.sprite = sp;
		}
	}

	public static GameObject FindMenuByName(string targetName)
	{
		MenuController[] array = Resources.FindObjectsOfTypeAll<MenuController>();
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].gameObject != null && array[i].gameObject.name == targetName && array[i].gameObject.scene.IsValid())
				{
					return array[i].gameObject;
				}
			}
		}
		return null;
	}

	public static GameObject FindTemplateBttn1()
	{
		GameObject gameObject = FindMenuByName("PlayMenu");
		if (gameObject != null)
		{
			Transform transform = gameObject.transform.Find("Bttn1");
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		GameObject gameObject2 = FindMenuByName("PlayMenu2");
		if (gameObject2 != null)
		{
			Transform transform = gameObject2.transform.Find("Bttn1");
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	private static void SetupSlotButton(Transform parent, GameObject templateBtn, string btnName, string targetScene, string label, Color textColor, Color bgColor, Vector2 pos, Vector3 scale)
	{
		if (parent == null || templateBtn == null)
		{
			return;
		}
		Transform transform = parent.Find(btnName);
		GameObject gameObject = null;
		if (transform == null)
		{
			gameObject = UnityEngine.Object.Instantiate(templateBtn, parent);
			gameObject.name = btnName;
		}
		else
		{
			gameObject = transform.gameObject;
		}
		if (gameObject != null)
		{
			gameObject.SetActive(value: true);
			StartButton component = gameObject.GetComponent<StartButton>();
			if (component != null)
			{
				component.TargetScene = targetScene;
			}
			TMP_Text componentInChildren = gameObject.GetComponentInChildren<TMP_Text>();
			if (componentInChildren != null)
			{
				componentInChildren.text = label;
				componentInChildren.color = textColor;
			}
			Image component2 = gameObject.GetComponent<Image>();
			if (component2 != null)
			{
				component2.color = bgColor;
			}
			RectTransform component3 = gameObject.GetComponent<RectTransform>();
			if (component3 != null)
			{
				component3.anchoredPosition = pos;
				component3.localScale = scale;
			}
		}
	}

	private static void SetupSlotImage(Transform parent, string imgName, Sprite sp, Color tint, Vector2 pos, Vector2 size, Vector3 scale)
	{
		if (parent == null)
		{
			return;
		}
		Transform transform = parent.Find(imgName);
		if (transform == null)
		{
			Transform transform2 = parent.Find("Image");
			if (transform2 != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(transform2.gameObject, parent);
				gameObject.name = imgName;
				transform = gameObject.transform;
			}
		}
		if (!(transform != null))
		{
			return;
		}
		transform.gameObject.SetActive(value: true);
		RectTransform component = transform.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchoredPosition = pos;
			component.sizeDelta = size;
			component.localScale = scale;
		}
		Image component2 = transform.GetComponent<Image>();
		if (component2 != null)
		{
			if (sp != null)
			{
				component2.sprite = sp;
			}
			component2.preserveAspect = true;
			component2.color = tint;
			component2.enabled = true;
		}
	}

	public static int GetModeFromButtonName(string gName, string targetScene)
	{
		if (gName == "BttnAntigravity" || targetScene == "Antigravity")
		{
			return 1;
		}
		if (gName == "BttnEvilAntigravity" || targetScene == "EvilAntigravity")
		{
			return 2;
		}
		if (gName == "BttnHaste" || targetScene == "Haste")
		{
			return 3;
		}
		if (gName == "BttnYemicem" || targetScene == "Yemicem")
		{
			return 4;
		}
		if (gName == "BttnKongo" || targetScene == "Kongo")
		{
			return 5;
		}
		if (gName == "BttnExtra1" || targetScene == "ExtraFreeRoam")
		{
			return 6;
		}
		if (gName == "BttnExtra2" || targetScene == "ExtraNescafe")
		{
			return 7;
		}
		if (gName == "BttnExtra3" || targetScene == "ExtraAyoChill")
		{
			return 8;
		}
		if (gName == "BttnExtra4" || targetScene == "ExtraTost")
		{
			return 9;
		}
		if (gName == "BttnExtra5" || targetScene == "ExtraRansom")
		{
			return 10;
		}
		if (gName == "BttnExtra6" || targetScene == "ExtraUnknown")
		{
			return 11;
		}
		return 0;
	}

	private static void SetTfoColor(TextFadeOut tfo, Color col)
	{
		if (tfo == null)
		{
			return;
		}
		tfo.originalColor = col;
		if (tfo.text != null)
		{
			tfo.text.color = new Color(col.r, col.g, col.b, tfo.text.color.a);
		}
	}

	public static Sprite GetUnknown1Sprite()
	{
		if (spUnknown1 == null)
		{
			spUnknown1 = LoadPngSprite("unknown1.png", 2.56f);
		}
		return spUnknown1;
	}

	public static Sprite GetUnknown2Sprite()
	{
		if (spUnknown2 == null)
		{
			spUnknown2 = LoadPngSprite("unknown2.png", 2.56f);
		}
		return spUnknown2;
	}

	public static AudioClip GetAmbiance1Clip()
	{
		if (clipAmbiance1 == null)
		{
			clipAmbiance1 = LoadWavFile("ambiance1.wav", "ambiance1");
		}
		return clipAmbiance1;
	}

	public static AudioClip GetAmbiance2Clip()
	{
		if (clipAmbiance2 == null)
		{
			clipAmbiance2 = LoadWavFile("ambiance2.wav", "ambiance2");
		}
		return clipAmbiance2;
	}

	public static void TriggerUnknownDesktopTxt()
	{
		if (unknownTxtTriggered)
		{
			return;
		}
		unknownTxtTriggered = true;
		System.Text.StringBuilder builder = new System.Text.StringBuilder();
		for (int i = 0; i < 160; i++)
		{
			builder.Append("UNKNOWN//");
			if (i % 5 == 4)
			{
				builder.Append(' ');
			}
		}
		NescafeScreen.Show(builder.ToString(), 14f, Color.black, Color.white, 9f, false, LoadWavFile("omori_help_me.wav", "omori_help_me"));
	}

	public static AudioClip GetUnknownTransformClip()
	{
		if (clipUnknownTransform == null)
		{
			clipUnknownTransform = LoadWavFile("unknown_transform.wav", "unknown_transform");
		}
		return clipUnknownTransform;
	}

	public static AudioClip GetUnknownWinClip()
	{
		if (clipUnknownWin == null)
		{
			clipUnknownWin = LoadWavFile("unknown_win.wav", "unknown_win");
		}
		return clipUnknownWin;
	}

	public static void EnsureSceneHook()
	{
		if (!sceneHookRegistered)
		{
			sceneHookRegistered = true;
			SceneManager.sceneLoaded += OnSceneLoaded;
		}
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
	{
		try
		{
			int num = PlayerPrefs.GetInt("AntigravityMode");
			if (num != 11 || !(scene.name == "Results"))
			{
				return;
			}
			AudioSource[] array = UnityEngine.Object.FindObjectsOfType<AudioSource>();
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						array[i].Stop();
						array[i].mute = true;
					}
				}
			}
			AudioClip unknownWinClip = GetUnknownWinClip();
			if (unknownWinClip != null)
			{
				GameObject gameObject = new GameObject("UnknownWinAudio");
				AudioSource audioSource = gameObject.AddComponent<AudioSource>();
				audioSource.spatialBlend = 0f;
				audioSource.volume = 1f;
				audioSource.loop = false;
				audioSource.clip = unknownWinClip;
				audioSource.Play();
			}
		}
		catch (Exception)
		{
		}
	}

	public static void ApplyOptionsPage(Transform optionsScreen)
	{
		if (optionsScreen == null)
		{
			return;
		}
		bool flag = optionsPage == 2;
		string[] array = new string[6] { "TurnSlideImage", "ControlsButtonPC", "ControlsButtonMobile", "TurnSlider", "RumbleToggle", "AnalogToggle" };
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = optionsScreen.Find(array[i]);
			if (transform != null)
			{
				transform.gameObject.SetActive(!flag);
			}
		}
		Transform transform2 = optionsScreen.Find("NextPageButton");
		if (transform2 != null)
		{
			transform2.gameObject.SetActive(!flag);
			if (!flag)
			{
				transform2.SetAsLastSibling();
			}
		}
		Transform transform3 = optionsScreen.Find("Page2Group");
		if (transform3 != null)
		{
			transform3.gameObject.SetActive(flag);
			if (flag)
			{
				transform3.SetAsLastSibling();
				UpdateBookSoundButtonUI(transform3);
			}
		}
		Transform transform4 = optionsScreen.Find("BackButton");
		if (transform4 != null)
		{
			transform4.gameObject.SetActive(value: true);
			transform4.SetAsLastSibling();
		}
	}

	public static void SetupOptionsScreen(Transform optionsScreen)
	{
		if (optionsScreen == null)
		{
			return;
		}
		try
		{
			LoadAllMenuSprites();
			CreateSpriteButton(optionsScreen, "NextPageButton", spNextPage, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(250f, 15f), new Vector2(240f, 42f), OnNextPageClicked);
			Transform transform = optionsScreen.Find("Page2Group");
			GameObject gameObject;
			if (transform == null)
			{
				gameObject = new GameObject("Page2Group", typeof(RectTransform));
				gameObject.transform.SetParent(optionsScreen, worldPositionStays: false);
				RectTransform component = gameObject.GetComponent<RectTransform>();
				component.anchorMin = Vector2.zero;
				component.anchorMax = Vector2.one;
				component.offsetMin = Vector2.zero;
				component.offsetMax = Vector2.zero;
				component.localScale = Vector3.one;
			}
			else
			{
				gameObject = transform.gameObject;
			}
			Transform transform2 = gameObject.transform.Find("TitleImage");
			GameObject gameObject2;
			if (transform2 == null)
			{
				gameObject2 = new GameObject("TitleImage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
				gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			}
			else
			{
				gameObject2 = transform2.gameObject;
			}
			RectTransform component2 = gameObject2.GetComponent<RectTransform>();
			if (component2 != null)
			{
				component2.anchorMin = new Vector2(0.5f, 0.5f);
				component2.anchorMax = new Vector2(0.5f, 0.5f);
				component2.pivot = new Vector2(0.5f, 0.5f);
				component2.anchoredPosition = new Vector2(0f, 90f);
				component2.sizeDelta = new Vector2(260f, 51f);
				component2.localScale = Vector3.one;
			}
			Image component3 = gameObject2.GetComponent<Image>();
			if (component3 != null)
			{
				component3.sprite = spTitleSayfa2;
				component3.color = Color.white;
				component3.preserveAspect = true;
			}
			bool flag = PlayerPrefs.GetInt("BookSoundEnabled", 1) == 1;
			CreateSpriteButton(gameObject.transform, "BookSoundButton", flag ? spBookSoundOn : spBookSoundOff, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(360f, 50f), OnBookSoundClicked);
			CreateSpriteButton(gameObject.transform, "PrevPageButton", spPrevPage, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-250f, 15f), new Vector2(230f, 42f), OnPrevPageClicked);
			Transform transform3 = optionsScreen.Find("BackButton");
			if (transform3 != null)
			{
				Button component4 = transform3.GetComponent<Button>();
				if (component4 != null)
				{
					component4.onClick.RemoveListener(ResetOptionsPage);
					component4.onClick.AddListener(ResetOptionsPage);
				}
			}
			ApplyOptionsPage(optionsScreen);
		}
		catch (Exception ex)
		{
			ModLog("SetupOptionsScreen EX: " + ex);
		}
	}

	public static void ResetOptionsPage()
	{
		optionsPage = 1;
	}

	public static void SetupOptionsScreenButton(Transform optionsScreen)
	{
		SetupOptionsScreen(optionsScreen);
	}

	public static void CleanStrayButtons(Transform root)
	{
		try
		{
			GameObject gameObject = GameObject.Find("MainMenu");
			string[] array;
			if (gameObject != null)
			{
				array = new string[4] { "BookSoundButton_Main", "BookSoundButton", "NextPageButton", "Page2Group" };
				for (int i = 0; i < array.Length; i++)
				{
					Transform transform = gameObject.transform.Find(array[i]);
					if (transform != null)
					{
						UnityEngine.Object.Destroy(transform.gameObject);
					}
				}
			}
			GameObject gameObject2 = GameObject.Find("MenuMenu");
			if (!(gameObject2 != null))
			{
				return;
			}
			array = new string[4] { "BookSoundButton_Menu", "BookSoundButton", "NextPageButton", "Page2Group" };
			for (int i = 0; i < array.Length; i++)
			{
				Transform transform = gameObject2.transform.Find(array[i]);
				if (transform != null)
				{
					UnityEngine.Object.Destroy(transform.gameObject);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public static void ReplaceCreditsText(Transform root)
	{
		// Vacant Guy adi silinmiyor; menude iki yapimci da yaziyor.
	}

	public static void OnOptionsManagerUpdate(OptionsManager om)
	{
		if (Time.frameCount % 15 != 0)
		{
			return;
		}
		if (!(om == null))
		{
			SetupOptionsScreen(om.transform);
		}
	}

	public static void OnUiSettingsRestore(UiSettings us)
	{
		if (!(us == null))
		{
			SetupOptionsScreen(us.transform);
		}
	}

	public static void OnGlobalUpdate()
	{
		if (Time.frameCount % 15 != 0)
		{
			return;
		}
		try
		{
			GameObject gameObject = GameObject.Find("OptionsMenu");
			if (gameObject != null && gameObject.activeInHierarchy)
			{
				SetupOptionsScreen(gameObject.transform);
			}
			GameObject gameObject2 = GameObject.Find("UISizeMenu");
			if (gameObject2 != null && gameObject2.activeInHierarchy)
			{
				SetupOptionsScreen(gameObject2.transform);
			}
		}
		catch (Exception)
		{
		}
	}

	public static void OnMenuUpdate(MenuController mc)
	{
		if (Time.frameCount % 15 != 0)
		{
			return;
		}
		if (!(mc == null) && !(mc.gameObject == null))
		{
			CleanStrayButtons(mc.transform);
			ReplaceCreditsText((mc.transform.parent != null) ? mc.transform.parent : mc.transform);
			if (mc.gameObject.name == "OptionsMenu" || mc.gameObject.name == "UISizeMenu")
			{
				SetupOptionsScreen(mc.transform);
			}
		}
	}

	public static void UpdateBookSoundButtonUI(Transform p2Group)
	{
		if (p2Group == null)
		{
			return;
		}
		Transform transform = p2Group.Find("BookSoundButton");
		if (!(transform == null))
		{
			Image component = transform.GetComponent<Image>();
			if (component != null)
			{
				LoadAllMenuSprites();
				bool flag = PlayerPrefs.GetInt("BookSoundEnabled", 1) == 1;
				component.sprite = (flag ? spBookSoundOn : spBookSoundOff);
			}
		}
	}

	public static void ModLog(string msg)
	{
		Debug.LogWarning(msg);
	}

	public static Sprite LoadMenuSprite(string fileName)
	{
		Texture2D texture = Resources.Load<Texture2D>("Nescafe/" + fileName.Replace(".png", ""));
		if (texture == null)
		{
			Debug.LogError("Resim yok: " + fileName);
			return null;
		}
		return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
	}

	public static void LoadAllMenuSprites()
	{
		if (spNextPage == null)
		{
			spNextPage = LoadMenuSprite("btn_next_page.png");
		}
		if (spPrevPage == null)
		{
			spPrevPage = LoadMenuSprite("btn_prev_page.png");
		}
		if (spBookSoundOn == null)
		{
			spBookSoundOn = LoadMenuSprite("btn_booksound_on.png");
		}
		if (spBookSoundOff == null)
		{
			spBookSoundOff = LoadMenuSprite("btn_booksound_off.png");
		}
		if (spTitleSayfa2 == null)
		{
			spTitleSayfa2 = LoadMenuSprite("title_sayfa2.png");
		}
	}

	public static GameObject CreateSpriteButton(Transform parent, string name, Sprite sprite, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 size, UnityAction onClick)
	{
		Transform transform = parent.Find(name);
		GameObject gameObject;
		if (transform != null)
		{
			gameObject = transform.gameObject;
		}
		else
		{
			gameObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
			gameObject.transform.SetParent(parent, worldPositionStays: false);
		}
		gameObject.SetActive(value: true);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (component != null)
		{
			component.anchorMin = anchorMin;
			component.anchorMax = anchorMax;
			component.pivot = pivot;
			component.anchoredPosition = anchoredPos;
			component.sizeDelta = size;
			component.localScale = Vector3.one;
		}
		Image component2 = gameObject.GetComponent<Image>();
		if (component2 != null)
		{
			if (sprite != null)
			{
				component2.sprite = sprite;
			}
			component2.color = Color.white;
			component2.preserveAspect = true;
			component2.raycastTarget = true;
			component2.enabled = true;
		}
		Button button = gameObject.GetComponent<Button>();
		if (button == null)
		{
			button = gameObject.AddComponent<Button>();
		}
		button.onClick.RemoveAllListeners();
		if (onClick != null)
		{
			button.onClick.AddListener(onClick);
		}
		return gameObject;
	}

	public static void OnNextPageClicked()
	{
		try
		{
			optionsPage = 2;
			GameObject gameObject = GameObject.Find("OptionsMenu");
			if (gameObject != null)
			{
				ApplyOptionsPage(gameObject.transform);
			}
		}
		catch (Exception ex)
		{
			ModLog("OnNextPageClicked EX: " + ex);
		}
	}

	public static void OnPrevPageClicked()
	{
		try
		{
			optionsPage = 1;
			GameObject gameObject = GameObject.Find("OptionsMenu");
			if (gameObject != null)
			{
				ApplyOptionsPage(gameObject.transform);
			}
		}
		catch (Exception ex)
		{
			ModLog("OnPrevPageClicked EX: " + ex);
		}
	}

	public static void OnBookSoundClicked()
	{
		try
		{
			bool flag = PlayerPrefs.GetInt("BookSoundEnabled", 1) == 1;
			PlayerPrefs.SetInt("BookSoundEnabled", (!flag) ? 1 : 0);
			PlayerPrefs.Save();
			GameObject gameObject = GameObject.Find("OptionsMenu");
			if (gameObject != null)
			{
				Transform transform = gameObject.transform.Find("Page2Group");
				if (transform != null)
				{
					UpdateBookSoundButtonUI(transform);
				}
			}
		}
		catch (Exception ex)
		{
			ModLog("OnBookSoundClicked EX: " + ex);
		}
	}
}
