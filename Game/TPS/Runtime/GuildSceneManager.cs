// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GuildSceneManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using CODEROR.Scripts.Decorate;
using Protos;
using System;
using System.Collections.Generic;
using TapSDK.Core.Internal.Utils;
using TPS.Lua;
using TPS.RunTime.Quest;
using TPS.Utility;
using TPSData;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime;

public class GuildSceneManager : Singleton<GuildSceneManager>
{
  private readonly int _guildLevelID = 43400331;
  private int _state;
  private GuildCommonSht _guildCommonSht = Singleton<ExcelDataLoader>.instance.Get<GuildCommonSht>(23000000);
  private Dictionary<int, GuildRepairInfo> _guildRepairInfos;
  private int _selfType;

  public int SelGuildRoomID { set; get; }

  public int GuildLevel { set; get; }

  public bool IsGuildScene() => this._guildLevelID == Singleton<LevelManager>.instance.levelID;

  public void SendEnterGuildScene(int state)
  {
    this._state = state;
    if (this.IsGuildScene())
      this.EnterGuildSceneHandle();
    else
      Singleton<LevelManager>.instance.EnterNewLevel(this._guildLevelID, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (Dictionary<int, ItemData>) null, (PetItemData) null);
  }

  public void EnterGuildSceneHandle()
  {
    switch (this._state)
    {
      case 1:
        this.TransferInfo(this._guildCommonSht.StorageTelLocation, this._guildCommonSht.StorageTelRotation);
        GameEntry.Lua.OpenUIWindow(LuaWindowConfig.GuildStorageWindow);
        break;
      case 2:
        this.TransferInfo(this._guildCommonSht.DonateTelLocation, this._guildCommonSht.DonateTelRotation);
        GameEntry.Lua.OpenUIWindow(LuaWindowConfig.GuildDonateWindow);
        break;
    }
    this.SetInteractionState();
    this._state = 0;
  }

  public void ChangeGuildSelfType(int type) => this._selfType = type;

  public bool CheckGuildInteract(BeUnit beUnit)
  {
    if (this.IsGuildScene() && beUnit is EntityUnit entityUnit)
    {
      InteractiveUnit linkInteractiveUnit = entityUnit.linkInteractiveUnit;
      if (linkInteractiveUnit != null && (bool) (UnityEngine.Object) linkInteractiveUnit.beObject)
      {
        if ((bool) (UnityEngine.Object) linkInteractiveUnit.beObject.GetComponent<DecorateFurniture>())
          return this._selfType != 4;
        if (linkInteractiveUnit.InteractionLevelSht != null && linkInteractiveUnit.InteractionLevelSht.LinkGuildRoom != 0)
          return this._selfType <= 2;
      }
    }
    return true;
  }

  public void SetGuildRepairInfos(GuildRepairInfo[] guildRepairInfos)
  {
    if (this._guildRepairInfos == null)
      this._guildRepairInfos = new Dictionary<int, GuildRepairInfo>(guildRepairInfos.Length);
    else
      this._guildRepairInfos.Clear();
    if (guildRepairInfos == null)
      return;
    int index = 0;
    for (int length = guildRepairInfos.Length; index < length; ++index)
      this._guildRepairInfos.Add(guildRepairInfos[index].Id, guildRepairInfos[index]);
  }

  public void AddGuildRepairInfo(GuildRepairInfo guildRepairInfo)
  {
    if (this._guildRepairInfos == null)
      this._guildRepairInfos = new Dictionary<int, GuildRepairInfo>();
    if (guildRepairInfo == null)
      return;
    if (this._guildRepairInfos.ContainsKey(guildRepairInfo.Id))
      this._guildRepairInfos[guildRepairInfo.Id] = guildRepairInfo;
    else
      this._guildRepairInfos.Add(guildRepairInfo.Id, guildRepairInfo);
    this.SetInteractionState();
  }

