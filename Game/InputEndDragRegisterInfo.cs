// Decompiled with JetBrains decompiler
// Type: InputEndDragRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputEndDragRegisterInfo : InputEventRegisterInfo<InputUIOnEndDragEvent>
{
  public DragAcceptor m_acceptor;
  public InputUIEventDragCallBack m_OnEndDrag;

  public override void AddListener()
  {
    base.AddListener();
    if (!((Object) this.m_acceptor != (Object) null))
      return;
    this.m_acceptor.m_OnEndDrag += this.m_OnEndDrag;
  }

  public override void RemoveListener()
  {
    base.RemoveListener();
    if ((Object) this.m_acceptor != (Object) null)
      this.m_acceptor.m_OnEndDrag -= this.m_OnEndDrag;
    this.m_acceptor = (DragAcceptor) null;
    this.m_OnEndDrag = (InputUIEventDragCallBack) null;
  }
}
