// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.PanelButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.UI;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class PanelButton : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler
{
  public Sprite buttonIcon;
  public Sprite selectedIcon;
  public string buttonText = "Button";
  private UIButtonVoice voiceConfig;
  [SerializeField]
  private CanvasGroup disabledCG;
  [SerializeField]
  private CanvasGroup normalCG;
  [SerializeField]
  private CanvasGroup highlightCG;
  [SerializeField]
  private CanvasGroup selectCG;
  [SerializeField]
  private TextMeshProUGUI disabledTextObj;
  [SerializeField]
  private TextMeshProUGUI normalTextObj;
  [SerializeField]
  private TextMeshProUGUI highlightTextObj;
  [SerializeField]
  private TextMeshProUGUI selectTextObj;
  [SerializeField]
  private Image disabledImageObj;
  [SerializeField]
  private Image normalImageObj;
  [SerializeField]
  private Image highlightImageObj;
  [SerializeField]
  private Image selectedImageObj;
  [SerializeField]
  private GameObject seperator;
  public bool isInteractable = true;
  public bool isSelected;
  public bool useLocalization = true;
  public bool useCustomText;
  public bool useSeperator = true;
  public bool useUINavigation;
  public Navigation.Mode navigationMode = Navigation.Mode.Automatic;
  public GameObject selectOnUp;
  public GameObject selectOnDown;
  public GameObject selectOnLeft;
  public GameObject selectOnRight;
  public bool wrapAround;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  public UnityEvent onClick = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  public UnityEvent onSelect = new UnityEvent();
  private bool isInitialized;
  private Button targetButton;
  private LocalizedObject localizedObject;
  [HideInInspector]
  public PanelButtonDimmer dimmer;

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.Initialize();
    this.UpdateUI();
  }

  private void Initialize()
  {
    if (!Application.isPlaying)
      return;
    if (this.useUINavigation)
      this.AddUINavigation();
    if ((Object) this.gameObject.GetComponent<Image>() == (Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    if ((Object) this.disabledCG != (Object) null)
      this.disabledCG.alpha = 0.0f;
    if ((Object) this.normalCG != (Object) null)
      this.normalCG.alpha = 1f;
    if ((Object) this.highlightCG != (Object) null)
      this.highlightCG.alpha = 0.0f;
    if ((Object) this.selectCG != (Object) null)
      this.selectCG.alpha = 0.0f;
    if (this.useLocalization)
    {
      this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
      if ((Object) this.localizedObject == (Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
      else if (this.useLocalization && !string.IsNullOrEmpty(this.localizedObject.localizationKey))
      {
        this.buttonText = this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey);
        this.localizedObject.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
        {
          this.buttonText = this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey);
          this.UpdateUI();
        }));
      }
    }
    this.voiceConfig = this.transform.GetComponent<UIButtonVoice>();
    this.isInitialized = true;
  }

  public void SetButtonText(string newText)
  {
    this.buttonText = newText;
    if (this.useLocalization && (Object) this.localizedObject != (Object) null && this.localizedObject.CheckLocalizationStatus())
    {
      this.localizedObject.localizationKey = newText;
      this.buttonText = this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey);
    }
    this.UpdateUI();
  }

  public void IsInteractable(bool value)
  {
    this.isInteractable = value;
    if (!this.isInteractable)
    {
      this.StartCoroutine("SetDisabled");
    }
    else
    {
      if (!this.isInteractable || this.isSelected)
        return;
      this.StartCoroutine("SetNormal");
    }
  }

  public void AddUINavigation()
  {
    if ((Object) this.targetButton == (Object) null)
    {
      this.targetButton = this.gameObject.SafeAddComponent<Button>();
      this.targetButton.transition = Selectable.Transition.None;
    }
    Navigation navigation = new Navigation();
    navigation.mode = this.navigationMode;
    if (this.navigationMode == Navigation.Mode.Vertical || this.navigationMode == Navigation.Mode.Horizontal)
      navigation.wrapAround = this.wrapAround;
    else if (this.navigationMode == Navigation.Mode.Explicit)
    {
      this.StartCoroutine("InitUINavigation", (object) navigation);
      return;
    }
    this.targetButton.navigation = navigation;
  }

  public void DisableUINavigation()
  {
    if (!((Object) this.targetButton != (Object) null))
      return;
    this.targetButton.navigation = new Navigation()
    {
      mode = Navigation.Mode.None
    };
  }

  public void OnPointerClick(PointerEventData eventData) => this.InvokeOnClick();

  public void InvokeOnClick()
  {
    if (!this.isInteractable)
      return;
    if ((Object) this.voiceConfig != (Object) null)
      this.voiceConfig.PlayClickVoice();
    this.onClick.Invoke();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if ((Object) this.dimmer != (Object) null)
      this.dimmer.DimButtons(this);
    if (!this.isInteractable || this.isSelected)
      return;
    this.onHover.Invoke();
    this.StartCoroutine("SetHighlight");
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if ((Object) this.dimmer != (Object) null)
      this.dimmer.LitButtons();
    if (!this.isInteractable || this.isSelected)
      return;
    this.onLeave.Invoke();
    this.StartCoroutine("SetNormal");
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (!this.isInteractable || this.isSelected)
      return;
    this.StartCoroutine("SetHighlight");
  }

  public void OnDeselect(BaseEventData eventData)
  {
    if (!this.isInteractable || this.isSelected)
      return;
    this.StartCoroutine("SetNormal");
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (!this.isInteractable || this.isSelected)
      return;
    this.onClick.Invoke();
  }

  public void UpdateUI()
  {
    if (this.useSeperator && (Object) this.transform.parent != (Object) null && this.transform.GetSiblingIndex() != this.transform.parent.childCount - 1 && (Object) this.seperator != (Object) null)
      this.seperator.SetActive(true);
    else if ((Object) this.seperator != (Object) null)
      this.seperator.SetActive(false);
    if (this.useCustomText)
      return;
    if ((Object) this.disabledTextObj != (Object) null)
      this.disabledTextObj.text = this.buttonText;
    if ((Object) this.normalTextObj != (Object) null)
      this.normalTextObj.text = this.buttonText;
    if ((Object) this.highlightTextObj != (Object) null)
      this.highlightTextObj.text = this.buttonText;
    if ((Object) this.selectTextObj != (Object) null)
      this.selectTextObj.text = this.buttonText;
    if ((Object) this.disabledImageObj != (Object) null && (Object) this.buttonIcon != (Object) null)
      this.disabledImageObj.transform.parent.gameObject.SetActive(true);
    else if ((Object) this.disabledImageObj != (Object) null && (Object) this.buttonIcon == (Object) null)
      this.disabledImageObj.transform.parent.gameObject.SetActive(false);
    if ((Object) this.normalImageObj != (Object) null && (Object) this.buttonIcon != (Object) null)
      this.normalImageObj.transform.parent.gameObject.SetActive(true);
    else if ((Object) this.normalImageObj != (Object) null && (Object) this.buttonIcon == (Object) null)
      this.normalImageObj.transform.parent.gameObject.SetActive(false);
    if ((Object) this.highlightImageObj != (Object) null && (Object) this.buttonIcon != (Object) null)
      this.highlightImageObj.transform.parent.gameObject.SetActive(true);
    else if ((Object) this.highlightImageObj != (Object) null && (Object) this.buttonIcon == (Object) null)
      this.highlightImageObj.transform.parent.gameObject.SetActive(false);
    if ((Object) this.selectedImageObj != (Object) null && (Object) this.selectedIcon != (Object) null)
      this.selectedImageObj.transform.parent.gameObject.SetActive(true);
    else if ((Object) this.selectedImageObj != (Object) null && (Object) this.buttonIcon != (Object) null)
      this.selectedImageObj.transform.parent.gameObject.SetActive(true);
    else if ((Object) this.selectedImageObj != (Object) null && (Object) this.buttonIcon == (Object) null && (Object) this.selectedIcon == (Object) null)
      this.selectedImageObj.transform.parent.gameObject.SetActive(false);
    if (this.isSelected)
    {
      if ((Object) this.disabledCG != (Object) null)
        this.disabledCG.alpha = 0.0f;
      if ((Object) this.normalCG != (Object) null)
        this.normalCG.alpha = 0.0f;
      if ((Object) this.highlightCG != (Object) null)
        this.highlightCG.alpha = 0.0f;
      if ((Object) this.selectCG != (Object) null)
        this.selectCG.alpha = 1f;
    }
    else if (!this.isInteractable)
    {
      if ((Object) this.disabledCG != (Object) null)
        this.disabledCG.alpha = 1f;
      if ((Object) this.normalCG != (Object) null)
        this.normalCG.alpha = 0.0f;
      if ((Object) this.highlightCG != (Object) null)
        this.highlightCG.alpha = 0.0f;
      if ((Object) this.selectCG != (Object) null)
        this.selectCG.alpha = 0.0f;
    }
    LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
  }

  public void SetSelected(bool value)
  {
    this.isSelected = value;
    if ((Object) this.dimmer != (Object) null)
      this.dimmer.LitButtons(this);
    if (this.isSelected)
    {
      this.StartCoroutine("SetSelect");
      this.onSelect.Invoke();
    }
    else
      this.StartCoroutine("SetNormal");
  }

  private IEnumerator SetDisabled()
  {
    PanelButton panelButton = this;
    panelButton.StopCoroutine("SetNormal");
    panelButton.StopCoroutine("SetHighlight");
    panelButton.StopCoroutine("SetSelect");
    while ((bool) (Object) panelButton.disabledCG && (double) panelButton.disabledCG.alpha < 0.99000000953674316)
    {
      panelButton.disabledCG.alpha += Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.normalCG != (Object) null)
        panelButton.normalCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.highlightCG != (Object) null)
        panelButton.highlightCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.selectCG != (Object) null)
        panelButton.selectCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      yield return (object) null;
    }
    if ((Object) panelButton.disabledCG != (Object) null)
      panelButton.disabledCG.alpha = 1f;
    if ((Object) panelButton.normalCG != (Object) null)
      panelButton.normalCG.alpha = 0.0f;
    if ((Object) panelButton.highlightCG != (Object) null)
      panelButton.highlightCG.alpha = 0.0f;
    if ((Object) panelButton.selectCG != (Object) null)
      panelButton.selectCG.alpha = 0.0f;
  }

  private IEnumerator SetNormal()
  {
    PanelButton panelButton = this;
    panelButton.StopCoroutine("SetDisabled");
    panelButton.StopCoroutine("SetHighlight");
    panelButton.StopCoroutine("SetSelect");
    while ((Object) panelButton.normalCG != (Object) null && (double) panelButton.normalCG.alpha < 0.99000000953674316)
    {
      if ((Object) panelButton.disabledCG != (Object) null)
        panelButton.disabledCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      panelButton.normalCG.alpha += Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.highlightCG != (Object) null)
        panelButton.highlightCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.selectCG != (Object) null)
        panelButton.selectCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      yield return (object) null;
    }
    if ((Object) panelButton.disabledCG != (Object) null)
      panelButton.disabledCG.alpha = 0.0f;
    if ((Object) panelButton.normalCG != (Object) null)
      panelButton.normalCG.alpha = 1f;
    if ((Object) panelButton.highlightCG != (Object) null)
      panelButton.highlightCG.alpha = 0.0f;
    if ((Object) panelButton.selectCG != (Object) null)
      panelButton.selectCG.alpha = 0.0f;
  }

  private IEnumerator SetHighlight()
  {
    PanelButton panelButton = this;
    panelButton.StopCoroutine("SetDisabled");
    panelButton.StopCoroutine("SetNormal");
    panelButton.StopCoroutine("SetSelect");
    while ((double) panelButton.highlightCG.alpha < 0.99000000953674316)
    {
      if ((Object) panelButton.disabledCG != (Object) null)
        panelButton.disabledCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.normalCG != (Object) null)
        panelButton.normalCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      panelButton.highlightCG.alpha += Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.selectCG != (Object) null)
        panelButton.selectCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      yield return (object) null;
    }
    if ((Object) panelButton.disabledCG != (Object) null)
      panelButton.disabledCG.alpha = 0.0f;
    if ((Object) panelButton.normalCG != (Object) null)
      panelButton.normalCG.alpha = 0.0f;
    if ((Object) panelButton.highlightCG != (Object) null)
      panelButton.highlightCG.alpha = 1f;
    if ((Object) panelButton.selectCG != (Object) null)
      panelButton.selectCG.alpha = 0.0f;
  }

  private IEnumerator SetSelect()
  {
    PanelButton panelButton = this;
    panelButton.StopCoroutine("SetDisabled");
    panelButton.StopCoroutine("SetNormal");
    panelButton.StopCoroutine("SetHighlight");
    while ((double) panelButton.selectCG.alpha < 0.99000000953674316)
    {
      if ((Object) panelButton.disabledCG != (Object) null)
        panelButton.disabledCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.normalCG != (Object) null)
        panelButton.normalCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      if ((Object) panelButton.highlightCG != (Object) null)
        panelButton.highlightCG.alpha -= Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      panelButton.selectCG.alpha += Time.unscaledDeltaTime * panelButton.fadingMultiplier;
      yield return (object) null;
    }
    if ((Object) panelButton.disabledCG != (Object) null)
      panelButton.disabledCG.alpha = 0.0f;
    if ((Object) panelButton.normalCG != (Object) null)
      panelButton.normalCG.alpha = 0.0f;
    if ((Object) panelButton.highlightCG != (Object) null)
      panelButton.highlightCG.alpha = 0.0f;
    if ((Object) panelButton.selectCG != (Object) null)
      panelButton.selectCG.alpha = 1f;
  }
}
