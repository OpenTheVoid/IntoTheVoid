// Decompiled with JetBrains decompiler
// Type: LODI_NavMeshAgent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace.FOptimizing;
using System;
using UnityEngine;
using UnityEngine.AI;

#nullable disable
[Serializable]
public sealed class LODI_NavMeshAgent : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private NavMeshAgent cmp;
  [Space(4f)]
  [Range(0.0f, 1f)]
  public float Priority = 1f;
  public ObstacleAvoidanceType Quality = (ObstacleAvoidanceType) 4;

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public string Name
  {
    get => this.LODName;
    set => this.LODName = value;
  }

  public bool CustomEditor => false;

  public bool Disable
  {
    get => this.SetDisabled;
    set => this.SetDisabled = value;
  }

  public bool DrawDisableOption => true;

  public bool SupportingTransitions => true;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public string HeaderText => "NavMeshAgent LOD Settings";

  public float ToCullDelay => 0.0f;

  public bool SupportVersions => false;

  public int DrawingVersion
  {
    get => 1;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public Texture Icon => (Texture) null;

  public Component TargetComponent => (Component) this.cmp;

  public void SetSameValuesAsComponent(Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.LogError((object) "[Custom OPTIMIZERS] Given component is null instead of NavMeshAgent!");
    NavMeshAgent navMeshAgent = component as NavMeshAgent;
    if (!((UnityEngine.Object) navMeshAgent != (UnityEngine.Object) null))
      return;
    this.Priority = (float) navMeshAgent.avoidancePriority;
    this.Quality = navMeshAgent.obstacleAvoidanceType;
    this.cmp = navMeshAgent;
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettingsRef)
  {
    LODI_NavMeshAgent lodiNavMeshAgent = initialSettingsRef as LODI_NavMeshAgent;
    NavMeshAgent navMeshAgent = component as NavMeshAgent;
    if (lodiNavMeshAgent == null || (UnityEngine.Object) navMeshAgent == (UnityEngine.Object) null)
    {
      Debug.Log((object) "[Custom OPTIMIZERS] Target LOD is not NavMeshAgent LOD or is null");
    }
    else
    {
      navMeshAgent.avoidancePriority = (int) Mathf.Clamp(lodiNavMeshAgent.Priority * this.Priority, 0.0f, 99f);
      navMeshAgent.obstacleAvoidanceType = this.Quality;
      FLOD.ApplyEnableDisableState((ILODInstance) this, (Component) navMeshAgent);
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component component)
  {
    if ((UnityEngine.Object) (component as NavMeshAgent) == (UnityEngine.Object) null)
      Debug.LogError((object) "[Custom OPTIMIZERS] Given component for reference values is null or is not NavMeshAgent Component!");
    float valueForLodLevel = FLOD.GetValueForLODLevel(1f, 0.0f, (float) lodIndex, (float) lodCount);
    this.Priority = valueForLodLevel;
    this.Quality = (ObstacleAvoidanceType) (int) ((double) (int) this.Quality * (double) valueForLodLevel);
    this.Name = "LOD" + (lodIndex + 2).ToString();
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.Priority = 0.0f;
    this.Quality = (ObstacleAvoidanceType) 0;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    this.Priority = 1f;
    this.Quality = (ObstacleAvoidanceType) 4;
  }

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
    this.Priority = 0.2f;
    this.Quality = (ObstacleAvoidanceType) 1;
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public void InterpolateBetween(ILODInstance lodA, ILODInstance lodB, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, lodA, lodB, transitionToB);
    LODI_NavMeshAgent lodiNavMeshAgent1 = lodA as LODI_NavMeshAgent;
    LODI_NavMeshAgent lodiNavMeshAgent2 = lodB as LODI_NavMeshAgent;
    this.Priority = Mathf.Lerp(lodiNavMeshAgent1.Priority, lodiNavMeshAgent2.Priority, transitionToB);
    this.Quality = (ObstacleAvoidanceType) (int) Mathf.Lerp((float) lodiNavMeshAgent1.Quality, (float) (int) lodiNavMeshAgent2.Quality, transitionToB);
  }
}
