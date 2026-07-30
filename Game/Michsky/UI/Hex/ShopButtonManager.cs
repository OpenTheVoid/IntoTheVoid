// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ShopButtonManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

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
[RequireComponent(typeof (Animator))]
public class ShopButtonManager : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler
{
  public ShopButtonManager.State state;
  public Sprite buttonIcon;
  public string buttonTitle = "Button";
  public string titleLocalizationKey;
  public string buttonDescription = "Description";
  public string descriptionLocalizationKey;
  public Sprite priceIcon;
  public string priceText = "123";
  [SerializeField]
  private Animator animator;
  public ButtonManager purchaseButton;
  public ButtonManager purchasedButton;
  public GameObject purchasedIndicator;
  public ModalWindowManager purchaseModal;
  public Image iconObj;
  public Image priceIconObj;
  public TextMeshProUGUI titleObj;
  public TextMeshProUGUI descriptionObj;
  public TextMeshProUGUI priceObj;
  public bool isInteractable = true;
  public bool enableIcon;
  public bool enableTitle = true;
  public bool enableDescription = true;
  public bool enablePrice = true;
  public bool useModalWindow = true;
  public bool useCustomContent;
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
  public UnityEvent onPurchaseClick = new UnityEvent();
  public UnityEvent onPurchase = new UnityEvent();
  public UnityEvent onClick = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  public UnityEvent onSelect = new UnityEvent();
  public UnityEvent onDeselect = new UnityEvent();
  private bool isInitialized;
  private float cachedStateLength = 0.5f;
  private Button targetButton;

