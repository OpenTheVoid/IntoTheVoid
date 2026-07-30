// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelModData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.DesData;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPS.RunTime.Quest;
using TPS.Spawner;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelModData : IUnitModBuff, ILevelQuestMod
{
  private Dictionary<int, int> buff2ModDic;

  public Dictionary<int, Dictionary<int, int>> modBattleBuffsDic { get; }

  public Dictionary<int, Dictionary<int, int>> modLvDic { get; private set; }

  public List<(int, int)> allLevelMods { get; private set; }

  public List<(int, int)> ownerLevelMods { get; private set; }

  public Dictionary<int, int> allRandomUpgradeModDict { get; private set; }

  public List<int> hadRandomUpgradeMaxLvModList { get; private set; }

  public Dictionary<int, int> ownerRandomUpgradeModDict { get; private set; }

  public Dictionary<int, int> alertModsDic { get; private set; }

  public LevelModData()
  {
    this.modBattleBuffsDic = new Dictionary<int, Dictionary<int, int>>();
    this.modLvDic = new Dictionary<int, Dictionary<int, int>>();
    List<int> fightCharacterId = Singleton<LevelManager>.instance.GetAllFightCharacterID();
    this.buff2ModDic = new Dictionary<int, int>();
    foreach (int num in fightCharacterId)
    {
      ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(num);
      FriendCampUnitType characterFriendCampType = dataByCharacterId.ItemDataToCharacterFriendCampType();
      Dictionary<int, int> modLvDict;
      Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(dataByCharacterId, out modLvDict, characterFriendCampType);
      this.modBattleBuffsDic[num] = battleModBuffs ?? new Dictionary<int, int>();
      this.modLvDic[num] = modLvDict ?? new Dictionary<int, int>();
      this.SetBuff2ModDict(modLvDict);
    }
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int, int>("QuestGetLevelMod", (QuestGetLevelModEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestGetRandomUpgrade", new Action<int, int>(this.QuestGetRandomUpgradeEvent));
  }

  private void AddMainCharacterUniqueBuff()
  {
    int mainCharaId = Singleton<LevelManager>.instance.mainCharaID;
    Dictionary<int, int> dictionary;
    if (Singleton<LevelManager>.instance.levelPetData == null || !this.modBattleBuffsDic.TryGetValue(mainCharaId, out dictionary))
      return;
    dictionary[13149976] = 1;
  }

  public void AddAlertMods(List<int> mods)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) mods))
      return;
    try
    {
      if (this.alertModsDic == null)
      {
        Dictionary<int, int> dictionary;
        this.alertModsDic = dictionary = new Dictionary<int, int>();
      }
      this.alertModsDic.Clear();
      foreach (int mod in mods)
      {
        if (mod > 0 && Singleton<ExcelDataLoader>.instance.Get<ModSht>(mod) != null)
        {
          int valueOrDefault = CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this.alertModsDic, mod, 0);
          this.alertModsDic[mod] = valueOrDefault + 1;
        }
      }
      this.WrapAlertData();
    }
    catch (Exception ex)
    {
      LogManager.LogError($"AddAlertMods 发生异常: {ex.Message}\n{ex.StackTrace}");
    }
  }

  private void WrapAlertData()
  {
    Dictionary<int, int> alertModsDic = this.alertModsDic;
    if (alertModsDic == null)
      return;
    if (alertModsDic.Count <= 0)
      return;
    try
    {
      foreach (KeyValuePair<int, int> keyValuePair in this.alertModsDic)
      {
        ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(keyValuePair.Key);
        if (modSht != null)
        {
          int[] itemId = modSht.ItemID;
          int key = keyValuePair.Key;
          int num = keyValuePair.Value;
          this.ApplyModLevelToCharacters(key, num, itemId);
          int modBuff = modSht.ModBuff;
          if (modBuff > 0)
            this.ApplyModBuffToCharacters(modBuff, num, itemId);
        }
      }
      this.SetBuff2ModDict(this.alertModsDic);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"WrapAlertData 发生异常: {ex.Message}\n{ex.StackTrace}");
    }
  }

  private void ApplyModLevelToCharacters(int modID, int modLevel, int[] itemIDs)
  {
    foreach (KeyValuePair<int, Dictionary<int, int>> keyValuePair in this.modLvDic)
    {
      int key = keyValuePair.Key;
      Dictionary<int, int> dictionary = keyValuePair.Value;
      if (this.ShouldApplyToCharacter(key, itemIDs))
      {
        int num;
        dictionary[modID] = !dictionary.TryGetValue(modID, out num) ? modLevel : num + modLevel;
      }
    }
  }

  private void ApplyModBuffToCharacters(int buffID, int buffLevel, int[] itemIDs)
  {
    foreach (KeyValuePair<int, Dictionary<int, int>> keyValuePair in this.modBattleBuffsDic)
    {
      int key = keyValuePair.Key;
      Dictionary<int, int> dictionary = keyValuePair.Value;
      if (this.ShouldApplyToCharacter(key, itemIDs))
      {
        int num;
        dictionary[buffID] = !dictionary.TryGetValue(buffID, out num) ? buffLevel : num + buffLevel;
      }
    }
  }

  private bool ShouldApplyToCharacter(int characterID, int[] itemIDs)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) itemIDs))
      return true;
    try
    {
      ItemData dataByCharacterId = Singleton<LevelManager>.instance.GetCharaItemDataByCharacterID(characterID);
      if (dataByCharacterId == null)
        return false;
      FriendCampUnitType characterFriendCampType = dataByCharacterId.ItemDataToCharacterFriendCampType();
      int num1;
      int weaponItemID;
      int num2;
      int num3;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitWeaponData(dataByCharacterId, out int _, out num1, out weaponItemID, out num2, out num3, characterFriendCampType);
      int frameItemID;
      Singleton<FriendlyUnitAttributeService>.instance.GetUnitFrameData(dataByCharacterId, out num3, out frameItemID, out num2, out num1, characterFriendCampType);
      return ((IEnumerable<int>) itemIDs).Contains<int>(weaponItemID) || ((IEnumerable<int>) itemIDs).Contains<int>(frameItemID);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"ShouldApplyToCharacter 发生异常，角色ID: {characterID}, 错误: {ex.Message}");
      return false;
    }
  }

  public void ResetCharacterBuffs(
    CharacterUnit characterUnit,
    ItemData itemData,
    FriendCampUnitType campType)
  {
    if (characterUnit == null || characterUnit.Invalid() || itemData == null)
      return;
    foreach (KeyValuePair<int, Dictionary<int, int>> keyValuePair1 in this.modBattleBuffsDic)
    {
      if (characterUnit.ExcelID == keyValuePair1.Key)
      {
        Dictionary<int, int> dictionary = keyValuePair1.Value;
        // ISSUE: explicit non-virtual call
        if (dictionary != null && (dictionary.Count) > 0)
        {
          foreach (KeyValuePair<int, int> keyValuePair2 in dictionary)
            Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) characterUnit, keyValuePair2.Key);
        }
      }
    }
    Dictionary<int, int> modLvDict;
    Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(itemData, out modLvDict, campType);
    this.modBattleBuffsDic[characterUnit.ExcelID] = battleModBuffs;
    this.modLvDic[characterUnit.ExcelID] = modLvDict;
    this.SetBuff2ModDict(modLvDict);
    this.WrapAlertData();
    // ISSUE: explicit non-virtual call
    if (battleModBuffs == null || (battleModBuffs.Count) <= 0)
      return;
    foreach (KeyValuePair<int, int> keyValuePair in battleModBuffs)
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) characterUnit, keyValuePair.Key, originalCreator: (BeUnit) characterUnit);
  }

  private void QuestGetLevelModEvent(int item1, int item2, int item3, int lv1, int lv2, int lv3)
  {
    if (this.allLevelMods == null)
    {
      List<(int, int)> valueTupleList;
      this.allLevelMods = valueTupleList = new List<(int, int)>();
    }
    this.allLevelMods.Clear();
    if (item1 > 0)
      this.allLevelMods.Add((item1, lv1 > 0 ? lv1 : 1));
    if (item2 > 0)
      this.allLevelMods.Add((item2, lv2 > 0 ? lv2 : 1));
    if (item3 > 0)
      this.allLevelMods.Add((item3, lv3 > 0 ? lv3 : 1));
    GlobalEvent.DispatchEvent("QuestGetLevelMod", (object) this.allLevelMods);
  }

  private void QuestGetRandomUpgradeEvent(int specialItemPoolID, int normalItemPoolID)
  {
    List<LoopItemData> loopItemDataList1 = (List<LoopItemData>) null;
    List<LoopItemData> loopItemDataList2 = (List<LoopItemData>) null;
    try
    {
      if (specialItemPoolID <= 0 || normalItemPoolID <= 0)
      {
        LogManager.LogError($"QuestGetRandomUpgrade 事件派发的池子ID无效: 特殊池={specialItemPoolID}, 普通池={normalItemPoolID}");
      }
      else
      {
        ItemPoolSht poolData1 = Singleton<ExcelDataLoader>.GetInstance().Get<ItemPoolSht>(specialItemPoolID);
        if (poolData1 == null)
        {
          LogManager.LogError($"QuestGetRandomUpgrade 特殊池数据无效: ID={specialItemPoolID}");
        }
        else
        {
          ItemPoolSht poolData2 = Singleton<ExcelDataLoader>.GetInstance().Get<ItemPoolSht>(normalItemPoolID);
          if (poolData2 == null)
          {
            LogManager.LogError($"QuestGetRandomUpgrade 普通池数据无效: ID={normalItemPoolID}");
          }
          else
          {
            loopItemDataList1 = LoopItemData.ConstructList<ItemPoolSht>(poolData1);
            loopItemDataList2 = LoopItemData.ConstructList<ItemPoolSht>(poolData2);
            if ((loopItemDataList1 == null || loopItemDataList1.Count == 0) && (loopItemDataList2 == null || loopItemDataList2.Count == 0))
            {
              // ISSUE: explicit non-virtual call
              // ISSUE: explicit non-virtual call
              LogManager.LogError($"QuestGetRandomUpgrade 两个池子均无有效物品: 特殊池={(loopItemDataList1 != null ? (loopItemDataList1.Count) : 0)}, 普通池={(loopItemDataList2 != null ? (loopItemDataList2.Count) : 0)}");
            }
            else
            {
              List<LoopItemData> spawnerItems1 = loopItemDataList1 == null || loopItemDataList1.Count <= 0 ? (List<LoopItemData>) null : RandomPool.GetSpawnerItems<LoopItemData>(loopItemDataList1, false, ignoreItems: this.hadRandomUpgradeMaxLvModList);
              List<LoopItemData> spawnerItems2 = loopItemDataList2 == null || loopItemDataList2.Count <= 0 ? (List<LoopItemData>) null : RandomPool.GetSpawnerItems<LoopItemData>(loopItemDataList2, false, 2, false, this.hadRandomUpgradeMaxLvModList);
              // ISSUE: explicit non-virtual call
              int count1 = spawnerItems1 != null ? (spawnerItems1.Count) : 0;
              // ISSUE: explicit non-virtual call
              int count2 = spawnerItems2 != null ? (spawnerItems2.Count) : 0;
              if (count1 < 1 && loopItemDataList1 != null)
              {
                int count3 = loopItemDataList1.Count;
              }
              if (count2 < 1 && loopItemDataList2 != null)
              {
                int count4 = loopItemDataList2.Count;
              }
              List<int> intList = (List<int>) null;
              if (this.allRandomUpgradeModDict == null)
              {
                Dictionary<int, int> dictionary;
                this.allRandomUpgradeModDict = dictionary = new Dictionary<int, int>();
              }
              if (count1 > 0 && spawnerItems1 != null)
              {
                intList = new List<int>();
                int itemId = spawnerItems1[0].itemId;
                intList.Add(itemId);
                this.UpdateAllUpgradeModItemLevel(itemId);
              }
              if (count2 > 0 && spawnerItems2 != null)
              {
                if (intList == null)
                  intList = new List<int>();
                foreach (LoopItemData loopItemData in spawnerItems2)
                {
                  if (loopItemData != null)
                  {
                    intList.Add(loopItemData.itemId);
                    this.UpdateAllUpgradeModItemLevel(loopItemData.itemId);
                  }
                }
              }
              GlobalEvent.DispatchEvent("QuestGetRandomUpgrade", (object) intList);
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError($"QuestGetRandomUpgradeEvent 发生异常: {ex.Message}\n{ex.StackTrace}");
    }
    finally
    {
      if (loopItemDataList1 != null)
        loopItemDataList1.ReleaseLoopItems();
      if (loopItemDataList2 != null)
        loopItemDataList2.ReleaseLoopItems();
    }
  }

  private void UpdateAllUpgradeModItemLevel(int itemId)
  {
    if (itemId <= 0)
      return;
    if (this.allRandomUpgradeModDict == null)
    {
      Dictionary<int, int> dictionary;
      this.allRandomUpgradeModDict = dictionary = new Dictionary<int, int>();
    }
    int num;
    if (this.allRandomUpgradeModDict.TryGetValue(itemId, out num))
      this.allRandomUpgradeModDict[itemId] = num + 1;
    else
      this.allRandomUpgradeModDict[itemId] = 1;
  }

  public void SelectRandomUpgradeModItem(int itemID, int level = 1)
  {
    try
    {
      if (itemID <= 0)
      {
        LogManager.LogError($"SelectUpgradeModItem: 无效的物品ID: {itemID}");
      }
      else
      {
        if (level <= 0)
          level = 1;
        ModSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<ModSht>(itemID);
        if (shtByItemLinkId == null)
        {
          LogManager.LogError($"@策划 没有发现ItemID={itemID} 的 ModSht");
        }
        else
        {
          if (this.ownerRandomUpgradeModDict == null)
          {
            Dictionary<int, int> dictionary;
            this.ownerRandomUpgradeModDict = dictionary = new Dictionary<int, int>();
          }
          int num1 = level;
          int num2;
          if (this.ownerRandomUpgradeModDict.TryGetValue(itemID, out num2))
            num1 += num2;
          this.ownerRandomUpgradeModDict[itemID] = num1;
          int maxLv = shtByItemLinkId.MaxLv;
          if (num1 >= maxLv)
          {
            if (this.hadRandomUpgradeMaxLvModList == null)
            {
              List<int> intList;
              this.hadRandomUpgradeMaxLvModList = intList = new List<int>();
            }
            if (!this.hadRandomUpgradeMaxLvModList.Contains(itemID))
              this.hadRandomUpgradeMaxLvModList.Add(itemID);
          }
          Singleton<LevelManager>.instance.AddModItemToCharacter(itemID, out bool _, level);
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError($"SelectUpgradeModItem 发生异常: {ex.Message}\n{ex.StackTrace}");
    }
  }

  public Dictionary<int, int> GetOwnerRandomUpgradeMods() => this.ownerRandomUpgradeModDict;

  public void SelectLevelModItem(int itemID, int lv)
  {
    if (itemID <= 0)
      return;
    if (this.ownerLevelMods == null)
    {
      List<(int, int)> valueTupleList;
      this.ownerLevelMods = valueTupleList = new List<(int, int)>();
    }
    this.ownerLevelMods.Add((itemID, lv));
    Singleton<LevelManager>.instance.AddModItemToCharacter(itemID, out bool _, lv);
    QuestEvent.SelectLevelModMonitor();
  }

  private void SetBuff2ModDict(Dictionary<int, int> modDict)
  {
    if (modDict == null)
      return;
    if (this.buff2ModDic == null)
      this.buff2ModDic = new Dictionary<int, int>();
    foreach (KeyValuePair<int, int> keyValuePair in modDict)
    {
      ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(keyValuePair.Key);
      if (modSht != null && modSht.ModBuff > 0)
        this.buff2ModDic[modSht.ModBuff] = modSht.ID;
    }
  }

  private void RemoveBuffFromModDict(int modId)
  {
    if (this.buff2ModDic == null || this.buff2ModDic.Count == 0)
      return;
    ModSht modSht = Singleton<ExcelDataLoader>.instance.Get<ModSht>(modId);
    if (modSht == null || modSht.ModBuff <= 0)
      return;
    int num;
    if (this.buff2ModDic.TryGetValue(modSht.ModBuff, out num) && num == modId)
      this.buff2ModDic.Remove(modSht.ModBuff);
  }

  public bool GetModByBuff(int buffID, out int modID)
  {
    modID = 0;
    Dictionary<int, int> buff2ModDic = this.buff2ModDic;
    // ISSUE: explicit non-virtual call
    return buff2ModDic != null && (buff2ModDic.TryGetValue(buffID, out modID));
  }

  public void AddModToCharacter(
    CharacterUnit characterUnit,
    ModSht modSht,
    int layer,
    Dictionary<int, (System.Type, float, string)> modDict)
  {
    if (this.modLvDic == null)
    {
      Dictionary<int, Dictionary<int, int>> dictionary;
      this.modLvDic = dictionary = new Dictionary<int, Dictionary<int, int>>();
    }
    if (characterUnit == null || characterUnit.IsDead || !(bool) (UnityEngine.Object) characterUnit.beObject)
      return;
    Dictionary<int, int> dictionary1;
    this.modLvDic.TryGetValue(characterUnit.ExcelID, out dictionary1);
    if (dictionary1 == null)
      dictionary1 = new Dictionary<int, int>();
    int modLv;
    if (dictionary1.TryGetValue(modSht.ID, out modLv))
      layer += modLv;
    dictionary1[modSht.ID] = layer;
    this.modLvDic[characterUnit.ExcelID] = dictionary1;
    if (modSht.ModBuff > 0)
    {
      this.SetBuff2ModDict(new Dictionary<int, int>()
      {
        {
          modSht.ID,
          1
        }
      });
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) characterUnit, modSht.ModBuff, originalCreator: (BeUnit) characterUnit);
    }
    if (modDict == null || modDict.Count <= 0 || !(characterUnit.Attr is CharacterAttr attr) || modDict == null || modDict.Count <= 0)
      return;
    if (modLv == 0)
    {
      attr.AddDynamicModAttr(modDict);
    }
    else
    {
      Dictionary<int, (System.Type, float, string)> modTypeValue1 = ValueDesData.GetModTypeValue(modSht.ID, modLv);
      Dictionary<int, (System.Type, float, string)> modTypeValue2 = ValueDesData.GetModTypeValue(modSht.ID, layer);
      Dictionary<int, (System.Type, float, string)> modDict1 = new Dictionary<int, (System.Type, float, string)>();
      foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modDict)
      {
        (System.Type, float, string) tuple1;
        modTypeValue1.TryGetValue(keyValuePair.Key, out tuple1);
        (System.Type, float, string) tuple2;
        modTypeValue2.TryGetValue(keyValuePair.Key, out tuple2);
        float num = (float) (-1.0 * ((double) tuple1.Item2 - (double) tuple2.Item2));
        modDict1[keyValuePair.Key] = (keyValuePair.Value.Item1, num, keyValuePair.Value.Item3);
      }
      attr.AddDynamicModAttr(modDict1);
    }
  }

  public void RemoveModToCharacter(
    CharacterUnit characterUnit,
    ModSht modSht,
    int layer,
    Dictionary<int, (System.Type, float, string)> modDict)
  {
    Dictionary<int, int> dictionary;
    int num1;
    if (characterUnit == null || characterUnit.IsDead || !(bool) (UnityEngine.Object) characterUnit.beObject || this.modLvDic == null || !this.modLvDic.TryGetValue(characterUnit.ExcelID, out dictionary) || !dictionary.TryGetValue(modSht.ID, out num1))
      return;
    int num2 = num1 - layer;
    if (num2 <= 0)
    {
      dictionary.Remove(modSht.ID);
      if (dictionary.Count == 0)
        this.modLvDic.Remove(characterUnit.ExcelID);
    }
    else
      dictionary[modSht.ID] = num2;
    if (modSht.ModBuff > 0 && num2 <= 0)
    {
      this.RemoveBuffFromModDict(modSht.ID);
      Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) characterUnit, modSht.ModBuff, 1);
    }
    if (modDict == null || modDict.Count <= 0 || !(characterUnit.Attr is CharacterAttr attr) || num2 > 0)
      return;
    Dictionary<int, (System.Type, float, string)> modDict1 = new Dictionary<int, (System.Type, float, string)>();
    foreach (KeyValuePair<int, (System.Type, float, string)> keyValuePair in modDict)
      modDict1[keyValuePair.Key] = (keyValuePair.Value.Item1, keyValuePair.Value.Item2, keyValuePair.Value.Item3);
    attr.RemoveDynamicModAttr(modDict1);
  }

  public (bool, int) GetCacheModLv(int charaID, int modID)
  {
    if (this.modLvDic == null)
      return (false, 0);
    Dictionary<int, int> dictionary;
    if (!this.modLvDic.TryGetValue(charaID, out dictionary))
      return (false, 0);
    if (dictionary == null)
      return (false, 0);
    int num;
    return !dictionary.TryGetValue(modID, out num) ? (false, 0) : (true, num);
  }

  public Dictionary<int, int> GetCharacterMods(int charaID)
  {
    Dictionary<int, int> dictionary;
    return this.modLvDic.TryGetValue(charaID, out dictionary) ? dictionary : (Dictionary<int, int>) null;
  }

  public void Dispose()
  {
    this.modLvDic?.Clear();
    this.modBattleBuffsDic?.Clear();
    this.buff2ModDic?.Clear();
    this.allLevelMods?.Clear();
    this.ownerLevelMods?.Clear();
    this.alertModsDic?.Clear();
    this.allRandomUpgradeModDict?.Clear();
    this.hadRandomUpgradeMaxLvModList?.Clear();
    this.ownerRandomUpgradeModDict?.Clear();
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int, int>("QuestGetLevelMod", (QuestGetLevelModEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestGetRandomUpgrade", new Action<int, int>(this.QuestGetRandomUpgradeEvent));
  }
}
