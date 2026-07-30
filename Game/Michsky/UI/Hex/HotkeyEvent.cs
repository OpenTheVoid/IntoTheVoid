// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HotkeyEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[AddComponentMenu("Hex UI/Input/Hotkey Event")]
public class HotkeyEvent : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler
{
  public HotkeyEvent.HotkeyType hotkeyType = HotkeyEvent.HotkeyType.Custom;
  public ControllerPreset controllerPreset;
  public InputAction hotkey;
  public string keyID = "Escape";
  public string hotkeyLabel = "Exit";
  [SerializeField]
  private GameObject iconParent;
  [SerializeField]
  private GameObject textParent;
  [SerializeField]
  private Image iconObj;
  [SerializeField]
  private TextMeshProUGUI labelObj;
  [SerializeField]
  private TextMeshProUGUI textObj;
  [SerializeField]
  private CanvasGroup normalCG;
  [SerializeField]
  private CanvasGroup highlightCG;
  public bool useSounds;
  public bool useLocalization = true;
  [Range(0.0f, 1f)]
  public float normalOpacity = 0.5f;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  public UnityEvent onHotkeyPress = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  private bool isInitialized;
  public bool useCooldown;
  public static bool isInCooldown;

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.Initialize();
    this.UpdateUI();
  }

  private void Update()
  {
    if (Application.isPlaying && this.hotkey.triggered && !this.useCooldown)
    {
      this.onHotkeyPress.Invoke();
    }
    else
    {
      if (!Application.isPlaying || !this.hotkey.triggered || !this.useCooldown || HotkeyEvent.isInCooldown)
        return;
      this.onHotkeyPress.Invoke();
      this.StopCoroutine("StartCooldown");
      this.StartCoroutine("StartCooldown");
    }
  }

  private void Initialize()
  {
    this.hotkey.Enable();
    if (this.hotkeyType == HotkeyEvent.HotkeyType.Dynamic && (Object) this.gameObject.GetComponent<Image>() == (Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    if ((Object) ControllerManager.instance != (Object) null && this.hotkeyType == HotkeyEvent.HotkeyType.Dynamic)
    {
      ControllerManager.instance.hotkeyObjects.Add(this);
      this.controllerPreset = ControllerManager.instance.currentControllerPreset;
    }
    if (this.useLocalization)
    {
      LocalizedObject localizedObject = this.gameObject.GetComponent<LocalizedObject>();
      if ((Object) localizedObject == (Object) null || !localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
      else if ((Object) localizedObject != (Object) null && !string.IsNullOrEmpty(localizedObject.localizationKey))
      {
        this.hotkeyLabel = localizedObject.GetKeyOutput(localizedObject.localizationKey);
        localizedObject.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
        {
          this.hotkeyLabel = localizedObject.GetKeyOutput(localizedObject.localizationKey);
          this.SetLabel(this.hotkeyLabel);
        }));
      }
    }
    if ((Object) UIManagerAudio.instance == (Object) null)
      this.useSounds = false;
    if (this.useSounds)
      this.onHotkeyPress.AddListener((UnityAction) (() => Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3")));
    this.isInitialized = true;
  }

  public void UpdateUI()
  {
    if (this.hotkeyType == HotkeyEvent.HotkeyType.Custom)
      return;
    if (this.hotkeyType == HotkeyEvent.HotkeyType.Dynamic)
    {
      if ((Object) this.controllerPreset == (Object) null)
        return;
      if ((Object) this.normalCG != (Object) null)
        this.normalCG.alpha = this.normalOpacity;
      if ((Object) this.highlightCG != (Object) null)
        this.highlightCG.alpha = 0.0f;
      bool flag = false;
      for (int index = 0; index < this.controllerPreset.items.Count; ++index)
      {
        if (this.controllerPreset.items[index].itemID == this.keyID)
        {
          flag = true;
          this.gameObject.SetActive(true);
          if ((Object) this.labelObj != (Object) null)
            this.labelObj.text = this.hotkeyLabel;
          if (this.controllerPreset.items[index].itemType == ControllerPreset.ItemType.Icon)
          {
            if ((Object) this.iconParent != (Object) null)
              this.iconParent.SetActive(true);
            if ((Object) this.textParent != (Object) null)
              this.textParent.SetActive(false);
            if ((Object) this.iconObj != (Object) null)
            {
              this.iconObj.sprite = this.controllerPreset.items[index].itemIcon;
              break;
            }
            break;
          }
          if (this.controllerPreset.items[index].itemType == ControllerPreset.ItemType.Text)
          {
            if ((Object) this.iconParent != (Object) null)
              this.iconParent.SetActive(false);
            if ((Object) this.textParent != (Object) null)
              this.textParent.SetActive(true);
            if ((Object) this.textObj != (Object) null)
            {
              this.textObj.text = this.controllerPreset.items[index].itemText;
              break;
            }
            break;
          }
          break;
        }
      }
      if (!flag)
        return;
    }
    if (this.gameObject.activeInHierarchy && Application.isPlaying)
    {
      this.StartCoroutine("LayoutFix");
    }
    else
    {
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
      if (!((Object) this.normalCG != (Object) null))
        return;
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.normalCG.GetComponent<RectTransform>());
    }
  }

  public void SetLabel(string value)
  {
    if ((Object) this.labelObj == (Object) null)
      return;
    this.labelObj.text = value;
    if (this.gameObject.activeInHierarchy)
    {
      this.StartCoroutine("LayoutFix");
    }
    else
    {
      if ((Object) this.normalCG != (Object) null)
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.normalCG.GetComponent<RectTransform>());
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
      LayoutRebuilder.ForceRebuildLayoutImmediate(this.transform.parent.GetComponent<RectTransform>());
    }
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    this.onHotkeyPress.Invoke();
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    if ((Object) this.normalCG == (Object) null || (Object) this.highlightCG == (Object) null || !this.gameObject.activeInHierarchy)
      return;
    this.StopCoroutine("SetHighlight");
    this.StartCoroutine("SetNormal");
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    this.onHover.Invoke();
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    if ((Object) this.normalCG == (Object) null || (Object) this.highlightCG == (Object) null)
      return;
    this.StopCoroutine("SetNormal");
    this.StartCoroutine("SetHighlight");
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    this.onLeave.Invoke();
    if ((Object) this.normalCG == (Object) null || (Object) this.highlightCG == (Object) null)
      return;
    this.StopCoroutine("SetHighlight");
    this.StartCoroutine("SetNormal");
  }

  private IEnumerator LayoutFix()
  {
    HotkeyEvent hotkeyEvent = this;
    yield return (object) new WaitForSecondsRealtime(0.025f);
    if ((Object) hotkeyEvent.normalCG != (Object) null)
      LayoutRebuilder.ForceRebuildLayoutImmediate(hotkeyEvent.normalCG.GetComponent<RectTransform>());
    LayoutRebuilder.ForceRebuildLayoutImmediate(hotkeyEvent.GetComponent<RectTransform>());
    LayoutRebuilder.ForceRebuildLayoutImmediate(hotkeyEvent.transform.parent.GetComponent<RectTransform>());
  }

  private IEnumerator SetNormal()
  {
    while ((double) this.normalCG.alpha > (double) this.normalOpacity)
    {
      this.normalCG.alpha -= Time.unscaledDeltaTime * this.fadingMultiplier;
      this.highlightCG.alpha -= Time.unscaledDeltaTime * this.fadingMultiplier;
      yield return (object) null;
    }
    this.normalCG.alpha = this.normalOpacity;
    this.highlightCG.alpha = 0.0f;
  }

  private IEnumerator SetHighlight()
  {
    while ((double) this.highlightCG.alpha < 0.99000000953674316)
    {
      this.normalCG.alpha += Time.unscaledDeltaTime * this.fadingMultiplier;
      this.highlightCG.alpha += Time.unscaledDeltaTime * this.fadingMultiplier;
      yield return (object) null;
    }
    this.normalCG.alpha = 1f;
    this.highlightCG.alpha = 1f;
  }

  private IEnumerator StartCooldown()
  {
    HotkeyEvent.isInCooldown = true;
    yield return (object) new WaitForSecondsRealtime(0.05f);
    HotkeyEvent.isInCooldown = false;
  }

  public enum HotkeyType
  {
    Dynamic,
    Custom,
  }
}
