// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.FollowEffectData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Diagnostics;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public struct FollowEffectData
{
  private EffectFlag Flag;

  public int effectCompID { get; set; }

  public int effectID { get; set; }

  public int OwnerExcelID { get; set; }

  public ComponentType Type { get; set; }

  public BaseUnit Self { get; set; }

  public BeUnit Caster { get; set; }

  public Vector3 position { get; set; }

  public Quaternion rotation { get; set; }

  public Vector3 scale { get; set; }

  public Vector3 offsetPos { get; set; }

  public GameObject parent { get; set; }

  public string effectName { get; set; }

  public GameObject forceFollowObject { get; set; }

  public BeUnit followUnit { get; set; }

  public bool HasFlag(EffectFlag flag) => (this.Flag & flag) != 0;

  public void AddFlag(EffectFlag flag) => this.Flag |= flag;

  public void RemoveFlag(EffectFlag flag) => this.Flag &= ~flag;

  public bool delayDestroyIsFollow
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

  public bool followTeam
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

  public bool childFollow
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

  public bool followRotation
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

  public float effectTime { get; set; }

  public BuffEffectRefreshBehaviour buffRefreshBehaviour { get; set; }

  public SkinnedMeshRenderer SkinnedMesh { get; set; }

  public Action<EffectObject> entityShowCBFun { get; set; }

  public float speed { get; set; }

  public float Distance { get; set; }

  public static FollowEffectData GetDefault()
  {
    return new FollowEffectData() { effectID = 0 };
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public void SetEffectName(string effectName) => this.effectName = effectName;
}