  public GuildRepairType GetGuildRepairType(int guildRepairID)
  {
    GuildRoomSht guildRoomSht = Singleton<ExcelDataLoader>.instance.Get<GuildRoomSht>(guildRepairID);
    int maxLevel = guildRoomSht.MaxLevel;
    GuildRepairInfo guildRepairInfo;
    if (this._guildRepairInfos == null || !this._guildRepairInfos.TryGetValue(guildRepairID, out guildRepairInfo))
      return maxLevel <= 1 ? (guildRoomSht.RepairTime != 0 ? GuildRepairType.UnRepaired : GuildRepairType.FullLevel) : (guildRoomSht.RepairTime != 0 ? GuildRepairType.UnRepaired : GuildRepairType.NotUpgraded);
    if (guildRepairInfo.Level >= maxLevel)
      return GuildRepairType.FullLevel;
    long repairedTime = guildRepairInfo.RepairedTime;
    if (repairedTime == 0L)
      return guildRepairInfo.Level != 0 ? GuildRepairType.NotUpgraded : GuildRepairType.UnRepaired;
    long num = DateUtility.ConvertDataTimeLong();
    return repairedTime <= num ? (guildRepairInfo.Level + 1 < maxLevel ? GuildRepairType.NotUpgraded : GuildRepairType.FullLevel) : (guildRepairInfo.Level != 0 ? GuildRepairType.BeUpgraded : GuildRepairType.BeUnderRepair);
  }

  public int GetGuildRepairLevel(int guildRepairID, GuildRoomSht guildRepairSht)
  {
    GuildRepairInfo guildRepairInfo;
    if (this._guildRepairInfos != null && this._guildRepairInfos.TryGetValue(guildRepairID, out guildRepairInfo))
    {
      int level = guildRepairInfo.Level;
      if (guildRepairInfo.RepairedTime != 0L && guildRepairInfo.RepairedTime <= DateUtility.ConvertDataTimeLong() && level != guildRepairSht.MaxLevel)
        ++level;
      return level;
    }
    return guildRepairSht.RepairTime == 0 ? 1 : 0;
  }

  public int GetGuildGeneratorLevel()
  {
    int guildGeneratorLevel = 0;
    List<GuildRoomSht> list = Singleton<ExcelDataLoader>.instance.GetList<GuildRoomSht>();
    int index = 0;
    for (int count = list.Count; index < count; ++index)
    {
      GuildRoomSht guildRepairSht = list[index];
      if (guildRepairSht.ContentGroup != null && guildRepairSht.GenerateEnergy.Length != 0 && guildRepairSht.GenerateEnergy[0] != 0)
      {
        int guildRepairLevel = this.GetGuildRepairLevel(guildRepairSht.ID, guildRepairSht);
        if (guildRepairLevel > guildGeneratorLevel)
          guildGeneratorLevel = guildRepairLevel;
      }
    }
    return guildGeneratorLevel;
  }

  public float[] GetRepairRate(int guildRepairID)
  {
    float[] repairRate = new float[2];
    GuildRepairInfo guildRepairInfo;
    if (!this._guildRepairInfos.TryGetValue(guildRepairID, out guildRepairInfo))
      return repairRate;
    GuildRoomSht guildRepairSht = Singleton<ExcelDataLoader>.instance.Get<GuildRoomSht>(guildRepairID);
    if (guildRepairSht == null)
      return repairRate;
    long num1 = DateUtility.ConvertDataTimeLong();
    int levelTime = this.GetLevelTime(guildRepairInfo.Level, guildRepairSht);
    long num2 = guildRepairInfo.RepairedTime - num1;
    float num3 = (float) (1.0 - (double) num2 / ((double) levelTime * 60.0));
    repairRate[0] = (float) Math.Round((double) num3 * 100.0, 1);
    repairRate[1] = (float) Math.Round((double) num2 / 3600.0, 1);
    return repairRate;
  }

