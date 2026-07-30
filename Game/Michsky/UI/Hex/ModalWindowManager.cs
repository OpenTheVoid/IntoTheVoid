// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ModalWindowManager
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

[RequireComponent(typeof (Animator))]
[RequireComponent(typeof (CanvasGroup))]
public class ModalWindowManager : MonoBehaviour
{
  public Image windowIcon;
  public TextMeshProUGUI windowTitle;
  public TextMeshProUGUI windowDescription;
  public ButtonManager confirmButton;
  public ButtonManager cancelButton;
  [SerializeField]
  private Animator mwAnimator;
  public Sprite icon;
  public string titleText = "Title";
  [TextArea(0, 4)]
  public string descriptionText = "Description here";
  public string titleKey;
  public string descriptionKey;
  public bool liftNavigationRestrictions;
  public bool useCustomContent;
  public bool isOn;
  public bool closeOnCancel = true;
  public bool closeOnConfirm = true;
  public bool showCancelButton = true;
  public bool showConfirmButton = true;
  public bool useLocalization = true;
  [Range(0.5f, 2f)]
  public float animationSpeed = 1f;
  public ModalWindowManager.StartBehaviour startBehaviour = ModalWindowManager.StartBehaviour.Disable;
  public ModalWindowManager.CloseBehaviour closeBehaviour;
  public ModalWindowManager.InputType inputType;
  public UnityEvent onConfirm;
  public UnityEvent onCancel;
  public UnityEvent onOpen;
  public UnityEvent onClose;
  private string animIn = "In";
  private string animOut = "Out";
  private string animSpeedKey = "AnimSpeed";
  private bool canProcessEventSystem;
  private float openStateLength;
  private float closeStateLength;
  private GameObject latestEventSystemObject;

  private void Awake()
  {
    this.InitModalWindow();
    this.InitEventSystem();
    this.UpdateUI();
  }

  private void Start()
  {
    if (this.startBehaviour == ModalWindowManager.StartBehaviour.Disable)
    {
      this.isOn = false;
      this.gameObject.SetActive(false);
    }
    else
    {
      if (this.startBehaviour != ModalWindowManager.StartBehaviour.Enable)
        return;
      this.isOn = false;
      this.OpenWindow();
    }
  }

  private void Update()
  {
    if (this.inputType == ModalWindowManager.InputType.Free || !this.isOn || !this.canProcessEventSystem || !ControllerManager.instance.gamepadEnabled)
      return;
    this.CheckForEventButtons();
  }

  private void InitModalWindow()
  {
    if ((Object) this.mwAnimator == (Object) null)
      this.mwAnimator = this.gameObject.GetComponent<Animator>();
    if (this.closeOnCancel)
      this.onCancel.AddListener(new UnityAction(this.CloseWindow));
    if (this.closeOnConfirm)
      this.onConfirm.AddListener(new UnityAction(this.CloseWindow));
    if ((Object) this.confirmButton != (Object) null)
      this.confirmButton.onClick.AddListener(new UnityAction(this.onConfirm.Invoke));
    if ((Object) this.cancelButton != (Object) null)
      this.cancelButton.onClick.AddListener(new UnityAction(this.onCancel.Invoke));
    if (this.useLocalization && !this.useCustomContent)
    {
      LocalizedObject component1 = this.GetComponent<LocalizedObject>();
      if ((Object) component1 == (Object) null || !component1.CheckLocalizationStatus())
      {
        this.useLocalization = false;
      }
      else
      {
        if ((Object) this.windowTitle != (Object) null && !string.IsNullOrEmpty(this.titleKey))
        {
          LocalizedObject component2 = this.windowTitle.gameObject.GetComponent<LocalizedObject>();
          if ((Object) component2 != (Object) null)
          {
            component2.tableIndex = component1.tableIndex;
            component2.localizationKey = this.titleKey;
            component2.UpdateItem();
          }
        }
        if ((Object) this.windowDescription != (Object) null && !string.IsNullOrEmpty(this.descriptionKey))
        {
          LocalizedObject component3 = this.windowDescription.gameObject.GetComponent<LocalizedObject>();
          if ((Object) component3 != (Object) null)
          {
            component3.tableIndex = component1.tableIndex;
            component3.localizationKey = this.descriptionKey;
            component3.UpdateItem();
          }
        }
      }
    }
    this.openStateLength = HexUIInternalTools.GetAnimatorClipLength(this.mwAnimator, "ModalWindow_In");
    this.closeStateLength = HexUIInternalTools.GetAnimatorClipLength(this.mwAnimator, "ModalWindow_Out");
  }

  private void InitEventSystem()
  {
    if ((Object) ControllerManager.instance == (Object) null)
      this.canProcessEventSystem = false;
    else if ((Object) this.cancelButton == (Object) null && (Object) this.confirmButton == (Object) null)
      this.canProcessEventSystem = false;
    else
      this.canProcessEventSystem = true;
  }

