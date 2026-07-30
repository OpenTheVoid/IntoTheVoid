// Decompiled with JetBrains decompiler
// Type: Yielders
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Comparers;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public static class Yielders
{
  public static bool Enabled = true;
  public static int _internalCounter = 0;
  private static WaitForEndOfFrame _endOfFrame = new WaitForEndOfFrame();
  private static WaitForFixedUpdate _fixedUpdate = new WaitForFixedUpdate();
  private static Dictionary<float, WaitForSeconds> _waitForSecondsYielders = new Dictionary<float, WaitForSeconds>(100, (IEqualityComparer<float>) new FloatComparer());
  private static Dictionary<float, WaitForSecondsRealtime> _waitForSecondsRealtimeYielders = new Dictionary<float, WaitForSecondsRealtime>(100, (IEqualityComparer<float>) new FloatComparer());

  public static WaitForEndOfFrame EndOfFrame
  {
    get
    {
      ++Yielders._internalCounter;
      return !Yielders.Enabled ? new WaitForEndOfFrame() : Yielders._endOfFrame;
    }
  }

  public static WaitForFixedUpdate FixedUpdate
  {
    get
    {
      ++Yielders._internalCounter;
      return !Yielders.Enabled ? new WaitForFixedUpdate() : Yielders._fixedUpdate;
    }
  }

  public static WaitForSeconds GetWaitForSeconds(float seconds)
  {
    ++Yielders._internalCounter;
    if (!Yielders.Enabled)
      return new WaitForSeconds(seconds);
    WaitForSeconds waitForSeconds;
    if (!Yielders._waitForSecondsYielders.TryGetValue(seconds, out waitForSeconds))
      Yielders._waitForSecondsYielders.Add(seconds, waitForSeconds = new WaitForSeconds(seconds));
    return waitForSeconds;
  }

  public static WaitForSecondsRealtime GetWaitForSecondsRealtime(float seconds)
  {
    ++Yielders._internalCounter;
    if (!Yielders.Enabled)
      return new WaitForSecondsRealtime(seconds);
    WaitForSecondsRealtime forSecondsRealtime;
    if (!Yielders._waitForSecondsRealtimeYielders.TryGetValue(seconds, out forSecondsRealtime))
      Yielders._waitForSecondsRealtimeYielders.Add(seconds, forSecondsRealtime = new WaitForSecondsRealtime(seconds));
    return forSecondsRealtime;
  }

  public static void ClearWaitForSeconds() => Yielders._waitForSecondsYielders.Clear();
}
