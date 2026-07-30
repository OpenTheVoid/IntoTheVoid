// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectCompose
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Diagnostics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public struct EffectCompose
{
  private string _effectName;
  private EffectFlag Flag;
  public Action<EffectObject> entityShowCBFun;

  public GameObject EffectGameObject { get; set; }

  public int ExcelID { get; set; }

  public Vector3 Position { get; set; }

  public Quaternion Rotation { get; set; }

  public Vector3 Scale { get; set; }

  public BeUnit FollowUnit { get; set; }

  public GameObject Parent { get; set; }

  public GameObject ForceFollowObject { get; set; }

  public Vector3 PosOffset { get; set; }

  public float DurationTime { get; set; }

  public BeUnit OriginalCreator { get; set; }

  public SkinnedMeshRenderer SMR { get; set; }

  public float Speed { get; set; }

  public float Distance { get; set; }

  public GameObject FollowRchild { get; set; }

  public bool NotActive { get; set; }

  public bool HasFlag(EffectFlag flag) => (this.Flag & flag) != 0;

  public void AddFlag(EffectFlag flag) => this.Flag |= flag;

  public void RemoveFlag(EffectFlag flag) => this.Flag &= ~flag;

  public bool FollowScale
  {
    get => this.HasFlag(EffectFlag.FollowScale);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.FollowScale);
      else
        this.RemoveFlag(EffectFlag.FollowScale);
    }
  }

  public bool ChildFollow
  {
    get => this.HasFlag(EffectFlag.ChildFollow);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.ChildFollow);
      else
        this.RemoveFlag(EffectFlag.ChildFollow);
    }
  }

  public bool Independent
  {
    get => this.HasFlag(EffectFlag.Independent);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.Independent);
      else
        this.RemoveFlag(EffectFlag.Independent);
    }
  }

  public bool FollowParentScale
  {
    get => !this.HasFlag(EffectFlag.FollowCreatorScale) && !this.HasFlag(EffectFlag.Independent);
  }

  public bool FollowCreatorScale
  {
    get => this.HasFlag(EffectFlag.FollowCreatorScale);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.FollowCreatorScale);
      else
        this.RemoveFlag(EffectFlag.FollowCreatorScale);
    }
  }

  public bool independentLife
  {
    get => this.HasFlag(EffectFlag.IndependentLife);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.IndependentLife);
      else
        this.RemoveFlag(EffectFlag.IndependentLife);
    }
  }

  public bool ForceFollow
  {
    get => this.HasFlag(EffectFlag.ForceFollow);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.ForceFollow);
      else
        this.RemoveFlag(EffectFlag.ForceFollow);
    }
  }

  public bool DelayDestroyIsFollow
  {
    get => this.HasFlag(EffectFlag.DelayDestroyIsFollow);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.DelayDestroyIsFollow);
      else
        this.RemoveFlag(EffectFlag.DelayDestroyIsFollow);
    }
  }

  public bool ForceFollowTeam
  {
    get => this.HasFlag(EffectFlag.FollowTeam);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.FollowTeam);
      else
        this.RemoveFlag(EffectFlag.FollowTeam);
    }
  }

  public bool FollowRotation
  {
    get => this.HasFlag(EffectFlag.FollowRotation);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.FollowRotation);
      else
        this.RemoveFlag(EffectFlag.FollowRotation);
    }
  }

  public bool NeedRotationOffset
  {
    get => this.HasFlag(EffectFlag.NeedRotationOffset);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.NeedRotationOffset);
      else
        this.RemoveFlag(EffectFlag.NeedRotationOffset);
    }
  }

  public bool IgnoreGlobalTimeScale
  {
    get => this.HasFlag(EffectFlag.IgnoreGlobalTimeScale);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.IgnoreGlobalTimeScale);
      else
        this.RemoveFlag(EffectFlag.IgnoreGlobalTimeScale);
    }
  }

  public bool DistanceCheck
  {
    get => this.HasFlag(EffectFlag.DistanceCheck);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.DistanceCheck);
      else
        this.RemoveFlag(EffectFlag.DistanceCheck);
    }
  }

  public bool VisibleWithCreator
  {
    get => this.HasFlag(EffectFlag.VisibleWithCreator);
    set
    {
      if (value)
        this.AddFlag(EffectFlag.VisibleWithCreator);
      else
        this.RemoveFlag(EffectFlag.VisibleWithCreator);
    }
  }

  public string Error { get; set; }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public void SetEffectName(string effectName) => this._effectName = effectName;

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public void SetErrorMsg(string error) => this.Error = error;

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public void SetEffectName(EffectObject effectObject) => effectObject.name = this._effectName;

  public void Invoke(EffectObject effectObject)
  {
    if (this.Scale == Vector3.zero)
      LogManager.LogError($"@策划 [创建特效] beUnitID:{this.OriginalCreator.ExcelID} effectID:{this.ExcelID} Scale = Vector3.zero !!{this._effectName}");
    Transform transform1 = effectObject.transform;
    transform1.SetPositionAndRotation(this.Position, this.Rotation);
    transform1.localScale = this.Scale;
    this.AssignEffectProperties(effectObject);
    if (!(bool) (UnityEngine.Object) this.SMR || transform1.childCount <= 0)
      return;
    foreach (Transform transform2 in transform1.GetChild(0))
    {
      ParticleSystem component;
      if (transform2.name.StartsWith("Mesh") && transform2.TryGetComponent<ParticleSystem>(out component))
      {
        ParticleSystem.ShapeModule shape = component.shape;
        (shape).skinnedMeshRenderer = this.SMR;
      }
    }
  }

  private void AssignEffectProperties(EffectObject effectObject)
  {
    effectObject.ExcelID = this.ExcelID;
    effectObject.parent = this.Parent;
    effectObject.independent = this.Independent;
    effectObject.forceFollowTeam = this.ForceFollowTeam;
    effectObject.forceFollow = this.ForceFollow;
    effectObject.delayDestroyIsFollow = this.DelayDestroyIsFollow;
    effectObject.forceFollowObject = this.ForceFollowObject;
    effectObject.followUnit = this.FollowUnit;
    effectObject.posOffset = this.PosOffset;
    effectObject.durationTime = this.DurationTime;
    effectObject.bfollowRotation = this.FollowRotation;
    effectObject.NeedRotationOffset = this.NeedRotationOffset;
    effectObject.bfollowPos = !this.Independent;
    effectObject.bfollowScale = this.FollowParentScale;
    effectObject.OriginalCreator = this.OriginalCreator;
    effectObject.childFollow = this.ChildFollow;
    effectObject.FollowRchild = this.FollowRchild;
    effectObject.ignoreGlobalTimeScale = this.IgnoreGlobalTimeScale;
    effectObject.FollowScale = this.FollowScale;
    effectObject.DistanceCheck = this.DistanceCheck;
    effectObject.ScreenDistance = this.Distance;
    effectObject.speed = (double) this.Speed == 0.0 ? 1f : this.Speed;
  }

  public void CreateAsyncEnd(EffectObject effectObject)
  {
    if ((UnityEngine.Object) effectObject == (UnityEngine.Object) null)
      return;
    Action<EffectObject> entityShowCbFun = this.entityShowCBFun;
    if (entityShowCbFun != null)
      entityShowCbFun(effectObject);
    this.entityShowCBFun = (Action<EffectObject>) null;
  }

  public static EffectCompose Default(int excelID)
  {
    return new EffectCompose()
    {
      ExcelID = excelID,
      Position = Vector3.zero,
      Scale = Vector3.one,
      Independent = false,
      ForceFollowTeam = false,
      ForceFollow = false,
      FollowUnit = (BeUnit) null,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = Vector3.zero,
      DurationTime = 0.0f,
      FollowRotation = false,
      OriginalCreator = (BeUnit) null,
      SMR = (SkinnedMeshRenderer) null
    };
  }
}
