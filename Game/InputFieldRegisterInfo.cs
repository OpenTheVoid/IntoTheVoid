// Decompiled with JetBrains decompiler
// Type: InputFieldRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine.Events;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputFieldRegisterInfo : InputEventRegisterInfo<InputUIInputFieldEvent>
{
  public TMP_InputField m_inputField;
  public UnityAction<string> m_iputChange;

  public override void RemoveListener()
  {
    base.RemoveListener();
    this.m_inputField.onValueChanged.RemoveListener(this.m_iputChange);
    this.m_inputField = (TMP_InputField) null;
    this.m_iputChange = (UnityAction<string>) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    this.m_inputField.onValueChanged.AddListener(this.m_iputChange);
  }
}
