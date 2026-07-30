// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.EssentialOptimizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/Essential Optimizer", 1)]
public class EssentialOptimizer : Optimizer_Base, IDropHandler, IEventSystemHandler, IFHierarchyIcon
{
  public List<EssentialLODsController> ToOptimize;

  protected override void OptimizerReset()
  {
  }

  public override void SyncWithReferences()
  {
    if (this.ToOptimize.Count <= 0 || this.ToOptimize[0].ControlerType == EssentialLODsController.EEssType.Unknown || this.ToOptimize[0].GetLODSettingsCount() - 2 == this.LODLevels)
      return;
    this.LODLevels = this.ToOptimize[0].GetLODSettingsCount() - 2;
    this.preLODLevels = this.LODLevels;
  }

  protected override void OnValidateRefreshComponents()
  {
    if (this.ToOptimize != null)
      this.RefreshToOptimizeList();
    else
      this.AssignComponentsToOptimizeFrom((Component) this.gameObject.transform, false);
  }

  protected override void OnValidateUpdateToOptimize(bool hard = false)
  {
    if (!(this.preLODLevels != this.LODLevels | hard))
      return;
    this.ResetLODs(hard);
  }

  public override void CheckForNullsToOptimize()
  {
    if (this.ToOptimize == null)
      return;
    for (int index = this.ToOptimize.Count - 1; index >= 0; --index)
    {
      if (this.ToOptimize[index] == null)
        this.ToOptimize.RemoveAt(index);
    }
  }

  protected override void ResetLODs(bool hard = false)
  {
  }

  protected override void RefreshInitialSettingsForOptimized()
  {
    this.RefreshDistances();
    for (int index = this.ToOptimize.Count - 1; index >= 0; --index)
    {
      if (this.ToOptimize == null)
        this.ToOptimize.RemoveAt(index);
      else
        this.ToOptimize[index].OnStart();
    }
  }

  public override void AssignComponentsToOptimizeFrom(Component target, bool includeAdvanced = false)
  {
  }