  private void Awake()
  {
    this.cachedStateLength = HexUIInternalTools.GetAnimatorClipLength(this.animator, "ShopButton_Highlighted") + 0.02f;
    this.InitializePurchaseEvents();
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
      ControllerManager.instance.shopButtons.Add(this);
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
      LocalizedObject mainLoc = this.GetComponent<LocalizedObject>();
      if ((Object) mainLoc == (Object) null || !mainLoc.CheckLocalizationStatus())
      {
        this.useLocalization = false;
      }
      else
      {
        if ((Object) this.titleObj != (Object) null && !string.IsNullOrEmpty(this.titleLocalizationKey))
        {
          LocalizedObject component = this.titleObj.gameObject.GetComponent<LocalizedObject>();
          if ((Object) component != (Object) null)
          {
            component.tableIndex = mainLoc.tableIndex;
            component.localizationKey = this.titleLocalizationKey;
            component.UpdateItem();
          }
        }
        if ((Object) this.descriptionObj != (Object) null && !string.IsNullOrEmpty(this.descriptionLocalizationKey))
        {
          LocalizedObject component = this.descriptionObj.gameObject.GetComponent<LocalizedObject>();
          if ((Object) component != (Object) null)
          {
            component.tableIndex = mainLoc.tableIndex;
            component.localizationKey = this.descriptionLocalizationKey;
            component.UpdateItem();
          }
        }
        mainLoc.onLanguageChanged.AddListener((UnityAction<string>) (_param1 =>
        {
          this.buttonTitle = mainLoc.GetKeyOutput(this.titleLocalizationKey);
          this.buttonDescription = mainLoc.GetKeyOutput(this.descriptionLocalizationKey);
          this.UpdateUI();
        }));
      }
    }
    this.isInitialized = true;
  }

  public void UpdateUI()
  {
    if (this.enableIcon && (Object) this.iconObj != (Object) null)
    {
      this.iconObj.gameObject.SetActive(true);
      this.iconObj.sprite = this.buttonIcon;
    }
    else if ((Object) this.iconObj != (Object) null)
      this.iconObj.gameObject.SetActive(false);
    if (this.enableTitle && (Object) this.titleObj != (Object) null)
    {
      this.titleObj.gameObject.SetActive(true);
      this.titleObj.text = this.buttonTitle;
    }
    else if ((Object) this.titleObj != (Object) null)
      this.titleObj.gameObject.SetActive(false);
    if (this.enableDescription && (Object) this.descriptionObj != (Object) null)
    {
      this.descriptionObj.gameObject.SetActive(true);
      this.descriptionObj.text = this.buttonDescription;
    }
    else if ((Object) this.descriptionObj != (Object) null)
    {
      this.descriptionObj.gameObject.SetActive(false);
      if (Application.isPlaying && this.enableTitle && (Object) this.titleObj != (Object) null)
        this.titleObj.transform.parent.gameObject.name = this.titleObj.gameObject.name + "_D";
    }
    if (!this.enablePrice && (Object) this.priceObj != (Object) null)
      this.priceObj.transform.parent.gameObject.SetActive(false);
    else if (this.enablePrice && (Object) this.priceIconObj != (Object) null)
    {
      if ((Object) this.priceObj != (Object) null)
      {
        this.priceObj.transform.parent.gameObject.SetActive(true);
        this.priceObj.text = this.priceText;
      }
      if ((Object) this.priceIconObj != (Object) null)
        this.priceIconObj.sprite = this.priceIcon;
    }
    this.UpdateState();
    if (!Application.isPlaying || !this.gameObject.activeInHierarchy)
      return;
    this.animator.enabled = true;
    this.animator.SetTrigger("Start");
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
  }

  public void UpdateState()
  {
    if ((Object) this.purchaseButton == (Object) null || (Object) this.purchasedButton == (Object) null || (Object) this.purchasedIndicator == (Object) null)
      return;
    if (this.state == ShopButtonManager.State.Default)
    {
      this.purchaseButton.gameObject.SetActive(true);
      this.purchasedButton.gameObject.SetActive(false);
      this.purchasedIndicator.gameObject.SetActive(false);
    }
    else
    {
      if (this.state != ShopButtonManager.State.Purchased)
        return;
      this.purchaseButton.gameObject.SetActive(false);
      this.purchasedButton.gameObject.SetActive(true);
      this.purchasedIndicator.gameObject.SetActive(true);
    }
  }

  public void SetState(ShopButtonManager.State tempState)
  {
    this.state = tempState;
    this.UpdateState();
  }

  public void Purchase()
  {
    if (this.state == ShopButtonManager.State.Purchased)
      return;
    this.SetState(ShopButtonManager.State.Purchased);
    this.onPurchase.Invoke();
  }

  public void InitializePurchaseEvents()
  {
    if ((Object) this.purchaseButton == (Object) null)
    {
      Debug.LogError((object) "<b>[Shop Button]</b> 'Purchase Button' is missing.", (Object) this);
    }
    else
    {
      this.purchaseButton.onClick.RemoveAllListeners();
      if (this.useModalWindow && (Object) this.purchaseModal != (Object) null)
        this.onPurchaseClick.AddListener((UnityAction) (() =>
        {
          this.purchaseModal.onConfirm.RemoveAllListeners();
          this.purchaseModal.onConfirm.AddListener(new UnityAction(this.Purchase));
          this.purchaseModal.onConfirm.AddListener(new UnityAction(this.purchaseModal.CloseWindow));
          this.purchaseModal.OpenWindow();
        }));
      this.purchaseButton.onClick.AddListener(new UnityAction(this.onPurchaseClick.Invoke));
      this.onClick.AddListener((UnityAction) (() =>
      {
        if (this.state == ShopButtonManager.State.Purchased)
          return;
        this.onPurchaseClick.Invoke();
      }));
    }
  }

  public void SetText(string text)
  {
    this.buttonTitle = text;
    this.UpdateUI();
  }

  public void SetIcon(Sprite icon)
  {
    this.buttonIcon = icon;
    this.UpdateUI();
  }

  public void SetPrice(string text)
  {
    this.priceText = text;
    this.UpdateUI();
  }

  public void SetInteractable(bool value) => this.isInteractable = value;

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
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    this.onClick.Invoke();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (this.useSounds)
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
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
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_ButtonHover");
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
      Singleton<AudioManager>.GetInstance().PlayVoice("Play_UI_Common_Click3");
    if ((Object) EventSystem.current.currentSelectedGameObject != (Object) this.gameObject)
      this.TriggerAnimation("Normal");
    this.onClick.Invoke();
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

  public enum State
  {
    Default,
    Purchased,
  }
}
