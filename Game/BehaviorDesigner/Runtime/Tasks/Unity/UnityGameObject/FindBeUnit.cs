// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject.FindBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

[TaskDescription("查找单位")]
public class FindBeUnit : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the GameObject to find")]
  public SharedInt ID;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should a random GameObject be found?")]
  public SharedBool IsLevelID;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should a random GameObject be found?")]
  public SharedBool Reverse;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object found by name")]
  [RequiredField]
  public SharedGameObject storeValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should a random GameObject be found?")]
  public SharedInt BuffID;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用Buff层数判定")]
  public SharedBool EnableBuffLayerCheck = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Buff层数比较操作符")]
  public FindBeUnit.BuffLayerOperator BuffLayerCompareOperator;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Buff层数比较值")]
  public SharedInt BuffLayerValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用范围检测")]
  public SharedBool EnableRangeCheck = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("检测范围")]
  public SharedFloat DetectionRange = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("范围检测的中心点，如果为空则使用自身位置")]
  public SharedGameObject RangeCenter;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否查找范围内距离最近的单位")]
  public SharedBool FindNearest = (SharedBool) false;
  private List<BeUnit> _returnList;

  public override void OnStart()
  {
    base.OnStart();
    this._returnList = new List<BeUnit>();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.storeValue == null)
      return TaskStatus.Failure;
    SharedInt buffId = this.BuffID;
    return buffId == null || buffId.Value <= 0 ? this.GetStoreValue() : this.GetStoreValueByBuffID();
  }

  private TaskStatus GetStoreValueByBuffID()
  {
    this._returnList.Clear();
    if ((this.IsLevelID.Value ? (Utility.GetUnitListByLevelIDInAllUnit(this._returnList, this.ID.Value, BeUnitQueryFilter.IgnoreDeadUnits) ? 1 : 0) : (Utility.GetUnitListByExcelIDInAllUnit(this._returnList, this.ID.Value, BeUnitQueryFilter.IgnoreDeadUnits) ? 1 : 0)) == 0)
    {
      this.storeValue.Value = (GameObject) null;
      return TaskStatus.Failure;
    }
    Vector3 rangeCenterPosition = this.GetRangeCenterPosition();
    if (this.FindNearest.Value)
    {
      BeUnit beUnit = (BeUnit) null;
      float num1 = float.MaxValue;
      foreach (BeUnit unit in this._returnList)
      {
        if (this.CheckBuffCondition(unit) && this.IsInRange(unit, rangeCenterPosition))
        {
          float num2 = Vector3.Distance(unit.beObject.transform.position, rangeCenterPosition);
          if ((double) num2 < (double) num1)
          {
            num1 = num2;
            beUnit = unit;
          }
        }
      }
      if (beUnit != null)
      {
        this.storeValue.Value = beUnit.beObject.gameObject;
        return TaskStatus.Success;
      }
      this.storeValue.Value = (GameObject) null;
      return TaskStatus.Failure;
    }
    SharedBool reverse = this.Reverse;
    if ((reverse != null ? (reverse.Value ? 1 : 0) : 0) != 0)
    {
      for (int index = this._returnList.Count - 1; index >= 0; --index)
      {
        BeUnit unit = this._returnList[index];
        if (this.CheckBuffCondition(unit) && this.IsInRange(unit, rangeCenterPosition))
        {
          this.storeValue.Value = unit.beObject.gameObject;
          return TaskStatus.Success;
        }
      }
    }
    else
    {
      for (int index = 0; index < this._returnList.Count; ++index)
      {
        BeUnit unit = this._returnList[index];
        if (this.CheckBuffCondition(unit) && this.IsInRange(unit, rangeCenterPosition))
        {
          this.storeValue.Value = unit.beObject.gameObject;
          return TaskStatus.Success;
        }
      }
    }
    this.storeValue.Value = (GameObject) null;
    return TaskStatus.Failure;
  }

  private bool CheckBuffCondition(BeUnit unit)
  {
    if (this.BuffID == null || this.BuffID.Value <= 0)
      return false;
    BuffUnit buff = Singleton<BuffManager>.GetInstance().GetBuff((IBuffTarget) unit, this.BuffID.Value);
    if (!this.EnableBuffLayerCheck.Value)
      return buff != null;
    int buffLayer = buff != null ? buff.buffLayer : 0;
    switch (this.BuffLayerCompareOperator)
    {
      case FindBeUnit.BuffLayerOperator.等于:
        return buffLayer == this.BuffLayerValue.Value;
      case FindBeUnit.BuffLayerOperator.大于:
        return buffLayer > this.BuffLayerValue.Value;
      case FindBeUnit.BuffLayerOperator.大于等于:
        return buffLayer >= this.BuffLayerValue.Value;
      case FindBeUnit.BuffLayerOperator.小于:
        return buffLayer < this.BuffLayerValue.Value;
      case FindBeUnit.BuffLayerOperator.小于等于:
        return buffLayer <= this.BuffLayerValue.Value;
      case FindBeUnit.BuffLayerOperator.不等于:
        return buffLayer != this.BuffLayerValue.Value;
      default:
        return false;
    }
  }

  private TaskStatus GetStoreValue()
  {
    this._returnList.Clear();
    if ((this.IsLevelID.Value ? (Utility.GetUnitListByLevelIDInAllUnit(this._returnList, this.ID.Value, BeUnitQueryFilter.IgnoreDeadUnits) ? 1 : 0) : (Utility.GetUnitListByExcelIDInAllUnit(this._returnList, this.ID.Value, BeUnitQueryFilter.IgnoreDeadUnits) ? 1 : 0)) == 0 || this._returnList.Count == 0)
    {
      this.storeValue.Value = (GameObject) null;
      return TaskStatus.Failure;
    }
    Vector3 rangeCenterPosition = this.GetRangeCenterPosition();
    if (this.EnableRangeCheck.Value)
    {
      if (this.FindNearest.Value)
      {
        BeUnit beUnit = (BeUnit) null;
        float num1 = float.MaxValue;
        foreach (BeUnit unit in this._returnList)
        {
          if (this.IsInRange(unit, rangeCenterPosition))
          {
            float num2 = Vector3.Distance(unit.beObject.transform.position, rangeCenterPosition);
            if ((double) num2 < (double) num1)
            {
              num1 = num2;
              beUnit = unit;
            }
          }
        }
        if (beUnit != null && (Object) beUnit.beObject != (Object) null)
        {
          this.storeValue.Value = beUnit.beObject.gameObject;
          return TaskStatus.Success;
        }
        this.storeValue.Value = (GameObject) null;
        return TaskStatus.Failure;
      }
      BeUnit beUnit1 = (BeUnit) null;
      for (int index = 0; index < this._returnList.Count; ++index)
      {
        if (this.IsInRange(this._returnList[index], rangeCenterPosition))
        {
          beUnit1 = this._returnList[index];
          break;
        }
      }
      if (beUnit1 != null && (Object) beUnit1.beObject != (Object) null)
      {
        this.storeValue.Value = beUnit1.beObject.gameObject;
        return TaskStatus.Success;
      }
      this.storeValue.Value = (GameObject) null;
      return TaskStatus.Failure;
    }
    BeUnit beUnit2 = this.IsLevelID.Value ? Utility.GetUnitByLevelIDInAllUnit(this.ID.Value, this.Reverse.Value) : Utility.GetUnitByExcelIDInAllUnit(this.ID.Value, this.Reverse.Value);
    if (beUnit2 == null || (Object) beUnit2.beObject == (Object) null)
    {
      this.storeValue.Value = (GameObject) null;
      return TaskStatus.Failure;
    }
    this.storeValue.Value = beUnit2.beObject.gameObject;
    return TaskStatus.Success;
  }

  private Vector3 GetRangeCenterPosition()
  {
    return this.RangeCenter != null && (Object) this.RangeCenter.Value != (Object) null ? this.RangeCenter.Value.transform.position : this.Owner.transform.position;
  }

  private bool IsInRange(BeUnit unit, Vector3 centerPosition)
  {
    if (!this.EnableRangeCheck.Value)
      return true;
    return unit != null && !((Object) unit.beObject == (Object) null) && (double) Vector3.Distance(unit.beObject.transform.position, centerPosition) <= (double) this.DetectionRange.Value;
  }

  public override void OnReset()
  {
    this.storeValue.Value = (GameObject) null;
    this._returnList.Clear();
    this.EnableRangeCheck.Value = false;
    this.DetectionRange.Value = 10f;
    this.RangeCenter.Value = (GameObject) null;
    this.FindNearest.Value = false;
    this.EnableBuffLayerCheck.Value = false;
    this.BuffLayerValue.Value = 0;
  }

  public enum BuffLayerOperator
  {
    等于,
    大于,
    大于等于,
    小于,
    小于等于,
    不等于,
  }
}
