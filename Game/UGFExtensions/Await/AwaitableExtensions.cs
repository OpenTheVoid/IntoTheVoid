// Decompiled with JetBrains decompiler
// Type: UGFExtensions.Await.AwaitableExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Event;
using GameFramework.Resource;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UniRx.Async;
using UnityGameFramework.Runtime;

#nullable disable
namespace UGFExtensions.Await;

public static class AwaitableExtensions
{
  private static readonly Dictionary<int, UniTaskCompletionSource<Entity>> s_EntityTcs = new Dictionary<int, UniTaskCompletionSource<Entity>>();
  private static readonly Dictionary<string, UniTaskCompletionSource<bool>> s_SceneTcs = new Dictionary<string, UniTaskCompletionSource<bool>>();

  public static void SubscribeEvent()
  {
    EventComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<EventComponent>();
    component.Subscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(AwaitableExtensions.OnShowEntitySuccess));
    component.Subscribe(ShowEntityFailureEventArgs.EventId, new EventHandler<GameEventArgs>(AwaitableExtensions.OnShowEntityFailure));
    component.Subscribe(LoadSceneSuccessEventArgs.EventId, new EventHandler<GameEventArgs>(AwaitableExtensions.OnLoadSceneSuccess));
    component.Subscribe(LoadSceneFailureEventArgs.EventId, new EventHandler<GameEventArgs>(AwaitableExtensions.OnLoadSceneFailure));
  }

  public static UniTask<Entity> ShowEntityAsync(
    this EntityComponent entityComponent,
    int entityId,
    System.Type entityLogicType,
    string entityAssetName,
    string entityGroupName,
    int priority,
    object userData)
  {
    UniTaskCompletionSource<Entity> completionSource = new UniTaskCompletionSource<Entity>();
    AwaitableExtensions.s_EntityTcs.Add(entityId, completionSource);
    entityComponent.ShowEntity(entityId, entityLogicType, entityAssetName, entityGroupName, priority, userData);
    return completionSource.Task;
  }

  private static void OnShowEntitySuccess(object sender, GameEventArgs e)
  {
    ShowEntitySuccessEventArgs successEventArgs = (ShowEntitySuccessEventArgs) e;
    if (successEventArgs.EntityLogicType == typeof (CommonEntityObject))
    {
      CommonEntityData userData = (CommonEntityData) successEventArgs.UserData;
      UniTaskCompletionSource<Entity> completionSource;
      AwaitableExtensions.s_EntityTcs.TryGetValue(userData.Id, out completionSource);
      if (completionSource == null)
        return;
      completionSource.TrySetResult(successEventArgs.Entity);
      AwaitableExtensions.s_EntityTcs.Remove(userData.Id);
    }
    else
    {
      if (!(successEventArgs.EntityLogicType == typeof (BeObject)))
        return;
      BeUnit userData = (BeUnit) successEventArgs.UserData;
      UniTaskCompletionSource<Entity> completionSource;
      AwaitableExtensions.s_EntityTcs.TryGetValue(userData.UID, out completionSource);
      if (completionSource == null)
        return;
      completionSource.TrySetResult(successEventArgs.Entity);
      AwaitableExtensions.s_EntityTcs.Remove(userData.UID);
    }
  }

  private static void OnShowEntityFailure(object sender, GameEventArgs e)
  {
    ShowEntityFailureEventArgs failureEventArgs = (ShowEntityFailureEventArgs) e;
    UniTaskCompletionSource<Entity> completionSource;
    AwaitableExtensions.s_EntityTcs.TryGetValue(failureEventArgs.EntityId, out completionSource);
    if (completionSource == null)
      return;
    completionSource.TrySetException((Exception) new GameFrameworkException(failureEventArgs.ErrorMessage));
    AwaitableExtensions.s_EntityTcs.Remove(failureEventArgs.EntityId);
  }

  public static UniTask<bool> LoadSceneAsync(
    this SceneComponent sceneComponent,
    string sceneAssetName)
  {
    UniTaskCompletionSource<bool> completionSource = new UniTaskCompletionSource<bool>();
    AwaitableExtensions.s_SceneTcs.Add(sceneAssetName, completionSource);
    sceneComponent.LoadScene(sceneAssetName);
    return completionSource.Task;
  }

  private static void OnLoadSceneSuccess(object sender, GameEventArgs e)
  {
    LoadSceneSuccessEventArgs successEventArgs = (LoadSceneSuccessEventArgs) e;
    UniTaskCompletionSource<bool> completionSource;
    AwaitableExtensions.s_SceneTcs.TryGetValue(successEventArgs.SceneAssetName, out completionSource);
    if (completionSource == null)
      return;
    completionSource.TrySetResult(true);
    AwaitableExtensions.s_SceneTcs.Remove(successEventArgs.SceneAssetName);
  }

  private static void OnLoadSceneFailure(object sender, GameEventArgs e)
  {
    LoadSceneFailureEventArgs failureEventArgs = (LoadSceneFailureEventArgs) e;
    UniTaskCompletionSource<bool> completionSource;
    AwaitableExtensions.s_SceneTcs.TryGetValue(failureEventArgs.SceneAssetName, out completionSource);
    if (completionSource == null)
      return;
    completionSource.TrySetException((Exception) new GameFrameworkException(failureEventArgs.ErrorMessage));
    AwaitableExtensions.s_SceneTcs.Remove(failureEventArgs.SceneAssetName);
  }

  public static async void LoadAssetsAsync<T>(
    this ResourceComponent resourceComponent,
    string[] assetName,
    CallBack<T[]> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
    where T : UnityEngine.Object
  {
    T[] assets;
    UniTask<T>[] tasks;
    if (assetName == null)
    {
      CallBack callBack = loadAssetFailureCallbacks;
      if (callBack == null)
      {
        assets = (T[]) null;
        tasks = (UniTask<T>[]) null;
      }
      else
      {
        callBack();
        assets = (T[]) null;
        tasks = (UniTask<T>[]) null;
      }
    }
    else
    {
      assets = new T[assetName.Length];
      tasks = new UniTask<T>[assets.Length];
      for (int index = 0; index < tasks.Length; ++index)
        tasks[index] = resourceComponent.LoadAssetAsync<T>(assetName[index]);
      T[] objArray = await UniTask.WhenAll<T>(tasks);
      for (int index = 0; index < assets.Length; ++index)
        assets[index] = tasks[index].Result;
      CallBack<T[]> callBack = loadAssetSuccessCallbacks;
      if (callBack == null)
      {
        assets = (T[]) null;
        tasks = (UniTask<T>[]) null;
      }
      else
      {
        callBack(assets);
        assets = (T[]) null;
        tasks = (UniTask<T>[]) null;
      }
    }
  }

  public static async UniTask<T[]> LoadAssetsAsync<T>(
    this ResourceComponent resourceComponent,
    string[] assetName,
    string errorLog = "")
    where T : UnityEngine.Object
  {
    if (assetName == null)
      return (T[]) null;
    T[] assets = new T[assetName.Length];
    UniTask<T>[] tasks = new UniTask<T>[assets.Length];
    for (int index = 0; index < tasks.Length; ++index)
      tasks[index] = resourceComponent.LoadAssetAsync<T>(assetName[index], errorLog);
    T[] objArray = await UniTask.WhenAll<T>(tasks);
    for (int index = 0; index < assets.Length; ++index)
      assets[index] = tasks[index].Result;
    return assets;
  }

  public static UniTask<T> LoadAssetAsync<T>(
    this ResourceComponent resourceComponent,
    string assetName,
    string errorLog = "")
    where T : UnityEngine.Object
  {
    UniTaskCompletionSource<T> loadAssetTcs = new UniTaskCompletionSource<T>();
    resourceComponent.LoadAsset(assetName, typeof (T), new LoadAssetCallbacks((LoadAssetSuccessCallback) ((tempAssetName, asset, duration, userdata) =>
    {
      UniTaskCompletionSource<T> completionSource = loadAssetTcs;
      T obj = asset as T;
      if ((UnityEngine.Object) obj != (UnityEngine.Object) null)
        completionSource.TrySetResult(obj);
      else
        completionSource.TrySetException((Exception) new GameFrameworkException($"Load asset failure load type is {asset.GetType()} but asset type is {typeof (T)}."));
    }), (LoadAssetFailureCallback) ((tempAssetName, status, errorMessage, userdata) => loadAssetTcs.TrySetException((Exception) new GameFrameworkException(errorLog + errorMessage)))));
    return loadAssetTcs.Task;
  }

  public static UniTask<T> PreLoadEnemyAsync<T>(
    this ResourceComponent resourceComponent,
    string assetName)
    where T : UnityEngine.Object
  {
    UniTaskCompletionSource<T> loadAssetTcs = new UniTaskCompletionSource<T>();
    resourceComponent.LoadAsset(assetName, typeof (T), new LoadAssetCallbacks((LoadAssetSuccessCallback) ((tempAssetName, asset, duration, userdata) =>
    {
      UniTaskCompletionSource<T> completionSource = loadAssetTcs;
      loadAssetTcs = (UniTaskCompletionSource<T>) null;
      T obj = asset as T;
      if ((UnityEngine.Object) obj != (UnityEngine.Object) null)
        completionSource.TrySetResult(obj);
      else
        completionSource.TrySetException((Exception) new GameFrameworkException($"Load asset failure load type is {asset.GetType()} but asset type is {typeof (T)}."));
    }), (LoadAssetFailureCallback) ((tempAssetName, status, errorMessage, userdata) => loadAssetTcs.TrySetException((Exception) new GameFrameworkException(errorMessage)))));
    return loadAssetTcs.Task;
  }
}
