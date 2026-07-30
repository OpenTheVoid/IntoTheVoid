// Decompiled with JetBrains decompiler
// Type: InputUIOnMouseEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class InputUIOnMouseEvent : InputUIEventBase
{
  public bool m_isDown;

  public static string GetEventKey(long uiEventKey, bool isDown)
  {
    InputUIEventType type = isDown ? InputUIEventType.PressDown : InputUIEventType.PressUp;
    return InputUIEventBase.GetEventKey(uiEventKey, type);
  }
}
