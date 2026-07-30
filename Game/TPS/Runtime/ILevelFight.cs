// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ILevelFight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public interface ILevelFight : 
  ILevelMechaInter,
  ILevelServantInter,
  ILevelPetInter,
  ISubLevel,
  ILevelInterface
{
  int GetBattleSupport1CharacterID();

  int GetBattleSupport2CharacterID();

  List<int> GetBattleOtherCharacters();

  bool ReplaceCharacterFrame(int charaID, int frameID);

  bool ReplacePreCharacterFrame(int charaID, int preID);

  FrameSkillTreeSht GetCharaTreeSkillByCharacter(
    BeUnit beUnit,
    SkillIndex skillIndex,
    out int skillLv);

  bool GetCharaAllTreeSkillsByCharacter(BeUnit beUnit, Dictionary<int, (int, int)> allTreeSkillDict);

  bool GetCharaAllTreeSkillsByCharacterID(
    int charaExcelID,
    Dictionary<int, (int, int)> allTreeSkillDict);

  void SetSupportWheel(List<ItemData> wheels);

  float GetAlliedUnitTechTreeAttribute(CampType alliedType, AttributeType attrType);

  float GetMechaUnitTechTreeAttribute(AttributeType alliedUnitType);
}
