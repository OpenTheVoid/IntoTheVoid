// Decompiled with JetBrains decompiler
// Type: InputButtonClickRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputButtonClickRegisterInfo : InputEventRegisterInfo<InputUIOnClickEvent>
{
  public Button m_button;
  public UnityAction m_OnClick;
  public UnityAction m_OnRightClick;
  private float cdSecond = 0.3f;
  private int cdInvokeNum;
  private CoroutineHandle corHandle;

  public bool inCD { private set; get; }

  public override void RemoveListener()
  {
    this.ResetCD();
    base.RemoveListener();
    if (!((UnityEngine.Object) this.m_button != (UnityEngine.Object) null))
      return;
    this.m_button.onClick.RemoveListener(this.m_OnClick);
    EventTrigger component = this.m_button.GetComponent<EventTrigger>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.triggers.RemoveAll((Predicate<EventTrigger.Entry>) (e => e.eventID == EventTriggerType.PointerClick));
    this.m_button = (Button) null;
    this.m_OnClick = (UnityAction) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    if (!((UnityEngine.Object) this.m_button != (UnityEngine.Object) null) || this.m_OnClick == null)
      return;
    this.m_button.onClick.AddListener(this.m_OnClick);
  }

  public void StartCDCalculate()
  {
    if (!(bool) (UnityEngine.Object) this.m_button || this.inCD)
      return;
    this.inCD = true;
    this.cdInvokeNum = 0;
    if (this.corHandle.IsValid)
      Timing.KillCoroutines(this.corHandle);
    this.corHandle = Timing.CallDelayed(this.cdSecond, new Action(this.ResetCD), this.m_button.gameObject);
  }

  public bool IsInCD()
  {
    if (this.inCD && this.cdInvokeNum <= 2)
    {
      ++this.cdInvokeNum;
      return true;
    }
    this.ResetCD();
    return false;
  }

  public override void OnInit() => this.ResetCD();

  public override void OnPop() => this.ResetCD();

  private void ResetCD()
  {
    if (this.corHandle.IsValid)
      Timing.KillCoroutines(this.corHandle);
    this.inCD = false;
    this.cdInvokeNum = 0;
  }
}
