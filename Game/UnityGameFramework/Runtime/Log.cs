// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.Log
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Diagnostics;

#nullable disable
namespace UnityGameFramework.Runtime;

public static class Log
{
  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug(object message) => GameFrameworkLog.Debug(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug(string message) => GameFrameworkLog.Debug(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T>(string format, T arg) => GameFrameworkLog.Debug<T>(format, arg);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2>(string format, T1 arg1, T2 arg2)
  {
    GameFrameworkLog.Debug<T1, T2>(format, arg1, arg2);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
  {
    GameFrameworkLog.Debug<T1, T2, T3>(format, arg1, arg2, arg3);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
  {
    GameFrameworkLog.Debug<T1, T2, T3, T4>(format, arg1, arg2, arg3, arg4);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5)
  {
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5>(format, arg1, arg2, arg3, arg4, arg5);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6)
  {
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6>(format, arg1, arg2, arg3, arg4, arg5, arg6);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7)
  {
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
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
    GameFrameworkLog.Debug<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info(object message) => GameFrameworkLog.Info(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info(string message) => GameFrameworkLog.Info(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T>(string format, T arg) => GameFrameworkLog.Info<T>(format, arg);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2>(string format, T1 arg1, T2 arg2)
  {
    GameFrameworkLog.Info<T1, T2>(format, arg1, arg2);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
  {
    GameFrameworkLog.Info<T1, T2, T3>(format, arg1, arg2, arg3);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
  {
    GameFrameworkLog.Info<T1, T2, T3, T4>(format, arg1, arg2, arg3, arg4);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5)
  {
    GameFrameworkLog.Info<T1, T2, T3, T4, T5>(format, arg1, arg2, arg3, arg4, arg5);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6)
  {
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6>(format, arg1, arg2, arg3, arg4, arg5, arg6);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7)
  {
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_INFO_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  public static void Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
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
    GameFrameworkLog.Info<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning(object message) => GameFrameworkLog.Warning(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning(string message) => GameFrameworkLog.Warning(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T>(string format, T arg) => GameFrameworkLog.Warning<T>(format, arg);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2>(string format, T1 arg1, T2 arg2)
  {
    GameFrameworkLog.Warning<T1, T2>(format, arg1, arg2);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
  {
    GameFrameworkLog.Warning<T1, T2, T3>(format, arg1, arg2, arg3);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
  {
    GameFrameworkLog.Warning<T1, T2, T3, T4>(format, arg1, arg2, arg3, arg4);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5)
  {
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5>(format, arg1, arg2, arg3, arg4, arg5);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6)
  {
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6>(format, arg1, arg2, arg3, arg4, arg5, arg6);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7)
  {
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_WARNING_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  public static void Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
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
    GameFrameworkLog.Warning<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error(object message) => GameFrameworkLog.Error(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error(string message) => GameFrameworkLog.Error(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T>(string format, T arg) => GameFrameworkLog.Error<T>(format, arg);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2>(string format, T1 arg1, T2 arg2)
  {
    GameFrameworkLog.Error<T1, T2>(format, arg1, arg2);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
  {
    GameFrameworkLog.Error<T1, T2, T3>(format, arg1, arg2, arg3);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
  {
    GameFrameworkLog.Error<T1, T2, T3, T4>(format, arg1, arg2, arg3, arg4);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5)
  {
    GameFrameworkLog.Error<T1, T2, T3, T4, T5>(format, arg1, arg2, arg3, arg4, arg5);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6)
  {
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6>(format, arg1, arg2, arg3, arg4, arg5, arg6);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7)
  {
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_ERROR_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  public static void Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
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
    GameFrameworkLog.Error<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal(object message) => GameFrameworkLog.Fatal(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal(string message) => GameFrameworkLog.Fatal(message);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T>(string format, T arg) => GameFrameworkLog.Fatal<T>(format, arg);

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2>(string format, T1 arg1, T2 arg2)
  {
    GameFrameworkLog.Fatal<T1, T2>(format, arg1, arg2);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3>(string format, T1 arg1, T2 arg2, T3 arg3)
  {
    GameFrameworkLog.Fatal<T1, T2, T3>(format, arg1, arg2, arg3);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4>(string format, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
  {
    GameFrameworkLog.Fatal<T1, T2, T3, T4>(format, arg1, arg2, arg3, arg4);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5)
  {
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5>(format, arg1, arg2, arg3, arg4, arg5);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6)
  {
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6>(format, arg1, arg2, arg3, arg4, arg5, arg6);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7>(
    string format,
    T1 arg1,
    T2 arg2,
    T3 arg3,
    T4 arg4,
    T5 arg5,
    T6 arg6,
    T7 arg7)
  {
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15);
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_FATAL_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  [Conditional("ENABLE_INFO_AND_ABOVE_LOG")]
  [Conditional("ENABLE_WARNING_AND_ABOVE_LOG")]
  [Conditional("ENABLE_ERROR_AND_ABOVE_LOG")]
  [Conditional("ENABLE_FATAL_AND_ABOVE_LOG")]
  public static void Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(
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
    GameFrameworkLog.Fatal<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11, T12, T13, T14, T15, T16>(format, arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
  }
}
