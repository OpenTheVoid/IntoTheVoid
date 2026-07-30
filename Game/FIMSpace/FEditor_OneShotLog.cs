// Decompiled with JetBrains decompiler
// Type: FIMSpace.FEditor_OneShotLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Diagnostics;
using UnityEngine;

#nullable disable
namespace FIMSpace;

public static class FEditor_OneShotLog
{
  public static bool CanDrawLog(
    string id,
    int delayToNextCallInSeconds = 2147483647 /*0x7FFFFFFF*/,
    int callLimitBeforeTimeMove = 1,
    int logSeparation = 0)
  {
    int id1 = Process.GetCurrentProcess().Id;
    if (PlayerPrefs.GetInt(id + "s", 0) != id1)
    {
      PlayerPrefs.SetInt(id + "s", id1);
      PlayerPrefs.SetString(id + "acc", DateTime.Now.ToBinary().ToString());
      PlayerPrefs.SetInt(id + "counter", 0);
      PlayerPrefs.SetInt(id + "sep", logSeparation);
      if (delayToNextCallInSeconds == int.MaxValue)
        return true;
    }
    else if (delayToNextCallInSeconds == int.MaxValue)
      return false;
    string s = PlayerPrefs.GetString(id + "acc");
    int num1 = PlayerPrefs.GetInt(id + "counter");
    int num2 = PlayerPrefs.GetInt(id + "sep");
    long dateData = default;
    ref long local = ref dateData;
    if (!long.TryParse(s, out local))
      return false;
    if (DateTime.Now.Subtract(DateTime.FromBinary(dateData)).TotalSeconds > (double) delayToNextCallInSeconds)
    {
      PlayerPrefs.SetInt(id + "counter", 0);
      num1 = 0;
      PlayerPrefs.SetString(id + "acc", DateTime.Now.ToBinary().ToString());
    }
    int num3 = num2 + 1;
    PlayerPrefs.SetInt(id + "sep", num3);
    if (num3 >= logSeparation)
    {
      int num4 = 0;
      PlayerPrefs.SetInt(id + "sep", num4);
      int num5 = num1 + 1;
      PlayerPrefs.SetInt(id + "counter", num5);
      if (num5 - 1 < callLimitBeforeTimeMove)
        return true;
    }
    return false;
  }

  public static bool EditorCanDrawLog(
    string id,
    int delayToNextCallInSeconds = 2147483647 /*0x7FFFFFFF*/,
    int callLimitBeforeTimeMove = 1,
    int logSeparation = 0)
  {
    return false;
  }
}
