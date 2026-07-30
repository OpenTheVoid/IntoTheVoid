// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.MechaChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Skill;

public class MechaChange : IChangeSkill
{
  public void ChangeBefore()
  {
  }

  public void ChangeSkill(CharacterUnit characterUnit, SkillBindFlag skillBindFlag)
  {
    Singleton<SkillManager>.GetInstance().ChangeFlyDown(characterUnit);
    Singleton<SkillManager>.GetInstance().ChangeShootSkill(characterUnit);
    Singleton<SkillManager>.GetInstance().ChangeNormalSkill(characterUnit);
    Singleton<SkillManager>.GetInstance().ChangeDefaultSkills(characterUnit, skillBindFlag);
    Singleton<SkillManager>.GetInstance().ChangeMechSkillIfNeed(characterUnit, skillBindFlag);
    Singleton<SkillManager>.GetInstance().ChangeMechaSkill(characterUnit, skillBindFlag);
    Singleton<SkillManager>.GetInstance().ChangeSkillT(characterUnit, skillBindFlag | SkillBindFlag.MechaBtn);
    Singleton<SkillManager>.GetInstance().ChangeSkillR(characterUnit, skillBindFlag | SkillBindFlag.MechaBtn);
    Singleton<SkillManager>.GetInstance().ChangeSkillQTE(characterUnit, SkillBindFlag.BindBtn | SkillBindFlag.MechaBtn);
    Singleton<SkillManager>.GetInstance().ChangeSkillExitTransform(characterUnit, SkillBindFlag.BindBtn);
  }
}
