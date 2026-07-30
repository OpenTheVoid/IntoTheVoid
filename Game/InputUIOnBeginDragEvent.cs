// Decompiled with JetBrains decompiler
// Type: InputUIOnBeginDragEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class InputUIOnBeginDragEvent : InputUIEventBase
{
  public Vector2 m_dragPosition;
  public Vector2 m_delta;

  public InputUIOnBeginDragEvent() => this.m_type = InputUIEventType.BeginDrag;

  public static string GetEventKey(long uiEventKey)
  {
    return InputUIEventBase.GetEventKey(uiEventKey, InputUIEventType.BeginDrag);
  }
}
