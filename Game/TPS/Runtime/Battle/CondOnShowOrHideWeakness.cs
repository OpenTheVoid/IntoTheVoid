// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondOnShowOrHideWeakness
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondOnShowOrHideWeakness : ConditionBase
{
  public SharedPInt PointID;
  public SharedPBool Show;

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    if (this.PointID == null)
      return true;
    EventParams.OnShowOrHideAttachPoint orHideAttachPoint;
    if (!beUnit.TryGetEventArg<EventParams.OnShowOrHideAttachPoint>(BuffTriggerEventType.OnShowOrHideAttachPoint, out orHideAttachPoint))
    {
      LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnShowOrHideAttachPoint}参数失败，请检查配置");
      return false;
    }
    int num1 = orHideAttachPoint.Show ? 1 : 0;
    bool? nullable = this.Show?.Value;
    int num2 = nullable ?? default ? 1 : 0;
    return num1 == num2 & nullable.HasValue && orHideAttachPoint.AttachPointUnit.ExcelID == this.PointID.Value;
  }

  public override void OnAwake(int uid)
  {
    this.PointID?.SafeSetReferenceID(uid);
    this.Show?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    CondOnShowOrHideWeakness showOrHideWeakness = ReferencePool.Acquire<CondOnShowOrHideWeakness>();
    showOrHideWeakness.PointID = this.PointID?.Copy();
    showOrHideWeakness.Show = this.Show?.Copy();
    return (IConditionComponent) showOrHideWeakness;
  }

  public override void Clear()
  {
    SharedPInt pointId = this.PointID;
    if (pointId != null)
      ((IReference) pointId).Release();
    SharedPBool show = this.Show;
    if (show == null)
      return;
    ((IReference) show).Release();
  }
}
