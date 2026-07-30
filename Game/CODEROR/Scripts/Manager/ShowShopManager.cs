// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.ShowShopManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Manager;

public class ShowShopManager : BaseDisplayManager<ShopDisplayEntityData, int>
{
  private int _currentDisplayedKey;
  private BaseDisplayManager<ShopDisplayEntityData, int>.LoadRequestByID _loadRequestByID;

  protected override float CacheExpireTime => 120f;

  protected override int MaxCacheCount => 5;

  public ShowShopManager() => this.Initialize();

  public void LoadShopDisplayByID(
    int resID,
    string resPath,
    Action onLoadBefore,
    Action<ShopDisplayEntityData> onLoaded,
    Action<string> onError = null,
    Action<GameObject> callBack = null)
  {
    ShowShopManager.ShopLoadRequestByID shopLoadRequestById = new ShowShopManager.ShopLoadRequestByID();
    shopLoadRequestById.Key = resID;
    shopLoadRequestById.ResPath = resPath;
    shopLoadRequestById.OnLoadedBefore = onLoadBefore;
    shopLoadRequestById.OnLoaded = onLoaded;
    shopLoadRequestById.OnError = onError;
    shopLoadRequestById.CallBack = callBack;
    this.LoadQueue.Enqueue((BaseDisplayManager<ShopDisplayEntityData, int>.LoadRequestByID) shopLoadRequestById);
    if (this.IsProcessingQueue)
      return;
    this.ProcessLoadQueue();
  }

  protected override async UniTask ProcessLoadQueue()
  {
    ShowShopManager manager = this;
    if (manager.IsProcessingQueue || manager.LoadQueue.Count == 0)
      return;
    manager.IsProcessingQueue = true;
    try
    {
      ShowShopManager.ShopLoadRequestByID currentRequest = (ShowShopManager.ShopLoadRequestByID) null;
      while (manager.LoadQueue.Count > 0)
      {
        BaseDisplayManager<ShopDisplayEntityData, int>.LoadRequestByID loadRequestById = manager.LoadQueue.Dequeue();
        if (manager.LoadQueue.Count > 0)
        {
          Action<string> onError = loadRequestById.OnError;
          if (onError != null)
            onError("Cancelled due to newer request");
        }
        else
        {
          currentRequest = loadRequestById as ShowShopManager.ShopLoadRequestByID;
          manager._loadRequestByID = (BaseDisplayManager<ShopDisplayEntityData, int>.LoadRequestByID) currentRequest;
          break;
        }
      }
      if (currentRequest != null)
      {
        try
        {
          Action onLoadedBefore = currentRequest.OnLoadedBefore;
          if (onLoadedBefore != null)
            onLoadedBefore();
          currentRequest.InitData(manager);
          currentRequest.Data.StartLoad();
          await manager.WaitForTimelineLoadComplete(currentRequest.Data, currentRequest.OnLoaded, currentRequest.OnError);
        }
        catch (Exception ex)
        {
          LogManager.LogError($"Error loading shopDisplay: {ex.Message} \n {ex.StackTrace}");
          Action<string> onError = currentRequest.OnError;
          if (onError != null)
            onError(ex.Message);
        }
      }
      currentRequest = (ShowShopManager.ShopLoadRequestByID) null;
    }
    finally
    {
      manager.IsProcessingQueue = false;
      manager._loadRequestByID = (BaseDisplayManager<ShopDisplayEntityData, int>.LoadRequestByID) null;
      if (manager.LoadQueue.Count > 0)
        manager.ProcessLoadQueue();
    }
  }

  private async UniTask WaitForTimelineLoadComplete(
    ShopDisplayEntityData shopDisplayData,
    Action<ShopDisplayEntityData> onLoaded,
    Action<string> onError)
  {
    ShowShopManager showShopManager = this;
    if (shopDisplayData == null)
    {
      Action<string> action = onError;
      if (action == null)
        return;
      action("ShopDisplayData is null");
    }
    else
    {
      float elapsed = 0.0f;
      bool isCompleted = false;
      float startTime = Time.time;
      while ((double) Time.time - (double) startTime < 10.0)
      {
        if ((bool) (UnityEngine.Object) shopDisplayData.GetBeObject && shopDisplayData.IsLoadingComplete)
        {
          if (isCompleted)
            return;
          isCompleted = true;
          if (showShopManager.LastAccessTime.ContainsKey(shopDisplayData.ResID))
            showShopManager.LastAccessTime[shopDisplayData.ResID] = Time.time;
          onLoaded(shopDisplayData);
          return;
        }
        if (shopDisplayData.IsLoadingCancel || shopDisplayData.IsDispose)
          return;
        await UniTask.Delay(TimeSpan.FromSeconds(0.0099999997764825821));
        elapsed += 0.01f;
      }
      if (isCompleted)
        return;
      string str = $"ShopDisplay {shopDisplayData.ResID}_{shopDisplayData.ResPath} load timeout after {(ValueType) 10f} seconds";
      Action<string> action = onError;
      if (action == null)
        return;
      action(str);
    }
  }

  public ShopDisplayEntityData GetOrCreateData(
    int resID,
    string resPath,
    Action<GameObject> callBack = null)
  {
    ShopDisplayEntityData data;
    if (this.DataPool.TryGetValue(resID, out data))
    {
      data.SetLoadData(resID, resPath, callBack);
      this.ReferenceCount[resID] = CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this.ReferenceCount, resID, 0) + 1;
      this.LastAccessTime[resID] = Time.time;
    }
    else
    {
      data = this.CreateData(resID);
      data.SetLoadData(resID, resPath, callBack);
      this.DataPool[resID] = data;
      this.ReferenceCount[resID] = 1;
      this.LastAccessTime[resID] = Time.time;
    }
    return data;
  }

  protected override ShopDisplayEntityData CreateData(int resID) => new ShopDisplayEntityData();

  protected override void ClearData(ShopDisplayEntityData data)
  {
    this.IsProcessingQueue = false;
    data?.Recycle();
  }

  public override void ClearAll()
  {
    base.ClearAll();
    this.ReleaseCurrentRequest();
  }

  private void ReleaseCurrentRequest()
  {
    if (this._loadRequestByID != null && this._loadRequestByID.Data != null && !this._loadRequestByID.Data.IsLoadingComplete)
      this._loadRequestByID.Data.Recycle();
    this._loadRequestByID = (BaseDisplayManager<ShopDisplayEntityData, int>.LoadRequestByID) null;
  }

  public int GetCurrentDisplayedItem() => this._currentDisplayedKey;

  public bool IsItemDisplayed(int key) => this._currentDisplayedKey == key;

  public class ShopLoadRequestByID : BaseDisplayManager<ShopDisplayEntityData, int>.LoadRequestByID
  {
    public void InitData(ShowShopManager manager)
    {
      this.Data = manager.GetOrCreateData(this.Key, this.ResPath, this.CallBack);
    }
  }
}
