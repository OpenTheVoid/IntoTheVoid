// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnBreakWeaknesses
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnBreakWeaknesses : ConditionBase
{
  public SharedPInt WeaknessID;

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    EventParams.AttachPointUnitCache attachPointUnitCache;
    if (!beUnit.TryGetEventArg<EventParams.AttachPointUnitCache>(BuffTriggerEventType.OnBreakAttachPoint, out attachPointUnitCache))
    {
      LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnBreakAttachPoint}参数失败，请检查配置");
      return false;
    }
    int? nullable = this.WeaknessID?.Value;
    int excelId = attachPointUnitCache.AttachPointUnit.ExcelID;
    return (nullable ?? default) == excelId & nullable.HasValue;
  }

  public override void OnAwake(int uid)
  {
    this.WeaknessID?.SafeSetReferenceID(uid);
    base.OnAwake(uid);
  }

  public override void Clear()
  {
    SharedPInt weaknessId = this.WeaknessID;
    if (weaknessId != null)
      ((IReference) weaknessId).Release();
    base.Clear();
  }

  public override IConditionComponent Copy()
  {
    CondOnBreakWeaknesses onBreakWeaknesses = ReferencePool.Acquire<CondOnBreakWeaknesses>();
    onBreakWeaknesses.WeaknessID = this.WeaknessID?.Copy();
    return (IConditionComponent) onBreakWeaknesses;
  }
}
