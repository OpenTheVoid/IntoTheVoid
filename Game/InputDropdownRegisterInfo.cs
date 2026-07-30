// Decompiled with JetBrains decompiler
// Type: InputDropdownRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine.Events;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputDropdownRegisterInfo : InputEventRegisterInfo<InputUIDropDownEvent>
{
  public TMP_Dropdown m_dropdown;
  public UnityAction<int> m_dropChange;

  public override void RemoveListener()
  {
    base.RemoveListener();
    this.m_dropdown.onValueChanged.RemoveListener(this.m_dropChange);
    this.m_dropdown = (TMP_Dropdown) null;
    this.m_dropChange = (UnityAction<int>) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    this.m_dropdown.onValueChanged.AddListener(this.m_dropChange);
  }
}
