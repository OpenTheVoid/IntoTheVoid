// Decompiled with JetBrains decompiler
// Type: ResourceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Resource;
using Opsive.Shared.Utility;
using System;
using System.Collections.Generic;
using System.Reflection;
using TPS.Lua;
using TPS.RunTime;
using TPS.UI;
using TPSData;
using UGFExtensions.Await;
using UniRx.Async;
using UnityEngine;
using UnityGameFramework.Editor;
using YooAsset;

#nullable disable
public static class ResourceManager
{
  private static Dictionary<string, Sprite> spritePool = new Dictionary<string, Sprite>();
  private static FieldInfo s_Field;

  public static UniTask<AnimationClip> LoadAnimationClipAsync(string assetName)
  {
    return GameEntry.Resource.LoadAssetAsync<AnimationClip>(assetName);
  }

  public static UniTask<T> LoadScriptableObjectAsync<T>(string assetName) where T : ScriptableObject
  {
    ResourceLoadInfo monitor = ResourceLoadMonitor.RecordLoadStart(assetName, typeof (T), LoadType.Load, LoadMode.Async);
    return InternalLoadAsync(assetName, monitor);

    static async UniTask<T> InternalLoadAsync(string name, ResourceLoadInfo monitor)
    {
      T obj1;
      try
      {
        T obj2 = await GameEntry.Resource.LoadAssetAsync<T>(name);
        ResourceLoadMonitor.RecordLoadComplete(monitor, (UnityEngine.Object) obj2 != (UnityEngine.Object) null);
        obj1 = obj2;
      }
      catch (Exception ex)
      {
        ResourceLoadMonitor.RecordLoadComplete(monitor, false, ex.Message);
        throw;
      }
      return obj1;
    }
  }

  public static UniTask<T> LoadAssetsAsync<T>(string assetName) where T : UnityEngine.Object
  {
    ResourceLoadInfo monitor = ResourceLoadMonitor.RecordLoadStart(assetName, typeof (T), LoadType.Load, LoadMode.Async);
    return InternalLoadAsync(assetName, monitor);

    static async UniTask<T> InternalLoadAsync(string name, ResourceLoadInfo monitor)
    {
      T obj1;
      try
      {
        T obj2 = await GameEntry.Resource.LoadAssetAsync<T>(name);
        ResourceLoadMonitor.RecordLoadComplete(monitor, (UnityEngine.Object) obj2 != (UnityEngine.Object) null);
        obj1 = obj2;
      }
      catch (Exception ex)
      {
        ResourceLoadMonitor.RecordLoadComplete(monitor, false, ex.Message);
        throw;
      }
      return obj1;
    }
  }

  public static UniTask<T[]> LoadAssetsAsync<T>(string[] assetName, string errorLog = "") where T : UnityEngine.Object
  {
    List<ResourceLoadInfo> monitors = new List<ResourceLoadInfo>();
    for (int index = 0; index < assetName.Length; ++index)
      monitors.Add(ResourceLoadMonitor.RecordLoadStart(assetName[index], typeof (T), LoadType.Load, LoadMode.Async));
    return InternalLoadAsync(assetName, monitors, errorLog);

    static async UniTask<T[]> InternalLoadAsync(
      string[] names,
      List<ResourceLoadInfo> monitors,
      string errLog)
    {
      T[] objArray1;
      try
      {
        T[] objArray2 = await GameEntry.Resource.LoadAssetsAsync<T>(names, errLog);
        for (int index = 0; index < monitors.Count; ++index)
          ResourceLoadMonitor.RecordLoadComplete(monitors[index], objArray2 != null);
        objArray1 = objArray2;
      }
      catch (Exception ex)
      {
        for (int index = 0; index < monitors.Count; ++index)
          ResourceLoadMonitor.RecordLoadComplete(monitors[index], false, ex.Message);
        throw;
      }
      return objArray1;
    }
  }

