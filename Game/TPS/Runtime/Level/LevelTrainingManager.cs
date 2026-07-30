// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelTrainingManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelTrainingManager : LevelFightBase
{
  private Dictionary<int, CharaSystemAttrChangeType> unitChangeFlagDic;

  public CharaSystemAttrChangeType charaSystemAttrChangeTypeFlag { get; private set; }

  public LevelTowerData levelTowerData { get; private set; }

  public LevelTrainingManager()
  {
    this.unitChangeFlagDic = new Dictionary<int, CharaSystemAttrChangeType>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("ShowUIWindow", new Action<int>(this.OnShowUIWindow));
    this.RegisterDynamicNetEvent();
  }

  private void RegisterDynamicNetEvent()
  {
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<FrameSkillLevelUpResponse>(new MessageHandler<FrameSkillLevelUpResponse>(this.OnFrameSkillLevelUp));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<FrameSkillRefreshResponse>(new MessageHandler<FrameSkillRefreshResponse>(this.OnFrameRefresh));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<FrameSetSlotSkillResponse>(new MessageHandler<FrameSetSlotSkillResponse>(this.OnFrameSetSlotSkill));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<ModUnloadResponse>(new MessageHandler<ModUnloadResponse>(this.OnModUnload));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<ModChangeResponse>(new MessageHandler<ModChangeResponse>(this.OnModChange));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<ModSetLoadMapResponse>(new MessageHandler<ModSetLoadMapResponse>(this.OnModSetLoadMap));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<ChangeWeaponResponse>(new MessageHandler<ChangeWeaponResponse>(this.OnChangeWeapon));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<PolarizationResponse>(new MessageHandler<PolarizationResponse>(this.OnPolarization));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<ModAllUnloadResponse>(new MessageHandler<ModAllUnloadResponse>(this.OnModAllUnload));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<ModLvUpResponse>(new MessageHandler<ModLvUpResponse>(this.OnModLevelUp));
    Singleton<MsgDispatcherManager>.instance.RegisterDynamicHandler<ModFullRankWithCoreResponse>(new MessageHandler<ModFullRankWithCoreResponse>(this.OnModFullRankWithCor));
  }

  private void UnregisterDynamicNetEvent()
  {
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<FrameSkillLevelUpResponse>(new MessageHandler<FrameSkillLevelUpResponse>(this.OnFrameSkillLevelUp));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<FrameSkillRefreshResponse>(new MessageHandler<FrameSkillRefreshResponse>(this.OnFrameRefresh));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<FrameSetSlotSkillResponse>(new MessageHandler<FrameSetSlotSkillResponse>(this.OnFrameSetSlotSkill));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<ModUnloadResponse>(new MessageHandler<ModUnloadResponse>(this.OnModUnload));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<ModChangeResponse>(new MessageHandler<ModChangeResponse>(this.OnModChange));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<ModSetLoadMapResponse>(new MessageHandler<ModSetLoadMapResponse>(this.OnModSetLoadMap));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<ChangeWeaponResponse>(new MessageHandler<ChangeWeaponResponse>(this.OnChangeWeapon));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<PolarizationResponse>(new MessageHandler<PolarizationResponse>(this.OnPolarization));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<ModAllUnloadResponse>(new MessageHandler<ModAllUnloadResponse>(this.OnModAllUnload));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<ModLvUpResponse>(new MessageHandler<ModLvUpResponse>(this.OnModLevelUp));
    Singleton<MsgDispatcherManager>.instance.UnregisterDynamicHandler<ModFullRankWithCoreResponse>(new MessageHandler<ModFullRankWithCoreResponse>(this.OnModFullRankWithCor));
  }

  private void OnFrameSkillLevelUp(FrameSkillLevelUpResponse res)
  {
    this.AddCharaFlag(res.FrameSeqID, CharaSystemAttrChangeType.SkillChange);
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.SkillChange;
  }

  private void OnFrameRefresh(FrameSkillRefreshResponse res)
  {
    this.AddCharaFlag(res.FrameSeqID, CharaSystemAttrChangeType.SkillChange);
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.SkillChange;
  }

  private void OnFrameSetSlotSkill(FrameSetSlotSkillResponse res)
  {
    this.AddCharaFlag(res.FrameSeqID, CharaSystemAttrChangeType.SkillChange);
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.SkillChange;
  }

  private void OnModUnload(ModUnloadResponse res)
  {
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.ModChange;
  }

  private void OnModChange(ModChangeResponse res)
  {
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.ModChange;
  }

  private void OnModSetLoadMap(ModSetLoadMapResponse res)
  {
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.ModChange;
  }

  private void OnModAllUnload(ModAllUnloadResponse res)
  {
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.ModChange;
  }

  private void OnModLevelUp(ModLvUpResponse res)
  {
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.ModChange;
  }

  private void OnModFullRankWithCor(ModFullRankWithCoreResponse res)
  {
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.ModChange;
  }

  private void OnChangeWeapon(ChangeWeaponResponse res)
  {
    this.AddCharaFlag(res.FrameSeqID, CharaSystemAttrChangeType.WeaponChange);
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.WeaponChange;
  }

  private void OnPolarization(PolarizationResponse res)
  {
    this.charaSystemAttrChangeTypeFlag |= CharaSystemAttrChangeType.ModChange;
  }

  public void ClearTrainFlag()
  {
    this.charaSystemAttrChangeTypeFlag = CharaSystemAttrChangeType.Null;
    this.unitChangeFlagDic?.Clear();
  }

  public bool ExistFlag(CharaSystemAttrChangeType changeType, int frameSeqID = 0)
  {
    if (frameSeqID <= 0 || (this.charaSystemAttrChangeTypeFlag & CharaSystemAttrChangeType.UnitFlag) == CharaSystemAttrChangeType.Null)
      return (this.charaSystemAttrChangeTypeFlag & changeType) != 0;
    CharaSystemAttrChangeType systemAttrChangeType;
    return this.unitChangeFlagDic.TryGetValue(frameSeqID, out systemAttrChangeType) && (systemAttrChangeType & changeType) != 0;
  }

  private void AddCharaFlag(int seqID, CharaSystemAttrChangeType changeType)
  {
    CharaSystemAttrChangeType systemAttrChangeType;
    if (this.unitChangeFlagDic.TryGetValue(seqID, out systemAttrChangeType))
      this.unitChangeFlagDic[seqID] = systemAttrChangeType | changeType;
    else
      this.unitChangeFlagDic[seqID] = changeType;
  }

  private void OnShowUIWindow(int windowID)
  {
    if (windowID != LuaWindowConfig.TeamChooseWindow)
      return;
    AutoReconnectController.IsOpen = true;
  }

  public void RefreshCharacterItemData()
  {
    if (this.allCharacterMap != null && this.allCharacterMap.itemDataMap0.Count > 0)
    {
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
    this.m_levelMechaData?.RefreshItemData();
    this.levelServantData?.RefreshItemData();
    this.levelTowerData?.RefreshItemData();
  }

  public void SetLevelTower(Dictionary<int, ItemData> characterIDs)
  {
    this.levelTowerData?.Dispose();
    this.levelTowerData = new LevelTowerData(characterIDs);
    this.levelTowerData.SetTowerBuffs();
  }

  public override void Clear()
  {
    base.Clear();
    this.levelTowerData?.Dispose();
    this.levelTowerData = (LevelTowerData) null;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("ShowUIWindow", new Action<int>(this.OnShowUIWindow));
    this.UnregisterDynamicNetEvent();
  }
}
