// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ButtonManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class ButtonManager : 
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
  public string buttonText = "Button";
  [Range(0.1f, 10f)]
  public float iconScale = 1f;
  [Range(1f, 200f)]
  public float textSize = 24f;
  [SerializeField]
  private CanvasGroup normalCG;
  [SerializeField]
  private CanvasGroup highlightCG;
  [SerializeField]
  private CanvasGroup disabledCG;
  public TextMeshProUGUI normalTextObj;
  public TextMeshProUGUI highlightTextObj;
  public TextMeshProUGUI disabledTextObj;
  public Image normalImageObj;
  public Image highlightImageObj;
  public Image disabledImageObj;
  [SerializeField]
  private GameObject tooltipObject;
  public bool autoFitContent = true;
  public ButtonManager.Padding padding;
  [Range(0.0f, 100f)]
  public int spacing = 12;
  [SerializeField]
  private HorizontalLayoutGroup disabledLayout;
  [SerializeField]
  private HorizontalLayoutGroup normalLayout;
  [SerializeField]
  private HorizontalLayoutGroup highlightedLayout;
  public HorizontalLayoutGroup mainLayout;
  [SerializeField]
  private ContentSizeFitter mainFitter;
  [SerializeField]
  private ContentSizeFitter targetFitter;
  [SerializeField]
  private RectTransform targetRect;
  public bool isInteractable = true;
  public bool enableIcon;
  public bool enableText = true;
  public bool useCustomContent;
  [SerializeField]
  private bool useCustomTextSize;
  public bool checkForDoubleClick = true;
  public bool useLocalization = true;
  public bool bypassUpdateOnEnable;
  public bool useUINavigation;
  public Navigation.Mode navigationMode = Navigation.Mode.Automatic;
  public GameObject selectOnUp;
  public GameObject selectOnDown;
  public GameObject selectOnLeft;
  public GameObject selectOnRight;
  public bool wrapAround;
  public bool useSounds = true;
  [Range(0.1f, 1f)]
  public float doubleClickPeriod = 0.25f;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  public UnityEvent onClick = new UnityEvent();
  public UnityEvent onDoubleClick = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  public UnityEvent onSelect = new UnityEvent();
  public UnityEvent onDeselect = new UnityEvent();
  private bool isInitialized;
  private bool waitingForDoubleClickInput;
  private Button targetButton;
  private LocalizedObject localizedObject;
  [HideInInspector]
  public ButtonDimmer dimmer;

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.Initialize();
    if (!this.bypassUpdateOnEnable)
      this.UpdateUI();
    if ((UnityEngine.Object) EventSystem.current != (UnityEngine.Object) null && (UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) this.gameObject)
      this.OnSelect((BaseEventData) null);
    if (Application.isPlaying && this.useUINavigation)
    {
      this.AddUINavigation();
    }
    else
    {
      if (!Application.isPlaying || this.useUINavigation || !((UnityEngine.Object) this.targetButton == (UnityEngine.Object) null))
        return;
      this.targetButton = this.gameObject.SafeAddComponent<Button>();
      if ((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null && !ControllerManager.instance.gamepadEnabled)
        this.targetButton.navigation = new Navigation()
        {
          mode = Navigation.Mode.None
        };
      this.targetButton.transition = Selectable.Transition.None;
    }
  }

  private void OnDisable()
  {
    if (!this.isInteractable)
      return;
    if ((UnityEngine.Object) this.disabledCG != (UnityEngine.Object) null)
      this.disabledCG.alpha = 0.0f;
    if ((UnityEngine.Object) this.normalCG != (UnityEngine.Object) null)
      this.normalCG.alpha = 1f;
    if (!((UnityEngine.Object) this.highlightCG != (UnityEngine.Object) null))
      return;
    this.highlightCG.alpha = 0.0f;
  }

  private void Initialize()
  {
    if ((UnityEngine.Object) ControllerManager.instance != (UnityEngine.Object) null)
      ControllerManager.instance.buttons.Add(this);
    if ((UnityEngine.Object) UIManagerAudio.instance == (UnityEngine.Object) null)
      this.useSounds = false;
    if ((UnityEngine.Object) this.normalCG == (UnityEngine.Object) null)
    {
      this.normalCG = new GameObject().AddComponent<CanvasGroup>();
      this.normalCG.gameObject.AddComponent<RectTransform>();
      this.normalCG.transform.SetParent(this.transform);
      this.normalCG.gameObject.name = "Normal";
    }
    if ((UnityEngine.Object) this.highlightCG == (UnityEngine.Object) null)
    {
      this.highlightCG = new GameObject().AddComponent<CanvasGroup>();
      this.highlightCG.gameObject.AddComponent<RectTransform>();
      this.highlightCG.transform.SetParent(this.transform);
      this.highlightCG.gameObject.name = "Highlight";
    }
    if ((UnityEngine.Object) this.disabledCG == (UnityEngine.Object) null)
    {
      this.disabledCG = new GameObject().AddComponent<CanvasGroup>();
      this.disabledCG.gameObject.AddComponent<RectTransform>();
      this.disabledCG.transform.SetParent(this.transform);
      this.disabledCG.gameObject.name = "Disabled";
    }
    if ((UnityEngine.Object) this.GetComponent<Image>() == (UnityEngine.Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    this.normalCG.alpha = 1f;
    this.highlightCG.alpha = 0.0f;
    this.disabledCG.alpha = 0.0f;
    if (this.useLocalization && !this.useCustomContent)
    {
      this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) this.localizedObject == (UnityEngine.Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
      else if ((UnityEngine.Object) this.localizedObject != (UnityEngine.Object) null && !string.IsNullOrEmpty(this.localizedObject.localizationKey))
      {
        this.buttonText = this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey);
        this.localizedObject.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
        {
          this.buttonText = this.localizedObject.GetKeyOutput(this.localizedObject.localizationKey);
          this.UpdateUI();
        }));
      }
    }
    this.isInitialized = true;
  }

  public void UpdateUI()
  {
    if (!this.autoFitContent)
    {
      if ((UnityEngine.Object) this.mainFitter != (UnityEngine.Object) null)
        this.mainFitter.enabled = false;
      if ((UnityEngine.Object) this.mainLayout != (UnityEngine.Object) null)
        this.mainLayout.enabled = false;
      if ((UnityEngine.Object) this.disabledLayout != (UnityEngine.Object) null)
        this.disabledLayout.childForceExpandWidth = false;
      if ((UnityEngine.Object) this.normalLayout != (UnityEngine.Object) null)
        this.normalLayout.childForceExpandWidth = false;
      if ((UnityEngine.Object) this.highlightedLayout != (UnityEngine.Object) null)
        this.highlightedLayout.childForceExpandWidth = false;
      if ((UnityEngine.Object) this.targetFitter != (UnityEngine.Object) null)
      {
        this.targetFitter.enabled = false;
        if ((UnityEngine.Object) this.targetRect != (UnityEngine.Object) null)
        {
          this.targetRect.anchorMin = new Vector2(0.0f, 0.0f);
          this.targetRect.anchorMax = new Vector2(1f, 1f);
          this.targetRect.offsetMin = new Vector2(0.0f, 0.0f);
          this.targetRect.offsetMax = new Vector2(0.0f, 0.0f);
        }
      }
    }
    else
    {
      if ((UnityEngine.Object) this.disabledLayout != (UnityEngine.Object) null)
        this.disabledLayout.childForceExpandWidth = true;
      if ((UnityEngine.Object) this.normalLayout != (UnityEngine.Object) null)
        this.normalLayout.childForceExpandWidth = true;
      if ((UnityEngine.Object) this.highlightedLayout != (UnityEngine.Object) null)
        this.highlightedLayout.childForceExpandWidth = true;
      if ((UnityEngine.Object) this.mainFitter != (UnityEngine.Object) null)
        this.mainFitter.enabled = true;
      if ((UnityEngine.Object) this.mainLayout != (UnityEngine.Object) null)
        this.mainLayout.enabled = true;
      if ((UnityEngine.Object) this.targetFitter != (UnityEngine.Object) null)
        this.targetFitter.enabled = true;
    }
    if ((UnityEngine.Object) this.disabledLayout != (UnityEngine.Object) null)
    {
      this.disabledLayout.padding = new RectOffset(this.padding.left, this.padding.right, this.padding.top, this.padding.bottom);
      this.disabledLayout.spacing = (float) this.spacing;
    }
    if ((UnityEngine.Object) this.normalLayout != (UnityEngine.Object) null)
    {
      this.normalLayout.padding = new RectOffset(this.padding.left, this.padding.right, this.padding.top, this.padding.bottom);
      this.normalLayout.spacing = (float) this.spacing;
    }
    if ((UnityEngine.Object) this.highlightedLayout != (UnityEngine.Object) null)
    {
      this.highlightedLayout.padding = new RectOffset(this.padding.left, this.padding.right, this.padding.top, this.padding.bottom);
      this.highlightedLayout.spacing = (float) this.spacing;
    }
    if (this.enableText)
    {
      if ((UnityEngine.Object) this.normalTextObj != (UnityEngine.Object) null)
      {
        this.normalTextObj.gameObject.SetActive(true);
        this.normalTextObj.text = this.buttonText;
        if (!this.useCustomTextSize)
          this.normalTextObj.fontSize = this.textSize;
      }
      if ((UnityEngine.Object) this.highlightTextObj != (UnityEngine.Object) null)
      {
        this.highlightTextObj.gameObject.SetActive(true);
        this.highlightTextObj.text = this.buttonText;
        if (!this.useCustomTextSize)
          this.highlightTextObj.fontSize = this.textSize;
        if (!Application.isPlaying && (UnityEngine.Object) this.tooltipObject != (UnityEngine.Object) null)
          this.tooltipObject.SetActive(false);
        else if ((UnityEngine.Object) this.tooltipObject != (UnityEngine.Object) null)
          this.tooltipObject.SetActive(true);
      }
      if ((UnityEngine.Object) this.disabledTextObj != (UnityEngine.Object) null)
      {
        this.disabledTextObj.gameObject.SetActive(true);
        this.disabledTextObj.text = this.buttonText;
        if (!this.useCustomTextSize)
          this.disabledTextObj.fontSize = this.textSize;
      }
    }
    else if (!this.enableText)
    {
      if ((UnityEngine.Object) this.normalTextObj != (UnityEngine.Object) null)
        this.normalTextObj.gameObject.SetActive(false);
      if ((UnityEngine.Object) this.highlightTextObj != (UnityEngine.Object) null)
        this.highlightTextObj.gameObject.SetActive(false);
      if ((UnityEngine.Object) this.disabledTextObj != (UnityEngine.Object) null)
        this.disabledTextObj.gameObject.SetActive(false);
      if ((UnityEngine.Object) this.tooltipObject != (UnityEngine.Object) null)
        this.tooltipObject.SetActive(false);
    }
    if (this.enableIcon)
    {
      Vector3 vector3 = new Vector3(this.iconScale, this.iconScale, this.iconScale);
      if ((UnityEngine.Object) this.normalImageObj != (UnityEngine.Object) null)
      {
        this.normalImageObj.transform.parent.gameObject.SetActive(true);
        this.normalImageObj.sprite = this.buttonIcon;
        this.normalImageObj.transform.localScale = vector3;
      }
      if ((UnityEngine.Object) this.highlightImageObj != (UnityEngine.Object) null)
      {
        this.highlightImageObj.transform.parent.gameObject.SetActive(true);
        this.highlightImageObj.sprite = this.buttonIcon;
        this.highlightImageObj.transform.localScale = vector3;
      }
      if ((UnityEngine.Object) this.disabledImageObj != (UnityEngine.Object) null)
      {
        this.disabledImageObj.transform.parent.gameObject.SetActive(true);
        this.disabledImageObj.sprite = this.buttonIcon;
        this.disabledImageObj.transform.localScale = vector3;
      }
    }
    else
    {
      if ((UnityEngine.Object) this.normalImageObj != (UnityEngine.Object) null)
        this.normalImageObj.transform.parent.gameObject.SetActive(false);
      if ((UnityEngine.Object) this.highlightImageObj != (UnityEngine.Object) null)
        this.highlightImageObj.transform.parent.gameObject.SetActive(false);
      if ((UnityEngine.Object) this.disabledImageObj != (UnityEngine.Object) null)
        this.disabledImageObj.transform.parent.gameObject.SetActive(false);
    }
    if (!Application.isPlaying || !this.gameObject.activeInHierarchy)
      return;
    if (!this.isInteractable)
      this.StartCoroutine("SetDisabled");
    else if (this.isInteractable && (double) this.disabledCG.alpha == 1.0)
      this.StartCoroutine("SetNormal");
    this.StartCoroutine("LayoutFix");
  }

  public void UpdateState()
  {
    if (!Application.isPlaying || !this.gameObject.activeInHierarchy)
      return;
    if (!this.isInteractable)
    {
      this.StartCoroutine("SetDisabled");
    }
    else
    {
      if (!this.isInteractable)
        return;
      this.StartCoroutine("SetNormal");
    }
  }

  public void SetText(string text)
  {
    this.buttonText = text;
    this.UpdateUI();
  }

  public void SetIcon(Sprite icon)
  {
    this.buttonIcon = icon;
    this.UpdateUI();
  }

  public void Interactable(bool value)
  {
    this.isInteractable = value;
    if (!this.gameObject.activeInHierarchy)
      return;
    if (!this.isInteractable)
    {
      this.StartCoroutine("SetDisabled");
    }
    else
    {
      if (!this.isInteractable)
        return;
      this.StartCoroutine("SetNormal");
    }
  }

  public void AddUINavigation()
  {
    if ((UnityEngine.Object) this.targetButton == (UnityEngine.Object) null)
    {
      this.targetButton = this.gameObject.SafeAddComponent<Button>();
      this.targetButton.transition = Selectable.Transition.None;
    }
    if (this.targetButton.navigation.mode == this.navigationMode)
      return;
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
    if (!((UnityEngine.Object) this.targetButton != (UnityEngine.Object) null))
      return;
    this.targetButton.navigation = new Navigation()
    {
      mode = Navigation.Mode.None
    };
  }

  public void InvokeOnClick()
  {
    if (!this.isInteractable)
      return;
    this.onClick.Invoke();
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.isInteractable || eventData.button != PointerEventData.InputButton.Left)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    this.onClick.Invoke();
    if (!this.checkForDoubleClick)
      return;
    if (this.waitingForDoubleClickInput)
    {
      this.onDoubleClick.Invoke();
      this.waitingForDoubleClickInput = false;
    }
    else
    {
      this.waitingForDoubleClickInput = true;
      if (!this.gameObject.activeInHierarchy)
        return;
      this.StopCoroutine("CheckForDoubleClick");
      this.StartCoroutine("CheckForDoubleClick");
    }
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if ((UnityEngine.Object) this.dimmer != (UnityEngine.Object) null)
      this.dimmer.DimButtons(this);
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.StartCoroutine("SetHighlight");
    this.onHover.Invoke();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if ((UnityEngine.Object) this.dimmer != (UnityEngine.Object) null)
      this.dimmer.LitButtons();
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetNormal");
    this.onLeave.Invoke();
  }

  public void OnSelect(BaseEventData eventData)
  {
    if ((UnityEngine.Object) this.dimmer != (UnityEngine.Object) null && this.dimmer.allowGamepad)
      this.dimmer.DimButtons(this);
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.StartCoroutine("SetHighlight");
    this.onSelect.Invoke();
  }

  public void OnDeselect(BaseEventData eventData)
  {
    if ((UnityEngine.Object) this.dimmer != (UnityEngine.Object) null && this.dimmer.allowGamepad)
      this.dimmer.LitButtons();
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetNormal");
    this.onDeselect.Invoke();
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject != (UnityEngine.Object) this.gameObject)
      this.StartCoroutine("SetNormal");
    this.onClick.Invoke();
  }

  private IEnumerator LayoutFix()
  {
    ButtonManager buttonManager = this;
    yield return (object) new WaitForSecondsRealtime(0.025f);
    LayoutRebuilder.ForceRebuildLayoutImmediate(buttonManager.GetComponent<RectTransform>());
    LayoutRebuilder.ForceRebuildLayoutImmediate(buttonManager.transform.parent.GetComponent<RectTransform>());
    if ((UnityEngine.Object) buttonManager.disabledCG != (UnityEngine.Object) null)
      LayoutRebuilder.ForceRebuildLayoutImmediate(buttonManager.disabledCG.GetComponent<RectTransform>());
    if ((UnityEngine.Object) buttonManager.normalCG != (UnityEngine.Object) null)
      LayoutRebuilder.ForceRebuildLayoutImmediate(buttonManager.normalCG.GetComponent<RectTransform>());
    if ((UnityEngine.Object) buttonManager.highlightCG != (UnityEngine.Object) null)
      LayoutRebuilder.ForceRebuildLayoutImmediate(buttonManager.highlightCG.GetComponent<RectTransform>());
  }

  private IEnumerator SetNormal()
  {
    ButtonManager buttonManager = this;
    buttonManager.StopCoroutine("SetHighlight");
    buttonManager.StopCoroutine("SetDisabled");
    while ((double) buttonManager.normalCG.alpha < 0.99000000953674316)
    {
      buttonManager.normalCG.alpha += Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      buttonManager.highlightCG.alpha -= Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      buttonManager.disabledCG.alpha -= Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      yield return (object) null;
    }
    buttonManager.normalCG.alpha = 1f;
    buttonManager.highlightCG.alpha = 0.0f;
    buttonManager.disabledCG.alpha = 0.0f;
  }

  private IEnumerator SetHighlight()
  {
    ButtonManager buttonManager = this;
    buttonManager.StopCoroutine("SetNormal");
    buttonManager.StopCoroutine("SetDisabled");
    while ((double) buttonManager.highlightCG.alpha < 0.99000000953674316)
    {
      buttonManager.normalCG.alpha -= Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      buttonManager.highlightCG.alpha += Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      buttonManager.disabledCG.alpha -= Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      yield return (object) null;
    }
    buttonManager.normalCG.alpha = 0.0f;
    buttonManager.highlightCG.alpha = 1f;
    buttonManager.disabledCG.alpha = 0.0f;
  }

  private IEnumerator SetDisabled()
  {
    ButtonManager buttonManager = this;
    buttonManager.StopCoroutine("SetNormal");
    buttonManager.StopCoroutine("SetHighlight");
    while ((double) buttonManager.disabledCG.alpha < 0.99000000953674316)
    {
      buttonManager.normalCG.alpha -= Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      buttonManager.highlightCG.alpha -= Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      buttonManager.disabledCG.alpha += Time.unscaledDeltaTime * buttonManager.fadingMultiplier;
      yield return (object) null;
    }
    buttonManager.normalCG.alpha = 0.0f;
    buttonManager.highlightCG.alpha = 0.0f;
    buttonManager.disabledCG.alpha = 1f;
  }

  private IEnumerator CheckForDoubleClick()
  {
    yield return (object) new WaitForSecondsRealtime(this.doubleClickPeriod);
    this.waitingForDoubleClickInput = false;
  }

  private IEnumerator InitUINavigation(Navigation nav)
  {
    yield return (object) new WaitForSecondsRealtime(0.1f);
    if ((UnityEngine.Object) this.selectOnUp != (UnityEngine.Object) null)
      nav.selectOnUp = this.selectOnUp.GetComponent<Selectable>();
    if ((UnityEngine.Object) this.selectOnDown != (UnityEngine.Object) null)
      nav.selectOnDown = this.selectOnDown.GetComponent<Selectable>();
    if ((UnityEngine.Object) this.selectOnLeft != (UnityEngine.Object) null)
      nav.selectOnLeft = this.selectOnLeft.GetComponent<Selectable>();
    if ((UnityEngine.Object) this.selectOnRight != (UnityEngine.Object) null)
      nav.selectOnRight = this.selectOnRight.GetComponent<Selectable>();
    this.targetButton.navigation = nav;
  }

  [Serializable]
  public class Padding
  {
    public int left = 18;
    public int right = 18;
    public int top = 15;
    public int bottom = 15;
  }
}
