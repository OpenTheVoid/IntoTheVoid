// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.Timer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UltimateSpawner;

public sealed class Timer
{
  private float startTime;

  public float StartTime => this.startTime;

  public float ElapsedTime => Time.time - this.startTime;

  public float ElapsedMilliseconds => this.ElapsedTime * 1000f;

  public void Reset() => this.startTime = Time.time;

  public bool HasElapsed(float amount) => this.HasElapsed(amount, false);

  public bool HasElapsed(float amount, bool autoReset)
  {
    if ((double) this.ElapsedTime <= (double) amount)
      return false;
    if (autoReset)
      this.Reset();
    return true;
  }
}
