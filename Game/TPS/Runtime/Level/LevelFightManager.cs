// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelFightManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelFightManager : 
  LevelFightBase,
  INormalFight,
  ILevelFight,
  ILevelMechaInter,
  ILevelServantInter,
  ILevelPetInter,
  ISubLevel,
  ILevelInterface,
  ILevelStalkerInter
{
  private LevelEntityRelicDecorate m_levelEntityRelicData;
  private LevelEmyBuffDecorate m_levelEmyBuffData;
  private LevelBuffEventData levelBuffEventData;
  private LevelNetDropData m_LevelNetDropData;

  public LevelTowerData levelTowerData { get; private set; }

  public LevelEntityRelicDecorate levelEntityRelicData
  {
    get
    {
      return this.m_levelEntityRelicData ?? (this.m_levelEntityRelicData = new LevelEntityRelicDecorate());
    }
  }

  private LevelStalkerData m_leveLStalkerData { get; set; }

  public LevelAlertInfoData levelAlertInfoData { get; set; }

  public List<int> wallaceBuffData { get; set; }

  public LevelEmyBuffDecorate levelEmyBuffData
  {
    get => this.m_levelEmyBuffData ?? new LevelEmyBuffDecorate();
  }

  public LevelNetDropData levelNetDropData => this.m_LevelNetDropData;

  public LevelFightManager()
  {
    this.levelBuffEventData = new LevelBuffEventData();
    this.levelBuffEventData.Init();
  }

  public ItemData GetTowerItemData(int alliedLevelShtID)
  {
    return this.levelTowerData?.GetTowerItemData(alliedLevelShtID) ?? (ItemData) null;
  }

  public bool GetTowerModBuff(int alliedLevelID, out Dictionary<int, int> modData)
  {
    modData = (Dictionary<int, int>) null;
    LevelTowerData levelTowerData = this.levelTowerData;
    return levelTowerData != null && levelTowerData.GetTowerModBuff(alliedLevelID, out modData);
  }

  public void SetTowerLevelData(int alliedLevelShtID, ItemData itemData)
  {
    this.levelTowerData?.SetTowerLevelData(alliedLevelShtID, itemData);
  }

  public void LaunchStalkerData()
  {
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting())
      return;
    this.DisposeLevelStalkerData();
    switch (this.levelSht.StalkerFlag)
    {
      case 1:
      case 2:
        this.m_leveLStalkerData = new LevelStalkerData();
        break;
    }
  }

  public override void SetNextLevelData(int nextLevelID)
  {
    base.SetNextLevelData(nextLevelID);
    this.LaunchStalkerData();
  }

  public override void EnterNewLevel(bool repeat)
  {
    try
    {
      this.DisposeLevelNetDropData();
      this.m_LevelNetDropData = new LevelNetDropData();
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
    finally
    {
      base.EnterNewLevel(repeat);
    }
  }

  public void SetAlertInfo()
  {
    this.DisposeLevelAlertInfoData();
    List<int> levelAlertBuffs = GameEntry.Lua.GetLevelAlertBuffs(this.levelSht.ID);
    List<int> levelAlertMods = GameEntry.Lua.GetLevelAlertMods(this.levelSht.ID);
    // ISSUE: explicit non-virtual call
    // ISSUE: explicit non-virtual call
    if ((levelAlertBuffs == null || (levelAlertBuffs.Count) <= 0) && (levelAlertMods == null || (levelAlertMods.Count) <= 0))
      return;
    this.levelAlertInfoData = new LevelAlertInfoData();
    this.levelAlertInfoData.Init(this.levelSht.ID, levelAlertBuffs, levelAlertMods);
  }

  public void SetLevelTower(Dictionary<int, ItemData> characterIDs)
  {
    this.levelTowerData?.Dispose();
    this.levelTowerData = new LevelTowerData(characterIDs);
    this.levelTowerData.SetTowerBuffs();
  }

  public void RefreshItemData()
  {
    this.RefreshCharacterItemData();
    this.levelTowerData?.RefreshItemData();
    this.m_levelMechaData?.RefreshItemData();
    this.levelServantData?.RefreshItemData();
    this.levelPetData?.RefreshItemData();
  }

  private void RefreshCharacterItemData()
  {
    if (this.allCharacterMap == null || this.allCharacterMap.itemDataMap0.Count <= 0)
      return;
    foreach (KeyValuePair<int, ItemData> keyValuePair in this.allCharacterMap.itemDataMap0)
    {
      int num;
      ItemData itemData;
      keyValuePair.Deconstruct(out num, out itemData);
      ItemData newData = itemData;
      if (newData != null && newData.SeqID > 0)
        GameEntry.Lua.GetBagItemData(newData.SeqID, ItemType.Frame)?.CopyData(newData);
    }
  }

  public float GetCurrentStalkerWeight()
  {
    LevelStalkerData leveLstalkerData = this.m_leveLStalkerData;
    return leveLstalkerData == null ? 0.0f : leveLstalkerData.currentStalkerWeight;
  }

  public bool ExistStalkerData() => this.m_leveLStalkerData != null;

  public void SetStalkerWeight(float weight) => this.m_leveLStalkerData?.SetStalkerWeight(weight);

  public override void Clear()
  {
    base.Clear();
    this.DisposeLevelNetDropData();
    this.DisposeLevelStalkerData();
    this.DisposeLevelAlertInfoData();
    this.levelTowerData?.Dispose();
    this.levelBuffEventData?.Dispose();
    this.levelBuffEventData = (LevelBuffEventData) null;
    this.m_levelEntityRelicData?.Dispose();
  }

  public override void PreExist()
  {
    base.PreExist();
    this.levelAlertInfoData?.Dispose();
  }

  private void DisposeLevelNetDropData()
  {
    this.m_LevelNetDropData?.Dispose();
    this.m_LevelNetDropData = (LevelNetDropData) null;
  }

  private void DisposeLevelStalkerData()
  {
    this.m_leveLStalkerData?.Dispose();
    this.m_leveLStalkerData = (LevelStalkerData) null;
  }

  private void DisposeLevelAlertInfoData()
  {
    this.levelAlertInfoData?.Dispose();
    this.levelAlertInfoData = (LevelAlertInfoData) null;
  }
}
