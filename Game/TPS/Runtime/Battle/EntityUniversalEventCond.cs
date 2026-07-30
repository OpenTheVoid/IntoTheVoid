// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityUniversalEventCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class EntityUniversalEventCond : ConditionBase
{
  public EntitySubTriggerEventType EventType;
  public EntityUniversalEventCond.IEntityUniversalEventCond Cond;
  public SharedPBool IsReverse;

  public override void EditorInit()
  {
    this.EventType = EntitySubTriggerEventType.None;
    this.IsReverse = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Cond?.SafeSetReferenceID(uid);
    this.IsReverse?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    EntityUniversalEventCond universalEventCond = ReferencePool.Acquire<EntityUniversalEventCond>();
    universalEventCond.Cond = this.Cond?.Copy();
    universalEventCond.EventType = this.EventType;
    universalEventCond.IsReverse = this.IsReverse?.Copy();
    return (IConditionComponent) universalEventCond;
  }

  public override void Clear()
  {
    SharedPBool isReverse = this.IsReverse;
    if (isReverse != null)
      ((IReference) isReverse).Release();
    EntityUniversalEventCond.IEntityUniversalEventCond cond = this.Cond;
    if (cond == null)
      return;
    ((IReference) cond).Release();
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is EntityUnit beUnit))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:EntityUniversalEvent有关的条件判定(Entity限定) 只能用在buff里");
      return false;
    }
    EventParams.Int5Cache int5Cache;
    if (!beUnit.TryGetSubEventArg<EventParams.Int5Cache>(this.EventType, out int5Cache))
    {
      LogManager.LogError($"{beUnit.ExcelID}:EntityUniversalEvent有关的条件判定(Entity限定) 触发 {this.EventType} 时并没有数据保存");
      return false;
    }
    EntityUniversalEventCond.IEntityUniversalEventCond cond = this.Cond;
    bool flag = cond != null && cond.Invoke(beUnit.ExcelID, int5Cache.val1, int5Cache.val2, int5Cache.val3, int5Cache.val4, int5Cache.val5);
    SharedPBool isReverse = this.IsReverse;
    return (isReverse != null ? (isReverse.GetValue() ? 1 : 0) : 0) == 0 ? flag : !flag;
  }

  public interface IEntityUniversalEventCond : 
    IDynamicReference,
    IDynamicCopy<EntityUniversalEventCond.IEntityUniversalEventCond>,
    IReference
  {
    bool Invoke(int excelID, int val1, int val2, int val3, int val4, int val5);
  }

  public abstract class EntityUniversalEventCondBase : 
    EntityUniversalEventCond.IEntityUniversalEventCond,
    IDynamicReference,
    IDynamicCopy<EntityUniversalEventCond.IEntityUniversalEventCond>,
    IReference
  {
    public abstract void SafeSetReferenceID(int uid);

    public abstract EntityUniversalEventCond.IEntityUniversalEventCond Copy();

    public abstract void Clear();

    public abstract bool Invoke(int excelID, int val1, int val2, int val3, int val4, int val5);

    public void Check()
    {
    }
  }

  public class IntCheckerCond : EntityUniversalEventCond.EntityUniversalEventCondBase
  {
    public SharedPInt Value;
    public DynamicParamsChecker.Operator CheckerOperator;
    public SharedPInt Index;

    public override void SafeSetReferenceID(int uid)
    {
      this.Value?.SafeSetReferenceID(uid);
      this.Index?.SafeSetReferenceID(uid);
    }

    public override EntityUniversalEventCond.IEntityUniversalEventCond Copy()
    {
      EntityUniversalEventCond.IntCheckerCond intCheckerCond = ReferencePool.Acquire<EntityUniversalEventCond.IntCheckerCond>();
      intCheckerCond.Value = this.Value?.Copy();
      intCheckerCond.CheckerOperator = this.CheckerOperator;
      intCheckerCond.Index = this.Index?.Copy();
      return (EntityUniversalEventCond.IEntityUniversalEventCond) intCheckerCond;
    }

    public override void Clear()
    {
      SharedPInt reference = this.Value;
      if (reference != null)
        ((IReference) reference).Release();
      SharedPInt index = this.Index;
      if (index == null)
        return;
      ((IReference) index).Release();
    }

    public override bool Invoke(int excelID, int val1, int val2, int val3, int val4, int val5)
    {
      if (this.Value == null)
        return false;
      SharedPInt index = this.Index;
      int num1;
      switch (index != null ? index.GetValue() : 1)
      {
        case 1:
          num1 = val1;
          break;
        case 2:
          num1 = val2;
          break;
        case 3:
          num1 = val3;
          break;
        case 4:
          num1 = val4;
          break;
        case 5:
          num1 = val5;
          break;
        default:
          LogManager.LogError($"{excelID}:EntityUniversalEvent有关的条件判定(Entity限定) 判断参数大小Int 跟第几个参数比 不合法");
          return false;
      }
      int num2 = this.Value.GetValue();
      switch (this.CheckerOperator)
      {
        case DynamicParamsChecker.Operator.大于:
          return num1 > num2;
        case DynamicParamsChecker.Operator.大于等于:
          return num1 >= num2;
        case DynamicParamsChecker.Operator.等于:
          return num1 == num2;
        case DynamicParamsChecker.Operator.小于:
          return num1 < num2;
        case DynamicParamsChecker.Operator.小于等于:
          return num1 <= num2;
        case DynamicParamsChecker.Operator.不等于:
          return num1 != num2;
        default:
          return false;
      }
    }
  }

  public class FloatCheckerCond : EntityUniversalEventCond.EntityUniversalEventCondBase
  {
    public SharedPFloat Value;
    public DynamicParamsChecker.Operator CheckerOperator;
    public SharedPInt Index;

    public override void SafeSetReferenceID(int uid)
    {
      this.Value?.SafeSetReferenceID(uid);
      this.Index?.SafeSetReferenceID(uid);
    }

    public override EntityUniversalEventCond.IEntityUniversalEventCond Copy()
    {
      EntityUniversalEventCond.FloatCheckerCond floatCheckerCond = ReferencePool.Acquire<EntityUniversalEventCond.FloatCheckerCond>();
      floatCheckerCond.Value = this.Value?.Copy();
      floatCheckerCond.CheckerOperator = this.CheckerOperator;
      floatCheckerCond.Index = this.Index?.Copy();
      return (EntityUniversalEventCond.IEntityUniversalEventCond) floatCheckerCond;
    }

    public override void Clear()
    {
      SharedPFloat reference = this.Value;
      if (reference != null)
        ((IReference) reference).Release();
      SharedPInt index = this.Index;
      if (index == null)
        return;
      ((IReference) index).Release();
    }

    public override bool Invoke(int excelID, int val1, int val2, int val3, int val4, int val5)
    {
      if (this.Value == null)
        return false;
      SharedPInt index = this.Index;
      float num1;
      switch (index != null ? index.GetValue() : 1)
      {
        case 1:
          num1 = (float) val1;
          break;
        case 2:
          num1 = (float) val2;
          break;
        case 3:
          num1 = (float) val3;
          break;
        case 4:
          num1 = (float) val4;
          break;
        case 5:
          num1 = (float) val5;
          break;
        default:
          LogManager.LogError($"{excelID}:EntityUniversalEvent有关的条件判定(Entity限定) 判断参数大小Float 跟第几个参数比 不合法");
          return false;
      }
      float num2 = this.Value.GetValue();
      switch (this.CheckerOperator)
      {
        case DynamicParamsChecker.Operator.大于:
          return (double) num1 > (double) num2;
        case DynamicParamsChecker.Operator.大于等于:
          return (double) num1 >= (double) num2;
        case DynamicParamsChecker.Operator.等于:
          return (double) Mathf.Abs(num1 - num2) < 1.4012984643248171E-45;
        case DynamicParamsChecker.Operator.小于:
          return (double) num1 < (double) num2;
        case DynamicParamsChecker.Operator.小于等于:
          return (double) num1 <= (double) num2;
        case DynamicParamsChecker.Operator.不等于:
          return (double) Mathf.Abs(num1 - num2) >= 1.4012984643248171E-45;
        default:
          return false;
      }
    }
  }
}
