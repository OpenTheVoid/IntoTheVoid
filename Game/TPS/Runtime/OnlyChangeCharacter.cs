// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.OnlyChangeCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class OnlyChangeCharacter : ChangeBase
{
  public override void OnChangeCharacterAbility(CharacterUnit characterUnit)
  {
    if (characterUnit.ExcelID == Singleton<LevelManager>.instance.GetBattleMainCharacterID())
    {
      Singleton<SkillUIManager>.GetInstance().OnChangeCharacterAbility(characterUnit);
      Singleton<SkillManager>.GetInstance().OnChangeCharacterSkill(characterUnit, SkillBindFlag.BindBtn);
    }
    else
      Singleton<SkillManager>.GetInstance().OnChangeCharacterSkill(characterUnit, SkillBindFlag.None);
  }
}
