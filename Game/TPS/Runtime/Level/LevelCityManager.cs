// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelCityManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelCityManager : ISubLevel, ILevelInterface, ICityUnique, ILevelPetInter
{
  private LevelModData m_levelModData;
  private LevelChestlingData m_levelChestlingData;
  private LevelSht m_levelSht;
  private ItemDataMap allCharacterMap;
  private int m_levelID;

  public int mainCharaID { get; set; }

  public int support1CharaID { get; set; }

  public int support2CharaID { get; set; }

  public LevelModData levelModData
  {
    get => this.m_levelModData ?? (this.m_levelModData = new LevelModData());
  }

  public LevelPetData levelPetData { get; private set; }

  public LevelSht levelSht
  {
    get
    {
      if (this.m_levelSht == null)
        this.m_levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(this.levelID);
      return this.m_levelSht;
    }
  }

  public int levelID
  {
    get
    {
      if (this.m_levelID <= 0)
        this.SetLevelID(0);
      return this.m_levelID;
    }
  }

  public int chapterID { get; set; }

  private void SetLevelID(int selectLv)
  {
    this.m_levelID = selectLv;
    this.m_levelSht = (LevelSht) null;
    if (this.m_levelID <= 0 || this.levelSht.LinkNode <= 0)
      return;
    this.SetChapterData(Singleton<ExcelDataLoader>.GetInstance().Get<NodeSht>(this.levelSht.LinkNode).City);
  }

  public void AddOtherPlayerData(int unitID, ItemData itemData)
  {
    if (this.allCharacterMap == null)
      this.allCharacterMap = new ItemDataMap();
    if (!Singleton<LevelManager>.instance.AnalysisCharaItemDataTestMode(itemData, out int _, out bool _))
      return;
    this.allCharacterMap.Add(unitID, itemData);
  }

  public void AddOtherPlayerData(BeUnit unit, ItemData itemData)
  {
    if (this.allCharacterMap == null)
      this.allCharacterMap = new ItemDataMap();
    if (!Singleton<LevelManager>.instance.AnalysisCharaItemDataTestMode(itemData, out int _, out bool _))
      return;
    this.allCharacterMap.Add(unit, itemData);
  }

  public void SetCharacterSquad(Dictionary<int, ItemData> characterIDs)
  {
    if (this.allCharacterMap == null)
      this.allCharacterMap = new ItemDataMap();
    this.allCharacterMap.itemDataMap0 = new Dictionary<int, ItemData>();
    if (characterIDs == null || characterIDs.Count <= 0)
      return;
    ItemData itemData;
    int characterID;
    if (characterIDs.TryGetValue(1, out itemData) && Singleton<LevelManager>.instance.AnalysisCharaItemData(itemData, out characterID, out bool _))
    {
      this.mainCharaID = characterID;
      this.allCharacterMap.Add(characterID, itemData);
    }
    this.support2CharaID = 0;
    this.support1CharaID = 0;
  }

  public void ResetCharaModBuffs()
  {
  }

  public int GetBattleMainCharacterID() => this.mainCharaID;

  public List<int> GetAllFightCharacterID()
  {
    return new List<int>()
    {
      this.GetBattleMainCharacterID()
    };
  }

  public int GetBattleCharactersAmount()
  {
    int charactersAmount = 0;
    if (this.GetBattleMainCharacterID() > 0)
      ++charactersAmount;
    return charactersAmount;
  }

  public void SetNextLevelData(int nextLevelID) => this.SetLevelID(nextLevelID);

  public void EnterNewLevel(bool repeat)
  {
    try
    {
      GameEntry.Lua.CloseAllWindow();
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
    finally
    {
      LuaCSharpBridgeUtil.StartProcedure("ProcedureCityPreLoad");
    }
  }

  public void SetChapterData(int cityID) => this.chapterID = cityID;

  public ItemData GetPreCharacter(int characterID)
  {
    ItemData itemData;
    if (!this.allCharacterMap.TryGetValue(characterID, out itemData))
      return (ItemData) null;
    return itemData == null || itemData.SeqID > 0 ? (ItemData) null : itemData;
  }

  public ItemData GetCharaItemDataByCharacterID(int characterID)
  {
    ItemData itemData;
    this.allCharacterMap.TryGetValue(characterID, out itemData);
    return itemData;
  }

  public ItemData GetCharaItemDataByCharacter(BeUnit unit)
  {
    ItemData itemData;
    this.allCharacterMap.TryGetValue(unit, out itemData);
    return itemData;
  }

  public bool ReplaceCharacterSkin(int charaID, int skinID)
  {
    ItemData dataByCharacterId = this.GetCharaItemDataByCharacterID(charaID);
    if (dataByCharacterId == null)
      return false;
    dataByCharacterId.CurrentSkin = skinID;
    return true;
  }

  public void Clear()
  {
    this.m_levelModData?.Dispose();
    this.allCharacterMap?.Clear();
    this.ReleaseLevelPet();
  }

  public void PreExist()
  {
  }

  public void SetLevelPet(PetItemData petItemData)
  {
    this.ReleaseLevelPet();
    if (petItemData == null)
      return;
    this.levelPetData = new LevelPetData(petItemData);
  }

  public void ReleaseLevelPet()
  {
    this.levelPetData?.Dispose();
    this.levelPetData = (LevelPetData) null;
  }
}
