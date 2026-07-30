// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondEntityElementFlagCheck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondEntityElementFlagCheck : ConditionBase
{
  public ElementFlag ElementFlag;

  public override bool OnCondition()
  {
    if (this.beUnit is EntityUnit beUnit)
      return (this.ElementFlag & beUnit.ElementFlag) != 0;
    LogManager.LogError("@策划 [实体: 元素判断] 只适用于实体配置中");
    return false;
  }

  public override IConditionComponent Copy()
  {
    CondEntityElementFlagCheck elementFlagCheck = ReferencePool.Acquire<CondEntityElementFlagCheck>();
    elementFlagCheck.ElementFlag = this.ElementFlag;
    return (IConditionComponent) elementFlagCheck;
  }
}