  private void CheckForEventButtons()
  {
    if (this.liftNavigationRestrictions || this.IsNavigationInFocus())
      return;
    if ((Object) this.cancelButton != (Object) null && !this.IsNavigationInFocus())
    {
      ControllerManager.instance.SelectUIObject(this.cancelButton.gameObject);
    }
    else
    {
      if (!((Object) this.confirmButton != (Object) null) || this.IsNavigationInFocus())
        return;
      ControllerManager.instance.SelectUIObject(this.confirmButton.gameObject);
    }
  }

  private bool IsNavigationInFocus()
  {
    return (Object) this.cancelButton != (Object) null && (Object) EventSystem.current.currentSelectedGameObject == (Object) this.cancelButton.gameObject || (Object) this.confirmButton != (Object) null && (Object) EventSystem.current.currentSelectedGameObject == (Object) this.confirmButton.gameObject;
  }

  public void UpdateUI()
  {
    if (!this.useCustomContent)
    {
      if ((Object) this.windowIcon != (Object) null)
        this.windowIcon.sprite = this.icon;
      if ((Object) this.windowTitle != (Object) null && (!this.useLocalization || string.IsNullOrEmpty(this.titleKey)))
        this.windowTitle.text = this.titleText;
      if ((Object) this.windowDescription != (Object) null && (!this.useLocalization || string.IsNullOrEmpty(this.titleKey)))
        this.windowDescription.text = this.descriptionText;
    }
    if (this.showCancelButton && (Object) this.cancelButton != (Object) null)
      this.cancelButton.gameObject.SetActive(true);
    else if ((Object) this.cancelButton != (Object) null)
      this.cancelButton.gameObject.SetActive(false);
    if (this.showConfirmButton && (Object) this.confirmButton != (Object) null)
    {
      this.confirmButton.gameObject.SetActive(true);
    }
    else
    {
      if (!((Object) this.confirmButton != (Object) null))
        return;
      this.confirmButton.gameObject.SetActive(false);
    }
  }

  public void OpenWindow()
  {
    if (this.isOn)
      return;
    if ((Object) EventSystem.current.currentSelectedGameObject != (Object) null)
      this.latestEventSystemObject = EventSystem.current.currentSelectedGameObject;
    this.gameObject.SetActive(true);
    this.isOn = true;
    this.StopCoroutine("DisableObject");
    this.StopCoroutine("DisableAnimator");
    this.StartCoroutine("DisableAnimator");
    this.mwAnimator.enabled = true;
    this.mwAnimator.SetFloat(this.animSpeedKey, this.animationSpeed);
    this.mwAnimator.Play(this.animIn);
    this.onOpen.Invoke();
  }

  public void CloseWindow()
  {
    if (!this.isOn)
      return;
    if (this.gameObject.activeSelf)
    {
      this.StopCoroutine("DisableObject");
      this.StopCoroutine("DisableAnimator");
      this.StartCoroutine("DisableObject");
    }
    this.isOn = false;
    this.mwAnimator.enabled = true;
    this.mwAnimator.SetFloat(this.animSpeedKey, this.animationSpeed);
    this.mwAnimator.Play(this.animOut);
    this.onClose.Invoke();
    if (!((Object) ControllerManager.instance != (Object) null) || !((Object) this.latestEventSystemObject != (Object) null) || !this.latestEventSystemObject.activeInHierarchy)
      return;
    ControllerManager.instance.SelectUIObject(this.latestEventSystemObject);
  }

  public void AnimateWindow()
  {
    if (!this.isOn)
      this.OpenWindow();
    else
      this.CloseWindow();
  }

  private IEnumerator DisableObject()
  {
    ModalWindowManager modalWindowManager = this;
    yield return (object) new WaitForSecondsRealtime(modalWindowManager.closeStateLength);
    if (modalWindowManager.closeBehaviour == ModalWindowManager.CloseBehaviour.Disable)
      modalWindowManager.gameObject.SetActive(false);
    else if (modalWindowManager.closeBehaviour == ModalWindowManager.CloseBehaviour.Destroy)
      Object.Destroy((Object) modalWindowManager.gameObject);
    modalWindowManager.mwAnimator.enabled = false;
  }

  private IEnumerator DisableAnimator()
  {
    yield return (object) new WaitForSecondsRealtime(this.openStateLength + 0.1f);
    this.mwAnimator.enabled = false;
  }

  public enum StartBehaviour
  {
    Enable,
    Disable,
  }

  public enum CloseBehaviour
  {
    Disable,
    Destroy,
  }

  public enum InputType
  {
    Focused,
    Free,
  }
}
