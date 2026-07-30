// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelTowerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Event;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPS.RunTime.Attributes;
using TPSData;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelTowerData : IUnitModBuff
{
  private List<ItemData> towerDataList;
  private Dictionary<int, ItemData> alliedLevelItemDict;
  private Dictionary<int, Dictionary<int, int>> towerBuffsDic;
  private Dictionary<int, ItemData> seqItemDataDict;
  private Dictionary<int, int> buff2ModDic;
  private bool hadAddEvent;
  private bool isInitialized;
  private Dictionary<int, float> afkTowerBaseBloodUpValDic;
  private List<int> afkTowerBuffs;
  private List<int> afkInterBuffs;

  public int towerCount
  {
    get
    {
      return !LinqExtensions.IsNullOrEmpty<ItemData>((IList<ItemData>) this.towerDataList) ? this.towerDataList.Count<ItemData>((Func<ItemData, bool>) (t => t != null)) : 0;
    }
  }

  public LevelTowerData(Dictionary<int, ItemData> characterIDs)
  {
    if (this.isInitialized)
      return;
    this.isInitialized = true;
    this.afkTowerBaseBloodUpValDic = (Dictionary<int, float>) null;
    this.afkTowerBuffs = (List<int>) null;
    this.afkInterBuffs = (List<int>) null;
    this.buff2ModDic = new Dictionary<int, int>();
    this.alliedLevelItemDict = new Dictionary<int, ItemData>();
    this.seqItemDataDict = new Dictionary<int, ItemData>();
    this.towerDataList = new List<ItemData>();
    if (characterIDs != null)
    {
      foreach (KeyValuePair<int, ItemData> characterId in characterIDs)
      {
        this.towerDataList.Add(characterId.Value);
        this.SetLevelTowerData(characterId.Value);
      }
    }
    this.SubscribeToEvents();
  }

  private void SubscribeToEvents()
  {
    if ((UnityEngine.Object) GameEntry.Event != (UnityEngine.Object) null && !GameEntry.Event.Check(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess)))
      GameEntry.Event.Subscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess));
    Opsive.Shared.Events.EventHandler.RegisterEvent<InteractiveObject>("RegisterInteractionObj", new Action<InteractiveObject>(this.OnRegisterInteractiveObj));
  }

  private void OnShowEntitySuccess(object sender, GameEventArgs e)
  {
    if (!(e is ShowEntitySuccessEventArgs successEventArgs) || !this.isInitialized)
      return;
    switch (successEventArgs.UserData)
    {
      case AlliedUnit alliedUnit:
        if (alliedUnit.AlliedType != CampType.Tower)
          break;
        this.AddTowerAfkBuffs(alliedUnit);
        break;
      case InteractiveUnit interactiveUnit:
        this.AddIntervalAfkAttrValWithBuff(interactiveUnit);
        break;
    }
  }

  private void OnRegisterInteractiveObj(InteractiveObject interactiveObject)
  {
    if ((UnityEngine.Object) interactiveObject == (UnityEngine.Object) null || !this.isInitialized)
      return;
    InteractiveUnit beUnit = interactiveObject.beUnit;
    if (beUnit == null || beUnit.LevelID != 20101054)
      return;
    this.AddIntervalAfkAttrValWithBuff(beUnit);
  }

  private void AddTowerAfkBuffs(AlliedUnit alliedUnit)
  {
    try
    {
      if (this.afkTowerBuffs == null)
        AttributeCalculateUtility.GetTechTreeTowerBuffs(AttributeCalculateUtility.AfkTowerType2TechTreeBuffTypes(alliedUnit.AlliedSht.AfkTowerType), ref this.afkTowerBuffs);
      List<int> afkTowerBuffs = this.afkTowerBuffs;
      if (afkTowerBuffs == null || afkTowerBuffs.Count <= 0)
        return;
      foreach (int afkTowerBuff in this.afkTowerBuffs)
        Singleton<BuffManager>.instance.AddBuff((IBuffTarget) alliedUnit, afkTowerBuff);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[Tower]=>Failed to apply buffs to unit {alliedUnit?.UID}: {ex.Message}");
    }
  }

  private void AddIntervalAfkAttrValWithBuff(InteractiveUnit interactiveUnit)
  {
    try
    {
      if (this.afkTowerBaseBloodUpValDic == null)
        AttributeCalculateUtility.GetTechTreeBuffTypeBuffVal(TechTreeBuffType.AFKTowerBaseBloodUp, ref this.afkTowerBaseBloodUpValDic);
      if (this.afkInterBuffs == null)
        AttributeCalculateUtility.GetTechTreeTowerBuffs(new TechTreeBuffType[1]
        {
          TechTreeBuffType.AFKTowerBaseBloodUp
        }, ref this.afkInterBuffs);
      Dictionary<int, float> baseBloodUpValDic = this.afkTowerBaseBloodUpValDic;
      if (baseBloodUpValDic != null && baseBloodUpValDic.Count > 0)
      {
        foreach (KeyValuePair<int, float> keyValuePair in this.afkTowerBaseBloodUpValDic)
        {
          AttributeType key = (AttributeType) keyValuePair.Key;
          float num = interactiveUnit.GetAttrValue(key, AttributeStateType.Final, false) * keyValuePair.Value;
          interactiveUnit.AddAttrValue(key, num);
        }
      }
      List<int> afkInterBuffs = this.afkInterBuffs;
      if (afkInterBuffs == null || afkInterBuffs.Count <= 0)
        return;
      foreach (int afkInterBuff in this.afkInterBuffs)
        Singleton<BuffManager>.instance.AddBuff((IBuffTarget) interactiveUnit, afkInterBuff);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Failed to apply buffs to unit {interactiveUnit?.UID}: {ex.Message}");
    }
  }

  private void SetLevelTowerData(ItemData data)
  {
    AlliedLevelSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<AlliedLevelSht>(data.ItemID);
    if (shtByItemLinkId != null)
      this.alliedLevelItemDict[shtByItemLinkId.ID] = data;
    this.seqItemDataDict.TryAdd(data.SeqID, data);
  }

  public void SetTowerBuffs()
  {
    if (this.alliedLevelItemDict.Count <= 0)
      return;
    this.towerBuffsDic = new Dictionary<int, Dictionary<int, int>>();
    foreach (KeyValuePair<int, ItemData> keyValuePair in this.alliedLevelItemDict)
    {
      Dictionary<int, int> modLvDict;
      Dictionary<int, int> battleModBuffs = Singleton<FriendlyUnitAttributeService>.instance.GetBattleModBuffs(keyValuePair.Value, out modLvDict, FriendCampUnitType.Tower);
      if (battleModBuffs == null || battleModBuffs.Count <= 0)
        break;
      this.towerBuffsDic[keyValuePair.Key] = battleModBuffs;
      this.SetBuff2ModDict(modLvDict);
    }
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

  public bool GetModByBuff(int buffID, out int modID)
  {
    modID = 0;
    Dictionary<int, int> buff2ModDic = this.buff2ModDic;
    // ISSUE: explicit non-virtual call
    return buff2ModDic != null && (buff2ModDic.TryGetValue(buffID, out modID));
  }

  public (bool, int) GetCacheModLv(int modID, int alliedLevelID = 0)
  {
    Dictionary<int, int> dictionary;
    int num;
    return this.towerBuffsDic != null && this.towerBuffsDic.TryGetValue(alliedLevelID, out dictionary) && dictionary.TryGetValue(modID, out num) ? (true, num) : (false, 0);
  }

  public bool GetTowerModBuff(int alliedLevelID, out Dictionary<int, int> modData)
  {
    modData = (Dictionary<int, int>) null;
    Dictionary<int, Dictionary<int, int>> towerBuffsDic = this.towerBuffsDic;
    // ISSUE: explicit non-virtual call
    return towerBuffsDic != null && (towerBuffsDic.TryGetValue(alliedLevelID, out modData));
  }

  public ItemData GetTowerItemData(int alliedLevelShtID)
  {
    ItemData towerItemData;
    this.alliedLevelItemDict.TryGetValue(alliedLevelShtID, out towerItemData);
    return towerItemData;
  }

  public ItemData GetItemDataBySeqID(int seqID)
  {
    foreach (KeyValuePair<int, ItemData> keyValuePair in this.alliedLevelItemDict)
    {
      if (keyValuePair.Value != null && keyValuePair.Value.SeqID == seqID)
        return keyValuePair.Value;
    }
    ItemData itemDataBySeqId;
    this.seqItemDataDict.TryGetValue(seqID, out itemDataBySeqId);
    return itemDataBySeqId;
  }

  public void SetTowerLevelData(int alliedLevelShtID, ItemData itemData)
  {
    if (itemData == null)
      return;
    this.alliedLevelItemDict[alliedLevelShtID] = itemData;
  }

  public List<ItemData> GetAllTowers() => this.towerDataList;

  public void RefreshItemData()
  {
    Dictionary<int, ItemData> alliedLevelItemDict = this.alliedLevelItemDict;
    if (alliedLevelItemDict == null || alliedLevelItemDict.Count <= 0)
      return;
    foreach (KeyValuePair<int, ItemData> keyValuePair in this.alliedLevelItemDict)
    {
      int num;
      ItemData itemData;
      keyValuePair.Deconstruct(out num, out itemData);
      ItemData newData = itemData;
      if (newData != null && newData.SeqID > 0)
        GameEntry.Lua.GetBagItemData(newData.SeqID, ItemType.Tower)?.CopyData(newData);
    }
  }

  public void Dispose()
  {
    if (!this.isInitialized)
      return;
    this.isInitialized = false;
    this.towerDataList?.Clear();
    this.alliedLevelItemDict?.Clear();
    this.towerBuffsDic?.Clear();
    this.seqItemDataDict?.Clear();
    this.buff2ModDic?.Clear();
    this.afkTowerBaseBloodUpValDic?.Clear();
    this.afkTowerBaseBloodUpValDic = (Dictionary<int, float>) null;
    this.afkTowerBuffs?.Clear();
    this.afkTowerBuffs = (List<int>) null;
    this.afkInterBuffs?.Clear();
    this.afkInterBuffs = (List<int>) null;
    this.isInitialized = false;
    GameEntry.Event.Unsubscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<InteractiveObject>("RegisterInteractionObj", new Action<InteractiveObject>(this.OnRegisterInteractiveObj));
  }
}
