// Decompiled with JetBrains decompiler
// Type: FSM.Timer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FSM;

public class Timer
{
  public float startTime;

  public float Elapsed => Time.time - this.startTime;

  public Timer() => this.startTime = Time.time;

  public void Reset() => this.startTime = Time.time;

  public static bool operator >(Timer timer, float duration)
  {
    return (double) timer.Elapsed > (double) duration;
  }

  public static bool operator <(Timer timer, float duration)
  {
    return (double) timer.Elapsed < (double) duration;
  }

  public static bool operator >=(Timer timer, float duration)
  {
    return (double) timer.Elapsed >= (double) duration;
  }

  public static bool operator <=(Timer timer, float duration)
  {
    return (double) timer.Elapsed <= (double) duration;
  }
}