  private int GetLevelTime(int lv, GuildRoomSht guildRepairSht)
  {
    switch (lv)
    {
      case 1:
        return guildRepairSht.UpgradeTime2;
      case 2:
        return guildRepairSht.UpgradeTime3;
      case 3:
        return guildRepairSht.UpgradeTime4;
      case 4:
        return guildRepairSht.UpgradeTime5;
      default:
        return guildRepairSht.RepairTime;
    }
  }

  public bool HasRepairInfo(int guildRepairID)
  {
    GuildRepairInfo guildRepairInfo;
    return !this._guildRepairInfos.TryGetValue(guildRepairID, out guildRepairInfo) || guildRepairInfo.RepairedTime == 0L;
  }

  public void SetInteractionState()
  {
    if (!this.IsGuildScene())
      return;
    int level = 0;
    List<GuildRoomSht> list = Singleton<ExcelDataLoader>.instance.GetList<GuildRoomSht>();
    int index1 = 0;
    for (int count = list.Count; index1 < count; ++index1)
    {
      GuildRoomSht guildRepairSht = list[index1];
      if (guildRepairSht.ContentGroup != null)
      {
        if (guildRepairSht.GenerateEnergy.Length == 0 || guildRepairSht.GenerateEnergy[0] == 0)
        {
          int guildRepairLevel = this.GetGuildRepairLevel(guildRepairSht.ID, guildRepairSht);
          if (guildRepairLevel > level)
            level = guildRepairLevel;
        }
        int index2 = 0;
        for (int length = guildRepairSht.ContentGroup.Length; index2 < length; ++index2)
        {
          int interactionLevelID = guildRepairSht.ContentGroup[index2];
          if (interactionLevelID != 0)
            this.SetSingleInteractionState(interactionLevelID);
        }
      }
    }
    QuestEvent.GuildGeneratorLevel(level);
  }

  private void SetSingleInteractionState(int interactionLevelID)
  {
    InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.instance.Get<InteractionLevelSht>(interactionLevelID);
    if (interactionLevelSht == null || interactionLevelSht.LinkGuildRoom == 0)
      return;
    GuildRoomSht guildRoomSht = Singleton<ExcelDataLoader>.instance.Get<GuildRoomSht>(interactionLevelSht.LinkGuildRoom);
    if (guildRoomSht == null || guildRoomSht.IntereactorState == null || guildRoomSht.IntereactorState.Length < 5)
      return;
    GuildRepairType guildRepairType = this.GetGuildRepairType(guildRoomSht.ID);
    int num = guildRoomSht.IntereactorState[(int) guildRepairType];
    InteractionState interactionState = new InteractionState();
    interactionState.InteractionID = interactionLevelID;
    if (guildRepairType != GuildRepairType.FullLevel || !guildRoomSht.MaxLevelDeleteState)
      interactionState.StateIDList.Add(num);
    Singleton<NPCStateDataService>.instance.InteractionStateChangeResponse(interactionState);
  }

  private void TransferInfo(int[] pos, int[] rot)
  {
    float num = 1f / 1000f;
    Vector3 position = new Vector3((float) pos[0] * num, (float) pos[1] * num, (float) pos[2] * num);
    Quaternion rotation = Quaternion.Euler(new Vector3((float) rot[0] * num, (float) rot[1] * num, (float) rot[2] * num));
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return;
    characterObj.CharacterLocomotion.SetPositionAndRotation(position, rotation, false, false);
  }

  public string GetSdkAvatar() => "";

  public async void SetIconTexture(RawImage rawImage, string iconAvatar)
  {
    if (string.IsNullOrEmpty(iconAvatar))
      return;
    Texture userAvatar = (Texture) null;
    try
    {
      userAvatar = await ImageUtils.LoadImage(iconAvatar, 30, true);
    }
    finally
    {
      int num = 0;
      if (num < 0 && (UnityEngine.Object) userAvatar != (UnityEngine.Object) null && (UnityEngine.Object) rawImage != (UnityEngine.Object) null)
        rawImage.texture = userAvatar;
    }
    userAvatar = (Texture) null;
  }
}
