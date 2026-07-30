// Decompiled with JetBrains decompiler
// Type: InputLongPressRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputLongPressRegisterInfo : InputEventRegisterInfo<InputUILongPressEvent>
{
  public LongPressAcceptor m_acceptor;
  public InputUIEventLongPressCallBack m_OnLongPress;

  public override void RemoveListener()
  {
    base.RemoveListener();
    if ((Object) this.m_acceptor != (Object) null)
      this.m_acceptor.OnLongPress -= this.m_OnLongPress;
    this.m_acceptor = (LongPressAcceptor) null;
    this.m_OnLongPress = (InputUIEventLongPressCallBack) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    if (!((Object) this.m_acceptor != (Object) null))
      return;
    this.m_acceptor.OnLongPress += this.m_OnLongPress;
  }
}
