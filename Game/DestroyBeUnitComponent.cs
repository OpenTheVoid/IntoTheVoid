// Decompiled with JetBrains decompiler
// Type: DestroyBeUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class DestroyBeUnitComponent : EntityComponentBase
{
  public SharedPBeUnitList TargetBeUnits;
  public SharedPBeUnit TargetBeUnit;

  public override void OnAwake(int uid)
  {
    this.TargetBeUnits?.SafeSetReferenceID(uid);
    this.TargetBeUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DestroyBeUnitComponent destroyBeUnitComponent = ReferencePool.Acquire<DestroyBeUnitComponent>();
    destroyBeUnitComponent.TargetBeUnits = this.TargetBeUnits?.Copy();
    destroyBeUnitComponent.TargetBeUnit = this.TargetBeUnit?.Copy();
    return (IComponent) destroyBeUnitComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList targetBeUnits = this.TargetBeUnits;
    if (targetBeUnits != null)
      ((IReference) targetBeUnits).Release();
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit == null)
      return;
    ((IReference) targetBeUnit).Release();
  }

  public override bool OnEnter()
  {
    this.DealBeUnits();
    this.DealBeUnit();
    return true;
  }

  private bool DealBeUnits()
  {
    if (this.TargetBeUnits == null || this.TargetBeUnits.Value == null)
      return false;
    foreach (BeUnit beUnit in this.TargetBeUnits.Value)
    {
      if (beUnit is EnemyUnit enemyUnit)
        enemyUnit.NoTriggerDying();
    }
    return true;
  }

  private bool DealBeUnit()
  {
    if (this.TargetBeUnit == null || this.TargetBeUnit.Value == null)
      return false;
    if (this.TargetBeUnit.Value is EnemyUnit enemyUnit)
      enemyUnit.NoTriggerDying();
    return true;
  }

  public override bool OnExit() => true;
}
