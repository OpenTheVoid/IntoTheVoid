// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnHitOrOnHitOtherElementFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnHitOrOnHitOtherElementFlag : ConditionBase
{
  public BuffTriggerEventType BuffTriggerEventType;
  public ElementFlag ElementFlag;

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
        IReadOnlyList<OneElement> elements1 = damageInfoCache1.DamageProcessInfo?.elementInfo.Elements;
        if (elements1 == null)
          return false;
        foreach (OneElement oneElement in (IEnumerable<OneElement>) elements1)
        {
          if ((oneElement.ElementFlag & this.ElementFlag) != ElementFlag.Null)
            return true;
        }
        return false;
      case BuffTriggerEventType.OnKillOther:
        EventParams.DamageInfoCache damageInfoCache2;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOther, out damageInfoCache2))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOther}参数失败，请检查配置");
          return false;
        }
        IReadOnlyList<OneElement> elements2 = damageInfoCache2.DamageProcessInfo?.elementInfo.Elements;
        if (elements2 == null)
          return false;
        foreach (OneElement oneElement in (IEnumerable<OneElement>) elements2)
        {
          if ((oneElement.ElementFlag & this.ElementFlag) != ElementFlag.Null)
            return true;
        }
        return false;
      case BuffTriggerEventType.OnHit:
        EventParams.DamageInfoCache damageInfoCache3;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHit, out damageInfoCache3))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHit}参数失败，请检查配置");
          return false;
        }
        IReadOnlyList<OneElement> elements3 = damageInfoCache3.DamageProcessInfo?.elementInfo.Elements;
        if (elements3 == null)
          return false;
        foreach (OneElement oneElement in (IEnumerable<OneElement>) elements3)
        {
          if ((oneElement.ElementFlag & this.ElementFlag) != ElementFlag.Null)
            return true;
        }
        return false;
      case BuffTriggerEventType.OnBreakAttachPoint:
        EventParams.AttachPointUnitCache attachPointUnitCache1;
        if (!beUnit.TryGetEventArg<EventParams.AttachPointUnitCache>(BuffTriggerEventType.OnBreakAttachPoint, out attachPointUnitCache1))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitAttachPoint}参数失败，请检查配置");
          return false;
        }
        IReadOnlyList<OneElement> elements4 = attachPointUnitCache1.AttachPointUnit?.LastDamageInfo?.elementInfo.Elements;
        if (elements4 == null)
          return false;
        foreach (OneElement oneElement in (IEnumerable<OneElement>) elements4)
        {
          if ((oneElement.ElementFlag & this.ElementFlag) != ElementFlag.Null)
            return true;
        }
        return false;
      case BuffTriggerEventType.OnHitAttachPoint:
        EventParams.AttachPointUnitCache attachPointUnitCache2;
        if (!beUnit.TryGetEventArg<EventParams.AttachPointUnitCache>(BuffTriggerEventType.OnHitAttachPoint, out attachPointUnitCache2))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitAttachPoint}参数失败，请检查配置");
          return false;
        }
        IReadOnlyList<OneElement> elements5 = attachPointUnitCache2.AttachPointUnit?.LastDamageInfo?.elementInfo.Elements;
        if (elements5 == null)
          return false;
        foreach (OneElement oneElement in (IEnumerable<OneElement>) elements5)
        {
          if ((oneElement.ElementFlag & this.ElementFlag) != ElementFlag.Null)
            return true;
        }
        return false;
      case BuffTriggerEventType.OnKillOtherBefore:
        EventParams.DamageInfoCache damageInfoCache4;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOtherBefore, out damageInfoCache4))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOtherBefore}参数失败，请检查配置");
          return false;
        }
        IReadOnlyList<OneElement> elements6 = damageInfoCache4.DamageProcessInfo?.elementInfo.Elements;
        if (elements6 == null)
          return false;
        foreach (OneElement oneElement in (IEnumerable<OneElement>) elements6)
        {
          if ((oneElement.ElementFlag & this.ElementFlag) != ElementFlag.Null)
            return true;
        }
        return false;
      default:
        LogManager.LogError($"组件触发类型错误! 未实现{this.BuffTriggerEventType}");
        return false;
    }
  }

  public override IConditionComponent Copy()
  {
    CondOnHitOrOnHitOtherElementFlag otherElementFlag = ReferencePool.Acquire<CondOnHitOrOnHitOtherElementFlag>();
    otherElementFlag.ElementFlag = this.ElementFlag;
    otherElementFlag.BuffTriggerEventType = this.BuffTriggerEventType;
    return (IConditionComponent) otherElementFlag;
  }
}
