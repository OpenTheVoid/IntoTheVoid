// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnHitDamageTypeCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnHitDamageTypeCond : ConditionBase
{
  public DmgSourceType dmgType;

  public override IConditionComponent Copy()
  {
    OnHitDamageTypeCond hitDamageTypeCond = ReferencePool.Acquire<OnHitDamageTypeCond>();
    hitDamageTypeCond.dmgType = this.dmgType;
    return (IConditionComponent) hitDamageTypeCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    EventParams.DamageInfoCache damageInfoCache;
    if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHit, out damageInfoCache))
    {
      LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHit}参数失败，请检查配置");
      return false;
    }
    return this.dmgType != DmgSourceType.SkillUtil ? damageInfoCache.DamageProcessInfo.originalSkillOrBuff is BuffUnit : damageInfoCache.DamageProcessInfo.originalSkillOrBuff is SkillUnitBase;
  }
}
