// Decompiled with JetBrains decompiler
// Type: InputDragRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputDragRegisterInfo : InputEventRegisterInfo<InputUIOnDragEvent>
{
  public DragAcceptor m_acceptor;
  public InputUIEventDragCallBack m_OnDrag;

  public override void AddListener()
  {
    base.AddListener();
    if (!((Object) this.m_acceptor != (Object) null))
      return;
    this.m_acceptor.m_OnDrag += this.m_OnDrag;
  }

  public override void RemoveListener()
  {
    base.RemoveListener();
    if ((Object) this.m_acceptor != (Object) null)
      this.m_acceptor.m_OnDrag -= this.m_OnDrag;
    this.m_acceptor = (DragAcceptor) null;
    this.m_OnDrag = (InputUIEventDragCallBack) null;
  }
}
