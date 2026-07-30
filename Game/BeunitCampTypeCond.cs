// Decompiled with JetBrains decompiler
// Type: BeunitCampTypeCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class BeunitCampTypeCond : ConditionBase
{
  public SharedPBeUnit beUnit;
  public BeUnitCampRelation teamCom;
  public BeUnitType BeUnitType;

  public override void EditorInit() => this.beUnit = SharedPBeUnit.Acquire();

  public override void OnAwake(int uid) => this.beUnit?.SafeSetReferenceID(uid);

  public override bool OnCondition()
  {
    return this.beUnit != null && this.beUnit.Value != null && this.CheckCamp(this.beUnit.Value) && this.CheckType(this.beUnit.Value);
  }

  private bool CheckType(BeUnit unit)
  {
    switch (this.BeUnitType)
    {
      case BeUnitType.None:
        return true;
      case BeUnitType.Character:
        return unit is CharacterUnit;
      case BeUnitType.Enemy:
        return unit is EnemyUnit;
      case BeUnitType.Interact:
        return unit is InteractiveUnit;
      case BeUnitType.Allied:
        return unit is AlliedUnit;
      case BeUnitType.Summoned:
        return unit is SummonedUnit;
      default:
        LogManager.LogError($"未实现类型{this.BeUnitType}");
        return true;
    }
  }

  private bool CheckCamp(BeUnit _beUnit)
  {
    return BeUnitCampUtility.CheckRelation(this.teamCom, this.GetOwnerFromUnit().BeUnitCamp, _beUnit.BeUnitCamp);
  }

  public override IConditionComponent Copy()
  {
    BeunitCampTypeCond beunitCampTypeCond = ReferencePool.Acquire<BeunitCampTypeCond>();
    beunitCampTypeCond.beUnit = this.beUnit?.Copy();
    beunitCampTypeCond.teamCom = this.teamCom;
    beunitCampTypeCond.BeUnitType = this.BeUnitType;
    return (IConditionComponent) beunitCampTypeCond;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.beUnit;
    if (beUnit == null)
      return;
    ((IReference) beUnit).Release();
  }
}
