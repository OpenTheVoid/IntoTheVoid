// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ILevelInterface
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Level;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public interface ILevelInterface
{
  LevelModData levelModData { get; }

  LevelSht levelSht { get; }

  int levelID { get; }

  int chapterID { get; }

  int mainCharaID { get; set; }

  int support1CharaID { get; set; }

  int support2CharaID { get; set; }

  void AddOtherPlayerData(BeUnit beUnit, ItemData itemData);

  void AddOtherPlayerData(int beUnitID, ItemData itemData);

  void SetCharacterSquad(Dictionary<int, ItemData> characterIDs);

  void ResetCharaModBuffs();

  int GetBattleMainCharacterID();

  ItemData GetCharaItemDataByCharacterID(int characterID);

  ItemData GetCharaItemDataByCharacter(BeUnit characterID);

  List<int> GetAllFightCharacterID();

  int GetBattleCharactersAmount();

  void SetChapterData(int cityID);

  ItemData GetPreCharacter(int characterID);

  void Clear();

  void PreExist();
}
