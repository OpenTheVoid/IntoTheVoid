// Decompiled with JetBrains decompiler
// Type: CommonRecycleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CommonRecycleComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBeUnitList BeUnitList;

  public override void OnAwake(int uid)
  {
    this.BeUnit?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRecycleComponent recycleComponent = ReferencePool.Acquire<CommonRecycleComponent>();
    recycleComponent.BeUnit = this.BeUnit?.Copy();
    recycleComponent.BeUnitList = this.BeUnitList?.Copy();
    return (IComponent) recycleComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList == null)
      return;
    ((IReference) beUnitList).Release();
  }

  public override bool OnEnter()
  {
    this.Recycle(this.BeUnit?.GetValue());
    List<TPS.RunTime.BeUnit> beUnitList = this.BeUnitList?.GetValue();
    if (beUnitList != null)
    {
      foreach (TPS.RunTime.BeUnit beUnit in beUnitList)
        this.Recycle(beUnit);
    }
    return true;
  }

  public override bool OnExit() => true;

  private void Recycle(TPS.RunTime.BeUnit beUnit)
  {
    if (!(beUnit is EnemyUnit enemyUnit))
      return;
    enemyUnit.NoTriggerDying();
  }
}
