// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.Optimizer2020LODsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public class Optimizer2020LODsController : LODsControllerBase
{
  [SerializeReference]
  public List<Component> ToOptimizes = new List<Component>();
  [SerializeReference]
  public Component ToOptimize;
  [SerializeReference]
  public ILODInstance LODInitial;
  [SerializeReference]
  public List<ILODInstance> LODInstances = new List<ILODInstance>();
  [SerializeField]
  private Optimizer2 eOptimizer;

  protected override List<ILODInstance> GetIFLODList() => this.LODInstances;

  public Optimizer2020LODsController(
    Optimizer_Base sourceOptimizer,
    Component toOptimize,
    int index,
    string header = "")
    : base(sourceOptimizer, toOptimize, index, header)
  {
    this.eOptimizer = sourceOptimizer as Optimizer2;
    this.ToOptimize = toOptimize;
  }

  public override void OnStart()
  {
    if (this.InitialSettings == null)
      this.GenerateInitialSettings();
    this.InitialSettings.SetSameValuesAsComponent(this.Component);
  }

  protected override void RefreshToOptimizeIndex()
  {
    for (int index = 0; index < this.eOptimizer.ToOptimize.Count; ++index)
    {
      if (this.eOptimizer.ToOptimize[index] == this)
      {
        this.ToOptimizeIndex = index;
        break;
      }
    }
  }

  internal override ILODInstance GetCurrentLOD() => this.GetIFLODList()[this.CurrentLODLevel];

  internal override ILODInstance GetCullingLOD()
  {
    return this.GetIFLODList()[this.GetIFLODList().Count - 2];
  }

  internal override ILODInstance GetHiddenLOD()
  {
    return this.GetIFLODList()[this.GetIFLODList().Count - 1];
  }

  protected override void GenerateNewLODSettings()
  {
    if ((UnityEngine.Object) this.ToOptimize == (UnityEngine.Object) null)
      Debug.Log((object) "[Optimizers] Unknown to optimize component!");
    else
      this.LODInstances = new List<ILODInstance>();
  }

  private void GenerateInitialSettings() => this.LODInitial = this.GenerateInstance();

  private ILODInstance GenerateInstance()
  {
    return LODInstanceGenerator.GenerateInstanceOutOf(this.ToOptimize);
  }

  protected override void CheckAndGenerateLODParameters()
  {
    if (this.GetLODSettingsCount() != this.optimizer.LODLevels + 2)
    {
      for (int index = 0; index < this.optimizer.LODLevels + 2; ++index)
        this.LODInstances.Add(this.GenerateInstance());
    }
    this.RefreshOptimizerLODCount();
  }

  internal override void ApplyLODLevelSettings(ILODInstance currentLOD)
  {
    if (currentLOD == null)
      return;
    this.CurrentLODLevel = currentLOD.Index;
    if (this.IsTransitioningOrOther())
      this.CurrentLODLevel = -1;
    currentLOD.ApplySettingsToTheComponent(this.Component, this.InitialSettings);
  }

  public void OnValidate()
  {
  }

  public void SetFromEssential(EssentialLODsController ess)
  {
    List<ILODInstance> ifloDsForOptimizer2 = ess.GetIFLODsForOptimizer2();
    if (ifloDsForOptimizer2.Count != this.LODInstances.Count || ifloDsForOptimizer2.Count <= 0 || ifloDsForOptimizer2[0].GetType() != this.LODInstances[0].GetType())
      return;
    for (int index = 0; index < this.LODInstances.Count; ++index)
      this.LODInstances[index] = ifloDsForOptimizer2[index].GetCopy();
  }

  public override ILODInstance GetLODSetting(int lod) => this.LODInstances[lod];

  public override int GetLODSettingsCount() => this.LODInstances.Count;

  public override ILODInstance InitialSettings
  {
    get => this.LODInitial;
    protected set => this.LODInitial = value;
  }
}
