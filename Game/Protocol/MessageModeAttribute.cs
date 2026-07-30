// Decompiled with JetBrains decompiler
// Type: Protocol.MessageModeAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace Protocol;

[AttributeUsage(AttributeTargets.Class)]
public class MessageModeAttribute : Attribute
{
  public SendMode Mode;

  public MessageModeAttribute(SendMode mode) => this.Mode = mode;
}
