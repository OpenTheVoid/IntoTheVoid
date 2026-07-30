// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.FixedTimeStepController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

public class FixedTimeStepController
{
  public static float deltaTime;
  private float fixedTime;
  private float fixedDeltaTime;
  private float fixedDeltaTimeCombined;
  private float timeAccum;
  private int totalFrameCount;
  private int frameSteps;

  public FixedTimeStepController(int framesPerSecond)
  {
    this.SetFPS(framesPerSecond);
    this.Reset();
  }

  public float GetDeltaTime() => this.fixedDeltaTime;

  public float GetDeltaTimeCombined() => this.fixedDeltaTimeCombined;

  public int GetFrameCount() => this.totalFrameCount;

  public int GetFrameSteps() => this.frameSteps;

  public float GetTime() => this.fixedTime;

  public void Reset()
  {
    this.fixedTime = 0.0f;
    this.totalFrameCount = 0;
    this.frameSteps = 0;
    this.fixedDeltaTimeCombined = 0.0f;
  }

  public void SetFPS(int framesPerSecond)
  {
    this.fixedDeltaTime = 1f / (float) Mathf.Max(1, framesPerSecond);
  }

  public void Update(float deltaTime)
  {
    this.timeAccum += deltaTime;
    this.fixedDeltaTimeCombined = 0.0f;
    this.frameSteps = 0;
    for (; (double) this.timeAccum > (double) this.fixedDeltaTime; this.timeAccum -= this.fixedDeltaTime)
    {
      this.fixedDeltaTimeCombined += this.fixedDeltaTime;
      ++this.frameSteps;
    }
    this.totalFrameCount += this.frameSteps;
    this.SetStaticData();
  }

  public void Execute(Action updateCallback)
  {
    if (this.frameSteps <= 0)
      return;
    this.SetStaticData();
    for (int index = 0; index < this.frameSteps; ++index)
      updateCallback();
  }

  public void SetStaticData() => FixedTimeStepController.deltaTime = this.fixedDeltaTime;
}
