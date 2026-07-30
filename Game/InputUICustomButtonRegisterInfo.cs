// Decompiled with JetBrains decompiler
// Type: InputUICustomButtonRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.UI;
using MEC;
using System;
using UnityEngine.Events;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputUICustomButtonRegisterInfo : InputEventRegisterInfo<InputUICustomButtonEvent>
{
  public UICustomButton m_button;
  public UnityAction m_OnClick;
  private float cdSecond = 0.3f;
  private int cdInvokeNum;
  private CoroutineHandle corHandle;

  public bool inCD { private set; get; }

  public override void RemoveListener()
  {
    this.ResetCD();
    base.RemoveListener();
    if ((UnityEngine.Object) this.m_button != (UnityEngine.Object) null && this.m_OnClick != null)
      this.m_button.onClick.RemoveListener(this.m_OnClick);
    this.m_button = (UICustomButton) null;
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