  public override void AssignCustomComponentToOptimize(MonoBehaviour target)
  {
    if (this.ToOptimize == null)
      this.ToOptimize = new List<EssentialLODsController>();
    List<Optimizer_Base> componentsInAllChildren = Optimizer_Base.FindComponentsInAllChildren<Optimizer_Base>(this.transform);
    this.manager = OptimizersManager.Instance;
    this.manager = (OptimizersManager) null;
    Component[] components = target.GetComponents<Component>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (EssentialLODsController.GetEssentialTypeAll(components[index]) != EssentialLODsController.EEssType.Unknown)
        this.AddToOptimizeIfCan(components[index], componentsInAllChildren);
    }
  }

  public void AddToOptimizeIfCan(Component target, List<Optimizer_Base> childOptimizers)
  {
  }

  public override void RemoveFromToOptimizeAt(int i)
  {
  }

  public override bool ContainsComponent(Component component)
  {
    for (int index = this.ToOptimize.Count - 1; index >= 0; --index)
    {
      if (this.ToOptimize == null)
        this.ToOptimize.RemoveAt(index);
      else if ((Object) this.ToOptimize[index].Component == (Object) component)
        return true;
    }
    return false;
  }

  public override void RefreshToOptimizeList()
  {
    for (int index = this.ToOptimize.Count - 1; index >= 0; --index)
    {
      if (this.ToOptimize[index] == null)
        this.ToOptimize.RemoveAt(index);
    }
  }

  public override int GetToOptimizeCount() => this.ToOptimize == null ? 0 : this.ToOptimize.Count;

  protected override void Start()
  {
    bool flag = false;
    for (int index = this.ToOptimize.Count - 1; index >= 0; --index)
    {
      if ((Object) this.ToOptimize[index].Component == (Object) null)
      {
        this.ToOptimize.RemoveAt(index);
        flag = true;
      }
    }
    if (flag)
      Debug.LogWarning((object) "[OPTIMIZERS] Optimizer had saved objects to optimize which are not existing anymore!");
    base.Start();
  }

  public override void EditorUpdate()
  {
    base.EditorUpdate();
    if (this.ToOptimize == null)
      return;
    for (int index = 0; index < this.ToOptimize.Count; ++index)
    {
      if (this.ToOptimize[index].GetLODSettingsCount() == 0)
        this.ToOptimize[index].GenerateLODParameters();
    }
  }

  protected override void AllLODComponents_ApplyCulledState()
  {
    for (int index = 0; index < this.ToOptimize.Count; ++index)
      this.ToOptimize[index].ApplyLODLevelSettings(this.ToOptimize[index].GetCullingLOD());
  }

  protected override void AllLODComponents_ApplyCurrentState()
  {
    if (this.ToOptimize.Count == 0 || this.ToOptimize[0].CurrentLODLevel < 0)
      return;
    for (int index = 0; index < this.ToOptimize.Count; ++index)
    {
      if (this.ToOptimize[index] != null)
        this.ToOptimize[index].ApplyLODLevelSettings(this.ToOptimize[index].GetCurrentLOD());
    }
  }

  protected override void AllLODComponents_RefreshChoosedLODState(int lodLevel)
  {
    for (int index = 0; index < this.ToOptimize.Count; ++index)
      this.ToOptimize[index].SetCurrentLODLevel(lodLevel);
  }

  protected override void AllLODComponents_ChangeChoosedLODState(int lodLevel)
  {
    for (int index = 0; index < this.ToOptimize.Count; ++index)
    {
      if (this.ToOptimize[index] != null)
      {
        this.ToOptimize[index].SetCurrentLODLevel(this.CurrentLODLevel);
        this.ToOptimize[index].ApplyLODLevelSettings(this.ToOptimize[index].GetCurrentLOD());
      }
    }
  }

  internal override Optimizers_LODTransition GetLodTransitionFor(int i, int targetLODLevel)
  {
    return new Optimizers_LODTransition(this.ToOptimize[i].Component, this.ToOptimize[i].GetLODSetting(this.CurrentBackLODLevel), this.ToOptimize[i].GetLODSetting(targetLODLevel), this.ToOptimize[i].InitialSettings);
  }

  public override void RefreshLODSettings() => this.OnValidateUpdateToOptimize(true);

  public string EditorIconPath
  {
    get => PlayerPrefs.GetInt("OptH", 1) == 0 ? "" : "FIMSpace/Optimizers 2/OptEsIconSmall";
  }

  public void OnDrop(PointerEventData data)
  {
  }

  protected override LODsControllerBase AddToOptimize(LODsControllerBase lod)
  {
    return (LODsControllerBase) null;
  }

  public override Component GetOptimizedComponent(int i)
  {
    return i >= this.ToOptimize.Count ? (Component) null : this.ToOptimize[i].Component;
  }

  internal override ILODInstance GetLODInstance(int i, int targetLODLevel)
  {
    if (i >= this.ToOptimize.Count)
      return (ILODInstance) null;
    return targetLODLevel >= this.ToOptimize[i].GetLODSettingsCount() ? (ILODInstance) null : this.ToOptimize[i].GetLODSetting(targetLODLevel);
  }

  internal override void RemoveToOptimize(LODsControllerBase lODsControllerBase)
  {
    for (int index = this.ToOptimize.Count - 1; index >= 0; --index)
    {
      LODsControllerBase dsControllerBase = (LODsControllerBase) this.ToOptimize[index];
      if (dsControllerBase == null)
        this.ToOptimize.RemoveAt(index);
      else if (dsControllerBase == lODsControllerBase)
      {
        this.ToOptimize.RemoveAt(index);
        break;
      }
    }
  }

  public override bool OptimizationListExists() => this.ToOptimize != null;
}
