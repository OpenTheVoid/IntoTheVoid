// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SpotButtonManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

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
[RequireComponent(typeof (Animator))]
public class SpotButtonManager : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler
{
  public Sprite buttonBackground;
  public string buttonTitle = "Button";
  public string titleLocalizationKey;
  [TextArea(0, 4)]
  public string buttonDescription = "Description";
  public string descriptionLocalizationKey;
  public string actionText = "Action";
  public string actionLocalizationKey;
  [SerializeField]
  private Animator animator;
  public Image backgroundObj;
  public TextMeshProUGUI titleObj;
  public TextMeshProUGUI descriptionObj;
  public TextMeshProUGUI actionObj;
  public bool isInteractable = true;
  public bool useCustomContent;
  [SerializeField]
  private bool checkForDoubleClick = true;
  [SerializeField]
  private bool useLocalization = true;
  [SerializeField]
  private bool bypassUpdateOnEnable;
  public bool useUINavigation;
  public Navigation.Mode navigationMode = Navigation.Mode.Automatic;
  public GameObject selectOnUp;
  public GameObject selectOnDown;
  public GameObject selectOnLeft;
  public GameObject selectOnRight;
  public bool wrapAround;
  public bool useSounds = true;
  [SerializeField]
  [Range(0.1f, 1f)]
  private float doubleClickPeriod = 0.25f;
  public UnityEvent onClick = new UnityEvent();
  public UnityEvent onDoubleClick = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  public UnityEvent onSelect = new UnityEvent();
  public UnityEvent onDeselect = new UnityEvent();
  private bool isInitialized;
  private float cachedStateLength = 0.5f;
  private bool waitingForDoubleClickInput;
  private Button targetButton;

  private void Awake()
  {
    this.cachedStateLength = HexUIInternalTools.GetAnimatorClipLength(this.animator, "SpotButton_Highlighted") + 0.1f;
  }

  private void OnEnable()
  {
    if (!this.isInitialized)
      this.Initialize();
    if (!this.bypassUpdateOnEnable)
      this.UpdateUI();
    if ((Object) EventSystem.current != (Object) null && (Object) EventSystem.current.currentSelectedGameObject == (Object) this.gameObject)
      this.TriggerAnimation("Highlighted");
    if (Application.isPlaying && this.useUINavigation)
    {
      this.AddUINavigation();
    }
    else
    {
      if (!Application.isPlaying || this.useUINavigation || !((Object) this.targetButton == (Object) null))
        return;
      this.targetButton = !((Object) this.gameObject.GetComponent<Button>() == (Object) null) ? this.GetComponent<Button>() : this.gameObject.AddComponent<Button>();
      if ((Object) ControllerManager.instance != (Object) null && !ControllerManager.instance.gamepadEnabled)
        this.targetButton.navigation = new Navigation()
        {
          mode = Navigation.Mode.None
        };
      this.targetButton.transition = Selectable.Transition.None;
    }
  }

  private void Initialize()
  {
    if ((Object) ControllerManager.instance != (Object) null)
      ControllerManager.instance.spotButtons.Add(this);
    if ((Object) UIManagerAudio.instance == (Object) null)
      this.useSounds = false;
    if ((Object) this.animator == (Object) null)
      this.animator = this.GetComponent<Animator>();
    if ((Object) this.GetComponent<Image>() == (Object) null)
    {
      Image image = this.gameObject.AddComponent<Image>();
      image.color = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      image.raycastTarget = true;
    }
    this.TriggerAnimation("Start");
    if (this.useLocalization && !this.useCustomContent)
    {
      LocalizedObject component1 = this.GetComponent<LocalizedObject>();
      if ((Object) component1 == (Object) null || !component1.CheckLocalizationStatus())
      {
        this.useLocalization = false;
      }
      else
      {
        if ((Object) this.titleObj != (Object) null && !string.IsNullOrEmpty(this.titleLocalizationKey))
        {
          LocalizedObject component2 = this.titleObj.gameObject.GetComponent<LocalizedObject>();
          if ((Object) component2 != (Object) null)
          {
            component2.tableIndex = component1.tableIndex;
            component2.localizationKey = this.titleLocalizationKey;
            component2.UpdateItem();
          }
        }
        if ((Object) this.descriptionObj != (Object) null && !string.IsNullOrEmpty(this.descriptionLocalizationKey))
        {
          LocalizedObject component3 = this.descriptionObj.gameObject.GetComponent<LocalizedObject>();
          if ((Object) component3 != (Object) null)
          {
            component3.tableIndex = component1.tableIndex;
            component3.localizationKey = this.descriptionLocalizationKey;
            component3.UpdateItem();
          }
        }
        if ((Object) this.actionObj != (Object) null && !string.IsNullOrEmpty(this.actionLocalizationKey))
        {
          LocalizedObject component4 = this.actionObj.gameObject.GetComponent<LocalizedObject>();
          if ((Object) component4 != (Object) null)
          {
            component4.tableIndex = component1.tableIndex;
            component4.localizationKey = this.actionLocalizationKey;
            component4.UpdateItem();
          }
        }
      }
    }
    this.isInitialized = true;
  }

