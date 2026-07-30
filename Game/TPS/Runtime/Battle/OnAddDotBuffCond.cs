// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnAddDotBuffCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnAddDotBuffCond : ConditionBase
{
  public DamageType damageType;
  public ElementFlag dmgType;

  public override IConditionComponent Copy()
  {
    OnAddDotBuffCond onAddDotBuffCond = ReferencePool.Acquire<OnAddDotBuffCond>();
    onAddDotBuffCond.dmgType = this.dmgType;
    onAddDotBuffCond.damageType = this.damageType;
    return (IConditionComponent) onAddDotBuffCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    EventParams.AddDotBuff addDotBuff;
    if (beUnit.TryGetEventArg<EventParams.AddDotBuff>(BuffTriggerEventType.AddDotBuff, out addDotBuff))
      return ((this.damageType == DamageType.Null ? 1 : (addDotBuff.Info.DamageType == this.damageType ? 1 : 0)) & (this.dmgType == ElementFlag.Null ? (true ? 1 : 0) : (addDotBuff.ElementFlag == this.dmgType ? 1 : 0))) != 0;
    LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.AddDotBuff}参数失败，请检查配置 " + beUnit.ExcelID.ToString());
    return false;
  }
}
