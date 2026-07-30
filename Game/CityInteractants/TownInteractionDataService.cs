// Decompiled with JetBrains decompiler
// Type: CityInteractants.TownInteractionDataService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CityInteractants;

public class TownInteractionDataService : Singleton<TownInteractionDataService>
{
  public const int CharacterInteractID = 20100001;
  private List<int> _activeNPCList;

  public TownInteractionAsset GetAsset(LevelSht levelSht = null)
  {
    return Singleton<TownInteractionAssetLoader>.instance.GetAsset(levelSht);
  }

  public int GetMaxInteractionCount(LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    return !((Object) asset != (Object) null) ? 0 : asset.maxInteractionCount;
  }

  public int GetTownID(LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    return !((Object) asset != (Object) null) ? 0 : asset.townID;
  }

  public List<int> GetActiveNPCList(LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    if ((Object) asset == (Object) null)
      return (List<int>) null;
    if (this._activeNPCList == null)
      this._activeNPCList = new List<int>();
    this._activeNPCList.Clear();
    if (asset.interactionPosDataList == null)
      return this._activeNPCList;
    foreach (KeyValuePair<int, TownInteractionAsset.InteractionPosData> interactionPosData in asset.interactionPosDataList)
    {
      if (Singleton<NPCStateDataService>.instance.interactionAllMap.ContainsKey(interactionPosData.Key))
        this._activeNPCList.Add(interactionPosData.Key);
    }
    return this._activeNPCList;
  }

  public Dictionary<int, NPCStateData> GetFixNPCs()
  {
    return Singleton<NPCStateDataService>.instance.interactionFixMap;
  }

  public Dictionary<int, NPCStateData> GetRandomNPCs()
  {
    return Singleton<NPCStateDataService>.instance.interactionRandomMap;
  }

  public Dictionary<int, NPCStateData> GetAllActiveNPCs()
  {
    return Singleton<NPCStateDataService>.instance.interactionAllMap;
  }

  public bool HasInteractionPos(int interactionLevelID, LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    return !((Object) asset == (Object) null) && asset.interactionPosDataList != null && asset.interactionPosDataList.ContainsKey(interactionLevelID);
  }

  public int GetFixPosCount(int interactionLevelID, LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    TownInteractionAsset.InteractionPosData interactionPosData;
    return (Object) asset == (Object) null || asset.interactionPosDataList == null || !asset.interactionPosDataList.TryGetValue(interactionLevelID, out interactionPosData) || interactionPosData?.fixPosList == null ? 0 : interactionPosData.fixPosList.Count;
  }

  public int GetRandomPosCount(int interactionLevelID, LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    TownInteractionAsset.InteractionPosData interactionPosData;
    return (Object) asset == (Object) null || asset.interactionPosDataList == null || !asset.interactionPosDataList.TryGetValue(interactionLevelID, out interactionPosData) || interactionPosData?.randomPosList == null ? 0 : interactionPosData.randomPosList.Count;
  }

  public TownInteractionAsset.PosData GetFixPosData(
    int interactionLevelID,
    int index,
    LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    if ((Object) asset == (Object) null || asset.interactionPosDataList == null)
      return (TownInteractionAsset.PosData) null;
    TownInteractionAsset.InteractionPosData interactionPosData;
    return asset.interactionPosDataList.TryGetValue(interactionLevelID, out interactionPosData) && interactionPosData?.fixPosList != null && index >= 0 && index < interactionPosData.fixPosList.Count ? interactionPosData.fixPosList[index] : (TownInteractionAsset.PosData) null;
  }

  public TownInteractionAsset.PosData GetRandomPosData(
    int interactionLevelID,
    int randomIndex = -1,
    LevelSht levelSht = null)
  {
    TownInteractionAsset asset = this.GetAsset(levelSht);
    if ((Object) asset == (Object) null || asset.interactionPosDataList == null)
      return (TownInteractionAsset.PosData) null;
    TownInteractionAsset.InteractionPosData interactionPosData;
    if (asset.interactionPosDataList.TryGetValue(interactionLevelID, out interactionPosData) && interactionPosData?.randomPosList != null && interactionPosData.randomPosList.Count > 0)
    {
      int index = randomIndex >= 0 ? randomIndex : Random.Range(0, interactionPosData.randomPosList.Count);
      if (index >= 0 && index < interactionPosData.randomPosList.Count)
        return interactionPosData.randomPosList[index];
    }
    return (TownInteractionAsset.PosData) null;
  }

  public bool FindTransforms(
    Transform rootTransform,
    TownInteractionAsset.PosData assetPosData,
    int interactionLevelID,
    int townID,
    out Transform spawnPoint,
    out Transform teleportPoint)
  {
    spawnPoint = (Transform) null;
    teleportPoint = (Transform) null;
    if ((Object) rootTransform == (Object) null)
      return false;
    if (!string.IsNullOrEmpty(assetPosData.spawnPos))
      spawnPoint = rootTransform.Find(assetPosData.spawnPos);
    if (!string.IsNullOrEmpty(assetPosData.teleportPos))
      teleportPoint = rootTransform.Find(assetPosData.teleportPos);
    if (!((Object) spawnPoint == (Object) null))
      return true;
    LogManager.LogError($"@城镇, 当前城镇ID:{townID} 没有找到交互物:{interactionLevelID} 的位置配置>>>>>>>>>>>>>>>>>>>");
    return false;
  }

  public bool GetFixPosTransform(
    Transform rootTransform,
    int interactionLevelID,
    int index,
    LevelSht levelSht,
    out Transform spawnPoint,
    out Transform teleportPoint)
  {
    spawnPoint = (Transform) null;
    teleportPoint = (Transform) null;
    TownInteractionAsset asset = this.GetAsset(levelSht);
    if ((Object) asset == (Object) null)
      return false;
    TownInteractionAsset.PosData fixPosData = this.GetFixPosData(interactionLevelID, index, levelSht);
    return fixPosData != null && this.FindTransforms(rootTransform, fixPosData, interactionLevelID, asset.townID, out spawnPoint, out teleportPoint);
  }

  public bool GetRandomPosTransform(
    Transform rootTransform,
    int interactionLevelID,
    out Transform spawnPoint,
    out Transform teleportPoint,
    int randomIndex = -1,
    LevelSht levelSht = null)
  {
    spawnPoint = (Transform) null;
    teleportPoint = (Transform) null;
    TownInteractionAsset asset = this.GetAsset(levelSht);
    if ((Object) asset == (Object) null)
      return false;
    TownInteractionAsset.PosData randomPosData = this.GetRandomPosData(interactionLevelID, randomIndex, levelSht);
    return randomPosData != null && this.FindTransforms(rootTransform, randomPosData, interactionLevelID, asset.townID, out spawnPoint, out teleportPoint);
  }
}
