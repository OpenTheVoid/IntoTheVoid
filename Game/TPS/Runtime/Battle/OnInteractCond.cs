// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnInteractCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnInteractCond : ConditionBase
{
  public EntityFlag m_InteractEntityFlag;

  public override IConditionComponent Copy()
  {
    OnInteractCond onInteractCond = ReferencePool.Acquire<OnInteractCond>();
    onInteractCond.m_InteractEntityFlag = this.m_InteractEntityFlag;
    return (IConditionComponent) onInteractCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
    {
      Debug.LogError((object) $"@策划: Buff专用的条件配到了其他的组件中使用: ID: {this.beUnit.ExcelID}");
      return true;
    }
    EventParams.EntityUnitCache entityUnitCache;
    if (beUnit.TryGetEventArg<EventParams.EntityUnitCache>(BuffTriggerEventType.OnInteract, out entityUnitCache))
      return entityUnitCache.Entity.HasEntityFlag(this.m_InteractEntityFlag);
    LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnInteract}参数失败，请检查配置");
    return false;
  }
}
