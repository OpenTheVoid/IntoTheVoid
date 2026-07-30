// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnHitCheckAttachID
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnHitCheckAttachID : ConditionBase
{
  public SharedPInt attachPointID;

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    EventParams.AttachPointUnitCache attachPointUnitCache;
    if (!beUnit.TryGetEventArg<EventParams.AttachPointUnitCache>(BuffTriggerEventType.OnHitAttachPoint, out attachPointUnitCache))
    {
      LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitAttachPoint}参数失败，请检查配置");
      return false;
    }
    int? nullable = this.attachPointID?.GetValue();
    int excelId = attachPointUnitCache.AttachPointUnit.ExcelID;
    return (nullable ?? default) == excelId & nullable.HasValue;
  }

  public override void OnAwake(int uid)
  {
    this.attachPointID?.SafeSetReferenceID(uid);
    base.OnAwake(uid);
  }

  public override IConditionComponent Copy()
  {
    CondOnHitCheckAttachID hitCheckAttachId = ReferencePool.Acquire<CondOnHitCheckAttachID>();
    hitCheckAttachId.attachPointID = this.attachPointID?.Copy();
    return (IConditionComponent) hitCheckAttachId;
  }

  public override void Clear()
  {
    SharedPInt attachPointId = this.attachPointID;
    if (attachPointId != null)
      ((IReference) attachPointId).Release();
    base.Clear();
  }
}
