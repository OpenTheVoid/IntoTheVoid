// Decompiled with JetBrains decompiler
// Type: InputDoubleClickRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputDoubleClickRegisterInfo : InputEventRegisterInfo<InputUIDoubleClickEvent>
{
  public DoubleClickAcceptor m_acceptor;
  public InputUIEventDoubleClickCallBack m_OnDoubleClick;

  public override void AddListener()
  {
    base.AddListener();
    if (!((Object) this.m_acceptor != (Object) null))
      return;
    this.m_acceptor.OnDoubleClick += this.m_OnDoubleClick;
  }

  public override void RemoveListener()
  {
    base.RemoveListener();
    if ((Object) this.m_acceptor != (Object) null)
      this.m_acceptor.OnDoubleClick -= this.m_OnDoubleClick;
    this.m_acceptor = (DoubleClickAcceptor) null;
    this.m_OnDoubleClick = (InputUIEventDoubleClickCallBack) null;
  }
}
