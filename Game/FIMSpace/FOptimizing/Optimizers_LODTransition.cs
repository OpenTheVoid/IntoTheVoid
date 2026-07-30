// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizers_LODTransition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

public class Optimizers_LODTransition
{
  public bool done;
  public ILODInstance From;
  public ILODInstance To;
  private readonly ILODInstance tempLOD;
  private ILODInstance breakLOD;
  private Component sceneComponent;
  private ILODInstance initialLODSettings;

  public Optimizers_LODTransition(
    Component sceneComp,
    ILODInstance from,
    ILODInstance to,
    ILODInstance initialLODSettingsRef)
  {
    if (!initialLODSettingsRef.SupportingTransitions || OptimizersManager.InstantTransition > 0)
    {
      to.ApplySettingsToTheComponent(sceneComp, initialLODSettingsRef);
      this.To = (ILODInstance) null;
      this.done = true;
    }
    if (from == null || to == null || initialLODSettingsRef == null)
    {
      Debug.Log((object) $"[Optimizers Transitions] Uknown transition data! [{from?.ToString()},{to?.ToString()},{initialLODSettingsRef?.ToString()}]");
      to.ApplySettingsToTheComponent(sceneComp, initialLODSettingsRef);
      this.To = (ILODInstance) null;
      this.done = true;
    }
    else
    {
      this.From = from;
      this.tempLOD = from.GetCopy();
      this.To = to;
      this.sceneComponent = sceneComp;
      this.initialLODSettings = initialLODSettingsRef;
    }
  }

  public void BreakCurrentTransition(ILODInstance to)
  {
    this.done = false;
    if (this.tempLOD != null)
      this.breakLOD = this.tempLOD.GetCopy();
    else if (this.From != null)
      this.breakLOD = this.From.GetCopy();
    this.From = this.breakLOD;
    this.To = to;
  }

  public void Update(float progress, float secondsAfter = 0.0f)
  {
    if (this.To == null)
      return;
    this.tempLOD.InterpolateBetween(this.From, this.To, progress);
    this.tempLOD.ApplySettingsToTheComponent(this.sceneComponent, this.initialLODSettings);
    if ((double) progress < 1.0)
      return;
    if (this.To.Disable)
    {
      if ((double) this.To.ToCullDelay <= 0.0)
      {
        this.done = true;
      }
      else
      {
        if ((double) secondsAfter < (double) this.To.ToCullDelay)
          return;
        this.done = true;
      }
    }
    else
      this.done = true;
  }

  public void Finish()
  {
    if (this.To == null)
      return;
    this.done = true;
    if (!((Object) this.sceneComponent != (Object) null))
      return;
    this.To.ApplySettingsToTheComponent(this.sceneComponent, this.initialLODSettings);
  }
}
