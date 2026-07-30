// Decompiled with JetBrains decompiler
// Type: EventHandRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
public class EventHandRegisterInfo
{
  public Enum m_EventKey;
  public EventHandle m_handle;

  public void RemoveListener() => GlobalEvent.RemoveEvent(this.m_EventKey, this.m_handle);
}
