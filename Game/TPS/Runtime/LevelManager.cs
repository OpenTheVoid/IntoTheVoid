// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LevelManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework.Procedure;
using Google.Protobuf;
using Google.Protobuf.Collections;
using MEC;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime.Attributes;
using TPS.RunTime.Level;
using TPS.Spawner;
using TPSData;
using TPSFramework;

using ProcedureBase = GameFramework.Procedure.ProcedureBase;

#nullable disable
namespace TPS.RunTime;

public class LevelManager : Singleton<LevelManager>, ILevelInterface
{
  private WorldPoolSht dropWorldPoolSht;
  private long refreshTimeStamp;
  public static readonly int MainPosition = 1;
  public static readonly int Support1Position = 2;
  public static readonly int Support2Position = 3;
  public static readonly int MainLevelID = 43400330;
  public float tmpXpBoostVal;
  private List<CharacterPreinstallSht> _transformableCharacterShts;
  private bool isFirstCityRoom;
  private ISubLevel plotEnterLevel;
  private Dictionary<int, int> interactionDropCountDict;
  private Dictionary<LevelNetCtrlType, CallBack<bool>> netCtrlDict;

  public static bool InCity
  {
    get
    {
      LevelManager instance = Singleton<LevelManager>.instance;
      return instance != null && instance.battleModeType == BattleModeType.InSimplerBattle;
    }
  }

  public bool isInMainCity => this.levelID == LevelManager.MainLevelID;

  public int levelDropIndex { get; set; }

  public int nearestCityID { get; set; }

  public bool hasBoostCard { get; set; }

  public LevelBeginResponse levelBeginRes { get; private set; }

  public LevelResourceResponse levelResourceRes { get; private set; }

  public float xPBoostVal { get; private set; }

  public static bool ForceTestBattle { get; set; }

  public BattleModeType battleModeType
  {
    get
    {
      if (LevelManager.ForceTestBattle || (UnityEngine.Object) GameEntry.Procedure == (UnityEngine.Object) null)
        return BattleModeType.InTestBattle;
      ProcedureBase currentProcedure = GameEntry.Procedure.CurrentProcedure;
      if (currentProcedure is ProcedureBattleTest)
        return BattleModeType.InTestBattle;
      ISubLevel levelInterface = this.levelInterface;
      if (levelInterface is LevelCityManager)
        return BattleModeType.InSimplerBattle;
      if (levelInterface is LevelFightBase)
        return BattleModeType.InFullyBattle;
      switch (currentProcedure)
      {
        case ProcedureCityPreLoad _:
        case ProcedureCity _:
          return BattleModeType.InSimplerBattle;
        default:
          return BattleModeType.InFullyBattle;
      }
    }
  }

  public LevelMechaData levelMechaData
  {
    get
    {
      return this.levelInterface is ILevelFight levelInterface ? levelInterface.levelMechaData : (LevelMechaData) null;
    }
  }

  public LevelServantData levelServantData
  {
    get
    {
      return this.levelInterface is ILevelFight levelInterface ? levelInterface.levelServantData : (LevelServantData) null;
    }
  }

  public LevelTowerData levelTowerData
  {
    get
    {
      if (this.levelInterface is INormalFight levelInterface1)
        return levelInterface1.levelTowerData;
      return this.levelInterface is LevelTrainingManager levelInterface2 ? levelInterface2.levelTowerData : (LevelTowerData) null;
    }
  }

  public LevelEntityRelicDecorate levelEntityRelicData
  {
    get
    {
      return this.levelInterface is INormalFight levelInterface ? levelInterface.levelEntityRelicData : (LevelEntityRelicDecorate) null;
    }
  }

  public List<int> wallaceBuffData
  {
    get
    {
      return this.levelInterface is INormalFight levelInterface ? levelInterface.wallaceBuffData : (List<int>) null;
    }
  }

  public LevelPetData levelPetData
  {
    get
    {
      return this.levelInterface is ILevelPetInter levelInterface ? levelInterface.levelPetData : (LevelPetData) null;
    }
  }

  public LevelModData levelModData => this.levelInterface?.levelModData;

  private LevelEmyBuffDecorate levelEmyBuffData
  {
    get
    {
      return this.levelInterface is INormalFight levelInterface ? levelInterface.levelEmyBuffData : (LevelEmyBuffDecorate) null;
    }
  }

  public LevelAlertInfoData levelAlertInfoData
  {
    get
    {
      return this.levelInterface is INormalFight levelInterface ? levelInterface.levelAlertInfoData : (LevelAlertInfoData) null;
    }
  }

  public ItemData[] supportWheel
  {
    get
    {
      if (this.battleModeType == BattleModeType.InTestBattle)
      {
        SupportSht supportSht1 = Singleton<ExcelDataLoader>.instance.Get<SupportSht>(GlobalConfig.instance.SupportID1);
        int itemId1 = supportSht1 != null ? supportSht1.ItemID : 0;
        SupportSht supportSht2 = Singleton<ExcelDataLoader>.instance.Get<SupportSht>(GlobalConfig.instance.SupportID2);
        int itemId2 = supportSht2 != null ? supportSht2.ItemID : 0;
        SupportSht supportSht3 = Singleton<ExcelDataLoader>.instance.Get<SupportSht>(GlobalConfig.instance.SupportID3);
        int itemId3 = supportSht3 != null ? supportSht3.ItemID : 0;
        SupportSht supportSht4 = Singleton<ExcelDataLoader>.instance.Get<SupportSht>(GlobalConfig.instance.SupportID4);
        int itemId4 = supportSht4 != null ? supportSht4.ItemID : 0;
        if (itemId1 == 0 && itemId2 == 0 && itemId3 == 0 && itemId4 == 0)
          return (ItemData[]) null;
        return new ItemData[4]
        {
          this.CreateTestItemData(itemId1),
          this.CreateTestItemData(itemId2),
          this.CreateTestItemData(itemId3),
          this.CreateTestItemData(itemId4)
        };
      }
      return this.levelInterface is LevelFightBase levelInterface ? levelInterface.levelSupportWheel : (ItemData[]) null;
    }
  }

