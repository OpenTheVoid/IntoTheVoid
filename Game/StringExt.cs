// Decompiled with JetBrains decompiler
// Type: StringExt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text;

#nullable disable
public static class StringExt
{
  private static string _stringBuilderTxt;

  private static StringBuilder StringBuilder { get; set; }

  public static void Init()
  {
    if (StringExt.StringBuilder != null)
      return;
    StringExt.StringBuilder = new StringBuilder(100);
    StringExt._stringBuilderTxt = string.Empty;
    StringExt._stringBuilderTxt = StringExt.StringBuilder.GetGarbageFreeString();
  }

  public static string Format<A>(string format_string, A arg1) where A : IConvertible
  {
    StringExt.StringBuilder.GarbageFreeClear();
    StringExt.StringBuilder.ConcatFormat<A, int, int, int>(format_string, arg1, 0, 0, 0);
    return StringExt._stringBuilderTxt;
  }

  public static string Format<A, B>(string format_string, A arg1, B arg2)
    where A : IConvertible
    where B : IConvertible
  {
    StringExt.StringBuilder.GarbageFreeClear();
    StringExt.StringBuilder.ConcatFormat<A, B, int, int>(format_string, arg1, arg2, 0, 0);
    return StringExt._stringBuilderTxt;
  }

  public static string Format<A, B, C>(string format_string, A arg1, B arg2, C arg3)
    where A : IConvertible
    where B : IConvertible
    where C : IConvertible
  {
    StringExt.StringBuilder.GarbageFreeClear();
    StringExt.StringBuilder.ConcatFormat<A, B, C, int>(format_string, arg1, arg2, arg3, 0);
    return StringExt._stringBuilderTxt;
  }

  public static string Format<A, B, C, D>(string format_string, A arg1, B arg2, C arg3, D arg4)
    where A : IConvertible
    where B : IConvertible
    where C : IConvertible
    where D : IConvertible
  {
    StringExt.StringBuilder.GarbageFreeClear();
    StringExt.StringBuilder.ConcatFormat<A, B, C, D>(format_string, arg1, arg2, arg3, arg4);
    return StringExt._stringBuilderTxt;
  }
}
