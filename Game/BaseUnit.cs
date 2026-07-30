// Decompiled with JetBrains decompiler
// Type: BaseUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class BaseUnit
{
  protected int excelID { get; set; }

  protected int uid { get; set; }

  public Vector3 BornPos { get; set; }

  public Quaternion BornQuaternion { get; set; }

  public UnitStateFlag LifeFlag { get; set; }

  public UnitState StateInfo { get; set; }

  public virtual float LocalTimeScale { get; set; } = 1f;

  public BeUnit OriginalCreator { get; set; }

  public virtual bool IgnoreGlobalTimeScale
  {
    get
    {
      return this.HasFlag(UnitStateFlag.IgnoreTimeScale) || this.HasFlag(UnitStateFlag.SystemIgnoreTimeScale);
    }
    set
    {
      if (value)
        this.AddFlag(UnitStateFlag.IgnoreTimeScale);
      else
        this.RemoveFlag(UnitStateFlag.IgnoreTimeScale);
    }
  }

  public virtual bool SystemIgnoreGlobalTimeScale
  {
    get => this.HasFlag(UnitStateFlag.SystemIgnoreTimeScale);
    set
    {
      if (value)
        this.AddFlag(UnitStateFlag.SystemIgnoreTimeScale);
      else
        this.RemoveFlag(UnitStateFlag.SystemIgnoreTimeScale);
    }
  }

  public bool needDestroy
  {
    get => this.HasFlag(UnitStateFlag.NeedDestroy);
    set
    {
      if (value)
        this.AddFlag(UnitStateFlag.NeedDestroy);
      else
        this.RemoveFlag(UnitStateFlag.NeedDestroy);
    }
  }

  public bool isDestroyed => this.StateInfo == UnitState.Destroyed;

  public bool isReadyInit => this.StateInfo == UnitState.Ready;

  public bool UnReady => this.StateInfo == UnitState.UnReady;

  public int ExcelID
  {
    get => this.excelID;
    set => this.excelID = value;
  }

  public int UID
  {
    get => this.uid;
    set => this.uid = value;
  }

  public virtual void OnInit()
  {
  }

  public virtual void OnCreate() => this.StateInfo = UnitState.Ready;

  public virtual void OnDestroy() => this.StateInfo = UnitState.Destroyed;

  public virtual void OnExit() => this.StateInfo = UnitState.Destroyed;

  public virtual void Update(float timer)
  {
  }

  public virtual void LogicUpdate(float timer)
  {
  }

  public virtual void LateUpdate(float timer)
  {
  }

  public virtual void LateUpdateEnd(float timer)
  {
  }
}
