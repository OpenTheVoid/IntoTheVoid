// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScriptableOptimizer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace FIMSpace.FOptimizing;

[AddComponentMenu("FImpossible Creations/Optimizers 2/Scriptable Optimizer", 1)]
public class ScriptableOptimizer : Optimizer_Base, IDropHandler, IEventSystemHandler, IFHierarchyIcon
{
  [Tooltip("If scriptable files 'LOD sets' should be saved inside prefab file as sub-assets.\nThis is more comfortable but Unity have big trouble in good serving them this way so it's recommended to save scriptable files inside project directory to avoid any issues.\n\nWith this option disabled you will see 'Shared LOD Set' parameter when you unfold some component LOD settings and you can save LOD Set file with 'New' button.")]
  public bool SaveSetFilesInPrefab = true;
  public List<ScriptableLODsController> ToOptimize;

  public string EditorIconPath
  {
    get => PlayerPrefs.GetInt("OptH", 1) == 0 ? "" : "FIMSpace/Optimizers 2/OptIconSmall";
  }

  public void OnDrop(PointerEventData data)
  {
  }

  public override bool OptimizationListExists() => this.ToOptimize != null;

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
    return targetLODLevel >= this.ToOptimize[i].LODSet.LevelOfDetailSets.Count ? (ILODInstance) null : this.ToOptimize[i].LODSet.LevelOfDetailSets[targetLODLevel].GetLODInstance();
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

  public ScrLOD_Base LoadLODReference(string resourcesPath)
  {
    ScrLOD_Base scrLodBase = Resources.Load<ScrLOD_Base>(resourcesPath);
    if (!((Object) scrLodBase == (Object) null))
      return scrLodBase;
    Debug.LogError((object) "[OPTIMIZERS CRITICAL ERROR] There are no references for base LOD Types, you removed them from resources folder???");
    return scrLodBase;
  }

  protected override void OptimizerReset()
  {
  }

  public override void SyncWithReferences()
  {
    if (this.ToOptimize.Count <= 0 || !((Object) this.ToOptimize[0].LODSet != (Object) null) || this.ToOptimize[0].LODSet.LevelOfDetailSets == null || this.ToOptimize[0].LODSet.LevelOfDetailSets.Count <= 0 || this.ToOptimize[0].LODSet.LevelOfDetailSets.Count - 2 == this.LODLevels)
      return;
    this.LODLevels = this.ToOptimize[0].LODSet.LevelOfDetailSets.Count - 2;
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
    if (this.preLODLevels != this.LODLevels | hard)
      this.ResetLODs(hard);
    this.preLODLevels = this.LODLevels;
  }

  public override void CheckForNullsToOptimize()
  {
    if (this.ToOptimize == null)
      return;
    for (int index = this.ToOptimize.Count - 1; index >= 0; --index)
    {
      if (this.ToOptimize[index] == null)
        this.ToOptimize.RemoveAt(index);
      else if ((Object) this.ToOptimize[index].Component == (Object) null)
        this.ToOptimize.RemoveAt(index);
    }
  }

  public override void CleanAsset()
  {
  }

  protected override void ResetLODs(bool hard = false)
  {
  }

  public override void RemoveAllComponentsFromToOptimize()
  {
  }

  public override void RemoveFromToOptimizeAt(int i)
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
    if (!this.UseMultiShape)
      return;
    this.AddToContainer = false;
    Debug.Log((object) "Multi shape detection no container!");
  }

  public override void AssignComponentsToOptimizeFrom(Component target, bool includeAdvanced = false)
  {
  }

  protected void TryAddLODControllerFor(
    ScrLOD_Base lod,
    Component target,
    List<Optimizer_Base> childOptims)
  {
  }

  public override void AssignCustomComponentToOptimize(MonoBehaviour target)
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
    bool flag = false;
    for (int index = 0; index < this.ToOptimize.Count; ++index)
    {
      if ((Object) this.ToOptimize[index].LODSet == (Object) null)
      {
        this.ToOptimize[index].GenerateLODParameters();
        flag = true;
      }
    }
    if (!flag)
      return;
    Debug.LogWarning((object) $"[OPTIMIZERS EDITOR] LOD Settings generated from scratch for {this.name}. Did you copy and paste objects through scenes? Unity is not able to remember LOD settings for not prefabed objects and to objects without shared settings between scenes like that :/ \n(without prefabing or saving shared settings this settings are scene assets, no object assets)");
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
      this.ToOptimize[index].ApplyLODLevelSettings(this.ToOptimize[index].GetCurrentLOD());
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
      this.ToOptimize[index].SetCurrentLODLevel(this.CurrentLODLevel);
      this.ToOptimize[index].ApplyLODLevelSettings(this.ToOptimize[index].GetCurrentLOD());
    }
  }

  internal override Optimizers_LODTransition GetLodTransitionFor(int i, int targetLODLevel)
  {
    return new Optimizers_LODTransition(this.ToOptimize[i].Component, this.ToOptimize[i].GetLODSetting(this.CurrentBackLODLevel), this.ToOptimize[i].GetLODSetting(targetLODLevel), this.ToOptimize[i].InitialSettings);
  }

  public override void RefreshLODSettings() => this.OnValidateUpdateToOptimize(true);
}
