// Decompiled with JetBrains decompiler
// Type: XLua.MonoPInvokeCallbackAttribute
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace XLua;

public class MonoPInvokeCallbackAttribute : Attribute
{
  private Type type;

  public MonoPInvokeCallbackAttribute(Type t) => this.type = t;
}
