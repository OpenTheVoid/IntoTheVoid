// Decompiled with JetBrains decompiler
// Type: TPS.UI.TimelineBindingManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using System;
using System.Collections.Generic;
using System.Threading;
using UniRx.Async;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.UI;

public class TimelineBindingManager : IDisposable
{
  private ShopDisplayEntityObject _shopDisplayEntityObject;
  private TimelineBindingInfo _timelineBindingInfo;
  private TimelineResourceLoader _resourceLoader;
  private TimelinePrefabProcessor _prefabProcessor;
  private bool _isDisposed;
  private CancellationTokenSource _cancellationTokenSource;
  public bool IsLoaded;
  public bool IsSuccess;

  public void Initialize(ShopDisplayEntityObject shopDisplayEntityObject)
  {
    this._shopDisplayEntityObject = shopDisplayEntityObject;
    this._timelineBindingInfo = shopDisplayEntityObject.timelineBindingInfo;
    this._resourceLoader = new TimelineResourceLoader();
    this._prefabProcessor = new TimelinePrefabProcessor();
    this._cancellationTokenSource = new CancellationTokenSource();
    this._isDisposed = false;
    this.IsSuccess = false;
    this.IsLoaded = false;
  }

  public void LoadResource(Action onSuccess, Action<Exception> onFailure, Action onCancel = null)
  {
    UniRx.Async.UniTaskExtensions.Forget(this.LoadResourceAsync(onSuccess, onFailure, onCancel, this._cancellationTokenSource.Token));
  }

  private async UniTask LoadResourceAsync(
    Action onSuccess,
    Action<Exception> onFailure,
    Action onCancel,
    CancellationToken cancellationToken)
  {
    if (!(bool) (UnityEngine.Object) this._timelineBindingInfo)
    {
      Action action = onSuccess;
      if (action == null)
        return;
      action();
    }
    else
    {
      try
      {
        cancellationToken.ThrowIfCancellationRequested();
        List<TimelineBindingInfo.PrefabInfo> prefabInfos = this._timelineBindingInfo.GetPrefabInfos();
        Dictionary<string, Entity> loadedPrefabs = await this._resourceLoader.LoadPrefabsAsync(prefabInfos, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        List<TimelineBindingInfo.WeaponPrefabInfo> weaponPrefabInfos = this._timelineBindingInfo.GetWeaponPrefabInfos();
        Dictionary<string, Entity> loadedEntities = await this._resourceLoader.LoadWeaponPrefabsAsync(weaponPrefabInfos, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        Transform transform = this._shopDisplayEntityObject.transform;
        this._prefabProcessor.ProcessPrefabs(loadedPrefabs, prefabInfos, transform);
        cancellationToken.ThrowIfCancellationRequested();
        this._prefabProcessor.ProcessWeaponPrefabs(loadedEntities, weaponPrefabInfos, transform);
        cancellationToken.ThrowIfCancellationRequested();
        await this._prefabProcessor.ProcessTimelineBindings(this._timelineBindingInfo.GetTimelineInfos(), transform, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        this.IsSuccess = true;
        Action action = onSuccess;
        if (action != null)
          action();
        prefabInfos = (List<TimelineBindingInfo.PrefabInfo>) null;
        loadedPrefabs = (Dictionary<string, Entity>) null;
        weaponPrefabInfos = (List<TimelineBindingInfo.WeaponPrefabInfo>) null;
      }
      catch (OperationCanceledException ex)
      {
        this.IsSuccess = false;
        this.CleanupResources();
        Action action = onCancel;
        if (action == null)
          return;
        action();
      }
      catch (Exception ex)
      {
        this.IsSuccess = false;
        this.CleanupResources();
        Action<Exception> action = onFailure;
        if (action == null)
          return;
        action(ex);
      }
      finally
      {
        this.IsLoaded = true;
      }
    }
  }

  public GameObject GetInstance(string nodeName) => this._prefabProcessor?.GetInstance(nodeName);

  public void CleanupResources()
  {
    this._cancellationTokenSource?.Cancel();
    this._resourceLoader?.CleanupResources();
    this._prefabProcessor?.Reset();
  }

  public void ResetLightmapData()
  {
    if (this._resourceLoader == null || !(bool) (UnityEngine.Object) this._resourceLoader.LightmapData)
      return;
    this._resourceLoader.LightmapData.ReActive();
  }

  public void Recycle()
  {
    this.IsLoaded = false;
    this.IsSuccess = false;
    this.CleanupResources();
  }

  public void Dispose()
  {
    if (this._isDisposed)
      return;
    this._cancellationTokenSource?.Cancel();
    this._cancellationTokenSource?.Dispose();
    this._cancellationTokenSource = (CancellationTokenSource) null;
    this._resourceLoader?.Dispose();
    this._prefabProcessor = (TimelinePrefabProcessor) null;
    this._isDisposed = true;
    this.IsLoaded = false;
    this.IsSuccess = false;
  }
}
