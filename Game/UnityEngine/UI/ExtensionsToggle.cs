// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.ExtensionsToggle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Runtime.CompilerServices;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

#nullable disable
namespace UnityEngine.UI;

[AddComponentMenu("UI/Extensions/Extensions Toggle", 31 /*0x1F*/)]
[RequireComponent(typeof (RectTransform))]
public class ExtensionsToggle : 
  Selectable,
  IPointerClickHandler,
  IEventSystemHandler,
  ISubmitHandler,
  ICanvasElement
{
  public string UniqueID;
  public ExtensionsToggle.ToggleTransition toggleTransition = ExtensionsToggle.ToggleTransition.Fade;
  public Graphic graphic;
  [SerializeField]
  private ExtensionsToggleGroup m_Group;
  [Tooltip("Use this event if you only need the bool state of the toggle that was changed")]
  public ExtensionsToggle.ToggleEvent onValueChanged = new ExtensionsToggle.ToggleEvent();
  [Tooltip("Use this event if you need access to the toggle that was changed")]
  public ExtensionsToggle.ToggleEventObject onToggleChanged = new ExtensionsToggle.ToggleEventObject();
  [FormerlySerializedAs("m_IsActive")]
  [Tooltip("Is the toggle currently on or off?")]
  [SerializeField]
  private bool m_IsOn;

  public ExtensionsToggleGroup Group
  {
    get => this.m_Group;
    set
    {
      this.m_Group = value;
      this.SetToggleGroup(this.m_Group, true);
      this.PlayEffect(true);
    }
  }

  protected ExtensionsToggle()
  {
  }

  public virtual void Rebuild(CanvasUpdate executing)
  {
  }

  public virtual void LayoutComplete()
  {
  }

  public virtual void GraphicUpdateComplete()
  {
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.SetToggleGroup(this.m_Group, false);
    this.PlayEffect(true);
  }

  protected override void OnDisable()
  {
    this.SetToggleGroup((ExtensionsToggleGroup) null, false);
    base.OnDisable();
  }

  protected override void OnDidApplyAnimationProperties()
  {
    if ((UnityEngine.Object) this.graphic != (UnityEngine.Object) null)
    {
      bool flag = !Mathf.Approximately(this.graphic.canvasRenderer.GetColor().a, 0.0f);
      if (this.m_IsOn != flag)
      {
        this.m_IsOn = flag;
        this.Set(!flag);
      }
    }
    base.OnDidApplyAnimationProperties();
  }

  private void SetToggleGroup(ExtensionsToggleGroup newGroup, bool setMemberValue)
  {
    ExtensionsToggleGroup group = this.m_Group;
    if ((UnityEngine.Object) this.m_Group != (UnityEngine.Object) null)
      this.m_Group.UnregisterToggle(this);
    if (setMemberValue)
      this.m_Group = newGroup;
    if ((UnityEngine.Object) this.m_Group != (UnityEngine.Object) null && this.IsActive())
      this.m_Group.RegisterToggle(this);
    if (!((UnityEngine.Object) newGroup != (UnityEngine.Object) null) || !((UnityEngine.Object) newGroup != (UnityEngine.Object) group) || !this.IsOn || !this.IsActive())
      return;
    this.m_Group.NotifyToggleOn(this);
  }

  public bool IsOn
  {
    get => this.m_IsOn;
    set => this.Set(value);
  }

  private void Set(bool value) => this.Set(value, true);

  private void Set(bool value, bool sendCallback)
  {
    if (this.m_IsOn == value)
      return;
    this.m_IsOn = value;
    if ((UnityEngine.Object) this.m_Group != (UnityEngine.Object) null && this.IsActive() && (this.m_IsOn || !this.m_Group.AnyTogglesOn() && !this.m_Group.AllowSwitchOff))
    {
      this.m_IsOn = true;
      this.m_Group.NotifyToggleOn(this);
    }
    this.PlayEffect(this.toggleTransition == ExtensionsToggle.ToggleTransition.None);
    if (!sendCallback)
      return;
    this.onValueChanged.Invoke(this.m_IsOn);
    this.onToggleChanged.Invoke(this);
  }

  private void PlayEffect(bool instant)
  {
    if ((UnityEngine.Object) this.graphic == (UnityEngine.Object) null)
      return;
    this.graphic.CrossFadeAlpha(this.m_IsOn ? 1f : 0.0f, instant ? 0.0f : 0.1f, true);
  }

  protected override void Start() => this.PlayEffect(true);

  private void InternalToggle()
  {
    if (!this.IsActive() || !this.IsInteractable())
      return;
    this.IsOn = !this.IsOn;
  }

  public virtual void OnPointerClick(PointerEventData eventData)
  {
    if (eventData.button != PointerEventData.InputButton.Left)
      return;
    this.InternalToggle();
  }

  public virtual void OnSubmit(BaseEventData eventData) => this.InternalToggle();

  Transform ICanvasElement.transform => this.transform;

  public enum ToggleTransition
  {
    None,
    Fade,
  }

  [Serializable]
  public class ToggleEvent : UnityEvent<bool>
  {
  }

  [Serializable]
  public class ToggleEventObject : UnityEvent<ExtensionsToggle>
  {
  }
}
