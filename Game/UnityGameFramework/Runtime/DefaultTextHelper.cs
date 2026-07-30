// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultTextHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Text;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultTextHelper : GameFramework.Utility.Text.ITextHelper
{
  private const int StringBuilderCapacity = 1024 /*0x0400*/;
  [ThreadStatic]
  private static StringBuilder s_CachedStringBuilder;

  public string Format<T>(string format, T arg)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2>(string format, T1 arg1, T2 arg2)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9, (object) arg10);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9, (object) arg10, (object) arg11);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9, (object) arg10, (object) arg11, (object) arg12);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9, (object) arg10, (object) arg11, (object) arg12, (object) arg13);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13,
    T14 arg14)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9, (object) arg10, (object) arg11, (object) arg12, (object) arg13, (object) arg14);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13,
    T14 arg14,
    T15 arg15)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9, (object) arg10, (object) arg11, (object) arg12, (object) arg13, (object) arg14, (object) arg15);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  public string Format<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7,
    T8 arg8,
    T9 arg9,
    T10 arg10,
    T11 arg11,
    T12 arg12,
    T13 arg13,
    T14 arg14,
    T15 arg15,
    T16 arg16)
  {
    if (format == null)
      throw new GameFrameworkException("Format is invalid.");
    DefaultTextHelper.CheckCachedStringBuilder();
    DefaultTextHelper.s_CachedStringBuilder.Length = 0;
    DefaultTextHelper.s_CachedStringBuilder.AppendFormat(format, (object) arg1, (object) arg2, (object) arg3, (object) arg4, (object) arg5, (object) arg6, (object) arg7, (object) arg8, (object) arg9, (object) arg10, (object) arg11, (object) arg12, (object) arg13, (object) arg14, (object) arg15, (object) arg16);
    return DefaultTextHelper.s_CachedStringBuilder.ToString();
  }

  private static void CheckCachedStringBuilder()
  {
    if (DefaultTextHelper.s_CachedStringBuilder != null)
      return;
    DefaultTextHelper.s_CachedStringBuilder = new StringBuilder(1024 /*0x0400*/);
  }
}
