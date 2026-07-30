// Decompiled with JetBrains decompiler
// Type: InputScrollRectRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputScrollRectRegisterInfo : InputEventRegisterInfo<InputUIOnScrollEvent>
{
  public ScrollRect m_scroll;
  public UnityAction<Vector2> m_ScrollChange;

  public override void RemoveListener()
  {
    base.RemoveListener();
    this.m_scroll.onValueChanged.RemoveListener(this.m_ScrollChange);
    this.m_scroll = (ScrollRect) null;
    this.m_ScrollChange = (UnityAction<Vector2>) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    this.m_scroll.onValueChanged.AddListener(this.m_ScrollChange);
  }
}
