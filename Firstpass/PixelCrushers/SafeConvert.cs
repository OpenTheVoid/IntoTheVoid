// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SafeConvert
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Globalization;

#nullable disable
namespace PixelCrushers;

public static class SafeConvert
{
  private const string CommaTag = "%COMMA%";
  private const string DoubleQuoteTag = "%QUOTE%";
  private const string NewlineTag = "%NEWLINE%";

  public static int ToInt(string s)
  {
    int result;
    return !int.TryParse(s, out result) ? 0 : result;
  }

  public static float ToFloat(string s)
  {
    float result;
    return !float.TryParse(s, NumberStyles.Any, (IFormatProvider) CultureInfo.InvariantCulture, out result) ? 0.0f : result;
  }

  public static string ToSerializedElement(string s)
  {
    return s.Contains(",") || s.Contains("\"") || s.Contains("\n") ? s.Replace(",", "%COMMA%").Replace("\"", "%QUOTE%").Replace("\n", "%NEWLINE%") : s;
  }

  public static string FromSerializedElement(string s)
  {
    return s.Contains("%COMMA%") || s.Contains("%QUOTE%") || s.Contains("%NEWLINE%") ? s.Replace("%COMMA%", ",").Replace("%QUOTE%", "\"").Replace("%NEWLINE%", "\n") : s;
  }
}
