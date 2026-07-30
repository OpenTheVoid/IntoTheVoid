// Decompiled with JetBrains decompiler
// Type: TPSFramework.WebUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPSFramework;

public static class WebUtility
{
  public static string EscapeString(string stringToEscape) => Uri.EscapeDataString(stringToEscape);

  public static string UnescapeString(string stringToUnescape)
  {
    return Uri.UnescapeDataString(stringToUnescape);
  }
}
