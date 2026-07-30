// Decompiled with JetBrains decompiler
// Type: EnemyExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public static class EnemyExtension
{
  public static bool EmyInSkill(this EnemyUnit emy)
  {
    if ((emy != null ? (emy.Invalid() ? 1 : 0) : 1) != 0)
      return false;
    Dictionary<int, SkillUnitBase> casterAllSkill = Singleton<SkillManager>.instance.GetCasterAllSKill((BeUnit) emy);
    if (casterAllSkill == null)
      return false;
    foreach (KeyValuePair<int, SkillUnitBase> keyValuePair in casterAllSkill)
    {
      SkillUnitBase skillUnitBase = keyValuePair.Value;
      if ((skillUnitBase != null ? (skillUnitBase.SkillRunning ? 1 : 0) : 0) != 0)
        return true;
    }
    return false;
  }

  public static bool AlliedInSkill(this AlliedUnit allied)
  {
    if ((allied != null ? (allied.Invalid() ? 1 : 0) : 1) != 0)
      return false;
    Dictionary<int, SkillUnitBase> casterAllSkill = Singleton<SkillManager>.instance.GetCasterAllSKill((BeUnit) allied);
    if (casterAllSkill == null)
      return false;
    foreach (KeyValuePair<int, SkillUnitBase> keyValuePair in casterAllSkill)
    {
      SkillUnitBase skillUnitBase = keyValuePair.Value;
      if ((skillUnitBase != null ? (skillUnitBase.SkillRunning ? 1 : 0) : 0) != 0)
        return true;
    }
    return false;
  }
}
