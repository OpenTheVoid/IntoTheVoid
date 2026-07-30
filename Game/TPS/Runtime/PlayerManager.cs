// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PlayerManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Collections;
using Protos;
using System.Collections.Generic;
using TPS.Lua;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class PlayerManager : BeUnitManager<PlayerUnit, PlayerManager>
{
  public virtual void ShowPrefab(int charaID, SkillIndex skillIndex, PlayerUnit playerUnit)
  {
    if (LevelManager.InCity)
      EntityExtension.ShowCityPlayer(charaID, playerUnit);
    else
      EntityExtension.ShowBattlePlayer(charaID, playerUnit);
  }

  protected override void OnExit()
  {
    this.RemoveUpdateEvent();
    base.OnExit();
  }

  public T CreatePlayerUnit<T>(
    int networkedId,
    int excelID,
    Vector3 bornPos,
    Quaternion quaternion)
    where T : PlayerUnit, new()
  {
    T playerUnit = this.Create<T>(excelID);
    playerUnit.BornPos = bornPos;
    playerUnit.ExcelID = excelID;
    playerUnit.NetworkedId = networkedId;
    if (quaternion != new Quaternion())
      playerUnit.BornQuaternion = quaternion;
    return playerUnit;
  }

  protected override void LateUpdate(float timer)
  {
    List<int> deadUnit = this.GetDeadUnit();
    IReadOnlyList<PlayerUnit> allUnit = this.GetAllUnit();
    int count = ((IReadOnlyCollection<PlayerUnit>) allUnit).Count;
    List<float> deadUnitTimer = this.GetDeadUnitTimer();
    for (int index = 0; index < count; ++index)
    {
      PlayerUnit playerUnit = allUnit[index];
      if (playerUnit != null && playerUnit.IsDead && !playerUnit.IsDemiDead && !deadUnit.Contains(playerUnit.UID))
      {
        playerUnit.DeadProgress();
        deadUnit.Add(playerUnit.UID);
        deadUnitTimer.Add(playerUnit.GetDestroyTimer());
      }
    }
    for (int index = 0; index < count; ++index)
    {
      PlayerUnit playerUnit = allUnit[index];
      if (playerUnit != null && deadUnit.Contains(playerUnit.UID) && !playerUnit.IsDead)
        deadUnit.Remove(playerUnit.UID);
    }
    base.LateUpdate(timer);
  }

  public Dictionary<int, string> GetNetworkedColors(
    MapField<int, FrameColor> frameColors,
    ref Dictionary<int, int> servantColors)
  {
    if (frameColors == null)
      return (Dictionary<int, string>) null;
    Dictionary<int, string> networkedColors = new Dictionary<int, string>(frameColors.Keys.Count);
    foreach (KeyValuePair<int, FrameColor> frameColor in frameColors)
    {
      if (frameColor.Value.CurrentColor != "")
        networkedColors.Add(frameColor.Key, frameColor.Value.CurrentColor);
      if (frameColor.Value.GreatColor != 0)
        servantColors.Add(frameColor.Key, frameColor.Value.GreatColor);
    }
    return networkedColors;
  }

  public Dictionary<int, int> GetNetworkedAccessory(
    MapField<int, int> frameAccessory,
    MapField<int, AccessoryColor> accessoryColorInfos,
    ref Dictionary<CommonAccessoryType, NetworkAccessoryData> networkedAccessory)
  {
    if (frameAccessory == null)
      return (Dictionary<int, int>) null;
    networkedAccessory.Clear();
    Dictionary<int, int> networkedAccessory1 = new Dictionary<int, int>(frameAccessory.Keys.Count);
    foreach (KeyValuePair<int, int> keyValuePair in frameAccessory)
    {
      FrameCommonAccessorySht commonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(keyValuePair.Value);
      if (commonAccessorySht != null)
      {
        AccessoryColor accessoryColor;
        accessoryColorInfos.TryGetValue(keyValuePair.Value, out accessoryColor);
        this.SetCommonAccessoryInfo(networkedAccessory, keyValuePair, accessoryColor, commonAccessorySht.CommonAccessoryType);
      }
      else
        networkedAccessory1.Add(keyValuePair.Key, keyValuePair.Value);
    }
    return networkedAccessory1;
  }

  private void SetCommonAccessoryInfo(
    Dictionary<CommonAccessoryType, NetworkAccessoryData> networkedAccessory,
    KeyValuePair<int, int> value,
    AccessoryColor accessoryColor,
    CommonAccessoryType type)
  {
    MapField<int, FrameColor> colorInfos = accessoryColor?.ColorInfos;
    int count = colorInfos != null ? colorInfos.Count : 0;
    NetworkAccessoryData networkAccessoryData = new NetworkAccessoryData()
    {
      AccessoryID = value.Value,
      Colors = new Dictionary<int, string>(count),
      ServantColors = new Dictionary<int, int>(count)
    };
    if (count > 0)
    {
      foreach (KeyValuePair<int, FrameColor> keyValuePair in colorInfos)
      {
        if (keyValuePair.Value.CurrentColor != "")
          networkAccessoryData.Colors.Add(keyValuePair.Key, keyValuePair.Value.CurrentColor);
        if (keyValuePair.Value.GreatColor != 0)
          networkAccessoryData.ServantColors.Add(keyValuePair.Key, keyValuePair.Value.GreatColor);
      }
    }
    networkedAccessory.Add(type, networkAccessoryData);
  }

  public bool DictionaryEqual<TKey, TValue>(
    Dictionary<TKey, TValue> dict1,
    Dictionary<TKey, TValue> dict2)
  {
    if (dict1 == dict2)
      return true;
    if (dict1 == null || dict2 == null || dict1.Count != dict2.Count)
      return false;
    foreach (KeyValuePair<TKey, TValue> keyValuePair in dict1)
    {
      TValue obj;
      if (!dict2.TryGetValue(keyValuePair.Key, out obj) || !obj.Equals((object) keyValuePair.Value))
        return false;
    }
    return true;
  }
}