  public void UpdateUI()
  {
    if ((Object) this.titleObj != (Object) null)
    {
      this.titleObj.gameObject.SetActive(true);
      this.titleObj.text = this.buttonTitle;
    }
    else if ((Object) this.titleObj != (Object) null)
      this.titleObj.gameObject.SetActive(false);
    if ((Object) this.descriptionObj != (Object) null)
    {
      this.descriptionObj.gameObject.SetActive(true);
      this.descriptionObj.text = this.buttonDescription;
    }
    else if ((Object) this.descriptionObj != (Object) null)
      this.descriptionObj.gameObject.SetActive(false);
    if ((Object) this.actionObj != (Object) null)
    {
      this.actionObj.gameObject.SetActive(true);
      this.actionObj.text = this.actionText;
    }
    else if ((Object) this.actionObj != (Object) null)
      this.actionObj.gameObject.SetActive(false);
    if ((Object) this.backgroundObj != (Object) null)
      this.backgroundObj.sprite = this.buttonBackground;
    if (!Application.isPlaying || !this.gameObject.activeInHierarchy)
      return;
    this.TriggerAnimation("Start");
  }

  public void SetTitle(string text)
  {
    this.buttonTitle = text;
    this.UpdateUI();
  }

  public void SetDescription(string text)
  {
    this.buttonDescription = text;
    this.UpdateUI();
  }

  public void SetActionText(string text)
  {
    this.actionText = text;
    this.UpdateUI();
  }

  public void SetBackground(Sprite bg)
  {
    this.buttonBackground = bg;
    this.UpdateUI();
  }

  public void Interactable(bool value) => this.isInteractable = value;

  public void AddUINavigation()
  {
    if ((Object) this.targetButton == (Object) null)
    {
      this.targetButton = !((Object) this.gameObject.GetComponent<Button>() == (Object) null) ? this.GetComponent<Button>() : this.gameObject.AddComponent<Button>();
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
    if (!((Object) this.targetButton != (Object) null))
      return;
    this.targetButton.navigation = new Navigation()
    {
      mode = Navigation.Mode.None
    };
  }

  public void InvokeOnClick() => this.onClick.Invoke();

  private void TriggerAnimation(string triggername)
  {
    this.animator.enabled = true;
    this.animator.ResetTrigger("Start");
    this.animator.ResetTrigger("Normal");
    this.animator.ResetTrigger("Highlighted");
    this.animator.SetTrigger(triggername);
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.isInteractable || eventData.button != PointerEventData.InputButton.Left)
      return;
    if (this.useSounds)
      UIManagerAudio.instance.audioSource.PlayOneShot(UIManagerAudio.instance.UIManagerAsset.clickSound);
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
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      UIManagerAudio.instance.audioSource.PlayOneShot(UIManagerAudio.instance.UIManagerAsset.hoverSound);
    this.TriggerAnimation("Highlighted");
    this.onHover.Invoke();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.TriggerAnimation("Normal");
    this.onLeave.Invoke();
  }

  public void OnSelect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      UIManagerAudio.instance.audioSource.PlayOneShot(UIManagerAudio.instance.UIManagerAsset.hoverSound);
    this.TriggerAnimation("Highlighted");
    this.onSelect.Invoke();
  }

  public void OnDeselect(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.TriggerAnimation("Normal");
    this.onDeselect.Invoke();
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      UIManagerAudio.instance.audioSource.PlayOneShot(UIManagerAudio.instance.UIManagerAsset.clickSound);
    if ((Object) EventSystem.current.currentSelectedGameObject != (Object) this.gameObject)
      this.TriggerAnimation("Normal");
    this.onClick.Invoke();
  }

  private IEnumerator CheckForDoubleClick()
  {
    yield return (object) new WaitForSecondsRealtime(this.doubleClickPeriod);
    this.waitingForDoubleClickInput = false;
  }

  private IEnumerator InitUINavigation(Navigation nav)
  {
    yield return (object) new WaitForSecondsRealtime(0.1f);
    if ((Object) this.selectOnUp != (Object) null)
      nav.selectOnUp = this.selectOnUp.GetComponent<Selectable>();
    if ((Object) this.selectOnDown != (Object) null)
      nav.selectOnDown = this.selectOnDown.GetComponent<Selectable>();
    if ((Object) this.selectOnLeft != (Object) null)
      nav.selectOnLeft = this.selectOnLeft.GetComponent<Selectable>();
    if ((Object) this.selectOnRight != (Object) null)
      nav.selectOnRight = this.selectOnRight.GetComponent<Selectable>();
    this.targetButton.navigation = nav;
  }

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSecondsRealtime(this.cachedStateLength);
    this.animator.enabled = false;
  }
}
