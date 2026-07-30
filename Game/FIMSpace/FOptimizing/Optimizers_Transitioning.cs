// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_Transitioning
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public class Optimizers_Transitioning
{
  public Optimizer_Base Optimizer;
  public int Index = -1;
  private float elapsed;
  private float transitionDuration;
  private int targetLODLevel;
  private bool allDone;
  private Optimizers_LODTransition[] lodTypes;

  public int Id { get; private set; }

  public bool Finished { get; private set; }

  public Optimizers_Transitioning(
    int optimizerId,
    Optimizer_Base optimizer,
    int targetLODLevel,
    float duration,
    int index = -1)
  {
    this.Id = optimizerId;
    this.Finished = false;
    this.Optimizer = optimizer;
    this.targetLODLevel = targetLODLevel;
    this.transitionDuration = duration;
    this.elapsed = 0.0f;
    this.Index = index;
    this.InitTransitioning();
  }

  private void InitTransitioning()
  {
    this.lodTypes = new Optimizers_LODTransition[this.Optimizer.GetToOptimizeCount()];
    for (int optimizedIndex = 0; optimizedIndex < this.lodTypes.Length; ++optimizedIndex)
      this.lodTypes[optimizedIndex] = this.Optimizer.GetLodTransitionFor(optimizedIndex, this.targetLODLevel);
    this.Optimizer.TransitionNextLOD = this.targetLODLevel;
    this.Optimizer.TransitionPercent = 0.0f;
  }

  internal void BreakCurrentTransition(float newDuration, int targetLODLevel)
  {
    this.transitionDuration = newDuration;
    this.targetLODLevel = targetLODLevel;
    this.elapsed = 0.0f;
    if (!((Object) this.Optimizer != (Object) null))
      return;
    this.BreakTransitioning();
  }

  private void BreakTransitioning()
  {
    for (int i = 0; i < this.lodTypes.Length; ++i)
      this.lodTypes[i].BreakCurrentTransition(this.Optimizer.GetLODInstance(i, this.targetLODLevel));
    this.Optimizer.TransitionNextLOD = this.targetLODLevel;
    this.Optimizer.TransitionPercent = -1f;
  }

  public void Finish()
  {
    this.Optimizer.SetLODLevel(this.targetLODLevel);
    for (int index = 0; index < this.lodTypes.Length; ++index)
      this.lodTypes[index].Finish();
    this.Finished = true;
    this.Optimizer.TransitionNextLOD = 0;
    this.Optimizer.TransitionPercent = -1f;
  }

  public void Update(float deltaTime)
  {
    this.elapsed += deltaTime;
    if (this.allDone)
      this.Finish();
    else if ((Object) this.Optimizer == (Object) null)
    {
      this.Finished = true;
    }
    else
    {
      float progress = this.elapsed / this.transitionDuration;
      this.Optimizer.TransitionPercent = progress;
      float secondsAfter = 0.0f;
      if ((double) this.elapsed > (double) this.transitionDuration)
        secondsAfter = this.elapsed - this.transitionDuration;
      if (!this.Optimizer.gameObject.activeInHierarchy)
        this.Optimizer.gameObject.SetActive(true);
      bool flag = true;
      for (int index = 0; index < this.lodTypes.Length; ++index)
      {
        if (!this.lodTypes[index].done)
        {
          this.lodTypes[index].Update(progress, secondsAfter);
          flag = false;
        }
      }
      if ((double) progress >= 1.0)
        this.allDone = flag;
      else
        this.allDone = false;
    }
  }
}
