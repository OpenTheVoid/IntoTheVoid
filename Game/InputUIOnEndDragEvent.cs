// Decompiled with JetBrains decompiler
// Type: InputUIOnEndDragEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class InputUIOnEndDragEvent : InputUIEventBase
{
  public Vector2 m_dragPosition;
  public Vector2 m_delta;

  public InputUIOnEndDragEvent() => this.m_type = InputUIEventType.EndDrag;

  public static string GetEventKey(long eventID)
  {
    return InputUIEventBase.GetEventKey(eventID, InputUIEventType.EndDrag);
  }
}
