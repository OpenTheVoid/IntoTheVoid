// Decompiled with JetBrains decompiler
// Type: InputUIInputEndEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class InputUIInputEndEvent : InputUIEventBase
{
  public string str;

  public InputUIInputEndEvent() => this.m_type = InputUIEventType.InputEnd;

  public static string GetEventKey(long uiEventKey)
  {
    return InputUIEventBase.GetEventKey(uiEventKey, InputUIEventType.InputEnd);
  }
}
