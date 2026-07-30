// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_DynamicClock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public class Optimizers_DynamicClock
{
  private int[] avgTicks;
  private int avgCounter;
  private Stopwatch watch;
  private static WaitForEndOfFrame waitForLateUpdate;
  private readonly float delayTolerance;
  private readonly float updateRatio;
  private readonly float maxDelay;

  public OptimizersManager Manager { get; private set; }

  public List<Optimizer_Base> Optimizers { get; private set; }

  public EOptimizingDistance OptimizingDistanceType { get; private set; }

  public long FrameTicksConsumption { get; private set; }

  public long LastMSConsumption { get; private set; }

  public long LastTicksConsumption { get; private set; }

  public int LastTickFrame { get; private set; }

  public int DelaysCount { get; private set; }

  public float AdaptedDelay { get; private set; }

  public Optimizers_DynamicClock(
    OptimizersManager manager,
    EOptimizingDistance type,
    List<Optimizer_Base> optimizers)
  {
    this.Manager = manager;
    this.OptimizingDistanceType = type;
    this.Optimizers = optimizers;
    if (Optimizers_DynamicClock.waitForLateUpdate == null)
      Optimizers_DynamicClock.waitForLateUpdate = new WaitForEndOfFrame();
    this.watch = new Stopwatch();
    this.AdaptedDelay = 0.01f;
    this.LastMSConsumption = 0L;
    this.FrameTicksConsumption = 0L;
    this.LastTicksConsumption = 0L;
    this.DelaysCount = 0;
    int length = 10;
    switch (type)
    {
      case EOptimizingDistance.Nearest:
        this.updateRatio = 0.1f;
        this.maxDelay = 0.3f;
        length = 10;
        this.delayTolerance = 3.5f;
        break;
      case EOptimizingDistance.Near:
        this.updateRatio = 0.4f;
        this.maxDelay = 1.1f;
        length = 7;
        this.delayTolerance = 1.6f;
        break;
      case EOptimizingDistance.MidFar:
        this.updateRatio = 0.75f;
        this.maxDelay = 1.5f;
        length = 5;
        this.delayTolerance = 1.3f;
        break;
      case EOptimizingDistance.Far:
        this.updateRatio = 1.25f;
        this.maxDelay = 3f;
        length = 4;
        this.delayTolerance = 1.15f;
        break;
      case EOptimizingDistance.Farthest:
        this.updateRatio = 2.25f;
        this.maxDelay = 6f;
        length = 4;
        this.delayTolerance = 1f;
        break;
    }
    this.avgTicks = new int[length];
    for (int index = 0; index < this.avgTicks.Length; ++index)
      this.avgTicks[index] = 0;
    this.AdaptedDelay = this.updateRatio + 1f / 1000f;
  }

  public IEnumerator WatchUpdate()
  {
    yield return (object) null;
    yield return (object) null;
    while (true)
    {
      long totalElapsed = 0;
      long totalTicks = 0;
      this.DelaysCount = 0;
      int ticksLimit = (int) (5000.0 * (double) Mathf.Lerp(1f, 2.375f, this.Manager.UpdateBoost) * (double) this.delayTolerance);
      if ((bool) (Object) this.Manager)
      {
        this.watch.Start();
        if ((bool) (Object) this.Manager.TargetCamera)
        {
          for (int i = this.Optimizers.Count - 1; i >= 0; --i)
          {
            if ((Object) this.Optimizers[i] == (Object) null)
            {
              this.Optimizers.RemoveAt(i);
            }
            else
            {
              this.Manager.CheckElement(this.Optimizers[i], i);
              if (this.watch.ElapsedTicks > (long) ticksLimit)
              {
                this.watch.Stop();
                yield return (object) null;
                this.DelaysCount++;
                totalElapsed += this.watch.ElapsedMilliseconds;
                totalTicks += this.watch.ElapsedTicks;
                this.FrameTicksConsumption = this.watch.ElapsedTicks;
                this.watch.Reset();
                this.watch.Start();
              }
            }
          }
        }
        this.watch.Stop();
        this.LastMSConsumption = totalElapsed + this.watch.ElapsedMilliseconds;
        this.LastTicksConsumption = totalTicks + this.watch.ElapsedTicks;
        this.AddAverage((int) this.LastTicksConsumption);
        this.UpdateAdaptation();
        yield return (object) new WaitForSeconds(this.AdaptedDelay);
        yield return (object) Optimizers_DynamicClock.waitForLateUpdate;
        this.FrameTicksConsumption = this.watch.ElapsedTicks;
        this.watch.Reset();
        this.LastTickFrame = Time.frameCount;
      }
      else
        break;
    }
    UnityEngine.Debug.LogError((object) $"[OPTIMIZERS] Manager is not existing anymore! Stopping dynamic clock! ({this.OptimizingDistanceType.ToString()})");
  }

  private void UpdateAdaptation()
  {
    float num1 = this.maxDelay;
    float num2 = 1f;
    if ((double) this.Manager.UpdateBoost > 0.0)
    {
      num2 = (float) (1.0 + (double) this.Manager.UpdateBoost * 2.0);
      num1 = this.maxDelay / (1f + this.Manager.UpdateBoost);
      if (this.OptimizingDistanceType < EOptimizingDistance.Far)
      {
        num1 /= 1f + this.Manager.UpdateBoost;
        num2 = (float) (1.0 + (double) this.Manager.UpdateBoost * 5.0);
      }
      else if (this.OptimizingDistanceType == EOptimizingDistance.Far)
      {
        num1 /= (float) (1.0 + (double) this.Manager.UpdateBoost / 2.0);
        num2 = (float) (1.0 + (double) this.Manager.UpdateBoost * 3.0);
      }
      else if (this.OptimizingDistanceType == EOptimizingDistance.Farthest)
      {
        num1 /= (float) (1.0 + (double) this.Manager.UpdateBoost / 1.5);
        num2 = (float) (1.0 + (double) this.Manager.UpdateBoost * 2.5);
      }
    }
    this.AdaptedDelay = (float) this.GetAverage() / 30000f * this.updateRatio / num2;
    if ((double) this.AdaptedDelay <= (double) num1)
      return;
    this.AdaptedDelay = num1;
  }

  private void AddAverage(int ticks)
  {
    this.avgTicks[this.avgCounter] = ticks;
    ++this.avgCounter;
    if (this.avgCounter < this.avgTicks.Length)
      return;
    this.avgCounter = 0;
  }

  public int GetAverage()
  {
    int num = 0;
    for (int index = 0; index < this.avgTicks.Length; ++index)
      num += this.avgTicks[index];
    return num / this.avgTicks.Length;
  }
}