  public LevelChestlingData levelChestlingData { get; private set; }

  public LevelSht levelSht => this.levelInterface?.levelSht;

  public int levelID
  {
    get
    {
      ISubLevel levelInterface = this.levelInterface;
      return levelInterface == null ? 0 : levelInterface.levelID;
    }
  }

  public int chapterID
  {
    get
    {
      ISubLevel levelInterface = this.levelInterface;
      return levelInterface == null ? 0 : levelInterface.chapterID;
    }
  }

  public int mainCharaID
  {
    get
    {
      ISubLevel levelInterface = this.levelInterface;
      return levelInterface == null ? 0 : levelInterface.mainCharaID;
    }
    set => this.levelInterface.mainCharaID = value;
  }

  public int support1CharaID
  {
    get
    {
      ISubLevel levelInterface = this.levelInterface;
      return levelInterface == null ? 0 : levelInterface.support1CharaID;
    }
    set => this.levelInterface.support1CharaID = value;
  }

  public int support2CharaID
  {
    get
    {
      ISubLevel levelInterface = this.levelInterface;
      return levelInterface == null ? 0 : levelInterface.support2CharaID;
    }
    set => this.levelInterface.support2CharaID = value;
  }

  public List<CharacterPreinstallSht> transformableCharacterShts
  {
    get
    {
      if (this._transformableCharacterShts != null)
        return this._transformableCharacterShts;
      if (this.levelSht == null)
        return (List<CharacterPreinstallSht>) null;
      if (this.levelSht.TemporaryTransformation.Length == 0 || this.levelSht.TemporaryTransformation[0] == 0)
        return (List<CharacterPreinstallSht>) null;
      if (this._transformableCharacterShts == null)
        this._transformableCharacterShts = new List<CharacterPreinstallSht>();
      foreach (int key in this.levelSht.TemporaryTransformation)
        this._transformableCharacterShts.Add(Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(key));
      return this._transformableCharacterShts;
    }
  }

  public ISubLevel levelInterface { get; private set; }

  public int lastLevelID { get; private set; }

  public override void Init()
  {
    this.levelChestlingData = new LevelChestlingData();
    GlobalEvent.AddEvent((Enum) NetRspType.ItemDropWorldPoolResponse, new EventHandle(this.ReceiveDropWorldPoolResponse));
    if (this.dropWorldPoolSht != null || this.battleModeType == BattleModeType.InTestBattle)
      return;
    this.SendDropWorldProtoMessage();
  }

  public bool IsMemoryEnter() => LuaCSharpBridgeUtil.GetEnterFightPort() == "MemoryEnter";

