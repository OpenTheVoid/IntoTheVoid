// Decompiled with JetBrains decompiler
// Type: CODEROR.UI.UICustomButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace CODEROR.UI;

[DisallowMultipleComponent]
public class UICustomButton : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  IPointerDownHandler,
  IPointerUpHandler
{
  [SerializeField]
  private int clickResID;
  [SerializeField]
  private int onHoveResID;
  [SerializeField]
  private int onLeaveResID;
  private static readonly int Normal = Animator.StringToHash(nameof (Normal));
  private static readonly int Pressed = Animator.StringToHash(nameof (Pressed));
  private static readonly int Highlighted = Animator.StringToHash(nameof (Highlighted));
  public bool isInteractable = true;
  public bool isSelected;
  private bool isPressing;
  private bool isPointerInside;
  private Animator _animator;
  public const string AnimParamNormal = "Normal";
  public const string AnimParamDisable = "Disabled";
  public const string AnimParamPressed = "Pressed";
  public const string AnimParamHighlight = "Highlighted";
  public const string AnimParamSelected = "Selected";
  public UnityEvent onClick = new UnityEvent();
  public UnityEvent onHover = new UnityEvent();
  public UnityEvent onLeave = new UnityEvent();
  public UnityEvent onSelected = new UnityEvent();
  public UnityEvent onDeselected = new UnityEvent();
  [HideInInspector]
  public InputUIEventType m_eventType;
  [HideInInspector]
  public Action HoverCallBack;
  [HideInInspector]
  public Action LeaveCallBack;

  private void Awake()
  {
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
      this._animator = this.GetComponent<Animator>();
    this.UpdateVisual();
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    if (eventData.button == PointerEventData.InputButton.Left)
      this.m_eventType = InputUIEventType.Click;
    else if (eventData.button == PointerEventData.InputButton.Right)
      this.m_eventType = InputUIEventType.RightClick;
    this.InvokeOnClick();
  }

  public void InvokeOnClick()
  {
    this.PlaySoundByResID(this.clickResID);
    this.onClick.Invoke();
    InputManager.Dispatch<InputUIOnClickEvent>(new InputUIOnClickEvent());
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    if (!this.isInteractable || this.isSelected)
      return;
    this.isPressing = true;
    if (!((UnityEngine.Object) this._animator != (UnityEngine.Object) null))
      return;
    this._animator.SetTrigger(UICustomButton.Pressed);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    if (!this.isInteractable || !this.isPressing)
      return;
    this.isPressing = false;
    if (this.isPointerInside || !((UnityEngine.Object) this._animator != (UnityEngine.Object) null))
      return;
    this._animator.SetTrigger(UICustomButton.Normal);
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.isPointerInside = true;
    if (!this.isSelected && !this.isPressing && (UnityEngine.Object) this._animator != (UnityEngine.Object) null)
      this._animator.SetTrigger(UICustomButton.Highlighted);
    this.PlaySoundByResID(this.onHoveResID);
    this.onHover.Invoke();
    Action hoverCallBack = this.HoverCallBack;
    if (hoverCallBack == null)
      return;
    hoverCallBack();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!this.isInteractable)
      return;
    this.isPointerInside = false;
    this.isPressing = false;
    if (!this.isSelected && (UnityEngine.Object) this._animator != (UnityEngine.Object) null)
      this._animator.SetTrigger(UICustomButton.Normal);
    this.PlaySoundByResID(this.onLeaveResID);
    this.onLeave.Invoke();
    Action leaveCallBack = this.LeaveCallBack;
    if (leaveCallBack == null)
      return;
    leaveCallBack();
  }

  public void SetSelected(bool value)
  {
    if (!this.isInteractable)
      return;
    this.isSelected = value;
    if ((UnityEngine.Object) this._animator != (UnityEngine.Object) null)
      this._animator.SetTrigger(this.isSelected ? "Selected" : "Normal");
    if (this.isSelected)
      this.onSelected.Invoke();
    else
      this.onDeselected.Invoke();
  }

  public void IsInteractable(bool value)
  {
    this.isInteractable = value;
    string name = !this.isInteractable ? "Disabled" : (this.isSelected ? "Selected" : "Normal");
    if (!((UnityEngine.Object) this._animator != (UnityEngine.Object) null))
      return;
    this._animator.SetTrigger(name);
  }

  private void UpdateVisual()
  {
    if (!((UnityEngine.Object) this._animator != (UnityEngine.Object) null))
      return;
    this._animator.SetTrigger(UICustomButton.Normal);
  }

  private void PlaySoundByResID(int resID)
  {
    if (resID <= 0 || !Singleton<AudioManager>.HasInstance())
      return;
    Singleton<AudioManager>.instance.PlayVoice(resID);
  }
}
