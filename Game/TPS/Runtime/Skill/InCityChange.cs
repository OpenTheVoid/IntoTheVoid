// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.InCityChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Skill;

public class InCityChange : IChangeSkill
{
  public void ChangeBefore()
  {
  }

  public void ChangeSkill(CharacterUnit characterUnit, SkillBindFlag skillBindFlag)
  {
    Singleton<SkillManager>.GetInstance().ChangeSkillA4(characterUnit, skillBindFlag);
    Singleton<SkillManager>.GetInstance().ChangeSkillDoubleJump(characterUnit, skillBindFlag);
  }
}
