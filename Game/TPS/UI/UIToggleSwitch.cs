// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIToggleSwitch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace TPS.UI;

public class UIToggleSwitch : Toggle
{
  public const string AnimParamNormal = "Normal";
  public const string AnimParamPressed = "Pressed";
  public const string AnimParamSelected = "Selected";
  public const string AnimParamHighlight = "Highlighted";
  private static readonly int Normal = Animator.StringToHash(nameof (Normal));
  private static readonly int Pressed = Animator.StringToHash(nameof (Pressed));
  private static readonly int Highlighted = Animator.StringToHash(nameof (Highlighted));
  private bool oldState;
  private bool isPressing;
  private bool isPointerInside;
  [SerializeField]
  private Animator animator;
  [SerializeField]
  private GameObject ctrlObj;

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.GetComponent<Animator>();
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.oldState = this.isOn;
    this.onValueChanged.AddListener(new UnityAction<bool>(this.OnToggleStateChanged));
    this.EvaluateAndToggleContent();
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.onValueChanged.RemoveListener(new UnityAction<bool>(this.OnToggleStateChanged));
  }

  protected override void DoStateTransition(Selectable.SelectionState state, bool instant)
  {
  }

  private void OnToggleStateChanged(bool state)
  {
    if (!this.IsActive() || !Application.isPlaying || this.oldState == state)
      return;
    this.oldState = state;
    this.EvaluateAndToggleContent();
    if (!((Object) this.animator != (Object) null))
      return;
    this.animator.SetTrigger(this.isOn ? "Selected" : "Normal");
  }

  private void EvaluateAndToggleContent()
  {
    if ((Object) this.targetGraphic != (Object) null)
      this.targetGraphic.gameObject.UICustomActive(!this.isOn);
    if ((Object) this.graphic != (Object) null)
      this.graphic.gameObject.UICustomActive(this.isOn);
    if (!((Object) this.ctrlObj != (Object) null))
      return;
    this.ctrlObj.UICustomActive(this.isOn);
  }

  public override void OnPointerEnter(PointerEventData eventData)
  {
    base.OnPointerEnter(eventData);
    this.isPointerInside = true;
    if (this.isOn || this.isPressing || !((Object) this.animator != (Object) null))
      return;
    this.animator.SetTrigger(UIToggleSwitch.Highlighted);
  }

  public override void OnPointerExit(PointerEventData eventData)
  {
    base.OnPointerExit(eventData);
    this.isPointerInside = false;
    this.isPressing = false;
    if (this.isOn || !((Object) this.animator != (Object) null))
      return;
    this.animator.SetTrigger(UIToggleSwitch.Normal);
  }

  public override void OnPointerDown(PointerEventData eventData)
  {
    if (this.isOn)
      return;
    base.OnPointerDown(eventData);
    this.isPressing = true;
    if (!((Object) this.animator != (Object) null))
      return;
    this.animator.SetTrigger(UIToggleSwitch.Pressed);
  }

  public override void OnPointerUp(PointerEventData eventData)
  {
    if (this.isOn)
      return;
    base.OnPointerUp(eventData);
    this.isPressing = false;
    if (this.isPointerInside || !((Object) this.animator != (Object) null))
      return;
    this.animator.SetTrigger(UIToggleSwitch.Normal);
  }
}
