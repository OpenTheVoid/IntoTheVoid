// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondEmyBeSeckill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondEmyBeSeckill : ConditionBase
{
  public BuffTriggerEventType BuffTriggerEventType;
  public SharedPBool isSeckill;

  public override void OnAwake(int uid) => this.isSeckill?.SafeSetReferenceID(uid);

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit) || this.isSeckill == null)
      return false;
    bool flag;
    switch (this.BuffTriggerEventType)
    {
      case BuffTriggerEventType.OnHit:
        EventParams.DamageInfoCache damageInfoCache1;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHit, out damageInfoCache1))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHit}参数失败，请检查配置");
          return false;
        }
        flag = damageInfoCache1.DamageProcessInfo.HasFlag(DamageFlag.Seckill);
        break;
      case BuffTriggerEventType.OnHitAfter:
        EventParams.DamageInfoCache damageInfoCache2;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOther, out damageInfoCache2))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOther}参数失败，请检查配置");
          return false;
        }
        if (damageInfoCache2.DamageProcessInfo == null)
          return false;
        flag = damageInfoCache2.DamageProcessInfo.HasFlag(DamageFlag.Seckill);
        break;
      default:
        LogManager.LogError($"组件触发类型错误! 未实现{this.BuffTriggerEventType}");
        return false;
    }
    return !this.isSeckill.Value ? !flag : flag;
  }

  public override IConditionComponent Copy()
  {
    CondEmyBeSeckill condEmyBeSeckill = ReferencePool.Acquire<CondEmyBeSeckill>();
    condEmyBeSeckill.isSeckill = this.isSeckill?.Copy();
    condEmyBeSeckill.BuffTriggerEventType = this.BuffTriggerEventType;
    return (IConditionComponent) condEmyBeSeckill;
  }

  public override void Clear()
  {
    SharedPBool isSeckill = this.isSeckill;
    if (isSeckill == null)
      return;
    ((IReference) isSeckill).Release();
  }
}
