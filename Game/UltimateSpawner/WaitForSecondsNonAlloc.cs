// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.WaitForSecondsNonAlloc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace UltimateSpawner;

public struct WaitForSecondsNonAlloc(float seconds) : IEnumerator
{
  private bool hasStarted = false;
  private float startTime = Time.time;
  private float waitTime = seconds;

  public object Current => (object) null;

  public float WaitTime => this.waitTime;

  public bool MoveNext()
  {
    if (!this.hasStarted)
    {
      this.startTime = Time.time;
      this.hasStarted = true;
    }
    return (double) Time.time <= (double) this.startTime + (double) this.waitTime;
  }

  public void Reset()
  {
    this.hasStarted = false;
    this.startTime = 0.0f;
  }

  public static IEnumerator WaitFor(float seconds)
  {
    return (IEnumerator) new WaitForSecondsNonAlloc(seconds);
  }
}
