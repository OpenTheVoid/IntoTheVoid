// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ReplaceMech
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using TPSFramework;

#nullable disable
namespace TPS.RunTime;

public class ReplaceMech : OnlyChangeCharacter
{
  public override void OnBeforeChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit curCharacter)
  {
  }

  public override void UpdateCharacterID(int characterId, CharacterUnit nextCharacter)
  {
    nextCharacter.UpdateCurrent = false;
  }

  public override void OnAfterChangeCharacterEvent(
    CacheCharacterData Context,
    CharacterUnit nextCharacter)
  {
    EntityExtension.HideEntityWithLoading(nextCharacter.UID);
  }

  public override void OnChangeCharacterAbility(CharacterUnit characterUnit)
  {
    Singleton<SkillManager>.GetInstance().OnChangeCharacterSkill((CharacterUnit) Singleton<CharacterManager>.GetInstance().Character, SkillBindFlag.BindBtn);
  }

  public override void ShowPrefab(int charaID, SkillIndex skillIndex, CharacterUnit charaUnit)
  {
    if (charaID == 0)
    {
      Singleton<SkillManager>.GetInstance().OnChangeCharacterSkill((CharacterUnit) Singleton<CharacterManager>.GetInstance().Character, SkillBindFlag.BindBtn);
    }
    else
    {
      switch (charaUnit)
      {
        case SelfUnit beUnit1:
          EntityExtension.ShowCharacter(charaID, beUnit1);
          break;
        case PlayerUnit beUnit2:
          EntityExtension.ShowBattlePlayer(charaID, beUnit2);
          break;
      }
    }
  }
}
