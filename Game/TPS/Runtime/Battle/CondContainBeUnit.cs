// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondContainBeUnit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondContainBeUnit : ConditionBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBeUnitList BeUnitList;
  public SharedPBool IsReverse;

  public override void EditorInit() => this.IsReverse = SharedPBool.Acquire();

  public override void OnAwake(int uid)
  {
    this.BeUnit?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.IsReverse?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    CondContainBeUnit condContainBeUnit = ReferencePool.Acquire<CondContainBeUnit>();
    condContainBeUnit.BeUnit = this.BeUnit?.Copy();
    condContainBeUnit.BeUnitList = this.BeUnitList.Copy();
    condContainBeUnit.IsReverse = this.IsReverse?.Copy();
    return (IConditionComponent) condContainBeUnit;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPBool isReverse = this.IsReverse;
    if (isReverse == null)
      return;
    ((IReference) isReverse).Release();
  }

  public override bool OnCondition()
  {
    bool flag = this.Cond();
    SharedPBool isReverse = this.IsReverse;
    return (isReverse != null ? (isReverse.GetValue() ? 1 : 0) : 0) == 0 ? flag : !flag;
  }

  private bool Cond()
  {
    List<global::TPS.RunTime.BeUnit> beUnitList = this.BeUnitList?.GetValue();
    if (beUnitList == null || beUnitList.Count == 0)
      return false;
    BeUnit beUnit = this.BeUnit?.GetValue();
    if (beUnit != null)
    {
      for (int index = 0; index < beUnitList.Count; ++index)
      {
        if (beUnitList[index] == beUnit)
          return true;
      }
    }
    return false;
  }
}
