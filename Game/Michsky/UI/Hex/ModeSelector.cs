// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ModeSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[DisallowMultipleComponent]
public class ModeSelector : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler
{
  public int currentModeIndex;
  public List<ModeSelector.Item> items = new List<ModeSelector.Item>();
  public string headerTitle = "Selected Mode";
  public string headerTitleKey = "";
  [SerializeField]
  private UIPopup modeSelectPopup;
  [SerializeField]
  private ImageFading transitionPanel;
  [SerializeField]
  private Transform itemParent;
  [SerializeField]
  private ButtonManager itemPreset;
  [SerializeField]
  private CanvasGroup normalCG;
  [SerializeField]
  private CanvasGroup highlightCG;
  [SerializeField]
  private CanvasGroup disabledCG;
  [SerializeField]
  private UIManagerAudio audioManager;
  [SerializeField]
  private TextMeshProUGUI disabledHeaderObj;
  [SerializeField]
  private TextMeshProUGUI normalHeaderObj;
  [SerializeField]
  private TextMeshProUGUI highlightHeaderObj;
  [SerializeField]
  private TextMeshProUGUI disabledTextObj;
  [SerializeField]
  private TextMeshProUGUI normalTextObj;
  [SerializeField]
  private TextMeshProUGUI highlightTextObj;
  [SerializeField]
  private Image backgroundImage;
  [SerializeField]
  private Image disabledIconObj;
  [SerializeField]
  private Image normalIconObj;
  [SerializeField]
  private Image highlightIconObj;
  public bool isInteractable = true;
  public bool useLocalization = true;
  public bool useUINavigation;
  public Navigation.Mode navigationMode = Navigation.Mode.Automatic;
  public GameObject selectOnUp;
  public GameObject selectOnDown;
  public GameObject selectOnLeft;
  public GameObject selectOnRight;
  public bool wrapAround;
  public bool useSounds = true;
  [Range(1f, 15f)]
  public float fadingMultiplier = 8f;
  public UnityEvent onClick = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  public UnityEvent onSelect = new UnityEvent();
  public UnityEvent onDeselect = new UnityEvent();
  private bool isInitialized;
  private bool isPopupOpen;
  private Button targetButton;
  private LocalizedObject localizedObject;
  private string tempTitleOutput;

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.Initialize();
    if (this.useLocalization && !string.IsNullOrEmpty(this.headerTitleKey))
    {
      LocalizedObject component1 = this.disabledHeaderObj.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) component1 != (UnityEngine.Object) null)
      {
        component1.localizationKey = this.headerTitleKey;
        component1.UpdateItem();
      }
      LocalizedObject component2 = this.normalHeaderObj.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) component2 != (UnityEngine.Object) null)
      {
        component2.localizationKey = this.headerTitleKey;
        component2.UpdateItem();
      }
      LocalizedObject component3 = this.highlightHeaderObj.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) component3 != (UnityEngine.Object) null)
      {
        component3.localizationKey = this.headerTitleKey;
        component3.UpdateItem();
      }
    }
    else
    {
      this.disabledHeaderObj.text = this.headerTitle;
      this.normalHeaderObj.text = this.headerTitle;
      this.highlightHeaderObj.text = this.headerTitle;
    }
    this.normalCG.alpha = 1f;
    this.highlightCG.alpha = 0.0f;
    this.disabledCG.alpha = 0.0f;
    if (!this.useLocalization || string.IsNullOrEmpty(this.items[this.currentModeIndex].titleKey))
      return;
    this.tempTitleOutput = this.localizedObject.GetKeyOutput(this.items[this.currentModeIndex].titleKey);
    this.SelectMode(this.currentModeIndex);
  }

  public void Initialize()
  {
    if (this.items.Count == 0)
      return;
    if ((UnityEngine.Object) this.audioManager == (UnityEngine.Object) null && UnityEngine.Object.FindObjectsOfType(typeof (UIManagerAudio)).Length != 0)
      this.audioManager = (UIManagerAudio) UnityEngine.Object.FindObjectsOfType(typeof (UIManagerAudio))[0];
    else
      this.useSounds = false;
    if ((UnityEngine.Object) this.gameObject.GetComponent<Image>() == (UnityEngine.Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    if (this.useUINavigation)
      this.AddUINavigation();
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
    if (this.useLocalization)
    {
      this.localizedObject = this.gameObject.GetComponent<LocalizedObject>();
      if ((UnityEngine.Object) this.localizedObject == (UnityEngine.Object) null || !this.localizedObject.CheckLocalizationStatus())
        this.useLocalization = false;
    }
    foreach (Component component in this.itemParent)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.gameObject);
    for (int index = 0; index < this.items.Count; ++index)
    {
      int tempIndex = index;
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemPreset.gameObject, new Vector3(0.0f, 0.0f, 0.0f), Quaternion.identity);
      gameObject.transform.SetParent(this.itemParent, false);
      gameObject.gameObject.name = this.items[index].title;
      ButtonManager itemButton = gameObject.GetComponent<ButtonManager>();
      itemButton.buttonIcon = this.items[index].icon;
      if (!this.useLocalization || string.IsNullOrEmpty(this.items[tempIndex].titleKey))
      {
        itemButton.buttonText = this.items[index].title;
      }
      else
      {
        LocalizedObject tempLoc = itemButton.GetComponent<LocalizedObject>();
        if ((UnityEngine.Object) tempLoc != (UnityEngine.Object) null)
        {
          tempLoc.tableIndex = this.localizedObject.tableIndex;
          tempLoc.localizationKey = this.items[index].titleKey;
          tempLoc.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
          {
            itemButton.buttonText = tempLoc.GetKeyOutput(tempLoc.localizationKey);
            itemButton.UpdateUI();
          }));
          tempLoc.InitializeItem();
          tempLoc.UpdateItem();
        }
      }
      itemButton.onClick.AddListener((UnityAction) (() =>
      {
        if (!string.IsNullOrEmpty(this.items[tempIndex].titleKey) && this.useLocalization)
          this.tempTitleOutput = this.localizedObject.GetKeyOutput(this.items[tempIndex].titleKey);
        this.SelectMode(tempIndex);
      }));
      itemButton.UpdateUI();
      if (tempIndex == this.currentModeIndex && !string.IsNullOrEmpty(this.items[tempIndex].titleKey) && this.useLocalization)
        this.tempTitleOutput = this.localizedObject.GetKeyOutput(this.items[tempIndex].titleKey);
    }
    this.onClick.AddListener((UnityAction) (() => this.AnimatePopup()));
    this.items[this.currentModeIndex].onModeSelection.Invoke();
    this.modeSelectPopup.gameObject.SetActive(false);
    this.ApplyModeData(this.currentModeIndex);
    this.isInitialized = true;
  }

  public void SelectMode(int index)
  {
    if ((UnityEngine.Object) this.transitionPanel == (UnityEngine.Object) null)
    {
      this.ApplyModeData(index);
    }
    else
    {
      this.transitionPanel.onFadeInEnd.RemoveAllListeners();
      this.transitionPanel.onFadeInEnd.AddListener((UnityAction) (() => this.ApplyModeData(index)));
      this.transitionPanel.FadeIn();
    }
    this.items[index].onModeSelection.Invoke();
    this.ClosePopup();
  }

  private void ApplyModeData(int index)
  {
    this.backgroundImage.sprite = this.items[index].background;
    this.disabledIconObj.sprite = this.items[index].icon;
    this.normalIconObj.sprite = this.items[index].icon;
    this.highlightIconObj.sprite = this.items[index].icon;
    if (string.IsNullOrEmpty(this.tempTitleOutput))
    {
      this.disabledTextObj.text = this.items[index].title;
      this.normalTextObj.text = this.items[index].title;
      this.highlightTextObj.text = this.items[index].title;
    }
    else
    {
      this.disabledTextObj.text = this.tempTitleOutput;
      this.normalTextObj.text = this.tempTitleOutput;
      this.highlightTextObj.text = this.tempTitleOutput;
    }
  }

  public void AnimatePopup()
  {
    if (this.isPopupOpen)
      this.ClosePopup();
    else
      this.OpenPopup();
  }

  public void OpenPopup()
  {
    this.isPopupOpen = true;
    this.modeSelectPopup.PlayIn();
  }

  public void ClosePopup()
  {
    this.isPopupOpen = false;
    this.modeSelectPopup.PlayOut();
  }

  public void UpdateState()
  {
    if (!Application.isPlaying || !this.gameObject.activeInHierarchy)
      return;
    if (!this.isPopupOpen)
      this.ClosePopup();
    else
      this.OpenPopup();
    if (!this.isInteractable)
      this.StartCoroutine("SetDisabled");
    else
      this.StartCoroutine("SetNormal");
  }

  public void Interactable(bool value)
  {
    this.isInteractable = value;
    if (!value)
      this.ClosePopup();
    if (!this.gameObject.activeInHierarchy)
      return;
    if (!this.isInteractable)
    {
      this.StartCoroutine("SetDisabled");
    }
    else
    {
      if (!this.isInteractable || (double) this.disabledCG.alpha != 1.0)
        return;
      this.StartCoroutine("SetNormal");
    }
  }

  public void AddUINavigation()
  {
    if ((UnityEngine.Object) this.targetButton == (UnityEngine.Object) null)
    {
      this.targetButton = this.gameObject.AddComponent<Button>();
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
    if (!((UnityEngine.Object) this.targetButton != (UnityEngine.Object) null))
      return;
    this.targetButton.navigation = new Navigation()
    {
      mode = Navigation.Mode.None
    };
  }

  public void InvokeOnClick() => this.onClick.Invoke();

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.isInteractable || eventData.button != PointerEventData.InputButton.Left)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    this.onClick.Invoke();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.StartCoroutine("SetHighlight");
    this.onHover.Invoke();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.StartCoroutine("SetNormal");
    this.onLeave.Invoke();
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
    this.StartCoroutine("SetHighlight");
    this.onSelect.Invoke();
  }

  public void OnDeselect(BaseEventData eventData)
  {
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

  private IEnumerator SetNormal()
  {
    ModeSelector modeSelector = this;
    modeSelector.StopCoroutine("SetHighlight");
    modeSelector.StopCoroutine("SetDisabled");
    while ((double) modeSelector.normalCG.alpha < 0.99000000953674316)
    {
      modeSelector.normalCG.alpha += Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      modeSelector.highlightCG.alpha -= Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      modeSelector.disabledCG.alpha -= Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      yield return (object) null;
    }
    modeSelector.normalCG.alpha = 1f;
    modeSelector.highlightCG.alpha = 0.0f;
    modeSelector.disabledCG.alpha = 0.0f;
  }

  private IEnumerator SetHighlight()
  {
    ModeSelector modeSelector = this;
    modeSelector.StopCoroutine("SetNormal");
    modeSelector.StopCoroutine("SetDisabled");
    while ((double) modeSelector.highlightCG.alpha < 0.99000000953674316)
    {
      modeSelector.normalCG.alpha -= Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      modeSelector.highlightCG.alpha += Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      modeSelector.disabledCG.alpha -= Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      yield return (object) null;
    }
    modeSelector.normalCG.alpha = 0.0f;
    modeSelector.highlightCG.alpha = 1f;
    modeSelector.disabledCG.alpha = 0.0f;
  }

  private IEnumerator SetDisabled()
  {
    ModeSelector modeSelector = this;
    modeSelector.StopCoroutine("SetNormal");
    modeSelector.StopCoroutine("SetHighlight");
    while ((double) modeSelector.disabledCG.alpha < 0.99000000953674316)
    {
      modeSelector.normalCG.alpha -= Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      modeSelector.highlightCG.alpha -= Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      modeSelector.disabledCG.alpha += Time.unscaledDeltaTime * modeSelector.fadingMultiplier;
      yield return (object) null;
    }
    modeSelector.normalCG.alpha = 0.0f;
    modeSelector.highlightCG.alpha = 0.0f;
    modeSelector.disabledCG.alpha = 1f;
  }

  private IEnumerator InitUINavigation(Navigation nav)
  {
    yield return (object) new WaitForSecondsRealtime(1f);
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
  public class Item
  {
    public string title = "Mode Title";
    public string titleKey = "";
    public Sprite icon;
    public Sprite background;
    public UnityEvent onModeSelection = new UnityEvent();
  }
}
