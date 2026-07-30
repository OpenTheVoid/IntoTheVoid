// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIResManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.UI;
using GameFramework;
using GameFramework.ObjectPool;
using GameFramework.Resource;
using GameFramework.UI;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;
using XLua;

using OpenLuaWindowSuccessEventArgs = GameFramework.UI.OpenLuaWindowSuccessEventArgs;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
public class UIResManager : Singleton<UIResManager>
{
  private IObjectPool<UIInstanceObject> m_InstancePool;
  private IObjectPoolManager m_ObjectPoolManager;
  private IResourceManager m_ResourceManager;
  private LoadAssetCallbacks m_LoadAssetCallbacks;
  private LoadAssetCallbacks m_PreLoadAssetCallbacks;
  private readonly ConcurrentDictionary<uint, int> m_Serial2WinDict = new ConcurrentDictionary<uint, int>();
  private readonly ConcurrentDictionary<uint, string> m_UIFormsBeingLoaded = new ConcurrentDictionary<uint, string>();
  private readonly ConcurrentDictionary<uint, object> m_AllLoadAssets = new ConcurrentDictionary<uint, object>();
  private readonly ConcurrentDictionary<uint, bool> m_UIFormsToReleaseOnLoad = new ConcurrentDictionary<uint, bool>();
  private readonly Dictionary<Image, Sprite> m_ImgSpriteDict = new Dictionary<Image, Sprite>();
  private readonly Dictionary<int, string> m_LatestImgPath = new Dictionary<int, string>();
  private readonly object m_ImgSpriteDictLock = new object();
  private readonly Dictionary<int, List<UIObjectData>> m_UiDataDict = new Dictionary<int, List<UIObjectData>>();
  private readonly ReaderWriterLockSlim m_UiDataDictLock = new ReaderWriterLockSlim();
  private EventHandler<OpenLuaWindowSuccessEventArgs> m_OpenUIFormSuccessEventHandler;
  private UIObject3DConfig m_Ui3dConfig;
  private UnityEngine.Object m_Ui3dVolume;
  private readonly string UI3DConfigPath = "UIObject3DConfig";
  private TMPFontSwitchConfig m_UIFontSwitchConfig;
  private bool m_IsDisposed;
  private readonly UIResManagerStats m_Stats = new UIResManagerStats();

  public event EventHandler<OpenLuaWindowSuccessEventArgs> OpenUIFormSuccess
  {
    add => this.m_OpenUIFormSuccessEventHandler += value;
    remove => this.m_OpenUIFormSuccessEventHandler -= value;
  }

