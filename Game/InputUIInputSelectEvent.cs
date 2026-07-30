// Decompiled with JetBrains decompiler
// Type: InputUIInputSelectEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public class InputUIInputSelectEvent : InputUIEventBase
{
  public string str;

  public InputUIInputSelectEvent() => this.m_type = InputUIEventType.InputSelect;

  public static string GetEventKey(long uiEventKey)
  {
    return InputUIEventBase.GetEventKey(uiEventKey, InputUIEventType.InputSelect);
  }
}
