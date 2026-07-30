// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelFightBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;
using UI.ThreeDimensional;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelFightBase : 
  ILevelFight,
  ILevelMechaInter,
  ILevelServantInter,
  ILevelPetInter,
  ISubLevel,
  ILevelInterface
{
  private LevelModData m_levelModData;
  protected LevelMechaData m_levelMechaData;
  private Dictionary<int, float> alliedTowerTreeAttrValDic;
  private List<int> alliedTowerTreeBuffs;
  private Dictionary<int, float> alliedServantTreeAttrValDic;
  private List<int> alliedServantTreeBuffs;
  private Dictionary<int, float> mechaTreeAttrValDic;
  private List<int> mechaTreeBuffs;
  private LevelSht m_levelSht;
  private int m_levelID;
  private Dictionary<int, Dictionary<int, (int, int)>> frameSeq2SkillDict;
  protected ItemDataMap allCharacterMap;

  public int mainCharaID { get; set; }

  public int support1CharaID { get; set; }

  public int support2CharaID { get; set; }

  public LevelServantData levelServantData { get; private set; }

  public LevelPetData levelPetData { get; private set; }

  public LevelModData levelModData
  {
    get => this.m_levelModData ?? (this.m_levelModData = new LevelModData());
  }

  public ItemData[] levelSupportWheel { get; private set; }

  public LevelMechaData levelMechaData
  {
    get
    {
      if (this.m_levelMechaData == null && Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
        this.m_levelMechaData = new LevelMechaData();
      return this.m_levelMechaData;
    }
    private set => this.m_levelMechaData = value;
  }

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
      {
        if (Singleton<LevelManager>.instance.battleModeType != BattleModeType.InFullyBattle)
          this.SetLevelID(43400001);
        else
          this.SetLevelID(0);
      }
      return this.m_levelID;
    }
  }

  public int chapterID { get; private set; }

  protected LevelFightBase()
  {
    GlobalEvent.AddEvent("ChangeTeamMainPosCharacter", new EventHandle(this.OnChangeCharaEvent));
    GlobalEvent.AddEvent("ChangeTeamMainPosPet", new EventHandle(this.OnChangePet));
    GlobalEvent.AddEvent("UnloadTeamMainPosPet", new EventHandle(this.OnUnloadPet));
  }

  public virtual void SetNextLevelData(int nextLevelID) => this.SetLevelID(nextLevelID);

  private void OnChangeCharaEvent(params object[] objs)
  {
    int int32 = Convert.ToInt32(objs[0]);
    if (int32 <= 0)
      return;
    ItemData bagItemData = GameEntry.Lua.GetBagItemData(int32, ItemType.Frame);
    if (bagItemData == null)
    {
      LogManager.LogError($"Dont Find seqID={int32}的fram数据");
    }
    else
    {
      if (ExcelUtility.GetShtByItemLinkID<FrameSht>(bagItemData.ItemID) == null)
        return;
      Singleton<CharacterManager>.instance.mainPosFrameSeqID = int32;
    }
  }

  private void OnChangePet(params object[] objs)
  {
    int int32 = Convert.ToInt32(objs[0]);
    if (int32 <= 0)
      return;
    LevelPetData levelPetData = Singleton<LevelManager>.instance.levelPetData;
    if (levelPetData != null)
    {
      PetItemData petItemData = levelPetData.petItemData;
    }
    if (GameEntry.Lua.GetGeneralItemData<PetItemData>(int32, ItemType.Pet) == null)
      LogManager.LogError($"Dont Find seqID={int32}的PetItemData数据");
    else
      Singleton<CharacterManager>.instance.mainPosPetSeqID = int32;
  }

  private void OnUnloadPet(params object[] objs)
  {
    Singleton<CharacterManager>.instance.mainPosPetSeqID = 0;
  }

  public virtual void EnterNewLevel(bool repeat)
  {
    UIObject3DTimer.ClearAllEvent();
    GameEntry.Lua.CloseAllWindow();
    LuaCSharpBridgeUtil.StartProcedure(repeat ? "ProcedureBattleRepeatPreLoad" : "ProcedureBattlePreLoad");
  }

  protected void SetLevelID(int selectLv)
  {
    this.m_levelID = selectLv;
    this.m_levelSht = (LevelSht) null;
    if (this.m_levelID <= 0 || this.levelSht.LinkNode <= 0)
      return;
    NodeSht nodeSht = Singleton<ExcelDataLoader>.GetInstance().Get<NodeSht>(this.levelSht.LinkNode);
    if (nodeSht == null)
      return;
    this.SetChapterData(nodeSht.City);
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
    this.support1CharaID = this.support2CharaID = 0;
    this.allCharacterMap.itemDataMap0 = new Dictionary<int, ItemData>();
    if (characterIDs == null || characterIDs.Count <= 0)
      return;
    ItemData itemData1;
    int characterID1;
    if (characterIDs.TryGetValue(1, out itemData1) && Singleton<LevelManager>.instance.AnalysisCharaItemData(itemData1, out characterID1, out bool _))
    {
      this.mainCharaID = characterID1;
      this.allCharacterMap.Add(characterID1, itemData1);
    }
    ItemData itemData2;
    int characterID2;
    if (characterIDs.TryGetValue(2, out itemData2) && Singleton<LevelManager>.instance.AnalysisCharaItemData(itemData2, out characterID2, out bool _))
    {
      this.support1CharaID = characterID2;
      this.allCharacterMap.Add(characterID2, itemData2);
    }
    ItemData itemData3;
    int characterID3;
    if (!characterIDs.TryGetValue(3, out itemData3) || !Singleton<LevelManager>.instance.AnalysisCharaItemData(itemData3, out characterID3, out bool _))
      return;
    this.support2CharaID = characterID3;
    this.allCharacterMap.Add(characterID3, itemData3);
  }

  public void SetSupportWheel(List<ItemData> wheels)
  {
    if (wheels == null || wheels.Count < 4)
      return;
    bool flag = true;
    if (this.levelSupportWheel == null)
    {
      ItemData[] itemDataArray;
      this.levelSupportWheel = itemDataArray = new ItemData[4];
    }
    for (int index = 0; index < this.levelSupportWheel.Length; ++index)
    {
      ItemData wheel = wheels[index];
      this.levelSupportWheel[index] = wheel;
      if (wheel != null)
        flag = false;
    }
    if (!flag)
      return;
    this.levelSupportWheel = (ItemData[]) null;
  }

  public void SetMechaSquad(Dictionary<int, ItemData> characterIDs)
  {
    if (characterIDs == null || characterIDs.Count <= 0 || (characterIDs != null ? new KeyValuePair<int, ItemData>?(characterIDs.FirstOrDefault<KeyValuePair<int, ItemData>>((Func<KeyValuePair<int, ItemData>, bool>) (x => x.Value != null))) : new KeyValuePair<int, ItemData>?()).Value.Value == null)
      return;
    this.levelMechaData?.Dispose();
    this.levelMechaData = new LevelMechaData();
    this.levelMechaData.SetMechaCharacters(characterIDs);
  }

  public void SetServantSquad(Dictionary<int, ItemData> petDatas)
  {
    if (petDatas == null || petDatas.Count <= 0)
      return;
    this.levelServantData?.Dispose();
    this.levelServantData = new LevelServantData(petDatas);
  }

  public void SetLevelPet(PetItemData pet)
  {
    this.ReleaseLevelPet();
    if (pet == null)
      return;
    this.levelPetData = new LevelPetData(pet);
  }

  public void ResetCharaModBuffs()
  {
    this.m_levelModData?.Dispose();
    this.m_levelModData = (LevelModData) null;
  }

  public int GetBattleMainCharacterID()
  {
    return Singleton<LevelManager>.instance.battleModeType != BattleModeType.InTestBattle ? this.mainCharaID : GlobalConfig.instance.characterId;
  }

  public int GetBattleSupport1CharacterID() => this.support1CharaID;

  public int GetBattleSupport2CharacterID() => this.support2CharaID;

  public List<int> GetBattleOtherCharacters()
  {
    List<int> battleOtherCharacters = new List<int>();
    switch (Singleton<LevelManager>.instance.battleModeType)
    {
      case BattleModeType.InTestBattle:
        int assistCharacters2 = GlobalConfig.instance.assistCharacters2;
        if (assistCharacters2 > 0)
          battleOtherCharacters.Add(assistCharacters2);
        int assistCharacters1 = GlobalConfig.instance.assistCharacters1;
        if (assistCharacters1 > 0)
        {
          battleOtherCharacters.Add(assistCharacters1);
          break;
        }
        break;
      case BattleModeType.InSimplerBattle:
        return battleOtherCharacters;
      default:
        if (this.support1CharaID > 0)
          battleOtherCharacters.Add(this.support1CharaID);
        if (this.support2CharaID > 0)
        {
          battleOtherCharacters.Add(this.support2CharaID);
          break;
        }
        break;
    }
    return battleOtherCharacters;
  }

  public List<int> GetAllFightCharacterID()
  {
    List<int> fightCharacterId = new List<int>();
    fightCharacterId.Add(this.GetBattleMainCharacterID());
    List<int> battleOtherCharacters = this.GetBattleOtherCharacters();
    for (int index = 0; index < battleOtherCharacters.Count; ++index)
      fightCharacterId.Add(battleOtherCharacters[index]);
    return fightCharacterId;
  }

  public int GetBattleCharactersAmount()
  {
    int num = 0;
    if (this.GetBattleMainCharacterID() > 0)
      ++num;
    return num + this.GetBattleOtherCharacters().Count;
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
    return this.allCharacterMap.TryGetValue(characterID, out itemData) ? itemData : (ItemData) null;
  }

  public ItemData GetCharaItemDataByCharacter(BeUnit beUnit)
  {
    ItemData itemData;
    this.allCharacterMap.TryGetValue(beUnit, out itemData);
    return itemData;
  }

  public FrameSkillTreeSht GetCharaTreeSkillByCharacter(
    BeUnit beUnit,
    SkillIndex skillIndex,
    out int skillLv)
  {
    skillLv = 1;
    ItemData itemData;
    if (!this.allCharacterMap.TryGetValue(beUnit, out itemData) || itemData == null || itemData.SeqID <= 0)
      return (FrameSkillTreeSht) null;
    if (this.frameSeq2SkillDict == null)
      this.frameSeq2SkillDict = new Dictionary<int, Dictionary<int, (int, int)>>();
    if (!this.frameSeq2SkillDict.ContainsKey(itemData.SeqID))
      this.WrapperFrameSkillInfo(itemData.SeqID);
    Dictionary<int, (int, int)> dictionary;
    (int, int) tuple;
    if (!this.frameSeq2SkillDict.TryGetValue(itemData.SeqID, out dictionary) || dictionary == null || !dictionary.TryGetValue((int) skillIndex, out tuple))
      return (FrameSkillTreeSht) null;
    skillLv = tuple.Item2;
    return Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(tuple.Item1);
  }

  public bool GetCharaAllTreeSkillsByCharacter(
    BeUnit beUnit,
    Dictionary<int, (int, int)> allTreeSkillDict)
  {
    ItemData itemData;
    if (!this.allCharacterMap.TryGetValue(beUnit, out itemData) || itemData == null || itemData.SeqID <= 0)
    {
      if (beUnit is CharacterUnit characterUnit)
      {
        if (allTreeSkillDict == null)
          allTreeSkillDict = new Dictionary<int, (int, int)>();
        FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(characterUnit.frameID);
        if (frameSht != null)
        {
          allTreeSkillDict.TryAdd(16 /*0x10*/, (frameSht.DefSkill_A5, 1));
          allTreeSkillDict.TryAdd(2, (frameSht.DefSkill_R, 1));
          allTreeSkillDict.TryAdd(1, (frameSht.DefSkill_A, 1));
          allTreeSkillDict.TryAdd(25, (frameSht.DefSkill_P, 1));
        }
      }
    }
    else
    {
      if (this.frameSeq2SkillDict == null)
        this.frameSeq2SkillDict = new Dictionary<int, Dictionary<int, (int, int)>>();
      if (!this.frameSeq2SkillDict.ContainsKey(itemData.SeqID))
        this.WrapperFrameSkillInfo(itemData.SeqID);
      Dictionary<int, (int, int)> dictionary;
      if (this.frameSeq2SkillDict.TryGetValue(itemData.SeqID, out dictionary))
      {
        foreach (KeyValuePair<int, (int, int)> keyValuePair in dictionary)
        {
          FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(keyValuePair.Value.Item1);
          if (frameSkillTreeSht != null)
          {
            if (allTreeSkillDict == null)
              allTreeSkillDict = new Dictionary<int, (int, int)>();
            allTreeSkillDict.TryAdd(keyValuePair.Key, (frameSkillTreeSht.ID, keyValuePair.Value.Item2));
          }
        }
      }
    }
    // ISSUE: explicit non-virtual call
    return allTreeSkillDict != null && (allTreeSkillDict.Count) > 0;
  }

  public bool GetCharaAllTreeSkillsByCharacterID(
    int charaExcelID,
    Dictionary<int, (int, int)> allTreeSkillDict)
  {
    ItemData dataByCharacterId = this.GetCharaItemDataByCharacterID(charaExcelID);
    if (dataByCharacterId == null)
      return false;
    if (dataByCharacterId == null || dataByCharacterId.SeqID <= 0)
    {
      FriendCampUnitType characterFriendCampType = dataByCharacterId.ItemDataToCharacterFriendCampType();
      int frameShtID;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(dataByCharacterId, out frameShtID, out int _, out int _, out int _, characterFriendCampType);
      FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameShtID);
      if (frameSht == null)
        return false;
      allTreeSkillDict.TryAdd(16 /*0x10*/, (frameSht.DefSkill_A5, 1));
      allTreeSkillDict.TryAdd(2, (frameSht.DefSkill_R, 1));
      allTreeSkillDict.TryAdd(1, (frameSht.DefSkill_A, 1));
      allTreeSkillDict.TryAdd(25, (frameSht.DefSkill_P, 1));
    }
    else
    {
      if (this.frameSeq2SkillDict == null)
        this.frameSeq2SkillDict = new Dictionary<int, Dictionary<int, (int, int)>>();
      if (!this.frameSeq2SkillDict.ContainsKey(dataByCharacterId.SeqID))
        this.WrapperFrameSkillInfo(dataByCharacterId.SeqID);
      Dictionary<int, (int, int)> dictionary;
      if (this.frameSeq2SkillDict.TryGetValue(dataByCharacterId.SeqID, out dictionary))
      {
        foreach (KeyValuePair<int, (int, int)> keyValuePair in dictionary)
        {
          FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(keyValuePair.Value.Item1);
          if (frameSkillTreeSht != null)
          {
            if (allTreeSkillDict == null)
              allTreeSkillDict = new Dictionary<int, (int, int)>();
            allTreeSkillDict.TryAdd(keyValuePair.Key, (frameSkillTreeSht.ID, keyValuePair.Value.Item2));
          }
        }
      }
    }
    // ISSUE: explicit non-virtual call
    return allTreeSkillDict != null && (allTreeSkillDict.Count) > 0;
  }

  private void WrapperFrameSkillInfo(int seqID)
  {
    List<SkillTreeData> frameSkillInfo = GameEntry.Lua.GetFrameSKillInfo(seqID);
    Dictionary<int, (int, int)> dictionary = new Dictionary<int, (int, int)>();
    this.frameSeq2SkillDict[seqID] = dictionary;
    if (frameSkillInfo == null || frameSkillInfo.Count <= 0)
      return;
    foreach (SkillTreeData skillTreeData in frameSkillInfo)
    {
      if (skillTreeData.skillTreeID > 0)
      {
        FrameSkillTreeSht frameSkillTreeSht = Singleton<ExcelDataLoader>.instance.Get<FrameSkillTreeSht>(skillTreeData.skillTreeID);
        if (frameSkillTreeSht == null)
        {
          LogManager.LogError($"[SetFrameSkillInfo] Dont Find FrameSkillTreeSht ID={skillTreeData.skillTreeID}");
        }
        else
        {
          SkillIndex indexBySkillType = ExcelUtility.GetSkillIndexBySkillType(frameSkillTreeSht.SkillType);
          if (indexBySkillType == SkillIndex.Null)
            LogManager.LogError($"[SetFrameSkillInfo] Dont Find SkillIndex by SkillType={frameSkillTreeSht.SkillType}");
          else
            this.frameSeq2SkillDict[seqID][(int) indexBySkillType] = (skillTreeData.skillTreeID, Math.Max(1, skillTreeData.skillLevel));
        }
      }
    }
  }

  public bool ReplaceCharacterFrame(int charaID, int frameID)
  {
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID);
    if (frameSht == null)
      return false;
    ItemData dataByCharacterId = this.GetCharaItemDataByCharacterID(charaID);
    if (dataByCharacterId == null)
      return false;
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
    {
      dataByCharacterId.PreinstallID = frameSht.LinkItemID;
    }
    else
    {
      dataByCharacterId.ItemID = frameSht.LinkItemID;
      dataByCharacterId.CurrentSkin = frameSht.DefaultSuit;
    }
    return true;
  }

  public bool ReplacePreCharacterFrame(int charaID, int preID)
  {
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(preID);
    if (characterPreinstallSht == null)
      return false;
    ItemData dataByCharacterId = this.GetCharaItemDataByCharacterID(charaID);
    if (dataByCharacterId == null)
      return false;
    if (dataByCharacterId.SeqID > 0)
    {
      LogManager.LogError("非预设角色，不可使用预设人物更换接口");
      return false;
    }
    dataByCharacterId.PreinstallID = preID;
    dataByCharacterId.ItemID = characterPreinstallSht.ItemID;
    dataByCharacterId.Rank = characterPreinstallSht.FrameLevel;
    return true;
  }

  private void SetAlliedTechTreeData()
  {
    if (this.alliedTowerTreeAttrValDic == null)
      this.alliedTowerTreeAttrValDic = new Dictionary<int, float>();
    if (this.alliedTowerTreeBuffs == null)
      this.alliedTowerTreeBuffs = new List<int>();
    if (this.alliedServantTreeAttrValDic == null)
      this.alliedServantTreeAttrValDic = new Dictionary<int, float>();
    if (this.alliedServantTreeBuffs == null)
      this.alliedServantTreeBuffs = new List<int>();
    try
    {
      foreach (KeyValuePair<int, List<TechTreeBuffType>> keyValuePair in AttributeCalculateUtility.AlliedTreeTypeDict)
      {
        Dictionary<int, float> treeNodeValDict = keyValuePair.Key == 10 ? this.alliedTowerTreeAttrValDic : this.alliedServantTreeAttrValDic;
        List<int> buffIDs = keyValuePair.Key == 10 ? this.alliedTowerTreeBuffs : this.alliedServantTreeBuffs;
        foreach (TechTreeBuffType techTreeBuffType in keyValuePair.Value)
          AttributeCalculateUtility.GetTechTreeBuffTypeBuffVal(techTreeBuffType, ref treeNodeValDict);
        AttributeCalculateUtility.GetTechTreeTowerBuffs(keyValuePair.Value.ToArray(), ref buffIDs);
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("[SetTechTreeData] Exception=" + ex.Message);
    }
  }

  private void SetMechaTechTreeData()
  {
    if (this.mechaTreeAttrValDic == null)
      this.mechaTreeAttrValDic = new Dictionary<int, float>();
    if (this.mechaTreeBuffs == null)
      this.mechaTreeBuffs = new List<int>();
    try
    {
      TechTreeBuffType[] techTreeBuffTypes = AttributeCalculateUtility.MechaSupportTechTreeBuffTypes;
      for (int index = 0; index < techTreeBuffTypes.Length; ++index)
      {
        AttributeCalculateUtility.GetTechTreeBuffTypeBuffVal(techTreeBuffTypes[index], ref this.mechaTreeAttrValDic);
        AttributeCalculateUtility.GetTechTreeTowerBuffs(techTreeBuffTypes, ref this.mechaTreeBuffs);
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("[SetMechaTechTreeData] Exception=" + ex.Message);
    }
  }

  public float GetAlliedUnitTechTreeAttribute(CampType alliedType, AttributeType attrType)
  {
    if (this.alliedTowerTreeAttrValDic == null || this.alliedServantTreeAttrValDic == null)
      this.SetAlliedTechTreeData();
    Dictionary<int, float> dictionary = alliedType == CampType.Tower ? this.alliedTowerTreeAttrValDic : this.alliedServantTreeAttrValDic;
    float techTreeAttribute = 0.0f;
    dictionary?.TryGetValue((int) attrType, out techTreeAttribute);
    return techTreeAttribute;
  }

  public float GetMechaUnitTechTreeAttribute(AttributeType attrType)
  {
    if (this.mechaTreeAttrValDic == null)
      this.SetMechaTechTreeData();
    float techTreeAttribute = 0.0f;
    this.mechaTreeAttrValDic?.TryGetValue((int) attrType, out techTreeAttribute);
    return techTreeAttribute;
  }

  public virtual void PreExist()
  {
  }

  public virtual void Clear()
  {
    this.DisposeFrameSkillData();
    this.ReleaseLevelPet();
    this.ReleaseTechTreeData();
    this.levelServantData?.Dispose();
    this.m_levelModData?.Dispose();
    this.m_levelMechaData?.Dispose();
    this.allCharacterMap?.Clear();
    GlobalEvent.RemoveEvent("ChangeTeamMainPosCharacter", new EventHandle(this.OnChangeCharaEvent));
    GlobalEvent.RemoveEvent("ChangeTeamMainPosPet", new EventHandle(this.OnChangePet));
    GlobalEvent.RemoveEvent("UnloadTeamMainPosPet", new EventHandle(this.OnUnloadPet));
  }

  public void DisposeFrameSkillData()
  {
    this.frameSeq2SkillDict?.Clear();
    this.frameSeq2SkillDict = (Dictionary<int, Dictionary<int, (int, int)>>) null;
  }

  public void ReleaseLevelPet()
  {
    this.levelPetData?.Dispose();
    this.levelPetData = (LevelPetData) null;
  }

  public void ReleaseTechTreeData()
  {
    this.alliedTowerTreeAttrValDic?.Clear();
    this.alliedTowerTreeAttrValDic = (Dictionary<int, float>) null;
    this.alliedTowerTreeBuffs?.Clear();
    this.alliedTowerTreeBuffs = (List<int>) null;
    this.alliedServantTreeAttrValDic?.Clear();
    this.alliedServantTreeAttrValDic = (Dictionary<int, float>) null;
  }

  public void DisposeFrameSkillDataBySeqID(int seqID)
  {
    if (this.frameSeq2SkillDict == null || !this.frameSeq2SkillDict.ContainsKey(seqID))
      return;
    this.frameSeq2SkillDict[seqID].Clear();
    this.frameSeq2SkillDict.Remove(seqID);
  }
}
