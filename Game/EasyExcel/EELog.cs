// Decompiled with JetBrains decompiler
// Type: EasyExcel.EELog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EasyExcel;

public static class EELog
{
  public static void Log(string message)
  {
    if (Application.isPlaying)
      return;
    Debug.Log((object) ("[EasyExcel] " + message));
  }

  public static void LogWarning(string message)
  {
    if (Application.isPlaying)
      return;
    Debug.LogWarning((object) ("[EasyExcel] " + message));
  }

  public static void LogError(string message)
  {
    if (Application.isPlaying)
      LogManager.LogError("[EasyExcel] " + message);
    else
      Debug.LogError((object) ("[EasyExcel] " + message));
  }
}
