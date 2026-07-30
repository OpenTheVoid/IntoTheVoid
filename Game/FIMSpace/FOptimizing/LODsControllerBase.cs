// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODsControllerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public abstract class LODsControllerBase
{
  [SerializeField]
  private bool constructed;
  public int ToOptimizeIndex = -1;
  [SerializeField]
  protected Optimizer_Base optimizer;
  public Component Component;
  public int Version;
  [SerializeField]
  [HideInInspector]
  protected bool lockFirstLOD = true;
  [SerializeField]
  [HideInInspector]
  private string editorHeader = "";
  [SerializeField]
  [HideInInspector]
  private bool drawProperties = true;
  private ILODInstance[] lockSupportCopy;

  public bool Constructed => this.constructed;

  public Optimizer_Base Optimizer => this.optimizer;

  public int LODLevelsCount => this.optimizer.LODLevels;

  public int CurrentLODLevel { get; protected set; }

  public ILODInstance ReferenceLOD
  {
    get => this.GetLODSettingsCount() > 0 ? this.GetLODSetting(0) : (ILODInstance) null;
  }

  public virtual ILODInstance InitialSettings { get; protected set; }

  public LODsControllerBase(
    Optimizer_Base sourceOptimizer,
    Component toOptimize,
    int index,
    string header = "")
  {
    this.ToOptimizeIndex = index;
    this.optimizer = sourceOptimizer;
    this.Component = toOptimize;
    this.constructed = true;
  }

  public abstract ILODInstance GetLODSetting(int lod);

  public abstract int GetLODSettingsCount();

  public virtual void OnStart()
  {
  }

  internal void SetCurrentLODLevel(int currentLODLevel)
  {
    this.CurrentLODLevel = currentLODLevel;
    if (currentLODLevel < this.GetLODSettingsCount())
      return;
    this.CurrentLODLevel = this.GetLODSettingsCount() - 1;
  }

  internal abstract void ApplyLODLevelSettings(ILODInstance currentLOD);

  internal abstract ILODInstance GetCurrentLOD();

  internal abstract ILODInstance GetCullingLOD();

  internal abstract ILODInstance GetHiddenLOD();

  public bool IsTransitioningOrOther()
  {
    return this.CurrentLODLevel < 0 || this.CurrentLODLevel > this.GetLODSettingsCount();
  }

  public void Editor_DrawValues(int selectedLOD = 0, int index = 0)
  {
  }

  protected virtual void Editor_MonoSimplyfy()
  {
  }

  protected virtual void Editor_ValuesChanged()
  {
  }

  public void GUI_HideProperties(bool hideThem)
  {
  }

  protected abstract void RefreshToOptimizeIndex();

  public void CheckComponentsCorrectness()
  {
    if (!((UnityEngine.Object) this.Component == (UnityEngine.Object) null))
      return;
    this.optimizer.RemoveToOptimize(this);
  }

  protected virtual void GUI_LODSettingHeader(ILODInstance iflod, int selectedLOD)
  {
  }

  public void GenerateLODParameters(bool hard = false)
  {
    this.lockSupportCopy = (ILODInstance[]) null;
    if (this.NeedToReGenerate(this.optimizer.LODLevels) | hard)
      this.GenerateNewLODSettings();
    this.CheckAndGenerateLODParameters();
    this.CheckCoreRequirements();
    this.RefreshLODAutoParametersSettings();
  }

  public void StoreLODLockedSettings()
  {
    this.lockSupportCopy = new ILODInstance[this.GetIFLODList().Count];
    this.GetIFLODList().CopyTo(this.lockSupportCopy);
    for (int index = 0; index < this.lockSupportCopy.Length; ++index)
    {
      if (this.lockSupportCopy[index].LockSettings)
        Debug.Log((object) "Store");
    }
  }

  public void RestoreLODLockedSettings()
  {
    if (this.lockSupportCopy == null)
      return;
    for (int index = 0; index < this.GetIFLODList().Count && index < this.lockSupportCopy.Length; ++index)
    {
      if (this.lockSupportCopy[index] != null && this.lockSupportCopy[index].LockSettings)
      {
        this.GetIFLODList()[index] = this.lockSupportCopy[index];
        this.GetIFLODList()[index].Disable = true;
        Debug.Log((object) $"reapplied {index.ToString()} sett = {this.lockSupportCopy[index].Disable.ToString()}");
      }
    }
  }

  protected abstract void CheckAndGenerateLODParameters();

  protected virtual bool NeedToReGenerate(int targetCount)
  {
    return this.GetLODSettingsCount() == 0 || this.GetLODSettingsCount() - 2 != targetCount;
  }

  protected void RefreshOptimizerLODCount()
  {
    if (this.GetLODSettingsCount() == 0)
      return;
    this.optimizer.LODLevels = this.GetLODSettingsCount() - 2;
  }

  protected abstract void GenerateNewLODSettings();

  protected virtual bool CheckCoreRequirements(bool hard = false) => true;

  protected virtual List<ILODInstance> GetIFLODList() => (List<ILODInstance>) null;

  public void RefreshLODAutoParametersSettings(float lowerer = 1f)
  {
    string str1 = this.optimizer.name.Replace("PR_", "").Replace("PR.", "");
    string str2 = str1.Substring(0, Mathf.Min(5, str1.Length)) + "[";
    string str3 = this.Component.GetType().ToString().Replace("FIMSpace.FOptimizing.", "").Replace("LOD_", "").Replace("FLOD_", "");
    string str4 = str3.Substring(0, Mathf.Min(6, str3.Length)) + "]";
    string str5 = str2 + str4;
    ILODInstance iflod1 = this.GetIFLODList()[0];
    iflod1.DrawingVersion = this.Version;
    if (!iflod1.LockSettings)
      iflod1.AssignSettingsAsForNearest(this.Component);
    iflod1.QualityLowerer = lowerer;
    iflod1.Name = str5 + "Nearest";
    for (int lodIndex = 0; lodIndex < this.optimizer.LODLevels - 1; ++lodIndex)
    {
      ILODInstance iflod2 = this.GetIFLODList()[lodIndex + 1];
      iflod2.DrawingVersion = this.Version;
      iflod2.QualityLowerer = lowerer;
      if (!iflod1.LockSettings)
        iflod2.AssignAutoSettingsAsForLODLevel(lodIndex, this.optimizer.LODLevels, this.Component);
      iflod2.Name = $"{str5}LOD{(lodIndex + 1).ToString()}";
    }
    ILODInstance iflod3 = this.GetIFLODList()[this.GetIFLODList().Count - 2];
    iflod3.DrawingVersion = this.Version;
    iflod3.QualityLowerer = lowerer;
    if (!iflod1.LockSettings)
      iflod3.AssignSettingsAsForCulled(this.Component);
    iflod3.Name = str5 + "Culled";
    ILODInstance iflod4 = this.GetIFLODList()[this.GetIFLODList().Count - 1];
    iflod4.DrawingVersion = this.Version;
    iflod4.QualityLowerer = lowerer;
    if (!iflod1.LockSettings)
    {
      iflod4.AssignAutoSettingsAsForLODLevel(this.optimizer.LODLevels - 2, this.optimizer.LODLevels, this.Component);
      iflod4.AssignSettingsAsForHidden(this.Component);
    }
    iflod4.Name = str5 + "Hidden";
  }

  public void AutoQualityLowerer(float lowerer = 1f)
  {
    this.GetIFLODList()[0].QualityLowerer = lowerer;
    if (!this.CheckCoreRequirements())
      return;
    for (int index = 1; index < this.optimizer.LODLevels; ++index)
    {
      ILODInstance iflod = this.GetIFLODList()[index];
      iflod.QualityLowerer = lowerer;
      if (!iflod.LockSettings)
        iflod.AssignAutoSettingsAsForLODLevel(index - 1, this.optimizer.LODLevels, this.Component);
    }
    ILODInstance iflod1 = this.GetIFLODList()[this.GetIFLODList().Count - 1];
    iflod1.QualityLowerer = lowerer;
    if (iflod1.LockSettings)
      return;
    iflod1.AssignSettingsAsForHidden(this.Component);
    iflod1.AssignAutoSettingsAsForLODLevel(this.optimizer.LODLevels - 1, this.optimizer.LODLevels + 1, this.Component);
  }
}
