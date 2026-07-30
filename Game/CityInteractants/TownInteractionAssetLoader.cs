// Decompiled with JetBrains decompiler
// Type: CityInteractants.TownInteractionAssetLoader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CityInteractants;

public class TownInteractionAssetLoader : Singleton<TownInteractionAssetLoader>
{
  private readonly Dictionary<int, TownInteractionAsset> _assetCache = new Dictionary<int, TownInteractionAsset>();

  public TownInteractionAsset GetAsset(LevelSht levelSht = null)
  {
    if (levelSht == null)
    {
      levelSht = Singleton<LevelManager>.instance.levelSht;
      if (levelSht == null)
      {
        LogManager.LogError("@TownInteractionAssetLoader, levelSht为空");
        return (TownInteractionAsset) null;
      }
    }
    int townInteractionData = levelSht.TownInteractionData;
    return townInteractionData <= 0 ? (TownInteractionAsset) null : this.GetOrLoadAsset(townInteractionData);
  }

  public TownInteractionAsset GetOrLoadAsset(int assetID)
  {
    if (assetID <= 0)
      return (TownInteractionAsset) null;
    TownInteractionAsset orLoadAsset1;
    if (this._assetCache.TryGetValue(assetID, out orLoadAsset1))
      return orLoadAsset1;
    TownInteractionAsset orLoadAsset2 = this.LoadAsset(assetID);
    if (orLoadAsset2 != null)
      this._assetCache[assetID] = orLoadAsset2;
    return orLoadAsset2;
  }

  private TownInteractionAsset LoadAsset(int assetID)
  {
    string empty = string.Empty;
    if (!ResourceSheetMananger.GetPath(assetID, ref empty))
    {
      LogManager.LogError($"@TownInteractionAssetLoader, 无法找到资源路径, ID:{assetID}");
      return (TownInteractionAsset) null;
    }
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset(empty);
    if (string.IsNullOrEmpty(scriptableObjectAsset))
    {
      LogManager.LogError($"@TownInteractionAssetLoader, 资源路径为空, ID:{assetID}, Name:{empty}");
      return (TownInteractionAsset) null;
    }
    TownInteractionAsset interactionAsset = ResourceManager.LoadAssetSync<TownInteractionAsset>(scriptableObjectAsset);
    if (!((Object) interactionAsset == (Object) null))
      return interactionAsset;
    LogManager.LogError("@TownInteractionAssetLoader, 加载的资源为空, Path:" + scriptableObjectAsset);
    return interactionAsset;
  }

  public void ClearCache(int assetID) => this._assetCache.Remove(assetID);

  public void ClearAllCache() => this._assetCache.Clear();

  public void PreloadAsset(int assetID)
  {
    if (assetID <= 0 || this._assetCache.ContainsKey(assetID))
      return;
    this.GetOrLoadAsset(assetID);
  }
}