  public UIObject3DConfig ui3dConfig
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.m_Ui3dConfig)
      {
        try
        {
          this.m_Ui3dConfig = ResourceManager.LoadAssetSync<UIObject3DConfig>("Assets/ABResources/Data/Scriptables/UI/UIObject3DConfig.asset");
        }
        catch (Exception ex)
        {
          LogManager.LogError("Failed to load UI 3D config: " + ex.Message);
        }
      }
      return this.m_Ui3dConfig;
    }
  }

  public TMPFontSwitchConfig pcFontSwitchConfig
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this.m_UIFontSwitchConfig)
      {
        try
        {
          this.m_UIFontSwitchConfig = ResourceManager.LoadAssetSync<TMPFontSwitchConfig>(UIResManagerConstants.UI_FONT_SWITCH_PATH);
        }
        catch (Exception ex)
        {
          LogManager.LogError("Failed to load UI TMPFontSwitchConfig: " + ex.Message);
        }
      }
      return this.m_UIFontSwitchConfig;
    }
  }

  public UnityEngine.Object ui3dVolume
  {
    get
    {
      if (this.m_Ui3dVolume == (UnityEngine.Object) null)
      {
        try
        {
          this.m_Ui3dVolume = UnityEngine.Resources.Load<UnityEngine.Object>("UIObject3DVolume");
        }
        catch (Exception ex)
        {
          LogManager.LogError("Failed to load UI 3D volume: " + ex.Message);
        }
      }
      return this.m_Ui3dVolume;
    }
  }

  public UIResManagerStats Stats
  {
    get
    {
      this.UpdateStats();
      return this.m_Stats;
    }
  }

  public override void Init()
  {
    base.Init();
    this.InitializeEventHandlers();
    this.InitializeResourceManager();
    this.InitializeObjectPool();
    this.RegisterEvents();
  }

  private void InitializeEventHandlers()
  {
    this.m_OpenUIFormSuccessEventHandler = (EventHandler<OpenLuaWindowSuccessEventArgs>) null;
  }

  private void InitializeResourceManager()
  {
    BaseComponent component1 = UnityGameFramework.Runtime.GameEntry.GetComponent<BaseComponent>();
    if ((UnityEngine.Object) component1 == (UnityEngine.Object) null)
    {
      Log.Fatal("Base component is invalid.");
    }
    else
    {
      this.m_ResourceManager = !component1.EditorResourceMode ? GameFrameworkEntry.GetModule<IResourceManager>() : component1.EditorResourceHelper;
      this.m_ObjectPoolManager = GameFrameworkEntry.GetModule<IObjectPoolManager>();
      if (this.m_ResourceManager == null || this.m_ObjectPoolManager == null)
        throw new GameFrameworkException("Resource manager or ObjectPoolManager is invalid.");
      UIComponent component2 = UnityGameFramework.Runtime.GameEntry.GetComponent<UIComponent>();
      if (!((UnityEngine.Object) component2 != (UnityEngine.Object) null))
        return;
      this.OpenUIFormSuccess += new EventHandler<OpenLuaWindowSuccessEventArgs>(component2.OnOpenLuaWindowSuccess);
    }
  }

  private void InitializeObjectPool()
  {
    this.m_InstancePool = this.m_ObjectPoolManager.CreateSingleSpawnObjectPool<UIInstanceObject>("UI Instance Pool");
    this.m_InstancePool.Priority = 100;
    this.m_InstancePool.Capacity = 100;
    this.m_InstancePool.ExpireTime = 0.0f;
    this.m_InstancePool.AutoReleaseInterval = 1f;
  }

  private void RegisterEvents()
  {
    this.m_LoadAssetCallbacks = new LoadAssetCallbacks(new GameFramework.Resource.LoadAssetSuccessCallback(this.LoadAssetSuccessCallback), new GameFramework.Resource.LoadAssetFailureCallback(this.LoadAssetFailureCallback), new GameFramework.Resource.LoadAssetUpdateCallback(this.LoadAssetUpdateCallback), new GameFramework.Resource.LoadAssetDependencyAssetCallback(this.LoadAssetDependencyAssetCallback));
    this.m_PreLoadAssetCallbacks = new LoadAssetCallbacks(new GameFramework.Resource.LoadAssetSuccessCallback(this.PreloadAssetSuccessCallback), new GameFramework.Resource.LoadAssetFailureCallback(this.PreloadAssetFailureCallback), new GameFramework.Resource.LoadAssetUpdateCallback(this.PreloadAssetUpdateCallback), new GameFramework.Resource.LoadAssetDependencyAssetCallback(this.PreloadAssetDependencyAssetCallback));
    Opsive.Shared.Events.EventHandler.RegisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>(this.ChangeQualityTexture));
    MonoEventManager.s_OnApplicationQuit += new ApplicationVoidCallback(this.ApplicationQuit);
  }

  public override void UnInit()
  {
    if (this.m_IsDisposed)
      return;
    try
    {
      base.UnInit();
      this.UnregisterEvents();
      this.ReleaseAllLoadingUIForms();
      this.ReleaseAllAsset();
      this.ReleaseAll3DObject();
      this.DisposeResources();
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error during UIResManager uninitialization: " + ex.Message);
    }
  }

  private void UnregisterEvents()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<AntiAliasingType>("SetAntiAliasing", new Action<AntiAliasingType>(this.ChangeQualityTexture));
    MonoEventManager.s_OnApplicationQuit -= new ApplicationVoidCallback(this.ApplicationQuit);
  }

  private void ApplicationQuit() => this.UnInit();

  private void DisposeResources() => this.m_UiDataDictLock?.Dispose();

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing)
  {
    if (this.m_IsDisposed)
      return;
    if (disposing)
      this.UnInit();
    this.m_IsDisposed = true;
  }

  public uint GetSerialID() => UIIdGenerater.GetSerialID();

  public void ReleaseAllLoadingUIForms()
  {
    foreach (KeyValuePair<uint, string> keyValuePair in this.m_UIFormsBeingLoaded)
      this.m_UIFormsToReleaseOnLoad.TryAdd(keyValuePair.Key, true);
    this.m_UIFormsBeingLoaded.Clear();
  }

  public void AddUIFormReleaseData(uint serialId)
  {
    if (!this.m_UIFormsBeingLoaded.ContainsKey(serialId))
      return;
    this.m_UIFormsToReleaseOnLoad.TryAdd(serialId, true);
  }

  public bool IsLoadingAssets(string windName)
  {
    return !string.IsNullOrEmpty(windName) && this.m_UIFormsBeingLoaded.Values.Contains(windName);
  }

  public void UnspawnAsset(uint serID)
  {
    object obj;
    if (!this.m_AllLoadAssets.TryRemove(serID, out obj))
      return;
    try
    {
      this.m_InstancePool.Unspawn(obj);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Error unspawning asset {serID}: {ex.Message}");
    }
  }

  public void SetLocked(GameObject obj, bool isLocked)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      return;
    try
    {
      this.m_InstancePool.SetLocked((object) obj, isLocked);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error setting lock on GameObject: " + ex.Message);
    }
  }

  public async UniTask ReleaseAllWindowAsset()
  {
    try
    {
      GameEntry.Lua.CloseAllWindow();
      UniTask<int> uniTask = UniTask.DelayFrame(1);
      int num1 = await uniTask;
      this.m_InstancePool.ReleaseAllUnused();
      uniTask = UniTask.DelayFrame(2);
      int num2 = await uniTask;
      GameEntry.Lua.UnloadLuaLoadedModule();
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error releasing all window assets: " + ex.Message);
    }
  }

  public void ReleaseAllAsset()
  {
    try
    {
      this.m_InstancePool.Release();
      this.m_AllLoadAssets.Clear();
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error releasing all assets: " + ex.Message);
    }
  }

  public void ReleaseAsset(uint serID)
  {
    object obj;
    if (!this.m_AllLoadAssets.TryRemove(serID, out obj))
      return;
    try
    {
      this.m_InstancePool.Unspawn(obj);
      this.m_InstancePool.ReleaseObject(obj);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Error releasing asset {serID}: {ex.Message}");
    }
  }

  public bool OpenWindowWithSerialID(
    int winID,
    uint serID,
    Action<uint, GameObject> cbFun,
    GameObject parent,
    bool setActive)
  {
    try
    {
      string winName;
      if (!LuaWindowConfig.GetWindowNameByID(winID, out winName) || string.IsNullOrEmpty(winName))
      {
        LogManager.LogError($"Window not found for ID: {winID}");
        return false;
      }
      bool usePcConfig = LuaCSharpBridgeUtil.UsePcWindowAsset(winID);
      string windowAsset = AssetPathUtility.GetWindowAsset(winName, usePcConfig);
      if (windowAsset.StringIsNull())
      {
        LogManager.LogError("Window asset path is invalid for: " + winName);
        return false;
      }
      if (this.IsLoadingAssets(windowAsset))
        return false;
      this.m_Serial2WinDict.TryAdd(serID, winID);
      return this.LoadAssetWithSerialID(serID, windowAsset, cbFun, parent, setActive, winID);
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Error opening window {winID}: {ex.Message}");
      return false;
    }
  }

  public void PreloadUIAsset(string assetPath, Action<uint, GameObject> cbFun, int windowID = -1)
  {
    if (string.IsNullOrEmpty(assetPath))
    {
      LogManager.LogError("Asset path is null or empty");
    }
    else
    {
      try
      {
        assetPath = GameEntry.Resource.ResPathProvider.GetRelResourcePath(assetPath);
        if (this.IsLoadingAssets(assetPath))
          return;
        UIInstanceObject uiInstanceObject = this.m_InstancePool.Spawn(assetPath);
        uint serialId = this.GetSerialID();
        if (uiInstanceObject == null)
        {
          this.m_UIFormsBeingLoaded.TryAdd(serialId, assetPath);
          UILoadDataInfo uiLoadDataInfo = UILoadDataInfo.PreloadCreate(serialId, windowID, cbFun);
          this.m_ResourceManager.LoadAsset(assetPath, 1, this.m_PreLoadAssetCallbacks, (object) uiLoadDataInfo);
        }
        else
        {
          if (cbFun == null)
            return;
          cbFun(0U, (GameObject) uiInstanceObject.Target);
        }
      }
      catch (Exception ex)
      {
        LogManager.LogError($"Error preloading UI asset {assetPath}: {ex.Message}");
        if (cbFun == null)
          return;
        cbFun(0U, (GameObject) null);
      }
    }
  }

  public uint LoadAssets(
    string assetPath,
    Action<uint, GameObject> cbFun,
    GameObject parent,
    bool setActive)
  {
    uint serialId = this.GetSerialID();
    this.LoadAssetWithSerialID(serialId, assetPath, cbFun, parent, setActive, -1);
    return serialId;
  }

  public bool LoadAssetWithSerialID(
    uint serialId,
    string assetPath,
    Action<uint, GameObject> cbFun,
    GameObject parent,
    bool setActive,
    int windowID)
  {
    if (assetPath.StringIsNull())
    {
      LogManager.LogError("Window name is invalid");
      return false;
    }
    if (cbFun == null)
    {
      LogManager.LogError("Callback is invalid");
      return false;
    }
    try
    {
      UIInstanceObject uiInstanceObject = this.m_InstancePool.Spawn(assetPath);
      if (uiInstanceObject == null)
      {
        this.m_UIFormsBeingLoaded.TryAdd(serialId, assetPath);
        UILoadDataInfo uiLoadDataInfo = UILoadDataInfo.Create(serialId, cbFun, parent, setActive, windowID);
        this.m_ResourceManager.LoadAsset(assetPath, 100, this.m_LoadAssetCallbacks, (object) uiLoadDataInfo);
      }
      else
        this.InternalOpenUIForm(serialId, assetPath, uiInstanceObject.Target, cbFun, parent, setActive, windowID, false);
      return true;
    }
    catch (Exception ex)
    {
      LogManager.LogError($"Error loading asset {assetPath}: {ex.Message}");
      return false;
    }
  }

  public void UnloadSprite(Image img, bool setNull = true)
  {
    if ((UnityEngine.Object) img == (UnityEngine.Object) null)
      return;
    lock (this.m_ImgSpriteDictLock)
    {
      Sprite asset;
      if (this.m_ImgSpriteDict.TryGetValue(img, out asset))
      {
        if ((UnityEngine.Object) asset != (UnityEngine.Object) null)
        {
          if (!string.IsNullOrEmpty(asset.name))
          {
            try
            {
              GameEntry.Resource.UnloadAsset((object) asset);
            }
            catch (Exception ex)
            {
              LogManager.LogError("Error unloading sprite: " + ex.Message);
            }
          }
        }
        this.m_ImgSpriteDict.Remove(img);
      }
      if (!setNull)
        return;
      img.sprite = (Sprite) null;
    }
  }

  public void SetImgSprite(Image img, string resPath, Action callBack = null)
  {
    if (!(bool) (UnityEngine.Object) img || string.IsNullOrEmpty(resPath))
      return;
    lock (this.m_ImgSpriteDictLock)
    {
      try
      {
        resPath = AssetPathUtility.GetSpriteAsset(resPath);
        int imgId = img.GetInstanceID();
        this.m_LatestImgPath[imgId] = resPath;
        ResourceManager.LoadIcon(resPath, (CallBack<Sprite>) (spr =>
        {
          if (!(bool) (UnityEngine.Object) img)
          {
            if (!((UnityEngine.Object) spr != (UnityEngine.Object) null))
              return;
            GameEntry.Resource.UnloadAsset((object) spr);
          }
          else
          {
            lock (this.m_ImgSpriteDictLock)
            {
              string str;
              if (this.m_LatestImgPath.TryGetValue(imgId, out str) && str != resPath)
              {
                if (!((UnityEngine.Object) spr != (UnityEngine.Object) null))
                  return;
                GameEntry.Resource.UnloadAsset((object) spr);
                return;
              }
              this.m_LatestImgPath.Remove(imgId);
              this.UnloadSprite(img, false);
              this.m_ImgSpriteDict[img] = spr;
            }
            img.sprite = spr;
            Action action = callBack;
            if (action == null)
              return;
            action();
          }
        }), (CallBack) (() =>
        {
          LogManager.LogError("Failed to load sprite: " + resPath);
          lock (this.m_ImgSpriteDictLock)
          {
            string str;
            if (this.m_LatestImgPath.TryGetValue(imgId, out str))
            {
              if (str == resPath)
                this.m_LatestImgPath.Remove(imgId);
            }
          }
          Action action = callBack;
          if (action == null)
            return;
          action();
        }));
      }
      catch (Exception ex)
      {
        LogManager.LogError("Error setting image sprite: " + ex.Message);
        Action action = callBack;
        if (action == null)
          return;
        action();
      }
    }
  }

  public void ClearAllDynamicSprite()
  {
    lock (this.m_ImgSpriteDictLock)
    {
      try
      {
        this.m_LatestImgPath.Clear();
        Dictionary<Image, Sprite> imgSpriteDict = this.m_ImgSpriteDict;
        // ISSUE: explicit non-virtual call
        if ((imgSpriteDict != null ? ((imgSpriteDict.Count) > 0 ? 1 : 0) : 0) == 0)
          return;
        foreach (KeyValuePair<Image, Sprite> keyValuePair in this.m_ImgSpriteDict)
        {
          if ((UnityEngine.Object) keyValuePair.Value != (UnityEngine.Object) null && !string.IsNullOrEmpty(keyValuePair.Value.name))
            GameEntry.Resource.UnloadAsset((object) keyValuePair.Value);
        }
        this.m_ImgSpriteDict.Clear();
      }
      catch (Exception ex)
      {
        LogManager.LogError("Error clearing dynamic sprites: " + ex.Message);
      }
    }
  }

  public void ClearNullUseSprite()
  {
    lock (this.m_ImgSpriteDictLock)
    {
      try
      {
        Dictionary<Image, Sprite> imgSpriteDict = this.m_ImgSpriteDict;
        // ISSUE: explicit non-virtual call
        if ((imgSpriteDict != null ? ((imgSpriteDict.Count) > 0 ? 1 : 0) : 0) == 0)
          return;
        List<Image> imageList = new List<Image>();
        foreach (KeyValuePair<Image, Sprite> keyValuePair in this.m_ImgSpriteDict)
        {
          if ((UnityEngine.Object) keyValuePair.Key == (UnityEngine.Object) null && (UnityEngine.Object) keyValuePair.Value != (UnityEngine.Object) null)
          {
            GameEntry.Resource.UnloadAsset((object) keyValuePair.Value);
            imageList.Add(keyValuePair.Key);
          }
        }
        foreach (Image key in imageList)
          this.m_ImgSpriteDict.Remove(key);
      }
      catch (Exception ex)
      {
        LogManager.LogError("Error clearing null sprites: " + ex.Message);
      }
    }
  }

  private void ChangeQualityTexture(AntiAliasingType aniType)
  {
    this.m_UiDataDictLock.EnterReadLock();
    try
    {
      if (this.m_UiDataDict == null || this.m_UiDataDict.Count <= 0)
        return;
      foreach (KeyValuePair<int, List<UIObjectData>> keyValuePair in this.m_UiDataDict)
      {
        if (!LinqExtensions.IsNullOrEmpty<UIObjectData>((IList<UIObjectData>) keyValuePair.Value))
        {
          for (int index = 0; index < keyValuePair.Value.Count; ++index)
          {
            UIObjectData uiObjectData = keyValuePair.Value[index];
            Vector2 byGraphicsQuality = Singleton<QualityManager>.instance.GetTextureSizeByGraphicsQuality(this.ui3dConfig.GetConfigSize((Object3DSizeType) keyValuePair.Key));
            int x = (int) byGraphicsQuality.x;
            int y = (int) byGraphicsQuality.y;
            uiObjectData.ResetRTSize(x, y);
          }
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error changing quality texture: " + ex.Message);
    }
    finally
    {
      this.m_UiDataDictLock.ExitReadLock();
    }
  }

  public void Load3DConfig()
  {
    if ((UnityEngine.Object) this.ui3dConfig == (UnityEngine.Object) null || this.ui3dConfig.m_SizeDict == null)
      return;
    foreach (KeyValuePair<Object3DSizeType, Vector2> keyValuePair in this.ui3dConfig.m_SizeDict)
    {
      int preLoadNum = this.ui3dConfig.GetPreLoadNum(keyValuePair.Key);
      if (preLoadNum > 0)
        this.PreLoad3DObj((int) keyValuePair.Key, preLoadNum);
    }
  }

  public void PreLoad3DObj(int sizeType, int num)
  {
  }

  public void ReleaseAll3DObject()
  {
    this.m_UiDataDictLock.EnterWriteLock();
    try
    {
      foreach (KeyValuePair<int, List<UIObjectData>> keyValuePair in this.m_UiDataDict)
      {
        if (!LinqExtensions.IsNullOrEmpty<UIObjectData>((IList<UIObjectData>) keyValuePair.Value))
        {
          foreach (UIObjectData uiObjectData in keyValuePair.Value)
            uiObjectData?.Dispose();
        }
      }
      this.m_UiDataDict.Clear();
      if (!(bool) this.m_Ui3dVolume)
        return;
      UnityEngine.Object.Destroy(this.m_Ui3dVolume);
      this.m_Ui3dVolume = (UnityEngine.Object) null;
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error releasing all 3D objects: " + ex.Message);
    }
    finally
    {
      this.m_UiDataDictLock.ExitWriteLock();
    }
  }

  public UIObjectData Get3DUIData(int sizeType)
  {
    this.m_UiDataDictLock.EnterUpgradeableReadLock();
    try
    {
      List<UIObjectData> uiObjectDataList;
      if (!this.m_UiDataDict.TryGetValue(sizeType, out uiObjectDataList) || LinqExtensions.IsNullOrEmpty<UIObjectData>((IList<UIObjectData>) uiObjectDataList))
      {
        this.m_UiDataDictLock.EnterWriteLock();
        try
        {
          this.PreLoad3DObj(sizeType, 1);
          this.m_UiDataDict.TryGetValue(sizeType, out uiObjectDataList);
        }
        finally
        {
          this.m_UiDataDictLock.ExitWriteLock();
        }
      }
      UIObjectData uiObjectData = uiObjectDataList?.Find((Predicate<UIObjectData>) (rt => rt.mValid));
      if (uiObjectData != null)
      {
        this.m_UiDataDictLock.EnterWriteLock();
        try
        {
          this.m_UiDataDict[sizeType].Remove(uiObjectData);
        }
        finally
        {
          this.m_UiDataDictLock.ExitWriteLock();
        }
      }
      return uiObjectData;
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error getting 3D UI data: " + ex.Message);
      return (UIObjectData) null;
    }
    finally
    {
      this.m_UiDataDictLock.ExitUpgradeableReadLock();
    }
  }

  public void Recycle3DUiData(UIObjectData data, int sizeType)
  {
    if (data == null)
      return;
    if (!data.mValid)
      return;
    try
    {
      if (data.qualityType != Singleton<QualityManager>.instance.graphicsQualityType)
      {
        data.Dispose();
      }
      else
      {
        this.m_UiDataDictLock.EnterWriteLock();
        try
        {
          List<UIObjectData> uiObjectDataList;
          if (!this.m_UiDataDict.TryGetValue(sizeType, out uiObjectDataList))
          {
            uiObjectDataList = new List<UIObjectData>();
            this.m_UiDataDict[sizeType] = uiObjectDataList;
          }
          else if (uiObjectDataList.Contains(data))
            return;
          data.Recycle();
          uiObjectDataList.Add(data);
        }
        finally
        {
          this.m_UiDataDictLock.ExitWriteLock();
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error recycling 3D UI data: " + ex.Message);
    }
  }

  private Transform GetParentTransform(GameObject cacheParent, int windowID)
  {
    try
    {
      return (windowID <= 0 ? 0 : (LuaWindowConfig.GetWindowNameByID(windowID, out string _) ? 1 : 0)) != 0 ? Singleton<UILayerManager>.instance.GetWindowRoot(windowID) : ((bool) (UnityEngine.Object) cacheParent ? cacheParent.transform.parent : (Transform) null);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error getting parent transform: " + ex.Message);
      return (Transform) null;
    }
  }

  private async UniTask InternalOpenUIForm(
    uint serialId,
    string assetName,
    object uiFormInstance,
    Action<uint, GameObject> callBack,
    GameObject parent,
    bool isActive,
    int windowID,
    bool newCreate)
  {
    UIResManager sender = this;
    try
    {
      if (uiFormInstance == null)
        LogManager.LogError("Open UIWindow Instance is invalid.");
      else if (callBack == null)
      {
        LogManager.LogError("Open UIWindow callBack is invalid.");
      }
      else
      {
        sender.m_AllLoadAssets.TryAdd(serialId, uiFormInstance);
        GameObject insObj = (GameObject) uiFormInstance;
        insObj.name = Util.ReplaceString(insObj.name, "(Clone)", "");
        if (newCreate)
        {
          if (windowID > 0)
          {
            int num = await UniTask.DelayFrame(1);
          }
        }
        else
        {
          sender.SetUIIObjParent(insObj, parent, windowID);
          insObj.SetActive(isActive);
        }
        if (sender.m_OpenUIFormSuccessEventHandler != null)
        {
          OpenLuaWindowSuccessEventArgs e = OpenLuaWindowSuccessEventArgs.Create(insObj, (object) null);
          sender.m_OpenUIFormSuccessEventHandler((object) sender, e);
          ReferencePool.Release((IReference) e);
        }
        callBack(serialId, insObj);
        insObj = (GameObject) null;
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error in InternalOpenUIForm: " + ex.Message);
      Action<uint, GameObject> action = callBack;
      if (action == null)
        return;
      action(serialId, (GameObject) null);
    }
  }

  private object InstantiateUI(object uiAssets, UILoadDataInfo loadInfo)
  {
    try
    {
      GameObject gameObject;
      if ((loadInfo.m_windowID <= 0 ? 0 : (LuaWindowConfig.GetWindowNameByID(loadInfo.m_windowID, out string _) ? 1 : 0)) != 0)
      {
        Transform windowRoot = Singleton<UILayerManager>.instance.GetWindowRoot(loadInfo.m_windowID);
        gameObject = UnityEngine.Object.Instantiate<GameObject>((GameObject) uiAssets, windowRoot);
        gameObject.SafeAddComponent<WindowOpenStep>().Init(loadInfo.m_windowID);
        Singleton<UILayerManager>.instance.SetWindowRoot(gameObject.transform, loadInfo.m_windowID);
        gameObject.SafeAddComponent<Canvas>();
        gameObject.SafeAddComponent<GraphicRaycaster>();
        gameObject.transform.SetLocalPositionX(6000f);
      }
      else
      {
        Transform transform = (bool) (UnityEngine.Object) loadInfo.m_parentRoot ? loadInfo.m_parentRoot.transform : (Transform) null;
        gameObject = UnityEngine.Object.Instantiate<GameObject>((GameObject) uiAssets, transform);
        gameObject.transform.localScale = Vector3.one;
      }
      gameObject.CustomActive(loadInfo.m_IsActive);
      return (object) gameObject;
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error instantiating UI: " + ex.Message);
      return (object) null;
    }
  }

  private void SetUIIObjParent(GameObject uiObj, GameObject parent, int windowID)
  {
    if ((UnityEngine.Object) uiObj == (UnityEngine.Object) null)
      return;
    try
    {
      if (windowID > 0)
      {
        Singleton<UILayerManager>.instance.SetWindowRoot(uiObj.transform, windowID);
      }
      else
      {
        if (!(bool) (UnityEngine.Object) parent)
          return;
        uiObj.transform.SetParent(parent.transform);
        uiObj.transform.localScale = Vector3.one;
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error setting UI object parent: " + ex.Message);
    }
  }

  private void ReleaseAsset(object uiFormAsset, object uiFormInstance)
  {
    try
    {
      UnityGameFramework.Runtime.GameEntry.GetComponent<ResourceComponent>()?.UnloadAsset(uiFormAsset);
      if (uiFormInstance == null)
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) uiFormInstance);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error releasing asset: " + ex.Message);
    }
  }

  private void LoadAssetSuccessCallback(
    string uiAssetName,
    object uiAsset,
    float duration,
    object userData)
  {
    try
    {
      UILoadDataInfo loadInfo = (UILoadDataInfo) userData;
      if (loadInfo == null)
        throw new GameFrameworkException("Open Window form info is invalid.");
      if (this.m_UIFormsToReleaseOnLoad.ContainsKey(loadInfo.m_serialID))
      {
        this.m_UIFormsToReleaseOnLoad.TryRemove(loadInfo.m_serialID, out bool _);
        ReferencePool.Release((IReference) loadInfo);
        this.ReleaseAsset(uiAsset, (object) null);
      }
      else
      {
        this.m_UIFormsBeingLoaded.TryRemove(loadInfo.m_serialID, out string _);
        object uiFormInstance = this.InstantiateUI(uiAsset, loadInfo);
        if (uiFormInstance == null)
        {
          LogManager.LogError("Failed to instantiate UI for " + uiAssetName);
          ReferencePool.Release((IReference) loadInfo);
        }
        else
        {
          UIInstanceObject uiInstanceObject = UIInstanceObject.Create(uiAssetName, uiAsset, uiFormInstance, loadInfo.m_windowID);
          this.m_InstancePool.Register(uiInstanceObject, true);
          this.InternalOpenUIForm(loadInfo.m_serialID, uiAssetName, uiInstanceObject.Target, loadInfo.m_callBack, loadInfo.m_parentRoot, loadInfo.m_IsActive, loadInfo.m_windowID, true);
          ReferencePool.Release((IReference) loadInfo);
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error in LoadAssetSuccessCallback: " + ex.Message);
    }
  }

  private void LoadAssetFailureCallback(
    string uiFormAssetName,
    LoadResourceStatus status,
    string errorMessage,
    object userData)
  {
    try
    {
      UILoadDataInfo uiLoadDataInfo = (UILoadDataInfo) userData;
      if (uiLoadDataInfo == null)
        throw new GameFrameworkException("Open Window form info is invalid.");
      if (this.m_UIFormsToReleaseOnLoad.ContainsKey(uiLoadDataInfo.m_serialID))
      {
        this.m_UIFormsToReleaseOnLoad.TryRemove(uiLoadDataInfo.m_serialID, out bool _);
        ReferencePool.Release((IReference) uiLoadDataInfo);
      }
      else
      {
        this.m_UIFormsBeingLoaded.TryRemove(uiLoadDataInfo.m_serialID, out string _);
        ReferencePool.Release((IReference) uiLoadDataInfo);
        LogManager.LogError (GameFramework.Utility.Text.Format<string, LoadResourceStatus, string>("Load UI Window failure, asset name '{0}', status '{1}', error message '{2}'.", uiFormAssetName, status, errorMessage));
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error in LoadAssetFailureCallback: " + ex.Message);
    }
  }

  private void LoadAssetUpdateCallback(string uiFormAssetName, float progress, object userData)
  {
    if ((UILoadDataInfo) userData != null)
      return;
    LogManager.LogError("Open UI form info is invalid.");
  }

  private void LoadAssetDependencyAssetCallback(
    string uiFormAssetName,
    string dependencyAssetName,
    int loadedCount,
    int totalCount,
    object userData)
  {
    if ((UILoadDataInfo) userData != null)
      return;
    LogManager.LogError("Open UI form info is invalid.");
  }

  private void PreloadAssetSuccessCallback(
    string uiAssetName,
    object uiAsset,
    float duration,
    object userData)
  {
    try
    {
      UILoadDataInfo loadInfo = (UILoadDataInfo) userData;
      if (loadInfo == null)
        throw new GameFrameworkException("Open Window form info is invalid.");
      this.m_UIFormsBeingLoaded.TryRemove(loadInfo.m_serialID, out string _);
      object uiFormInstance = this.InstantiateUI(uiAsset, loadInfo);
      if (uiFormInstance == null)
      {
        LogManager.LogError("Failed to instantiate UI for preload " + uiAssetName);
        ReferencePool.Release((IReference) loadInfo);
        Action<uint, GameObject> mCallBack = loadInfo.m_callBack;
        if (mCallBack == null)
          return;
        mCallBack(loadInfo.m_serialID, (GameObject) null);
      }
      else
      {
        UIInstanceObject uiInstanceObject = UIInstanceObject.Create(uiAssetName, uiAsset, uiFormInstance, loadInfo.m_windowID);
        this.m_InstancePool.Register(uiInstanceObject, true);
        GameObject target = (GameObject) uiInstanceObject.Target;
        this.m_InstancePool.Unspawn((object) target);
        Action<uint, GameObject> mCallBack = loadInfo.m_callBack;
        if (mCallBack != null)
          mCallBack(loadInfo.m_serialID, target);
        ReferencePool.Release((IReference) loadInfo);
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error in PreloadAssetSuccessCallback: " + ex.Message);
    }
  }

  private void PreloadAssetFailureCallback(
    string uiFormAssetName,
    LoadResourceStatus status,
    string errorMessage,
    object userData)
  {
    try
    {
      UILoadDataInfo uiLoadDataInfo = (UILoadDataInfo) userData;
      if (uiLoadDataInfo == null)
        throw new GameFrameworkException("PreLoad Asset form info is invalid.");
      this.m_UIFormsBeingLoaded.TryRemove(uiLoadDataInfo.m_serialID, out string _);
      LogManager.LogError (GameFramework.Utility.Text.Format<string, LoadResourceStatus, string>("PreLoad UI Window failure, asset name '{0}', status '{1}', error message '{2}'.", uiFormAssetName, status, errorMessage));
      Action<uint, GameObject> mCallBack = uiLoadDataInfo.m_callBack;
      if (mCallBack != null)
        mCallBack(uiLoadDataInfo.m_serialID, (GameObject) null);
      ReferencePool.Release((IReference) uiLoadDataInfo);
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error in PreloadAssetFailureCallback: " + ex.Message);
    }
  }

  private void PreloadAssetUpdateCallback(string uiFormAssetName, float progress, object userData)
  {
    if ((UILoadDataInfo) userData != null)
      return;
    LogManager.LogError("Open UI form info is invalid.");
  }

  private void PreloadAssetDependencyAssetCallback(
    string uiFormAssetName,
    string dependencyAssetName,
    int loadedCount,
    int totalCount,
    object userData)
  {
    if ((UILoadDataInfo) userData != null)
      return;
    LogManager.LogError("Open UI form info is invalid.");
  }

  private void UpdateStats()
  {
    try
    {
      this.m_Stats.LoadingAssetsCount = this.m_UIFormsBeingLoaded.Count;
      lock (this.m_ImgSpriteDictLock)
        this.m_Stats.CachedSpritesCount = this.m_ImgSpriteDict.Count;
      this.m_UiDataDictLock.EnterReadLock();
      try
      {
        this.m_Stats.Active3DObjectsCount = 0;
        foreach (KeyValuePair<int, List<UIObjectData>> keyValuePair in this.m_UiDataDict)
        {
          UIResManagerStats stats = this.m_Stats;
          int active3DobjectsCount = stats.Active3DObjectsCount;
          List<UIObjectData> uiObjectDataList = keyValuePair.Value;
          // ISSUE: explicit non-virtual call
          int count = uiObjectDataList != null ? (uiObjectDataList.Count) : 0;
          stats.Active3DObjectsCount = active3DobjectsCount + count;
        }
      }
      finally
      {
        this.m_UiDataDictLock.ExitReadLock();
      }
      UIResManagerStats stats1 = this.m_Stats;
      IObjectPool<UIInstanceObject> instancePool = this.m_InstancePool;
      int count1 = instancePool != null ? instancePool.Count : 0;
      stats1.PooledObjectsCount = count1;
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error updating stats: " + ex.Message);
      this.m_Stats.Reset();
    }
  }
}
