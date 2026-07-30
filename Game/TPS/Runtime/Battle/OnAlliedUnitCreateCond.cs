// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnAlliedUnitCreateCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnAlliedUnitCreateCond : ConditionBase
{
  public OnAlliedUnitCreateCond.IAlliedUnitCond Cond;
  public SharedPBool IsReverse;

  public override void EditorInit()
  {
    this.IsReverse = SharedPBool.Acquire();
    this.Cond = (OnAlliedUnitCreateCond.IAlliedUnitCond) new OnAlliedUnitCreateCond.CampTypeCond();
  }

  public override void OnAwake(int uid)
  {
    this.Cond?.SafeSetReferenceID(uid);
    this.IsReverse?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    OnAlliedUnitCreateCond alliedUnitCreateCond = ReferencePool.Acquire<OnAlliedUnitCreateCond>();
    alliedUnitCreateCond.Cond = this.Cond?.Copy();
    alliedUnitCreateCond.IsReverse = this.IsReverse;
    return (IConditionComponent) alliedUnitCreateCond;
  }

  public override void Clear()
  {
    OnAlliedUnitCreateCond.IAlliedUnitCond cond = this.Cond;
    if (cond != null)
      ((IReference) cond).Release();
    SharedPBool isReverse = this.IsReverse;
    if (isReverse == null)
      return;
    ((IReference) isReverse).Release();
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
    {
      Debug.LogError((object) $"@策划: ID: {this.beUnit.ExcelID} 当AlliedUnit创建时(Buff限定) 只能在buff中使用");
      return true;
    }
    EventParams.AlliedUnitCache alliedUnitCache;
    if (!beUnit.TryGetEventArg<EventParams.AlliedUnitCache>(BuffTriggerEventType.OnAlliedUnitCreate, out alliedUnitCache))
    {
      LogManager.LogError($"{beUnit.ExcelID}:当AlliedUnit创建时(Buff限定) 触发 {(Enum) BuffTriggerEventType.OnAlliedUnitCreate} 时并没有数据保存");
      return false;
    }
    AlliedUnit alliedUnit = alliedUnitCache.AlliedUnit;
    if (alliedUnit == null)
    {
      LogManager.LogError($"{beUnit.ExcelID}:当AlliedUnit创建时(Buff限定) 触发 {(Enum) BuffTriggerEventType.OnAlliedUnitCreate} 时拿到的 alliedUnit 为空");
      return false;
    }
    OnAlliedUnitCreateCond.IAlliedUnitCond cond = this.Cond;
    bool flag = cond != null && cond.Invoke(beUnit.ExcelID, alliedUnit);
    SharedPBool isReverse = this.IsReverse;
    return (isReverse != null ? (isReverse.GetValue() ? 1 : 0) : 0) == 0 ? flag : !flag;
  }

  public interface IAlliedUnitCond : 
    IDynamicReference,
    IDynamicCopy<OnAlliedUnitCreateCond.IAlliedUnitCond>,
    IReference
  {
    bool Invoke(int excelID, AlliedUnit alliedUnit);
  }

  public abstract class AlliedUnitCondBase : 
    OnAlliedUnitCreateCond.IAlliedUnitCond,
    IDynamicReference,
    IDynamicCopy<OnAlliedUnitCreateCond.IAlliedUnitCond>,
    IReference
  {
    public abstract void SafeSetReferenceID(int uid);

    public abstract OnAlliedUnitCreateCond.IAlliedUnitCond Copy();

    public abstract void Clear();

    public abstract bool Invoke(int excelID, AlliedUnit alliedUnit);
  }

  public class CampTypeCond : OnAlliedUnitCreateCond.AlliedUnitCondBase
  {
    public CampType Value;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override OnAlliedUnitCreateCond.IAlliedUnitCond Copy()
    {
      OnAlliedUnitCreateCond.CampTypeCond campTypeCond = ReferencePool.Acquire<OnAlliedUnitCreateCond.CampTypeCond>();
      campTypeCond.Value = this.Value;
      return (OnAlliedUnitCreateCond.IAlliedUnitCond) campTypeCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(int excelID, AlliedUnit alliedUnit)
    {
      return alliedUnit.AlliedSht.AlliedType == this.Value;
    }
  }
}
