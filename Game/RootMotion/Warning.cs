// Decompiled with JetBrains decompiler
// Type: RootMotion.Warning
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion;

public static class Warning
{
  public static bool logged;

  public static void Log(string message, Warning.Logger logger, bool logInEditMode = false)
  {
    if (!logInEditMode && !Application.isPlaying || Warning.logged)
      return;
    if (logger != null)
      logger(message);
    Warning.logged = true;
  }

  public static void Log(string message, Transform context, bool logInEditMode = false)
  {
    if (!logInEditMode && !Application.isPlaying || Warning.logged)
      return;
    Debug.LogWarning((object) message, (Object) context);
    Warning.logged = true;
  }

  public delegate void Logger(string message);
}
