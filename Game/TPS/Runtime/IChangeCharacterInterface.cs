// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IChangeCharacterInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public interface IChangeCharacterInterface
{
  void BeforeChangeCharacter(CacheCharacterData context);

  void ExecuteEventCharacterExit(CharacterUnit currentChara);

  void ExecuteEventLastCharacterExit(CharacterUnit lastChara);

  void OnBeforeChangeCharacterEvent(CacheCharacterData context, CharacterUnit curCharacter);

  void UpdateCharacterID(int characterId, CharacterUnit nextCharacter);

  void PlayerChangeCharacterSkill(
    CharacterUnit characterUnit,
    SkillIndex skillIndex,
    bool forceUpdateAnim);

  void OnLoadCharacterSuccessCallBack(CharacterUnit characterUnit);

  void OnChangeCharacterAbility(CharacterUnit characterUnit);

  void ShowPrefab(int charaID, SkillIndex skillIndex, CharacterUnit charaUnit);

  void ShowPrefabAfter(CharacterUnit nextCharacter);

  void OnAfterChangeCharacterEvent(CacheCharacterData context, CharacterUnit nextCharacter);

  void SuccessLoadObjectCallBack(CharacterUnit nextCharacter);
}
