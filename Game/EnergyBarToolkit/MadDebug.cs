// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadDebug
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadDebug
{
  public const string internalPostfix = "\nThis is an internal error. Please report this to support@madpixelmachine.com";
  private static HashSet<string> messages = new HashSet<string>();

  public static void Assert(bool condition, string message)
  {
    if (!condition)
      throw new MadDebug.AssertException(message);
  }

  public static void Log(string message) => MadDebug.Log(message, (UnityEngine.Object) null);

  public static void Log(string message, UnityEngine.Object context)
  {
  }

  public static void LogOnce(string message) => MadDebug.LogOnce(message, (UnityEngine.Object) null);

  public static void LogOnce(string message, UnityEngine.Object context)
  {
    if (MadDebug.messages.Contains(message))
      return;
    MadDebug.messages.Add(message);
    Debug.Log((object) message, context);
  }

  public static void LogWarningOnce(string message)
  {
    MadDebug.LogWarningOnce(message, (UnityEngine.Object) null);
  }

  public static void LogWarningOnce(string message, UnityEngine.Object context)
  {
    if (MadDebug.messages.Contains(message))
      return;
    MadDebug.messages.Add(message);
    Debug.LogWarning((object) message, context);
  }

  public static void LogErrorOnce(string message) => MadDebug.LogErrorOnce(message, (UnityEngine.Object) null);

  public static void LogErrorOnce(string message, UnityEngine.Object context)
  {
    if (MadDebug.messages.Contains(message))
      return;
    MadDebug.messages.Add(message);
    Debug.LogError((object) message, context);
  }

  public static void Internal(string message)
  {
    Debug.LogError((object) (message + "\nThis is an internal error. Please report this to support@madpixelmachine.com"));
  }

  public static void Internal(string message, UnityEngine.Object context)
  {
    Debug.LogError((object) (message + "\nThis is an internal error. Please report this to support@madpixelmachine.com"), context);
  }

  public class AssertException(string message) : Exception(message)
  {
  }
}
