// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondEnemyWeaknessStateChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondEnemyWeaknessStateChecker : ConditionBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPInt PointID;
  public SharedPBool IsBroken;

  public override bool OnCondition()
  {
    if (this.TargetUnit == null || this.PointID == null || !(this.TargetUnit.Value is EnemyUnit enemyUnit))
      return false;
    BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
    if (attachPoints == null)
      return false;
    foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
    {
      if (beAttachPointUnit != null && beAttachPointUnit.ExcelID == this.PointID.Value)
        return this.IsBroken != null ? this.IsBroken.Value == beAttachPointUnit.Invalid : !beAttachPointUnit.IsBroken;
    }
    return false;
  }

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.PointID?.SafeSetReferenceID(uid);
    this.IsBroken?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPInt pointId = this.PointID;
    if (pointId != null)
      ((IReference) pointId).Release();
    SharedPBool isBroken = this.IsBroken;
    if (isBroken == null)
      return;
    ((IReference) isBroken).Release();
  }

  public override IConditionComponent Copy()
  {
    CondEnemyWeaknessStateChecker weaknessStateChecker = ReferencePool.Acquire<CondEnemyWeaknessStateChecker>();
    weaknessStateChecker.TargetUnit = this.TargetUnit?.Copy();
    weaknessStateChecker.PointID = this.PointID?.Copy();
    weaknessStateChecker.IsBroken = this.IsBroken?.Copy();
    return (IConditionComponent) weaknessStateChecker;
  }
}
