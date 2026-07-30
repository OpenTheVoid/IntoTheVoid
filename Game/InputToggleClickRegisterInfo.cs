// Decompiled with JetBrains decompiler
// Type: InputToggleClickRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputToggleClickRegisterInfo : InputEventRegisterInfo<InputUIToggleChangeEvent>
{
  public Toggle m_toggle;
  public UnityAction<bool> m_ToggleChange;

  public override void RemoveListener()
  {
    base.RemoveListener();
    this.m_toggle.onValueChanged.RemoveListener(this.m_ToggleChange);
    this.m_toggle = (Toggle) null;
    this.m_ToggleChange = (UnityAction<bool>) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    this.m_toggle.onValueChanged.AddListener(this.m_ToggleChange);
  }
}
