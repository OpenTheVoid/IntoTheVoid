// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ScriptableLODsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public class ScriptableLODsController : LODsControllerBase
{
  public ScrOptimizer_LODSettings LODSet;
  [SerializeField]
  private ScrOptimizer_LODSettings sharedLODSet;
  [SerializeField]
  private ScrOptimizer_LODSettings uniqueLODSet;
  [SerializeField]
  private ScriptableOptimizer sOptimizer;
  [HideInInspector]
  public ScrLOD_Base RootReference;
  [SerializeField]
  [HideInInspector]
  private ILODInstance initialSettings;
  [HideInInspector]
  public bool UsingShared;
  private List<ILODInstance> _iflod;
  public int nullTry;
  public static string pathTo = "";

  public ScrOptimizer_LODSettings GetSharedSet() => this.sharedLODSet;

  public ScrOptimizer_LODSettings GetUniqueSet() => this.uniqueLODSet;

  public ScriptableOptimizer GetOptimizer => this.sOptimizer;

  public override ILODInstance InitialSettings
  {
    get => this.initialSettings;
    protected set => this.initialSettings = value;
  }

  public ScriptableLODsController(
    Optimizer_Base sourceOptimizer,
    Component toOptimize,
    int index,
    string header = "",
    ScrLOD_Base rootReference = null)
    : base(sourceOptimizer, toOptimize, index, header)
  {
    this.sOptimizer = sourceOptimizer as ScriptableOptimizer;
    this.RootReference = rootReference;
  }

  public override ILODInstance GetLODSetting(int i)
  {
    if ((UnityEngine.Object) this.LODSet == (UnityEngine.Object) null)
      this.GenerateLODParameters();
    else if (this.LODSet.LevelOfDetailSets == null)
      this.GenerateLODParameters();
    return this.LODSet.LevelOfDetailSets[i].GetLODInstance();
  }

  public override int GetLODSettingsCount() => this.LODSet.LevelOfDetailSets.Count;

  public override void OnStart()
  {
    if (!(bool) (UnityEngine.Object) this.RootReference)
      return;
    if (this.InitialSettings == null)
      this.InitialSettings = this.RootReference.GetScrLODInstance().GetLODInstance();
    this.InitialSettings.SetSameValuesAsComponent(this.Component);
  }

  internal override void ApplyLODLevelSettings(ILODInstance currentLOD)
  {
    if (currentLOD == null)
    {
      if ((UnityEngine.Object) this.RootReference == (UnityEngine.Object) null)
        Debug.LogError((object) $"[OPTIMIZERS] CRITICAL ERROR: There is no root reference in Optimizer's LOD Controller! ({this.optimizer?.ToString()}) Try adding Optimizers Manager again to the scene or import newest version from the Asset Store!");
      Debug.LogError((object) $"[OPTIMIZERS] Target LOD is NULL! ({this.optimizer.name} - {this.RootReference.name})");
    }
    else
    {
      this.CurrentLODLevel = currentLOD.Index;
      if (this.IsTransitioningOrOther())
        this.CurrentLODLevel = -1;
      currentLOD.ApplySettingsToTheComponent(this.Component, this.InitialSettings);
    }
  }

  protected override void RefreshToOptimizeIndex()
  {
    for (int index = 0; index < this.sOptimizer.ToOptimize.Count; ++index)
    {
      if (this.sOptimizer.ToOptimize[index] == this)
      {
        this.ToOptimizeIndex = index;
        break;
      }
    }
  }

  internal override ILODInstance GetCurrentLOD()
  {
    return this.LODSet.LevelOfDetailSets[this.CurrentLODLevel].GetLODInstance();
  }

  internal override ILODInstance GetCullingLOD()
  {
    return this.LODSet.LevelOfDetailSets[this.LODSet.LevelOfDetailSets.Count - 2].GetLODInstance();
  }

  internal override ILODInstance GetHiddenLOD()
  {
    return this.LODSet.LevelOfDetailSets[this.LODSet.LevelOfDetailSets.Count - 1].GetLODInstance();
  }

  protected override List<ILODInstance> GetIFLODList()
  {
    if (this._iflod == null || this._iflod.Count != this.GetLODSettingsCount())
    {
      this._iflod = new List<ILODInstance>();
      for (int index = 0; index < this.LODSet.LevelOfDetailSets.Count; ++index)
        this._iflod.Add(this.LODSet.LevelOfDetailSets[index].GetLODInstance());
    }
    return this._iflod;
  }

  protected override void Editor_MonoSimplyfy()
  {
  }

  protected override bool CheckCoreRequirements(bool hard = false)
  {
    if (!(bool) (UnityEngine.Object) this.RootReference)
    {
      if (hard)
      {
        if (GUILayout.Button(new GUIContent("Retry"), new GUILayoutOption[2]
        {
          GUILayout.Width(50f),
          GUILayout.Height(15f)
        }))
        {
          this.optimizer.RemoveAllComponentsFromToOptimize();
          this.optimizer.AssignComponentsToBeOptimizedFromAllChildren(this.optimizer.gameObject);
          if (this.sOptimizer.ToOptimize.Count == 0)
            this.optimizer.AssignComponentsToBeOptimizedFromAllChildren(this.optimizer.gameObject, true);
        }
      }
      else
      {
        Debug.LogError((object) "[OPTIMIZERS] No Root Reference! Try adding Optimizers Manager again!");
        return false;
      }
    }
    return true;
  }

  protected override void GenerateNewLODSettings()
  {
    ScrOptimizer_LODSettings lodSettings = this.LODSet;
    if (!((UnityEngine.Object) this.LODSet != (UnityEngine.Object) null))
      lodSettings = ScriptableObject.CreateInstance<ScrOptimizer_LODSettings>();
    if (this.UsingShared)
      this.SetSharedLODSettings(lodSettings);
    else
      this.SetUniqueLODSettings(lodSettings);
  }

  protected override bool NeedToReGenerate(int targetCount)
  {
    bool reGenerate = false;
    if ((UnityEngine.Object) this.LODSet == (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.uniqueLODSet == (UnityEngine.Object) null && (UnityEngine.Object) this.sharedLODSet == (UnityEngine.Object) null)
      {
        reGenerate = true;
        this.GenerateNewLODSettings();
      }
      else
        this.LODSet = !((UnityEngine.Object) this.uniqueLODSet != (UnityEngine.Object) null) ? this.sharedLODSet : this.uniqueLODSet;
    }
    else if (this.LODSet.LevelOfDetailSets == null)
    {
      reGenerate = true;
      this.LODSet.LevelOfDetailSets = new List<ScrLOD_Base>();
    }
    else if (this.LODSet.LevelOfDetailSets.Count == 0)
    {
      reGenerate = true;
    }
    else
    {
      if (!((UnityEngine.Object) this.LODSet.LevelOfDetailSets[0] != (UnityEngine.Object) null))
        reGenerate = true;
      if (targetCount != this.LODSet.LevelOfDetailSets.Count + 2)
        reGenerate = true;
      else if (targetCount != 0)
      {
        bool flag = false;
        for (int index = 0; index < this.LODSet.LevelOfDetailSets.Count; ++index)
        {
          if ((bool) (UnityEngine.Object) this.LODSet.LevelOfDetailSets[index])
          {
            flag = true;
            break;
          }
        }
        if (flag)
          reGenerate = true;
      }
    }
    return reGenerate;
  }

  public void SetSharedLODSettings(ScrOptimizer_LODSettings lodSettings)
  {
  }

  public static bool CheckLODSetCorrectness(
    ScrOptimizer_LODSettings lodSet,
    ILODInstance referenceLOD)
  {
    if (lodSet.LevelOfDetailSets.Count == 0)
    {
      Debug.LogError((object) "[OPTIMIZERS] LOD Set is empty");
      return false;
    }
    if ((UnityEngine.Object) lodSet.LevelOfDetailSets[0] == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "[OPTIMIZERS] LOD Set element is null");
      return false;
    }
    System.Type type = lodSet.LevelOfDetailSets[0].GetLODInstance().GetType();
    if (type == referenceLOD.GetType())
      return true;
    Debug.LogError((object) $"[OPTIMIZERS] Type of LODSet is uncorrect! (<color=red><b>{type.ToString()}</b></color>) You need <color=blue><b>{referenceLOD.GetType().ToString()}</b></color> type");
    return false;
  }

  public void SetUniqueLODSettings(ScrOptimizer_LODSettings lodSettings)
  {
    if (Application.isPlaying)
      Debug.LogWarning((object) "[OPTIMIZERS] No allowed in playmode!");
    else if ((UnityEngine.Object) lodSettings == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "[OPTIMIZERS] Target lod settings cannot be null!");
    }
    else
    {
      this.sharedLODSet = (ScrOptimizer_LODSettings) null;
      this.uniqueLODSet = lodSettings;
      this.LODSet = lodSettings;
      this.LODSet.name = "LOD Set-" + this.optimizer.name;
      this.UsingShared = false;
    }
  }

  protected override void CheckAndGenerateLODParameters()
  {
  }

  public bool LostRequiredReferences()
  {
    return (UnityEngine.Object) this.RootReference == (UnityEngine.Object) null || (UnityEngine.Object) this.uniqueLODSet == (UnityEngine.Object) null && (UnityEngine.Object) this.sharedLODSet == (UnityEngine.Object) null;
  }

  protected override void Editor_ValuesChanged()
  {
  }

  public ScrOptimizer_LODSettings SaveLODSet()
  {
    // ISSUE: variable of the null type
    __Null local = null;
    string str1 = "";
    string str2 = "";
    if (!((UnityEngine.Object) this.RootReference != (UnityEngine.Object) null))
      return (ScrOptimizer_LODSettings) local;
    string name;
    if ((UnityEngine.Object) this.Component == (UnityEngine.Object) null)
    {
      name = this.optimizer.name;
      string str3 = this.RootReference.GetType().ToString().Replace("FIMSpace.FOptimizing.", "").Replace("LOD_", "").Replace("FLOD_", "");
      int startIndex = str3.LastIndexOf('.') + 1;
      str1 = str3.Substring(startIndex, str3.Length - startIndex);
    }
    else
    {
      name = this.Component.name;
      string str4 = this.Component.GetType().ToString();
      int startIndex = str4.LastIndexOf('.') + 1;
      str1 = str4.Substring(startIndex, str4.Length - startIndex);
    }
    string str5 = name.Replace("PR_", "").Replace("PR.", "");
    str2 = str5.Substring(0, Mathf.Min(11, str5.Length));
    return (ScrOptimizer_LODSettings) local;
  }

  public void CheckAssetStructureCorrectness()
  {
    if ((bool) (UnityEngine.Object) this.RootReference)
      return;
    Debug.LogError((object) "[OPTIMIZERS] CRITICAL ERROR: There is no root reference in Optimizer's LOD Controller! Try adding Optimizers Manager again to the scene or import newest version from the Asset Store!");
  }
}
