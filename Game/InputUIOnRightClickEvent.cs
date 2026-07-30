// Decompiled with JetBrains decompiler
// Type: InputUIOnRightClickEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class InputUIOnRightClickEvent : InputUIEventBase
{
  public InputUIOnRightClickEvent() => this.m_type = InputUIEventType.RightClick;

  public static string GetEventKey(long uiEventID)
  {
    return InputUIEventBase.GetEventKey(uiEventID, InputUIEventType.RightClick);
  }
}
