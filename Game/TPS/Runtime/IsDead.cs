// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IsDead
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class IsDead : ISkillControlCondition
{
  public SkillDynamicBeUnit BeUnit;
  public bool Revert;
  private TPS.RunTime.BeUnit _targetBeUnit;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    this._targetBeUnit = this.BeUnit.GetValue(skillUnit.ExcelID, skillUnit.UID);
    if (this._targetBeUnit == null)
      return true;
    bool flag = this._targetBeUnit.IsDead;
    if (this.Revert)
      flag = !flag;
    return flag;
  }
}
