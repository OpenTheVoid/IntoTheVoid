// Decompiled with JetBrains decompiler
// Type: RoguePoolData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
public class RoguePoolData
{
  private Dictionary<int, ItemSht> itemShtDict;
  public Dictionary<int, int> selectItemDic;
  private Dictionary<int, int> rgSetDict;
  public static int CurBuildCount;
  public static int WellingScore;
  private RoguePoolData.PoolData fixedPool;
  private RoguePoolData.PoolData combinePool;
  public Dictionary<int, RoguePoolData.PoolData> charaWeaponPool;
  public Dictionary<int, RoguePoolData.PoolData> charaRogueItemPool;
  private Dictionary<int, RoguePoolData.PoolData> poolDict;
  private Dictionary<int, (RoguePoolType, int, BuildItemData)> entityRelicDict;
  private const int CombinePoolTotalKey = 1000;

  public List<int> selectItems { get; private set; }

  public static int DropGoldNum
  {
    get
    {
      return (int) Singleton<TeamManager>.instance.TeamUnit.GetAttrValue(AttributeType.Gold, AttributeStateType.Final, false);
    }
  }

  public void Init()
  {
    RoguePoolData.CurBuildCount = 1;
    RoguePoolData.WellingScore = 0;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("QuestRogueReward", (EventFun));
    Opsive.Shared.Events.EventHandler.RegisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnemyDeadEvent));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("QuestEnterRoom", (QuestEnterRoom));
    this.itemShtDict = new Dictionary<int, ItemSht>(10);
    this.selectItemDic = new Dictionary<int, int>();
    this.rgSetDict = new Dictionary<int, int>();
    this.poolDict = new Dictionary<int, RoguePoolData.PoolData>();
    this.AddInitialGold();
    this.GeneratePoolData();
  }

  private void GeneratePoolData()
  {
    this.combinePool = (RoguePoolData.PoolData) null;
    IReadOnlyList<CharacterUnit> allUnit = Singleton<CharacterManager>.instance.GetAllUnit();
    if (allUnit == null || ((IReadOnlyCollection<CharacterUnit>) allUnit).Count == 0)
    {
      LogManager.LogError("Cant Find Character Unit");
    }
    else
    {
      List<RoguePoolData.PoolData> list = IPool<RoguePoolData.PoolData>.Get();
      this.GetCombineSubPoolData(ref list, allUnit);
      this.GenerateCombinePoolDataBySubPools(list);
      this.GenerateWeaponPool(allUnit);
      this.GenerateRogueItemPool(allUnit);
      IPool<RoguePoolData.PoolData>.Release(list);
    }
  }

  private void GetCombineSubPoolData(
    ref List<RoguePoolData.PoolData> list,
    IReadOnlyList<CharacterUnit> allUnit)
  {
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) allUnit)
    {
      if (characterUnit is TempCharacterUnit tempCharacterUnit)
      {
        CharacterPreinstallSht charaPreinstallSht = tempCharacterUnit.charaPreinstallSht;
        if (charaPreinstallSht.RogueItemPool > 0)
        {
          ItemPoolSht poolSht = Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(charaPreinstallSht.RogueItemPool);
          if (poolSht == null)
          {
            LogManager.LogError($"Cant Find ItemPoolSht ID={charaPreinstallSht.RogueItemPool}");
          }
          else
          {
            RoguePoolData.PoolData poolData = this.CreatePoolData(poolSht);
            if (poolData != null)
              list.Add(poolData);
          }
        }
      }
    }
    int[] relicPool = Singleton<LevelManager>.instance.levelSht.RelicPool;
    if (relicPool.IntArrayIsEmpty())
      return;
    int key = relicPool[0];
    ItemPoolSht poolSht1 = Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(key);
    if (poolSht1 == null)
    {
      LogManager.LogError($"Cant Find ItemPoolSht ID={key}");
    }
    else
    {
      RoguePoolData.PoolData poolData = this.CreatePoolData(poolSht1);
      list.Add(poolData);
    }
  }

  private void GenerateCombinePoolDataBySubPools(List<RoguePoolData.PoolData> subCombinePools)
  {
    if (LinqExtensions.IsNullOrEmpty<RoguePoolData.PoolData>((IList<RoguePoolData.PoolData>) subCombinePools))
      return;
    this.combinePool = new RoguePoolData.PoolData((ItemPoolSht) null);
    this.combinePool.firstItemPoolID = 1000;
    foreach (RoguePoolData.PoolData subCombinePool in subCombinePools)
    {
      RoguePoolData.PoolData combinePool1 = this.combinePool;
      List<LoopItemData> loopItemDataList1;
      if (combinePool1.firstLayerLoopItems == null)
        combinePool1.firstLayerLoopItems = loopItemDataList1 = new List<LoopItemData>(subCombinePool.firstLayerLoopItems.Count * subCombinePools.Count);
      this.combinePool.firstLayerLoopItems.AddRange((IEnumerable<LoopItemData>) subCombinePool.firstLayerLoopItems);
      RoguePoolData.PoolData combinePool2 = this.combinePool;
      if (combinePool2.poolItemDict == null)
      {
        Dictionary<int, List<LoopItemData>> dictionary;
        combinePool2.poolItemDict = dictionary = new Dictionary<int, List<LoopItemData>>();
      }
      foreach (KeyValuePair<int, List<LoopItemData>> keyValuePair in subCombinePool.poolItemDict)
      {
        int num;
        keyValuePair.Deconstruct(out num, out loopItemDataList1);
        int key = num;
        List<LoopItemData> collection = loopItemDataList1;
        if (key == subCombinePool.firstItemPoolID)
        {
          List<LoopItemData> loopItemDataList2;
          if (!this.combinePool.poolItemDict.TryGetValue(0, out loopItemDataList2))
          {
            loopItemDataList2 = new List<LoopItemData>();
            this.combinePool.poolItemDict[1000] = loopItemDataList2;
            this.combinePool.firstLayerLoopItems[this.combinePool.firstLayerLoopItems.FindIndex((Predicate<LoopItemData>) (x => x.itemId == key))].itemId = 1000;
          }
          this.combinePool.poolItemDict[1000].AddRange((IEnumerable<LoopItemData>) collection);
        }
        else
          this.combinePool.poolItemDict[key] = collection;
      }
    }
  }

  private void GenerateWeaponPool(IReadOnlyList<CharacterUnit> allUnit)
  {
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) allUnit)
    {
      if (characterUnit is TempCharacterUnit tempCharacterUnit)
      {
        CharacterPreinstallSht charaPreinstallSht = tempCharacterUnit.charaPreinstallSht;
        if (charaPreinstallSht.RogueItemPool > 0)
        {
          ItemPoolSht poolSht = Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(charaPreinstallSht.RogueWeaponItemPool);
          if (poolSht == null)
          {
            LogManager.LogError($"Cant Find ItemPoolSht ID={charaPreinstallSht.RogueWeaponItemPool}");
          }
          else
          {
            RoguePoolData.PoolData poolData = this.CreatePoolData(poolSht);
            if (poolData != null)
            {
              if (this.charaWeaponPool == null)
                this.charaWeaponPool = new Dictionary<int, RoguePoolData.PoolData>();
              this.charaWeaponPool[tempCharacterUnit.ExcelID] = poolData;
            }
          }
        }
      }
    }
  }

  private void GenerateRogueItemPool(IReadOnlyList<CharacterUnit> allUnit)
  {
    foreach (CharacterUnit characterUnit in (IEnumerable<CharacterUnit>) allUnit)
    {
      if (characterUnit is TempCharacterUnit tempCharacterUnit)
      {
        CharacterPreinstallSht charaPreinstallSht = tempCharacterUnit.charaPreinstallSht;
        if (charaPreinstallSht.RogueItemPool > 0)
        {
          ItemPoolSht poolSht = Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(charaPreinstallSht.RogueItemPool);
          if (poolSht == null)
          {
            LogManager.LogError($"Cant Find ItemPoolSht ID={charaPreinstallSht.RogueItemPool}");
          }
          else
          {
            RoguePoolData.PoolData poolData = this.CreatePoolData(poolSht);
            if (poolData != null)
            {
              if (this.charaRogueItemPool == null)
                this.charaRogueItemPool = new Dictionary<int, RoguePoolData.PoolData>();
              this.charaRogueItemPool[tempCharacterUnit.ExcelID] = poolData;
            }
          }
        }
      }
    }
  }

  private void QuestEnterRoom(int val1, int val2, int val3, int val4, int val5)
  {
    ++RoguePoolData.CurBuildCount;
    GlobalEvent.DispatchEvent(nameof (QuestEnterRoom), (object) RoguePoolData.CurBuildCount);
  }

  private void EnemyDeadEvent(EnemyUnit enemyUnit)
  {
    if (enemyUnit == null || Singleton<ExcelDataLoader>.GetInstance().Get<EnemyLevelSht>(enemyUnit.EnemyLevelID) == null)
      return;
    RoguePoolData.WellingScore += enemyUnit.EnemyLevelSht.Gold;
  }

  private void EventFun(int val1, int val2, int val3, int val4, int val5, int val6)
  {
    switch (val1)
    {
      case -3:
        this.ChangeRogueItemRareWeight(val2, val3, val4, val5, val6);
        break;
      case -2:
        this.ChangeWeaponItemRareWeight(val2, val3, val4, val5, val6);
        break;
      case -1:
        this.ChangeCombineItemRareWeight(val2, val3, val4, val5, val6);
        break;
      default:
        this.FixedPoolEventDel(val1, val2, val3, val4, val5, val6);
        break;
    }
    Singleton<MapManager>.instance.activeRoom?.areaCtrl.ResetSpawnerWeightData();
    this.ShowSelectWindow((int) this.Val2RoguePoolType(val1));
  }

  private void FixedPoolEventDel(int val1, int val2, int val3, int val4, int val5, int val6)
  {
    if (this.fixedPool != null && this.fixedPool.poolSht.ID != val1)
    {
      LogManager.LogError($"@正康 Rogue ItemPoolSht的id 不一致，最初ID={this.fixedPool.poolSht.ID}," + $"当前ID={val1},levelID={Singleton<LevelManager>.instance.levelID}");
    }
    else
    {
      ItemPoolSht poolSht = Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(val1);
      if (poolSht == null)
        LogManager.LogError($"@正康 ID={val1}的ItemPoolSht不存在");
      else if (this.fixedPool == null)
        this.fixedPool = this.CreatePoolDataWithWeight(poolSht, val2, val3, val4, val5, val6);
      else
        this.ChangePoolItemWeight(this.fixedPool, val2, val3, val4, val5, val6);
    }
  }

  private void ChangeWeaponItemRareWeight(int val2, int val3, int val4, int val5, int val6)
  {
    if (this.charaWeaponPool == null || this.charaWeaponPool.Count <= 0)
    {
      LogManager.LogError("Weapon Pool Is Empty");
    }
    else
    {
      foreach (KeyValuePair<int, RoguePoolData.PoolData> keyValuePair in this.charaWeaponPool)
        this.ChangePoolItemWeight(keyValuePair.Value, val2, val3, val4, val5, val6);
    }
  }

  private void ChangeRogueItemRareWeight(int val2, int val3, int val4, int val5, int val6)
  {
    if (this.charaRogueItemPool == null || this.charaRogueItemPool.Count <= 0)
    {
      LogManager.LogError("CharaRogueItemPool Pool Is Empty");
    }
    else
    {
      foreach (KeyValuePair<int, RoguePoolData.PoolData> keyValuePair in this.charaRogueItemPool)
        this.ChangePoolItemWeight(keyValuePair.Value, val2, val3, val4, val5, val6);
    }
  }

  private void ChangeCombineItemRareWeight(int val2, int val3, int val4, int val5, int val6)
  {
    if (this.combinePool == null)
      LogManager.LogError("combinePool  Null");
    else
      this.ChangePoolItemWeight(this.combinePool, val2, val3, val4, val5, val6);
  }

  public RoguePoolData.PoolData CreatePoolDataWithWeight(
    ItemPoolSht poolSht,
    int val2,
    int val3,
    int val4,
    int val5,
    int val6,
    bool isAdd = false)
  {
    RoguePoolData.PoolData poolData = this.CreatePoolData(poolSht, isAdd);
    this.ChangePoolItemWeight(poolData, val2, val3, val4, val5, val6);
    return poolData;
  }

  private void ChangePoolItemWeight(
    RoguePoolData.PoolData poolData,
    int val2,
    int val3,
    int val4,
    int val5,
    int val6)
  {
    int rareVal1 = poolData.rareValArray[0];
    int rareVal2 = poolData.rareValArray[1];
    int rareVal3 = poolData.rareValArray[2];
    int rareVal4 = poolData.rareValArray[3];
    poolData.rareValArray[0] = val3;
    poolData.rareValArray[1] = val4;
    poolData.rareValArray[2] = val5;
    poolData.rareValArray[3] = val6;
    poolData.weightChangeNum = val2;
    int num = val3;
    if ((rareVal1 != num || rareVal2 != val4 || rareVal3 != val5 ? 1 : (rareVal4 != val6 ? 1 : 0)) == 0)
      return;
    foreach (KeyValuePair<int, List<LoopItemData>> keyValuePair in poolData.poolItemDict)
    {
      foreach (LoopItemData loopItemData in keyValuePair.Value)
      {
        ItemSht itemSht;
        if (this.itemShtDict.TryGetValue(loopItemData.itemId, out itemSht) && itemSht.Rare - 1 < poolData.rareValArray.Length)
          loopItemData.weight = poolData.rareValArray[itemSht.Rare - 1];
      }
    }
  }

  public RoguePoolData.PoolData CreatePoolData(ItemPoolSht poolSht, bool isAdd = false)
  {
    RoguePoolData.PoolData poolData1 = new RoguePoolData.PoolData(poolSht);
    List<LoopItemData> loopItemDataList1 = LoopItemData.ConstructList<ItemPoolSht>(poolSht);
    poolData1.firstLayerLoopItems = loopItemDataList1;
    if (loopItemDataList1.Count <= 0)
    {
      LogManager.LogError($"@正康 ID={poolSht.ID}的ItemPoolSht配置有问题");
      return (RoguePoolData.PoolData) null;
    }
    int itemId = loopItemDataList1[0].itemId;
    poolData1.firstItemPoolID = itemId;
    for (int index = 0; index < loopItemDataList1.Count; ++index)
    {
      LoopItemData loopItemData1 = loopItemDataList1[index];
      ItemPoolSht poolData2 = Singleton<ExcelDataLoader>.instance.Get<ItemPoolSht>(loopItemData1.itemId);
      if (poolData2 == null)
      {
        LogManager.LogError($"@正康 ID={poolSht.ID}的{loopItemData1.itemId}的ItemPoolSht配置有问题");
      }
      else
      {
        List<LoopItemData> loopItemDataList2 = LoopItemData.ConstructList<ItemPoolSht>(poolData2);
        if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) loopItemDataList2))
        {
          LogManager.LogError($"@正康 ID={poolSht.ID}的{loopItemData1.itemId}的 {loopItemDataList1[index]}的ItemPoolSht没有找到");
        }
        else
        {
          foreach (LoopItemData loopItemData2 in loopItemDataList2)
          {
            loopItemData2.originUID = loopItemData1.itemId;
            if (!this.itemShtDict.ContainsKey(loopItemData2.itemId))
            {
              ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(loopItemData2.itemId);
              if (itemSht == null)
                LogManager.LogError($"@正康 没有找到ItemPoolSht={loopItemData1.itemId},id={loopItemData2.itemId}的ItemSht");
              else
                this.itemShtDict[loopItemData2.itemId] = itemSht;
            }
          }
          poolData1.poolItemDict[loopItemData1.itemId] = loopItemDataList2;
        }
      }
    }
    if (isAdd)
      this.poolDict[poolSht.ID] = poolData1;
    return poolData1;
  }

  public BuildItemData GetRelicItem(ItemPoolSht poolSht)
  {
    RoguePoolData.PoolData poolData;
    if (!this.poolDict.TryGetValue(poolSht.ID, out poolData))
    {
      poolData = this.CreatePoolData(poolSht, true);
      if (poolData == null)
        return new BuildItemData();
      this.poolDict[poolSht.ID] = poolData;
    }
    List<BuildItemData> buildItems = this.GetBuildItems(poolData, 1);
    return !LinqExtensions.IsNullOrEmpty<BuildItemData>((IList<BuildItemData>) buildItems) ? buildItems.First<BuildItemData>() : new BuildItemData();
  }

  public BuildItemData GetRelicWithChangeVal(
    ItemPoolSht poolSht,
    int val2,
    int val3,
    int val4,
    int val5,
    int val6)
  {
    RoguePoolData.PoolData poolDataWithWeight;
    if (!this.poolDict.TryGetValue(poolSht.ID, out poolDataWithWeight))
    {
      poolDataWithWeight = this.CreatePoolDataWithWeight(poolSht, val2, val3, val4, val5, val6, true);
      if (poolDataWithWeight == null)
        return new BuildItemData();
      this.poolDict[poolSht.ID] = poolDataWithWeight;
    }
    List<BuildItemData> buildItems = this.GetBuildItems(poolDataWithWeight, 1);
    return !LinqExtensions.IsNullOrEmpty<BuildItemData>((IList<BuildItemData>) buildItems) ? buildItems.First<BuildItemData>() : new BuildItemData();
  }

  public void AddEntityRelicData(
    int entityID,
    RoguePoolType poolType,
    int poolShtID,
    BuildItemData itemData)
  {
    if (this.entityRelicDict == null)
      this.entityRelicDict = new Dictionary<int, (RoguePoolType, int, BuildItemData)>(7);
    this.entityRelicDict[entityID] = (poolType, poolShtID, itemData);
  }

  public bool SelectEntityRelic(int entityID, out BuildItemData itemData)
  {
    itemData = new BuildItemData();
    Dictionary<int, (RoguePoolType, int, BuildItemData)> entityRelicDict = this.entityRelicDict;
    if (entityRelicDict == null || entityRelicDict.Count <= 0)
    {
      LogManager.LogError("Dont Find EntityRelic");
      return false;
    }
    (RoguePoolType, int, BuildItemData) tuple;
    if (!this.entityRelicDict.TryGetValue(entityID, out tuple))
    {
      LogManager.LogError("Dont Find EntityRelic");
      return false;
    }
    itemData = tuple.Item3;
    RoguePoolData.PoolData poolDataByPoolType = this.GetPoolDataByPoolType((int) tuple.Item1, tuple.Item2);
    if (poolDataByPoolType == null)
    {
      LogManager.LogError($"Dont Find PoolData Type={tuple.Item1},fromPoolID={tuple.Item2}");
      return false;
    }
    this.AddModData(poolDataByPoolType, tuple.Item3);
    this.entityRelicDict.Remove(entityID);
    return true;
  }

  public bool GetEntityRelic(int entityID, out BuildItemData itemData)
  {
    itemData = new BuildItemData();
    Dictionary<int, (RoguePoolType, int, BuildItemData)> entityRelicDict = this.entityRelicDict;
    if (entityRelicDict == null || entityRelicDict.Count <= 0)
    {
      LogManager.LogError("Dont Find EntityRelic");
      return false;
    }
    (RoguePoolType, int, BuildItemData) tuple;
    if (!this.entityRelicDict.TryGetValue(entityID, out tuple))
    {
      LogManager.LogError("Dont Find EntityRelic");
      return false;
    }
    itemData = tuple.Item3;
    return true;
  }

  private void AddInitialGold()
  {
    int levelId = Singleton<LevelManager>.instance.levelID;
    if (levelId <= 0)
    {
      LogManager.LogError($"[RoguePoolData]:: => AddInitialGold 没有找到LevelID={levelId}");
    }
    else
    {
      LevelSht levelSht = Singleton<ExcelDataLoader>.instance.Get<LevelSht>(levelId);
      if (levelSht == null || levelSht.LevelType != LevelType.Rogue)
        return;
      Singleton<TeamManager>.instance.TeamUnit.AddAttrValue(AttributeType.Gold, (float) Mathf.Max(0, levelSht.InitialGold));
    }
  }

  public void ShowSelectWindow(int typeIndex)
  {
    GlobalEvent.DispatchEvent("RoguePool_ShowSelectWindow", (object) typeIndex);
    EntityExtension.SetEffectGroupExpire(60f, 2f);
  }

  public void PutItemsToPool(List<BuildItemData> itemList, int enumIndex)
  {
    if (LinqExtensions.IsNullOrEmpty<BuildItemData>((IList<BuildItemData>) itemList))
      return;
    foreach (BuildItemData buildItemData in itemList)
    {
      BuildItemData item = buildItemData;
      RoguePoolData.PoolData poolDataByPoolType = this.GetPoolDataByPoolType(enumIndex, item.fromPoolID);
      if (poolDataByPoolType == null)
      {
        LogManager.LogError($"Bug !! Dont Find RoguePoolData RoguePoolType={enumIndex},fromePoolID={item.fromPoolID}");
        break;
      }
      List<LoopItemData> loopItemDataList;
      if (poolDataByPoolType.poolItemDict.TryGetValue(item.fromPoolID, out loopItemDataList))
      {
        LoopItemData loopItemData = loopItemDataList.Find((Predicate<LoopItemData>) (x => x.itemId == item.itemID));
        if (loopItemData != null)
          --loopItemData.hadSpawnerCount;
        else
          LogManager.LogError($"Dont Find Item id={item.fromPoolID}");
      }
      LoopItemData loopItemData1 = poolDataByPoolType.firstLayerLoopItems.Find((Predicate<LoopItemData>) (x => x.itemId == item.fromPoolID));
      if (loopItemData1 != null)
        --loopItemData1.hadSpawnerCount;
    }
  }

  private RoguePoolData.PoolData GetPoolDataByPoolType(int enumIndex, int relicItemPoolID = 0)
  {
    RoguePoolType roguePoolType = (RoguePoolType) enumIndex;
    switch (roguePoolType)
    {
      case RoguePoolType.WeaponPool:
      case RoguePoolType.ItemPool:
        SelfUnit character = Singleton<CharacterManager>.instance.Character;
        if (character == null)
          return (RoguePoolData.PoolData) null;
        RoguePoolData.PoolData poolDataByPoolType1;
        if ((roguePoolType == RoguePoolType.WeaponPool ? this.charaWeaponPool : this.charaRogueItemPool).TryGetValue(character.ExcelID, out poolDataByPoolType1))
          return poolDataByPoolType1;
        LogManager.LogError($"Dont Find RoguePoolData RoguePoolType={roguePoolType},charaID={character.ExcelID}");
        return (RoguePoolData.PoolData) null;
      case RoguePoolType.FixedPool:
        return this.fixedPool;
      case RoguePoolType.Relic:
        RoguePoolData.PoolData poolDataByPoolType2;
        this.poolDict.TryGetValue(relicItemPoolID, out poolDataByPoolType2);
        return poolDataByPoolType2;
      default:
        return this.combinePool;
    }
  }

  public void RecordLockItems(List<BuildItemData> itemList, int enumIndex)
  {
    if (LinqExtensions.IsNullOrEmpty<BuildItemData>((IList<BuildItemData>) itemList))
      return;
    RoguePoolData.PoolData poolDataByPoolType = this.GetPoolDataByPoolType(enumIndex);
    if (poolDataByPoolType == null)
      LogManager.LogError($"Bug !! Dont Find RoguePoolData RoguePoolType={enumIndex}");
    else
      poolDataByPoolType.LockPoolItemList = itemList;
  }

  public void SelectBuildItemFromRogueReward(List<BuildItemData> itemList, int enumIndex)
  {
    if (LinqExtensions.IsNullOrEmpty<BuildItemData>((IList<BuildItemData>) itemList))
      return;
    RoguePoolData.PoolData poolDataByPoolType = this.GetPoolDataByPoolType(enumIndex);
    if (poolDataByPoolType == null)
      LogManager.LogError($"Bug !! Dont Find RoguePoolData RoguePoolType={enumIndex}");
    else
      this.SelectBuildItem(poolDataByPoolType, itemList);
  }

  private void SelectBuildItem(RoguePoolData.PoolData poolData, List<BuildItemData> itemList)
  {
    foreach (BuildItemData buildItemData in itemList)
      this.AddModData(poolData, buildItemData);
  }

  private void AddModData(RoguePoolData.PoolData poolData, BuildItemData buildItemData)
  {
    LoopItemData loopItemData1 = poolData.firstLayerLoopItems.Find((Predicate<LoopItemData>) (x => x.itemId == buildItemData.fromPoolID));
    if (loopItemData1 == null)
    {
      LogManager.LogError($"Dont Find Item id={buildItemData.fromPoolID}");
    }
    else
    {
      int num1 = 1;
      int num2;
      if (this.selectItemDic.TryGetValue(buildItemData.itemID, out num2))
        num1 = num2 + 1;
      this.selectItemDic[buildItemData.itemID] = num1;
      if (this.selectItems == null)
      {
        List<int> intList;
        this.selectItems = intList = new List<int>();
      }
      this.selectItems.Add(buildItemData.itemID);
      this.AddSelectItemToCharacter(buildItemData.itemID);
      LoopItemData loopItemData2 = poolData.poolItemDict[poolData.firstItemPoolID].Find((Predicate<LoopItemData>) (x => x.itemId == buildItemData.itemID));
      bool flag = true;
      int num3 = -1;
      if (loopItemData1.itemId != poolData.firstItemPoolID)
      {
        flag = false;
        loopItemData1.weight += poolData.weightChangeNum;
        if (loopItemData2 != null)
        {
          ++loopItemData2.hadSpawnerCount;
          num3 = loopItemData2.CanSpawnCount(true);
          flag = true;
        }
      }
      else
      {
        num3 = loopItemData2.CanSpawnCount(true);
        foreach (KeyValuePair<int, List<LoopItemData>> keyValuePair in poolData.poolItemDict)
        {
          KeyValuePair<int, List<LoopItemData>> poolItem = keyValuePair;
          if (poolItem.Key != poolData.firstItemPoolID && poolItem.Value.Find((Predicate<LoopItemData>) (x => x.itemId == buildItemData.itemID)) != null)
            poolData.firstLayerLoopItems.Find((Predicate<LoopItemData>) (x => x.itemId == poolItem.Key)).weight += poolData.weightChangeNum;
        }
      }
      if (!flag)
        return;
      foreach (KeyValuePair<int, List<LoopItemData>> keyValuePair in poolData.poolItemDict)
      {
        KeyValuePair<int, List<LoopItemData>> poolItem = keyValuePair;
        if (poolItem.Key != poolData.firstItemPoolID && poolItem.Value.Find((Predicate<LoopItemData>) (x => x.itemId == buildItemData.itemID)) != null)
        {
          LoopItemData loopItemData3 = poolData.firstLayerLoopItems.Find((Predicate<LoopItemData>) (x => x.itemId == poolItem.Key));
          loopItemData3.max = Mathf.Min(Mathf.Max(num3 - loopItemData3.hadSpawnerCount, 0), loopItemData3.max);
        }
      }
    }
  }

  private void AddSelectItemToCharacter(int modItemID)
  {
    bool isRGSet;
    Singleton<LevelManager>.instance.AddModItemToCharacter(modItemID, out isRGSet);
    if (!isRGSet)
      return;
    this.ModSetCalculate(ExcelUtility.GetShtByItemLinkID<ModSht>(modItemID), modItemID);
  }

  private void ModSetCalculate(ModSht modSht, int modItemID)
  {
    if (modSht.SetNumber <= 0)
      return;
    RGSetSht rgSetSht = Singleton<ExcelDataLoader>.instance.Get<RGSetSht>(modSht.SetNumber);
    if (rgSetSht == null)
      return;
    int[] subItem = rgSetSht.SubItem;
    int[] level = rgSetSht.Level;
    int[] buff = rgSetSht.Buff;
    if (subItem.IntArrayIsEmpty() || level.IntArrayIsEmpty() || buff.IntArrayIsEmpty() || level.Length != buff.Length)
      return;
    int num1 = 0;
    for (int index = 0; index < subItem.Length; ++index)
      num1 += this.GetOwnerNum(subItem[index]);
    if (num1 <= 0)
      return;
    for (int index = 0; index < level.Length; ++index)
    {
      int num2 = level[index];
      int num3;
      if (num2 <= num1 && (!this.rgSetDict.TryGetValue(rgSetSht.ID, out num3) || num3 < num2))
      {
        foreach (IBuffTarget target in (IEnumerable<CharacterUnit>) Singleton<CharacterManager>.GetInstance().GetAllUnit())
          Singleton<BuffManager>.instance.AddBuff(target, buff[index]);
        this.rgSetDict[rgSetSht.ID] = num2;
      }
    }
  }

  private void ReplaceCharacterWeapon(int modItemID)
  {
    if (ExcelUtility.GetShtByItemLinkID<WeaponSht>(modItemID) == null)
      return;
    Singleton<CharacterManager>.instance.Character.ReplaceWeaponByItemID(modItemID);
    Singleton<CharacterManager>.instance.CharacterObj.ReloadRuntime();
  }

  public int GetOwnerNum(int itemID)
  {
    int ownerNum;
    this.selectItemDic.TryGetValue(itemID, out ownerNum);
    return ownerNum;
  }

  public List<BuildItemData> GetRogueRewardItems(int count, int enumIndex)
  {
    RoguePoolData.PoolData poolDataByPoolType = this.GetPoolDataByPoolType(enumIndex);
    if (poolDataByPoolType != null)
      return this.GetBuildItems(poolDataByPoolType, count);
    LogManager.LogError($"Bug !! Dont Find RoguePoolData RoguePoolType={enumIndex}");
    return (List<BuildItemData>) null;
  }

  public List<BuildItemData> GetLockRogueItems(int enumIndex)
  {
    return this.GetPoolDataByPoolType(enumIndex)?.LockPoolItemList;
  }

  public List<BuildItemData> GetBuildItems(RoguePoolData.PoolData poolData, int count)
  {
    List<BuildItemData> buildItems = (List<BuildItemData>) null;
    List<int> intList = IPool<int>.Get();
    for (int index = 0; index < count; ++index)
    {
      List<LoopItemData> spawnerItems1 = RandomPool.GetSpawnerItems<LoopItemData>(poolData.firstLayerLoopItems);
      bool flag = LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) spawnerItems1);
      if (!flag)
      {
        if (buildItems == null)
          buildItems = new List<BuildItemData>();
        int itemId = spawnerItems1[0].itemId;
        List<LoopItemData> spawnerItems2 = RandomPool.GetSpawnerItems<LoopItemData>(poolData.poolItemDict[itemId], allowRepeat: false, ignoreItems: intList);
        if (this.CheckRandomPoolData(spawnerItems2))
        {
          buildItems.Add(new BuildItemData()
          {
            itemID = spawnerItems2[0].itemId,
            fromPoolID = itemId
          });
          intList.Add(spawnerItems2[0].itemId);
          IPool<LoopItemData>.Release(spawnerItems2);
        }
        else
          continue;
      }
      if (spawnerItems1 != null)
        IPool<LoopItemData>.Release(spawnerItems1);
      if (flag)
        break;
    }
    IPool<int>.Release(intList);
    return buildItems;
  }

  public RoguePoolType Val2RoguePoolType(int val)
  {
    RoguePoolType roguePoolType;
    switch (val)
    {
      case -3:
        roguePoolType = RoguePoolType.ItemPool;
        break;
      case -2:
        roguePoolType = RoguePoolType.WeaponPool;
        break;
      case -1:
        roguePoolType = RoguePoolType.CombinePool;
        break;
      default:
        roguePoolType = val > 0 ? RoguePoolType.FixedPool : RoguePoolType.Null;
        break;
    }
    return roguePoolType;
  }

  private bool CheckRandomPoolData(List<LoopItemData> data)
  {
    if (data == null)
      return false;
    if (data.Count > 0)
      return true;
    IPool<LoopItemData>.Release(data);
    return false;
  }

  public void Dispose()
  {
    this.combinePool?.Dispose();
    this.combinePool = (RoguePoolData.PoolData) null;
    if (this.charaRogueItemPool != null)
    {
      foreach (KeyValuePair<int, RoguePoolData.PoolData> keyValuePair in this.charaRogueItemPool)
        keyValuePair.Value?.Dispose();
    }
    if (this.poolDict != null)
    {
      foreach (KeyValuePair<int, RoguePoolData.PoolData> keyValuePair in this.poolDict)
        keyValuePair.Value?.Dispose();
    }
    if (this.charaWeaponPool != null)
    {
      foreach (KeyValuePair<int, RoguePoolData.PoolData> keyValuePair in this.charaWeaponPool)
        keyValuePair.Value?.Dispose();
    }
    this.charaWeaponPool?.Clear();
    this.poolDict?.Clear();
    RoguePoolData.CurBuildCount = 0;
    this.itemShtDict?.Clear();
    this.selectItems?.Clear();
    this.selectItemDic?.Clear();
    this.rgSetDict?.Clear();
    this.entityRelicDict?.Clear();
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("QuestRogueReward", (EventFun));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnemyDeadEvent));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("QuestEnterRoom", (QuestEnterRoom));
  }

  public class PoolData
  {
    public ItemPoolSht poolSht { get; set; }

    public int firstItemPoolID { get; set; }

    public List<LoopItemData> firstLayerLoopItems { get; set; }

    public Dictionary<int, List<LoopItemData>> poolItemDict { get; set; }

    public List<BuildItemData> LockPoolItemList { get; set; }

    public int weightChangeNum { get; set; }

    public int[] rareValArray { get; set; }

    public PoolData(ItemPoolSht itemPoolSht)
    {
      this.poolSht = itemPoolSht;
      this.weightChangeNum = 0;
      this.rareValArray = new int[4];
      this.poolItemDict = new Dictionary<int, List<LoopItemData>>(3);
      this.LockPoolItemList = new List<BuildItemData>(3);
    }

    public void Dispose()
    {
      if (!LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) this.firstLayerLoopItems))
      {
        foreach (LoopItemData firstLayerLoopItem in this.firstLayerLoopItems)
        {
          if (firstLayerLoopItem != null && !firstLayerLoopItem.IsRelease)
            ((IReference) firstLayerLoopItem).Release();
        }
        this.firstLayerLoopItems.Clear();
        this.firstLayerLoopItems = (List<LoopItemData>) null;
      }
      Dictionary<int, List<LoopItemData>> poolItemDict = this.poolItemDict;
      // ISSUE: explicit non-virtual call
      if ((poolItemDict != null ? ((poolItemDict.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        foreach (KeyValuePair<int, List<LoopItemData>> keyValuePair in this.poolItemDict)
        {
          if (!LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) keyValuePair.Value))
          {
            foreach (LoopItemData reference in keyValuePair.Value)
            {
              if (reference != null && !reference.IsRelease)
                ((IReference) reference).Release();
            }
            keyValuePair.Value.Clear();
          }
        }
        this.poolItemDict.Clear();
        this.poolItemDict = (Dictionary<int, List<LoopItemData>>) null;
      }
      this.LockPoolItemList.Clear();
      this.LockPoolItemList = (List<BuildItemData>) null;
      this.poolSht = (ItemPoolSht) null;
      this.rareValArray = (int[]) null;
    }
  }
}