  public override void UnInit()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.ItemDropWorldPoolResponse, new EventHandle(this.ReceiveDropWorldPoolResponse));
  }

  public ItemPoolSht GetInteractionWorldDropPoolSht()
  {
    WorldPoolSht dropWorldPoolSht = this.dropWorldPoolSht;
    int itemPoolChest = dropWorldPoolSht != null ? dropWorldPoolSht.ItemPoolChest : 0;
    return itemPoolChest > 0 ? Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(itemPoolChest) : (ItemPoolSht) null;
  }

  public ItemPoolSht GetEmyWorldDropPoolSht(EnmType enmType)
  {
    if (this.dropWorldPoolSht == null)
      return (ItemPoolSht) null;
    int key = 0;
    switch (enmType)
    {
      case EnmType.Ordinary:
        key = this.dropWorldPoolSht.ItemPoolOrdinary;
        break;
      case EnmType.Elite:
        key = this.dropWorldPoolSht.ItemPoolElite;
        break;
      case EnmType.Epic:
        key = this.dropWorldPoolSht.ItemPoolEpic;
        break;
      case EnmType.Puny:
        key = this.dropWorldPoolSht.ItemPoolPuny;
        break;
    }
    return key <= 0 ? (ItemPoolSht) null : Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(key);
  }

  private void SendDropWorldProtoMessage()
  {
    NetworkManager.SendProtoMessage((IMessage) new ItemDropWorldPoolRequest());
  }

  public ItemPoolSht GetShowDropWorldPoolSht(out long refreshTime)
  {
    refreshTime = this.refreshTimeStamp;
    WorldPoolSht dropWorldPoolSht = this.dropWorldPoolSht;
    int itemPoolEpic = dropWorldPoolSht != null ? dropWorldPoolSht.ItemPoolEpic : 0;
    return itemPoolEpic <= 0 ? (ItemPoolSht) null : Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(itemPoolEpic);
  }

  public void Clear()
  {
    this.levelInterface?.Clear();
    this.netCtrlDict?.Clear();
    this.levelInterface = (ISubLevel) null;
    this.levelDropIndex = 0;
    this.tmpXpBoostVal = 0.0f;
  }

  public void PreExist() => this.levelInterface.PreExist();

  public void SetFightLevelType(int newLevelID)
  {
    this.levelInterface?.Clear();
    this.levelInterface = (ISubLevel) new LevelFightManager();
    this.levelInterface.SetNextLevelData(newLevelID);
  }

  public void SetTrainingLevelType(int newLevelID)
  {
    this.levelInterface?.Clear();
    this.levelInterface = (ISubLevel) new LevelTrainingManager();
    this.levelInterface.SetNextLevelData(newLevelID);
  }

  public void SetCityLevelType(int newLevelID)
  {
    this.levelInterface?.Clear();
    this.levelInterface = (ISubLevel) new LevelCityManager();
    this.levelInterface.SetNextLevelData(newLevelID);
    this.nearestCityID = newLevelID;
  }

  public void SetOnlyFunLevelType(int newLevelID)
  {
    this.plotEnterLevel = this.levelInterface;
    this.levelInterface = (ISubLevel) new LevelOnlyFunManager();
    this.levelInterface.SetNextLevelData(newLevelID);
  }

  public void AddOtherPlayerData(BeUnit beUnit, ItemData itemData)
  {
    this.levelInterface?.AddOtherPlayerData(beUnit, itemData);
  }

  public void AddOtherPlayerData(int beUnitID, ItemData itemData)
  {
    this.levelInterface?.AddOtherPlayerData(beUnitID, itemData);
  }

  public void SetCharacterSquad(Dictionary<int, ItemData> characterIDs)
  {
    this.levelInterface?.SetCharacterSquad(characterIDs);
  }

  public void SetMechaSquad(Dictionary<int, ItemData> characterIDs)
  {
    if (!(this.levelInterface is ILevelFight levelInterface))
      return;
    levelInterface.SetMechaSquad(characterIDs);
  }

  public void ResetMechaData2Preinstall(int itemID)
  {
    if (!(this.levelInterface is ILevelFight levelInterface))
      return;
    CharacterPreinstallSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<CharacterPreinstallSht>(itemID);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"cant find CharacterPreinstallSht by itemID={itemID}");
    }
    else
    {
      CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(ExcelUtility.GetShtByItemLinkID<FrameSht>(shtByItemLinkId.ItemID).Character);
      ItemData itemData1 = new ItemData();
      if (this.battleModeType == BattleModeType.InTestBattle)
      {
        GlobalConfig.instance.MechaID = characterSht.ID;
        itemData1.ItemID = characterSht.ID;
      }
      else
      {
        ItemData itemData2 = new ItemData()
        {
          PreinstallID = shtByItemLinkId.ID,
          ItemID = shtByItemLinkId.ID,
          Rank = shtByItemLinkId.FrameLevel
        };
        levelInterface.SetMechaSquad(new Dictionary<int, ItemData>()
        {
          {
            1,
            itemData2
          }
        });
      }
      Singleton<TeamManager>.instance.ResetMechaData(characterSht.ID);
    }
  }

  public void SetServantSquad(Dictionary<int, ItemData> characterIDs)
  {
    if (!(this.levelInterface is ILevelFight levelInterface))
      return;
    levelInterface.SetServantSquad(characterIDs);
  }

  public void SetLevelTower(Dictionary<int, ItemData> towerDataList)
  {
    if (this.levelInterface is INormalFight levelInterface1)
    {
      levelInterface1.SetLevelTower(towerDataList);
    }
    else
    {
      if (!(this.levelInterface is LevelTrainingManager levelInterface))
        return;
      levelInterface.SetLevelTower(towerDataList);
    }
  }

  public void SetLevelPet(PetItemData petItemData)
  {
    if (!(this.levelInterface is ILevelPetInter levelInterface))
      return;
    levelInterface.SetLevelPet(petItemData);
  }

  public void ReleaseLevelPet()
  {
    if (!(this.levelInterface is ILevelFight levelInterface))
      return;
    levelInterface.ReleaseLevelPet();
  }

  public void SetLevelAlertInfo()
  {
    if (!(this.levelInterface is INormalFight levelInterface))
      return;
    levelInterface.SetAlertInfo();
  }

  public void SetSupportWheel(List<ItemData> wheels)
  {
    if (!(this.levelInterface is ILevelFight levelInterface))
      return;
    levelInterface.SetSupportWheel(wheels);
  }

  public float GetCurrentStalkerWeight()
  {
    return !(this.levelInterface is INormalFight levelInterface) ? 0.0f : levelInterface.GetCurrentStalkerWeight();
  }

  public void SetCurrentStalkerWeight(float weight)
  {
    if (!(this.levelInterface is INormalFight levelInterface))
      return;
    levelInterface.SetStalkerWeight(weight);
  }

  public bool IsExistStalkerData()
  {
    return this.levelInterface is INormalFight levelInterface && levelInterface.ExistStalkerData();
  }

  public ItemData GetTowerItemData(int alliedLevelShtID)
  {
    return this.levelTowerData?.GetTowerItemData(alliedLevelShtID);
  }

  public bool GetTowerModBuff(int alliedLevelID, out Dictionary<int, int> modData)
  {
    return this.levelTowerData.GetTowerModBuff(alliedLevelID, out modData);
  }

  public void SetTowerLevelData(int alliedLevelShtID, ItemData itemData)
  {
    this.levelTowerData.SetTowerLevelData(alliedLevelShtID, itemData);
  }

  public ItemData GetTowerUnitItemData(AlliedUnit alliedUnit)
  {
    if (alliedUnit == null)
      return (ItemData) null;
    if (alliedUnit.AlliedType != CampType.Tower)
    {
      LogManager.LogError($"该类型非Tower,不能获取towerItemData alliedType={alliedUnit.AlliedType}");
      return (ItemData) null;
    }
    ItemData itemData;
    return Singleton<AlliedManager>.instance.GetTowerSeqID(alliedUnit.UID, out itemData) ? itemData : (ItemData) null;
  }

  public void AddEntityRelic(int entityID, int itemID)
  {
    this.levelEntityRelicData?.AddEntityRelicItem(entityID, itemID);
  }

  public bool SelectEntityRelicItem(
    int entityID,
    int level,
    out int itemID,
    int[] validCharacters = null)
  {
    itemID = 0;
    LevelEntityRelicDecorate levelEntityRelicData = this.levelEntityRelicData;
    return levelEntityRelicData != null && levelEntityRelicData.SelectEntityRelicItem(entityID, level, out itemID, validCharacters);
  }

  public bool GetEntityRelicItem(int entityID, out int itemID)
  {
    itemID = 0;
    LevelEntityRelicDecorate levelEntityRelicData = this.levelEntityRelicData;
    return levelEntityRelicData != null && levelEntityRelicData.GetEntityRelicItem(entityID, out itemID);
  }

  public void AddModItemToCharacter(int modItemID, out bool isRGSet, int lv = 1)
  {
    isRGSet = false;
    this.levelEntityRelicData?.AddModItemToCharacter(modItemID, out isRGSet, (int[]) null, lv);
  }

  public void ResetCharaModBuffs() => this.levelInterface?.ResetCharaModBuffs();

  public int GetBattleMainCharacterID()
  {
    ISubLevel levelInterface = this.levelInterface;
    return levelInterface == null ? 0 : levelInterface.GetBattleMainCharacterID();
  }

  public int GetBattleSupport1CharacterID()
  {
    return !(this.levelInterface is ILevelFight levelInterface) ? 0 : levelInterface.GetBattleSupport1CharacterID();
  }

  public int GetBattleSupport2CharacterID()
  {
    return !(this.levelInterface is ILevelFight levelInterface) ? 0 : levelInterface.GetBattleSupport2CharacterID();
  }

  public ItemData GetCharaItemDataByCharacter(BeUnit unit)
  {
    ItemData itemData = (ItemData) null;
    if (unit is PetUnit key)
    {
      if (RoomManagerDemo.IsInRoom)
      {
        BeUnit originalCreator = key.OriginalCreator;
        if ((originalCreator != null ? (originalCreator.IsNetworkedPlayer() ? 1 : 0) : 0) != 0)
        {
          PetItemData itemDataByCharacter;
          if (Singleton<RoomManagerDemo>.instance.petUnitToPetItemData.TryGetValue(key, out itemDataByCharacter))
            return (ItemData) itemDataByCharacter;
          LogManager.LogError($"Dont Find PetItemData By pet.OriginalCreator.UID:={key.OriginalCreator.UID}");
          return (ItemData) null;
        }
      }
      else
      {
        LevelPetData levelPetData = this.levelPetData;
        return levelPetData == null ? (ItemData) null : (ItemData) levelPetData.petItemData;
      }
    }
    if (!RoomManagerDemo.IsInMultiplayerGameOrWaiting() && this.UnitIsMecha(unit))
    {
      if ((unit is TempMechaUnit ? 1 : (this.battleModeType == BattleModeType.InTestBattle ? 1 : 0)) != 0 && this.levelMechaData == null)
      {
        LogManager.LogError("levelMechaData==null");
        return (ItemData) null;
      }
      this.levelMechaData?.GetMechaData(out itemData);
      if (itemData != null)
        return itemData;
    }
    return this.levelInterface?.GetCharaItemDataByCharacter(unit);
  }

  private bool UnitIsMecha(BeUnit unit)
  {
    return unit.ExcelID == Singleton<TeamManager>.instance.MechaID && !(unit is TempCharacterUnit);
  }

  public ItemData GetCharaItemDataByCharacterID(int characterID)
  {
    if (characterID == Singleton<TeamManager>.instance.MechaID && characterID > 0)
    {
      if (this.levelMechaData == null)
      {
        LogManager.LogError("levelMechaData==null");
        return (ItemData) null;
      }
      ItemData itemData;
      this.levelMechaData.GetMechaData(out itemData);
      return itemData;
    }
    return this.levelInterface?.GetCharaItemDataByCharacterID(characterID);
  }

  public bool ReplaceCharacterFrame(int charaID, int frameID)
  {
    return this.levelInterface is ILevelFight levelInterface && levelInterface.ReplaceCharacterFrame(charaID, frameID);
  }

  public bool ReplacePreCharacterFrame(int charaID, int preID)
  {
    return this.levelInterface is ILevelFight levelInterface && levelInterface.ReplacePreCharacterFrame(charaID, preID);
  }

  public List<int> GetBattleOtherCharacters()
  {
    return !(this.levelInterface is ILevelFight levelInterface) ? (List<int>) null : levelInterface.GetBattleOtherCharacters();
  }

  public bool ReplaceCharacterSkin(int charaID, int skinID)
  {
    return this.levelInterface is ICityUnique levelInterface && levelInterface.ReplaceCharacterSkin(charaID, skinID);
  }

  public List<int> GetAllFightCharacterID() => this.levelInterface?.GetAllFightCharacterID();

  public int GetBattleCharactersAmount()
  {
    ISubLevel levelInterface = this.levelInterface;
    return levelInterface == null ? 0 : levelInterface.GetBattleCharactersAmount();
  }

  private void SetNewLevelData(
    Dictionary<int, ItemData> characterIDs,
    Dictionary<int, ItemData> mechaDataList,
    Dictionary<int, ItemData> servantDataList,
    Dictionary<int, ItemData> towerDataList,
    PetItemData petItemData,
    List<ItemData> wheels)
  {
    this.SetCharacterSquad(characterIDs);
    Singleton<LevelManager>.instance.SetMechaSquad(mechaDataList);
    Singleton<LevelManager>.instance.SetServantSquad(servantDataList);
    Singleton<LevelManager>.instance.SetLevelTower(towerDataList);
    Singleton<LevelManager>.instance.SetLevelPet(petItemData);
    Singleton<LevelManager>.instance.SetLevelAlertInfo();
    Singleton<LevelManager>.instance.SetSupportWheel(wheels);
  }

  private void ClearCacheLevelData()
  {
    Singleton<LevelManager>.instance.ResetCharaModBuffs();
    this._transformableCharacterShts = (List<CharacterPreinstallSht>) null;
  }

  public void EnterFirstCityLevel()
  {
    this.SetCityLevelType(LevelManager.MainLevelID);
    this.SendLevelBeginEvent(true);
  }

  public void EnterNewLevel(
    int newLevelID,
    Dictionary<int, ItemData> characterIDs,
    Dictionary<int, ItemData> mechaDataList,
    Dictionary<int, ItemData> servantDataList,
    Dictionary<int, ItemData> towerDataList,
    PetItemData petItemData,
    List<ItemData> wheels = null)
  {
    this.levelDropIndex = 0;
    this.tmpXpBoostVal = 0.0f;
    this.interactionDropCountDict?.Clear();
    ISubLevel levelInterface = this.levelInterface;
    this.lastLevelID = levelInterface != null ? levelInterface.levelID : 0;
    this.hasBoostCard = GameEntry.Lua.GetActiveBoostValue(79) > 0;
    this.ClearCacheLevelData();
    this.SetLevelInter(newLevelID);
    this.SetNewLevelData(characterIDs, mechaDataList, servantDataList, towerDataList, petItemData, wheels);
    this.SendLevelBeginEvent(false);
    GlobalEvent.DispatchEvent(nameof (EnterNewLevel), (object) newLevelID);
  }

  private void SendLevelBeginEvent(bool isEnterFirstCity)
  {
    this.levelBeginRes = (LevelBeginResponse) null;
    this.levelResourceRes = (LevelResourceResponse) null;
    this.netCtrlDict?.Clear();
    this.netCtrlDict = new Dictionary<LevelNetCtrlType, CallBack<bool>>();
    this.isFirstCityRoom = isEnterFirstCity;
    InputUIEventProxy.IsUIActive = false;
    this.OpenNetReconnect(LevelNetCtrlType.BeginNewLevel, new CallBack<bool>(this.StartSendLevelBeginEvent));
  }

  private void SendLevelRoomResource()
  {
    NetworkManager.SendProtoMessage((IMessage) new LevelResourceRequest()
    {
      LevelID = this.levelID
    });
  }

  private void StartSendLevelBeginEvent(bool isConnected)
  {
    if (isConnected)
    {
      this.SendLevelRoomResource();
      NetworkManager.SendProtoMessage((IMessage) new LevelBeginRequest()
      {
        LevelID = this.levelID
      });
      Timing.CallDelayed(2f, (Action) (() => InputUIEventProxy.IsUIActive = true));
    }
    else
      InputUIEventProxy.IsUIActive = true;
  }

  public void RecLevelBeginRes(LevelBeginResponse levelBeginResponse)
  {
    if (levelBeginResponse.LevelID != this.levelID)
    {
      LogManager.LogError($"LevelBeginResponse.LevelID={levelBeginResponse.LevelID}和当前的关卡ID={this.levelID}不同！！");
    }
    else
    {
      if (this.levelBeginRes != null && this.levelBeginRes.LevelID == this.levelID)
        return;
      InputUIEventProxy.IsUIActive = true;
      this.levelBeginRes = levelBeginResponse;
      this.CloseNetReconnect(LevelNetCtrlType.BeginNewLevel, new CallBack<bool>(this.StartSendLevelBeginEvent));
      if (this.isFirstCityRoom)
        return;
      this.CalculateXpBoostValue(levelBeginResponse.BoostData);
      this.levelInterface.EnterNewLevel();
    }
  }

  public void RecLevelResourceRes(LevelResourceResponse levelResourceResponse)
  {
    if (levelResourceResponse.LevelID != this.levelID)
    {
      LogManager.LogError($"levelResourceResponse.LevelID={levelResourceResponse.LevelID}和当前的关卡ID={this.levelID}不同！！");
    }
    else
    {
      if (this.levelResourceRes != null && levelResourceResponse.LevelID == this.levelID)
        return;
      this.levelResourceRes = levelResourceResponse;
    }
  }

  public void CalculateXpBoostValue(RepeatedField<BoostType> boostType)
  {
    this.xPBoostVal = 0.0f;
    if (LinqExtensions.IsNullOrEmpty<BoostType>((IList<BoostType>) boostType))
      return;
    foreach (BoostType boostType1 in boostType)
    {
      if (boostType1.Type == 34)
        this.xPBoostVal += (float) boostType1.BoostVal;
    }
    this.xPBoostVal /= 100f;
  }

  public void SetTmpXpBoostValue(float number) => this.tmpXpBoostVal = number;

  public void AddBossDropData(EnemyDropInfo drop)
  {
    if (!(this.levelInterface is LevelFightManager levelInterface))
      return;
    levelInterface.levelNetDropData?.AddBossDropData(drop);
  }

  public void AddEnemySpawnerDrop(SpawnerBase spawner, LevelEnemyDropResponse dropRes)
  {
    if (!(this.levelInterface is LevelFightManager levelInterface))
      return;
    levelInterface.levelNetDropData?.AddEnemySpawnerDrop(spawner, dropRes);
  }

  public SingleEnemyDrop GetInteractionDropItem(int interLevelShtID)
  {
    if (!(this.levelInterface is LevelFightManager levelInterface))
      return (SingleEnemyDrop) null;
    return levelInterface.levelNetDropData?.GetInteractionDropItem(interLevelShtID);
  }

  public SingleEnemyDrop GetBossDropItem()
  {
    if (!(this.levelInterface is LevelFightManager levelInterface))
      return (SingleEnemyDrop) null;
    return levelInterface.levelNetDropData?.GetBossDropItem();
  }

  public SingleEnemyDrop GetEmyDropItem(SpawnerBase spawner, int emyType)
  {
    if (!(this.levelInterface is LevelFightManager levelInterface))
      return (SingleEnemyDrop) null;
    return levelInterface.levelNetDropData?.GetEmyDropItem(spawner, emyType);
  }

  public void EnterBattleTest()
  {
    this.SetLevelInter(43400001);
    Dictionary<int, ItemData> characterIDs = new Dictionary<int, ItemData>()
    {
      {
        LevelManager.MainPosition,
        new ItemData()
        {
          SeqID = 0,
          ItemID = GlobalConfig.instance.characterId,
          Rank = 1
        }
      }
    };
    if (GlobalConfig.instance.assistCharacters1 > 0)
      characterIDs[LevelManager.Support1Position] = new ItemData()
      {
        SeqID = 0,
        ItemID = GlobalConfig.instance.assistCharacters1,
        Rank = 1
      };
    if (GlobalConfig.instance.assistCharacters2 > 0)
      characterIDs[LevelManager.Support2Position] = new ItemData()
      {
        SeqID = 0,
        ItemID = GlobalConfig.instance.assistCharacters2,
        Rank = 1
      };
    this.SetNewLevelData(characterIDs, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (PetItemData) null, (List<ItemData>) null);
  }

  public void EnterMainScene() => this.ResetCharaModBuffs();

  public void EnterNextLevelWithKeepLevelData(int newLevelID, bool clearCacheData, bool repeat = false)
  {
    this.RefreshItemData();
    if (clearCacheData)
      this.ClearCacheLevelData();
    this.levelDropIndex = 0;
    this.tmpXpBoostVal = 0.0f;
    ISubLevel levelInterface = this.levelInterface;
    this.lastLevelID = levelInterface != null ? levelInterface.levelID : 0;
    if (!this.LevelIsSameWithCurrent(newLevelID))
      this.SetLevelInter(newLevelID);
    else
      this.levelInterface?.SetNextLevelData(newLevelID);
    this.SendLevelBeginEvent(false);
  }

  public void PlotLevelEnd()
  {
    if (this.plotEnterLevel is LevelCityManager)
      this.levelInterface = this.plotEnterLevel;
    else
      this.plotEnterLevel = (ISubLevel) null;
  }

  private void SetLevelInter(int newLevelID)
  {
    LevelSht levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(newLevelID);
    if (levelSht == null)
      LogManager.LogError($"LevelSht Dont Find id={newLevelID}");
    else if (levelSht.NodeType == TPSData.NodeType.OnlyFunGus)
      this.SetOnlyFunLevelType(newLevelID);
    else if (levelSht.LevelType == LevelType.City)
      this.SetCityLevelType(newLevelID);
    else if (newLevelID == GameConfigUtilities.TrainngGroundLevel[0])
      this.SetTrainingLevelType(newLevelID);
    else
      this.SetFightLevelType(newLevelID);
  }

  private bool LevelIsSameWithCurrent(int levelID)
  {
    return Singleton<ExcelDataLoader>.instance.Get<LevelSht>(levelID) != null && this.levelInterface != null && this.levelSht != null && this.GetLevelType(levelID) == this.levelInterface.GetType();
  }

  private System.Type GetLevelType(int newLevelID)
  {
    LevelSht levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(newLevelID);
    if (levelSht == null)
    {
      LogManager.LogError($"LevelSht Dont Find id={newLevelID}");
      return (System.Type) null;
    }
    if (levelSht.NodeType == TPSData.NodeType.OnlyFunGus)
      return typeof (LevelOnlyFunManager);
    if (levelSht.LevelType == LevelType.City)
      return typeof (LevelCityManager);
    return levelSht.ID == GameConfigUtilities.TrainngGroundLevel[0] ? typeof (LevelTrainingManager) : typeof (LevelFightManager);
  }

  public void SetChapterData(int cityID) => this.levelInterface?.SetChapterData(cityID);

  public void AddLevelEmyBuff(EnemyUnit emy) => this.levelEmyBuffData?.AddLevelBuffToEmy(emy);

  public ItemData GetPreCharacter(int characterID)
  {
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      return (ItemData) null;
    return this.levelInterface?.GetPreCharacter(characterID);
  }

  public void ReceiveDropWorldPoolResponse(params object[] objs)
  {
    if (!(objs[0] is ItemDropWorldPoolResponse worldPoolResponse))
      return;
    int itemDropWorldPoolId = worldPoolResponse.ItemDropWorldPoolID;
    this.refreshTimeStamp = worldPoolResponse.RefreshTimestamp;
    if (itemDropWorldPoolId <= 0)
      return;
    WorldPoolSht worldPoolSht = Singleton<ExcelDataLoader>.instance.Get<WorldPoolSht>(itemDropWorldPoolId);
    if (worldPoolSht == null)
      LogManager.LogError("Dont Find WorldPoolSht ID={itemPoolID}");
    else
      this.dropWorldPoolSht = worldPoolSht;
  }

  public bool AnalysisCharaItemDataTestMode(
    ItemData itemData,
    out int characterID,
    out bool isPreinstall)
  {
    characterID = 0;
    isPreinstall = false;
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
    {
      ref int local = ref characterID;
      CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(itemData.ItemID);
      int id = characterSht != null ? characterSht.ID : 0;
      local = id;
      return characterID > 0;
    }
    isPreinstall = true;
    FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.ItemID);
    ref int local1 = ref characterID;
    CharacterSht characterSht1 = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(shtByItemLinkId.Character);
    int id1 = characterSht1 != null ? characterSht1.ID : 0;
    local1 = id1;
    return characterID > 0;
  }

  public bool AnalysisCharaItemData(ItemData itemData, out int characterID, out bool isPreinstall)
  {
    characterID = 0;
    isPreinstall = false;
    if (itemData == null)
      return false;
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
    {
      ref int local = ref characterID;
      CharacterSht characterSht = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(itemData.ItemID);
      int id = characterSht != null ? characterSht.ID : 0;
      local = id;
      return characterID > 0;
    }
    if (itemData.SeqID > 0)
    {
      isPreinstall = false;
      FrameSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSht>(itemData.ItemID);
      characterID = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(shtByItemLinkId.Character).ID;
      return characterID > 0;
    }
    isPreinstall = true;
    CharacterPreinstallSht characterPreinstallSht = Singleton<ExcelDataLoader>.instance.Get<CharacterPreinstallSht>(itemData.PreinstallID);
    if (characterPreinstallSht == null)
    {
      LogManager.LogError($"Dont Find CharacterPreinstallSht PreinstallID ={itemData.PreinstallID}");
      return false;
    }
    itemData.Rank = characterPreinstallSht.FrameLevel;
    FrameSht shtByItemLinkId1 = ExcelUtility.GetShtByItemLinkID<FrameSht>(characterPreinstallSht.ItemID);
    if (shtByItemLinkId1 == null)
    {
      LogManager.LogError($"Dont Find frameSht CharacterPreinstallSht.ItemID ={characterPreinstallSht.ItemID}");
      return false;
    }
    ref int local1 = ref characterID;
    CharacterSht characterSht1 = Singleton<ExcelDataLoader>.instance.Get<CharacterSht>(shtByItemLinkId1.Character);
    int id1 = characterSht1 != null ? characterSht1.ID : 0;
    local1 = id1;
    return characterID > 0;
  }

  public bool GetModByBuff(int buffID, out int modID, FriendCampUnitType unitType)
  {
    modID = 0;
    switch (unitType)
    {
      case FriendCampUnitType.NormalCharacter:
      case FriendCampUnitType.TempCharacter:
      case FriendCampUnitType.TestCharacter:
        LevelModData levelModData = this.levelModData;
        // ISSUE: explicit non-virtual call
        return levelModData != null && (levelModData.GetModByBuff(buffID, out modID));
      case FriendCampUnitType.MechaCharacter:
      case FriendCampUnitType.TempMechaCharacter:
      case FriendCampUnitType.TestMechaCharacter:
        LevelMechaData levelMechaData = this.levelMechaData;
        // ISSUE: explicit non-virtual call
        return levelMechaData != null && (levelMechaData.GetModByBuff(buffID, out modID));
      case FriendCampUnitType.Allied:
      case FriendCampUnitType.TestAllied:
        LevelServantData levelServantData = this.levelServantData;
        // ISSUE: explicit non-virtual call
        return levelServantData != null && (levelServantData.GetModByBuff(buffID, out modID));
      case FriendCampUnitType.Tower:
        LevelTowerData levelTowerData = this.levelTowerData;
        // ISSUE: explicit non-virtual call
        return levelTowerData != null && (levelTowerData.GetModByBuff(buffID, out modID));
      case FriendCampUnitType.NetworkedPlayer:
        LogManager.LogError("不要对联机角色调用这个接口");
        return false;
      case FriendCampUnitType.Pet:
        LevelPetData levelPetData = this.levelPetData;
        return levelPetData != null && levelPetData.GetModByBuff(buffID, out modID);
      default:
        return false;
    }
  }

  public (bool, int) GetCacheModLv(int modID, int unitID, FriendCampUnitType unitType)
  {
    switch (unitType)
    {
      case FriendCampUnitType.NormalCharacter:
      case FriendCampUnitType.TempCharacter:
      case FriendCampUnitType.TestCharacter:
        LevelModData levelModData = this.levelModData;
        // ISSUE: explicit non-virtual call
        return levelModData == null ? default : (levelModData.GetCacheModLv(unitID, modID));
      case FriendCampUnitType.MechaCharacter:
      case FriendCampUnitType.TempMechaCharacter:
      case FriendCampUnitType.TestMechaCharacter:
        LevelMechaData levelMechaData = this.levelMechaData;
        // ISSUE: explicit non-virtual call
        return levelMechaData == null ? default : (levelMechaData.GetCacheModLv(modID, unitID));
      case FriendCampUnitType.Allied:
      case FriendCampUnitType.TestAllied:
        LevelServantData levelServantData1 = this.levelServantData;
        // ISSUE: explicit non-virtual call
        return levelServantData1 == null ? default : (levelServantData1.GetCacheModLv(modID, unitID));
      case FriendCampUnitType.Tower:
        LevelServantData levelServantData2 = this.levelServantData;
        // ISSUE: explicit non-virtual call
        return levelServantData2 == null ? default : (levelServantData2.GetCacheModLv(unitID, modID));
      case FriendCampUnitType.Pet:
        LevelPetData levelPetData = this.levelPetData;
        return levelPetData == null ? default : levelPetData.GetCacheModLv(modID, unitID);
      default:
        return default;
    }
  }

  public (bool, int) GetNetworkedCacheModLv(int networkedId, int modID)
  {
    NetworkedEntity networkedEntity = Singleton<RoomManagerDemo>.instance._networkedUnitManager.GetNetworkedEntity(networkedId);
    if (networkedEntity == null)
      return default;
    if (!(networkedEntity.unit is PlayerUnit unit))
      return default;
    int num;
    return unit.modLvDic.TryGetValue(modID, out num) ? (true, num) : default;
  }

  public RepeatedField<int> GetNodeInteractionIDs()
  {
    return this.levelSht == null ? (RepeatedField<int>) null : GameEntry.Lua.GetNodeInteractionIDs(this.levelSht.LinkNode);
  }

  public void RefreshItemData()
  {
    if (!(this.levelInterface is LevelFightManager levelInterface))
      return;
    levelInterface.RefreshItemData();
  }

  public void OpenNetReconnect(LevelNetCtrlType ctrlType, CallBack<bool> callBack)
  {
    if (this.netCtrlDict == null)
      return;
    CallBack<bool> callBack1;
    if (this.netCtrlDict.TryGetValue(ctrlType, out callBack1) && callBack1 != null)
      AutoReconnectController.OnEndReconnect -= callBack1;
    this.netCtrlDict[ctrlType] = callBack;
    AutoReconnectController.OnEndReconnect += callBack;
    AutoReconnectController.IsOpen = true;
    if (!NetworkManager.NetIsBreak)
    {
      if (callBack == null)
        return;
      callBack(true);
    }
    else
      AutoReconnectController.StartReconnect();
  }

  public void CloseNetReconnect(LevelNetCtrlType ctrlType, CallBack<bool> callBack)
  {
    CallBack<bool> callBack1;
    if (!this.netCtrlDict.TryGetValue(ctrlType, out callBack1))
      return;
    if (callBack1 != null)
      AutoReconnectController.OnEndReconnect -= callBack;
    this.netCtrlDict.Remove(ctrlType);
    if (this.netCtrlDict.Count > 0)
      return;
    AutoReconnectController.IsOpen = false;
  }

  public int GetRoomRes(RoomSht roomSht)
  {
    if (this.levelResourceRes != null && !LinqExtensions.IsNullOrEmpty<SingleRoomResource>((IList<SingleRoomResource>) this.levelResourceRes.LevelResInfos))
    {
      for (int index = 0; index < this.levelResourceRes.LevelResInfos.Count; ++index)
      {
        SingleRoomResource levelResInfo = this.levelResourceRes.LevelResInfos[index];
        if (levelResInfo.RoomID == roomSht.ID && levelResInfo.ResID > 0)
          return levelResInfo.ResID;
      }
    }
    return roomSht.RoomRes;
  }

  public bool GetCharaTreeSkillByCharacter(
    BeUnit beUnit,
    SkillIndex skillIndex,
    out FrameSkillTreeSht skillTreeSht,
    out int skillLv)
  {
    skillLv = 1;
    skillTreeSht = (FrameSkillTreeSht) null;
    if (this.levelInterface is ILevelFight levelInterface)
      skillTreeSht = levelInterface.GetCharaTreeSkillByCharacter(beUnit, skillIndex, out skillLv);
    return skillTreeSht != null;
  }

  public bool GetCharaTreeSkillsByCharacter(
    BeUnit beUnit,
    SkillIndex skillIndex,
    out FrameSkillTreeSht skillTreeSht,
    out int skillLv)
  {
    skillLv = 1;
    skillTreeSht = (FrameSkillTreeSht) null;
    if (this.levelInterface is ILevelFight levelInterface)
      skillTreeSht = levelInterface.GetCharaTreeSkillByCharacter(beUnit, skillIndex, out skillLv);
    return skillTreeSht != null;
  }

  public bool GetCharaAllTreeSkillsByCharacter(
    BeUnit beUnit,
    Dictionary<int, (int, int)> allTreeSkillDict)
  {
    return this.levelInterface is ILevelFight levelInterface && levelInterface.GetCharaAllTreeSkillsByCharacter(beUnit, allTreeSkillDict);
  }

  public bool GetCharaAllTreeSkillsByCharacterID(
    int charaExcelID,
    Dictionary<int, (int, int)> allTreeSkillDict)
  {
    return this.levelInterface is ILevelFight levelInterface && levelInterface.GetCharaAllTreeSkillsByCharacterID(charaExcelID, allTreeSkillDict);
  }

  public float GetAlliedUnitTechTreeAttribute(CampType alliedType, AttributeType attrType)
  {
    return this.levelInterface is ILevelFight levelInterface ? levelInterface.GetAlliedUnitTechTreeAttribute(alliedType, attrType) : this.GetAlliedTechTreeData(alliedType, attrType);
  }

  private float GetAlliedTechTreeData(CampType alliedType, AttributeType attrType)
  {
    Dictionary<int, float> treeNodeValDict = IDictionaryPool<int, float>.Get();
    float alliedTechTreeData = 0.0f;
    try
    {
      foreach (TechTreeBuffType techTreeBuffType in alliedType == CampType.Tower ? AttributeCalculateUtility.AlliedTreeTypeDict[10] : AttributeCalculateUtility.AlliedTreeTypeDict[9])
        AttributeCalculateUtility.GetTechTreeBuffTypeBuffVal(techTreeBuffType, ref treeNodeValDict);
      treeNodeValDict?.TryGetValue((int) attrType, out alliedTechTreeData);
      return alliedTechTreeData;
    }
    catch (Exception ex)
    {
      LogManager.LogError("[SetTechTreeData] Exception=" + ex.Message);
    }
    finally
    {
      IDictionaryPool<int, float>.Release(treeNodeValDict);
    }
    return alliedTechTreeData;
  }

  public float GetMechaUnitTechTreeAttribute(AttributeType attrType)
  {
    return this.levelInterface is ILevelFight levelInterface ? levelInterface.GetMechaUnitTechTreeAttribute(attrType) : this.GetMechaTechTreeData(attrType);
  }

  private float GetMechaTechTreeData(AttributeType attrType)
  {
    Dictionary<int, float> treeNodeValDict = IDictionaryPool<int, float>.Get();
    float mechaTechTreeData = 0.0f;
    try
    {
      foreach (TechTreeBuffType techTreeBuffType in AttributeCalculateUtility.MechaSupportTechTreeBuffTypes)
        AttributeCalculateUtility.GetTechTreeBuffTypeBuffVal(techTreeBuffType, ref treeNodeValDict);
      treeNodeValDict?.TryGetValue((int) attrType, out mechaTechTreeData);
      return mechaTechTreeData;
    }
    catch (Exception ex)
    {
      LogManager.LogError("[SetMechaTechTreeData] Exception=" + ex.Message);
    }
    finally
    {
      IDictionaryPool<int, float>.Release(treeNodeValDict);
    }
    return mechaTechTreeData;
  }

  private ItemData CreateTestItemData(int itemID)
  {
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID);
    if (itemSht == null || itemSht.ItemType == ItemType.Tower)
      return (ItemData) null;
    return new ItemData() { ItemID = itemID, Amount = 99 };
  }
}