  public static void LoadAssetsAsync<T>(
    string[] assetName,
    CallBack<T[]> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
    where T : UnityEngine.Object
  {
    List<ResourceLoadInfo> infos = new List<ResourceLoadInfo>();
    for (int index = 0; index < assetName.Length; ++index)
      infos.Add(ResourceLoadMonitor.RecordLoadStart(assetName[index], typeof (T), LoadType.Load, LoadMode.Async));
    GameEntry.Resource.LoadAssetsAsync<T>(assetName, (CallBack<T[]>) (assets =>
    {
      for (int index = 0; index < infos.Count; ++index)
        ResourceLoadMonitor.RecordLoadComplete(infos[index], assets != null);
      CallBack<T[]> callBack = loadAssetSuccessCallbacks;
      if (callBack == null)
        return;
      callBack(assets);
    }), (CallBack) (() =>
    {
      for (int index = 0; index < infos.Count; ++index)
        ResourceLoadMonitor.RecordLoadComplete(infos[index], false, "batch load failed");
      CallBack callBack = loadAssetFailureCallbacks;
      if (callBack == null)
        return;
      callBack();
    }));
  }

  public static void LoadAsset<T>(
    int resID,
    CallBack<T> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
    where T : UnityEngine.Object
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return;
    ResourceManager.LoadAsset<T>(path, loadAssetSuccessCallbacks, loadAssetFailureCallbacks);
  }

  public static void LoadAsset<T>(
    string assetName,
    CallBack<T> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null,
    bool logWarning = true)
    where T : UnityEngine.Object
  {
    if ((UnityEngine.Object) GameEntry.Resource == (UnityEngine.Object) null)
    {
      LogManager.LogError("GameEntry.Resource 未初始化！");
    }
    else
    {
      ResourceLoadInfo resourceLoadInfo = ResourceLoadMonitor.RecordLoadStart(assetName, typeof (T), LoadType.Load, LoadMode.Async);
      ResourceManager.LoadAssetCallBacksUserData<T> userData = new ResourceManager.LoadAssetCallBacksUserData<T>()
      {
        loadAssetSuccessCallbacks = loadAssetSuccessCallbacks,
        loadAssetFailureCallbacks = loadAssetFailureCallbacks,
        logWarning = logWarning,
        monitor = resourceLoadInfo
      };
      GameEntry.Resource.LoadAsset(assetName, ResourceManager.LoadAssetCb<T>.LoadAssetCallbacks, (object) userData);
    }
  }

  public static T LoadAssetSync<T>(string assetName) where T : UnityEngine.Object
  {
    ResourceLoadInfo loadInfo = ResourceLoadMonitor.RecordLoadStart(assetName, typeof (T), LoadType.Load, LoadMode.Sync);
    UnityEngine.Object @object = GameEntry.Resource.LoadAssetSync(assetName, typeof (T));
    int num = @object != (UnityEngine.Object) null ? 1 : 0;
    ResourceLoadMonitor.RecordLoadComplete(loadInfo, num != 0);
    return @object as T;
  }

  public static void LoadScriptObject<T>(
    int resID,
    CallBack<T> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
    where T : ScriptableObject
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return;
    ResourceManager.LoadScriptObject<T>(path, loadAssetSuccessCallbacks, loadAssetFailureCallbacks);
  }

  public static void LoadScriptObject<T>(
    string assetName,
    CallBack<T> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
    where T : ScriptableObject
  {
    ResourceManager.LoadAsset<T>(assetName, loadAssetSuccessCallbacks, loadAssetFailureCallbacks);
  }

  public static void GetVideoPath<T>(
    string location,
    CallBack<string> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
  {
    string t = location;
    RawFileHandle rawFileHandle = YooAssets.GetPackage(GameEntry.Resource.PackageRawName).LoadRawFileSync(location);
    if (rawFileHandle.IsDone)
      t = rawFileHandle.GetRawFilePath();
    rawFileHandle.Release();
    if (!string.IsNullOrEmpty(t))
    {
      if (loadAssetSuccessCallbacks == null)
        return;
      loadAssetSuccessCallbacks(t);
    }
    else
    {
      if (loadAssetFailureCallbacks == null)
        return;
      loadAssetFailureCallbacks();
    }
  }

  public static void LoadIcon(
    int resID,
    CallBack<Sprite> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return;
    ResourceManager.LoadIcon(AssetPathUtility.GetSpriteAsset(path), loadAssetSuccessCallbacks, loadAssetFailureCallbacks);
  }

  public static Sprite GetSprite(string spriteName, Texture2D texture)
  {
    if (ResourceManager.spritePool.ContainsKey(spriteName))
      return ResourceManager.spritePool[spriteName];
    Sprite sprite = Sprite.Create(texture, new Rect(0.0f, 0.0f, (float) texture.width, (float) texture.height), new Vector2(0.5f, 0.5f));
    ResourceManager.ReturnSprite(spriteName, sprite);
    return sprite;
  }

  public static bool HasSprite(string spriteName)
  {
    return ResourceManager.spritePool.ContainsKey(spriteName);
  }

  public static void ReturnSprite(string spriteName, Sprite sprite)
  {
    ResourceManager.spritePool[spriteName] = sprite;
  }

  public static void LoadIcon(
    string assetName,
    CallBack<Sprite> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
  {
    if ((UnityEngine.Object) GameEntry.Resource == (UnityEngine.Object) null)
      LogManager.LogError("GameEntry.Resource 未初始化！");
    else
      GameEntry.Resource.LoadAsset(assetName, typeof (Sprite), new LoadAssetCallbacks((LoadAssetSuccessCallback) ((_, asset, duration, userData) =>
      {
        switch (asset)
        {
          case Texture2D texture2:
            Sprite sprite = ResourceManager.GetSprite(assetName, texture2);
            CallBack<Sprite> callBack1 = loadAssetSuccessCallbacks;
            if (callBack1 == null)
              break;
            callBack1(sprite);
            break;
          case Sprite t2:
            CallBack<Sprite> callBack2 = loadAssetSuccessCallbacks;
            if (callBack2 == null)
              break;
            callBack2(t2);
            break;
          default:
            LogManager.LogError(GameFramework.Utility.Text.Format<string, System.Type, System.Type>("[Load] 类型错误,@assetname:{0} @assetType:{1}, @loadType{2}", assetName, asset.GetType(), typeof (Sprite)));
            break;
        }
      }), (LoadAssetFailureCallback) ((_, asset, errorMessage, userData) =>
      {
        CallBack callBack = loadAssetFailureCallbacks;
        if (callBack == null)
          return;
        callBack();
      })));
  }

  public static async UniTask<Sprite> LoadIconAsync(int resID)
  {
    string path = "";
    if (resID == 0)
    {
      Debug.LogError((object) "@策划 [RESLoad] error id == 0");
      return (Sprite) null;
    }
    return !ResourceSheetMananger.GetPath(resID, ref path) || string.IsNullOrEmpty(path) ? (Sprite) null : await ResourceManager.LoadIconAsync(path);
  }

  public static void LoadTexture(
    string assetName,
    CallBack<Texture> loadAssetSuccessCallbacks,
    CallBack loadAssetFailureCallbacks = null)
  {
    if ((UnityEngine.Object) GameEntry.Resource == (UnityEngine.Object) null)
      LogManager.LogError("GameEntry.Resource 未初始化！");
    else
      GameEntry.Resource.LoadAsset(assetName, typeof (Texture), new LoadAssetCallbacks((LoadAssetSuccessCallback) ((_, asset, duration, userData) =>
      {
        if (asset is Texture2D t2)
        {
          CallBack<Texture> callBack = loadAssetSuccessCallbacks;
          if (callBack == null)
            return;
          callBack((Texture) t2);
        }
        else
          LogManager.LogError(GameFramework.Utility.Text.Format<string, System.Type, System.Type>("[Load] 类型错误,@assetname:{0} @assetType:{1}, @loadType{2}", assetName, asset.GetType(), typeof (Texture)));
      }), (LoadAssetFailureCallback) ((_, asset, errorMessage, userData) =>
      {
        CallBack callBack = loadAssetFailureCallbacks;
        if (callBack == null)
          return;
        callBack();
      })));
  }

  public static async UniTask<Sprite> LoadIconAsync(string assetName)
  {
    Texture2D texture = await ResourceManager.LoadAssetsAsync<Texture2D>(assetName);
    return !((UnityEngine.Object) texture != (UnityEngine.Object) null) ? (Sprite) null : ResourceManager.GetSprite(assetName, texture);
  }

  public static void UnloadAsset(object asset)
  {
    if (!((UnityEngine.Object) GameEntry.Resource != (UnityEngine.Object) null))
      return;
    GameEntry.Resource.UnloadAsset(asset);
  }

  public static async UniTask AsyncHideAndRelease()
  {
    UniTask uniTask = ResourceManager.HideAllEntities();
    await uniTask;
    uniTask = ResourceManager.AsyncReleaseByCoordinator();
    await uniTask;
  }

  public static async UniTask HideAllEntities()
  {
    await Singleton<UIResManager>.instance.ReleaseAllWindowAsset();
    int num1 = await UniTask.DelayFrame(0);
    PreloadCoordinator.Instance.UnlockReleaseSetForCleanup();
    GameEntry.Entity.HideAllLoadingEntities();
    GameEntry.Entity.HideAllLoadedEntities();
    int num2 = await UniTask.DelayFrame(1);
    GameEntry.ObjectPool.ReleaseAllUnused();
  }

  public static void SetUnLoadUnUsedAssetsInterval(float min, float max)
  {
    GameEntry.Resource.MinUnloadUnusedAssetsInterval = min;
    GameEntry.Resource.MaxUnloadUnusedAssetsInterval = max;
  }

  public static void DynamicSetLoadResourceAgentHelper(int count)
  {
    GameEntry.Resource.DynamicSetLoadResourceAgentHelper(count);
  }

  public static void SetResInitFinsh() => GameEntry.Resource.initResFinsh = true;

  public static async UniTask AsyncRelease() => await ResourceManager.AsyncReleaseByCoordinator();

  public static async UniTask AsyncReleaseByCoordinator()
  {
    int num = await UniTask.DelayFrame(0);
    Singleton<UIResManager>.instance.ClearNullUseSprite();
    ResourceManager.ClearGenericPool();
    GameEntry.ObjectPool.ReleaseAllUnused();
    LuaEnvironment.BigTick();
    PreloadCoordinator.Instance.ApplyGroupExpireStrategy();
    GameEntry.Resource.ForceUnloadUnusedAssets(true);
  }

  public static void ClearGenericPool()
  {
    try
    {
      if (ResourceManager.s_Field == (FieldInfo) null)
        ResourceManager.s_Field = typeof (GenericObjectPool).GetField("s_GenericPool", BindingFlags.Static | BindingFlags.NonPublic);
      ((Dictionary<System.Type, object>) ResourceManager.s_Field.GetValue((object) null)).Clear();
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex.Message);
    }
  }

  public static void LoadGameObject(int resID, Action<GameObject> loadAssetSuccessCallbacks)
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return;
    ResourceManager.LoadGameObject(path, loadAssetSuccessCallbacks);
  }

  public static void LoadGameObject(string assetName, Action<GameObject> loadAssetSuccessCallbacks)
  {
    assetName = AssetPathUtility.GetResFullPath(assetName);
    ResourceManager.LoadAsset<GameObject>(assetName, new CallBack<GameObject>(loadAssetSuccessCallbacks.Invoke));
  }

  public static void LoadIconAsync(int resID, Action<Sprite> loadAssetSuccessCallbacks)
  {
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      return;
    ResourceManager.LoadIconAsync(AssetPathUtility.GetSpriteAsset(path), loadAssetSuccessCallbacks);
  }

  public static void LoadIconAsync(string assetName, Action<Sprite> loadAssetSuccessCallbacks)
  {
    ResourceManager.LoadIcon(assetName, (CallBack<Sprite>) (sprite =>
    {
      Action<Sprite> action = loadAssetSuccessCallbacks;
      if (action == null)
        return;
      action(sprite);
    }));
  }

  public static T Load<T>(string pathName) where T : UnityEngine.Object
  {
    return Resources.Load<T>(pathName);
  }

  public static string LoadText(string name)
  {
    TextAsset textAsset = ResourceManager.Load<TextAsset>(name);
    return (UnityEngine.Object) textAsset == (UnityEngine.Object) null ? (string) null : textAsset.text;
  }

  public static void ShutDown()
  {
    foreach (KeyValuePair<string, Sprite> keyValuePair in ResourceManager.spritePool)
      UnityEngine.Object.Destroy((UnityEngine.Object) keyValuePair.Value);
    ResourceManager.spritePool.Clear();
  }

  public static bool HasAsset(string stringPath) => GameEntry.Resource.HasAsset(stringPath) > 0;

  public static class Editor
  {
  }

  private class LoadAssetCallBacksUserData<T> where T : UnityEngine.Object
  {
    public CallBack<T> loadAssetSuccessCallbacks;
    public CallBack loadAssetFailureCallbacks;
    public bool logWarning;
    public ResourceLoadInfo monitor;
  }

  private class LoadAssetCb<T> where T : UnityEngine.Object
  {
    public static LoadAssetCallbacks LoadAssetCallbacks = new LoadAssetCallbacks(new LoadAssetSuccessCallback(ResourceManager.LoadAssetCb<T>.LoadAssetSuccessCallback), new LoadAssetFailureCallback(ResourceManager.LoadAssetCb<T>.LoadAssetFailureCallback));

    private static void LoadAssetSuccessCallback(
      string assetName,
      object asset,
      float duration,
      object userData)
    {
      ResourceManager.LoadAssetCallBacksUserData<T> callBacksUserData = (ResourceManager.LoadAssetCallBacksUserData<T>) userData;
      CallBack<T> successCallbacks = callBacksUserData.loadAssetSuccessCallbacks;
      if (asset is T t)
      {
        ResourceLoadMonitor.RecordLoadComplete(callBacksUserData.monitor, true);
        successCallbacks(t);
      }
      else
      {
        LogManager.LogError(GameFramework.Utility.Text.Format<string, System.Type, System.Type>("[Load] 类型错误,@assetname:{0} @assetType:{1}, @loadType{2}", assetName, asset.GetType(), typeof (T)));
        ResourceLoadMonitor.RecordLoadComplete(callBacksUserData.monitor, false, "Type mismatch");
      }
    }

    private static void LoadAssetFailureCallback(
      string assetName,
      LoadResourceStatus status,
      string errorMessage,
      object userData)
    {
      ResourceManager.LoadAssetCallBacksUserData<T> callBacksUserData = (ResourceManager.LoadAssetCallBacksUserData<T>) userData;
      int num = callBacksUserData.logWarning ? 1 : 0;
      ResourceLoadMonitor.RecordLoadComplete(callBacksUserData.monitor, false, errorMessage);
      CallBack failureCallbacks = callBacksUserData.loadAssetFailureCallbacks;
      if (failureCallbacks == null)
        return;
      failureCallbacks();
    }
  }
}
