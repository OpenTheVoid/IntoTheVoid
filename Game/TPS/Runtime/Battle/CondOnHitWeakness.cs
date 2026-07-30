// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnHitWeakness
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnHitWeakness : ConditionBase
{
  public BuffTriggerEventType BuffTriggerEventType;

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    switch (this.BuffTriggerEventType)
    {
      case BuffTriggerEventType.OnHitOther:
        EventParams.DamageInfoCache damageInfoCache1;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOther, out damageInfoCache1))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOther}参数失败，请检查配置");
          return false;
        }
        return damageInfoCache1.DamageProcessInfo != null && damageInfoCache1.DamageProcessInfo.hitWeakness;
      case BuffTriggerEventType.OnKillOther:
        EventParams.DamageInfoCache damageInfoCache2;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOther, out damageInfoCache2))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOther}参数失败，请检查配置");
          return false;
        }
        return damageInfoCache2.DamageProcessInfo != null && damageInfoCache2.DamageProcessInfo.hitWeakness;
      case BuffTriggerEventType.OnHit:
        EventParams.DamageInfoCache damageInfoCache3;
        if (beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHit, out damageInfoCache3))
          return damageInfoCache3.DamageProcessInfo.hitWeakness;
        LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHit}参数失败，请检查配置");
        return false;
      case BuffTriggerEventType.OnHitOtherBefore:
        EventParams.DamageInfoCache damageInfoCache4;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOtherBefore, out damageInfoCache4))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOtherBefore}参数失败，请检查配置");
          return false;
        }
        return damageInfoCache4.DamageProcessInfo != null && damageInfoCache4.DamageProcessInfo.hitWeakness;
      default:
        LogManager.LogError($"组件触发类型错误! 未实现{this.BuffTriggerEventType}");
        return false;
    }
  }

  public override IConditionComponent Copy()
  {
    CondOnHitWeakness condOnHitWeakness = ReferencePool.Acquire<CondOnHitWeakness>();
    condOnHitWeakness.BuffTriggerEventType = this.BuffTriggerEventType;
    return (IConditionComponent) condOnHitWeakness;
  }
}
