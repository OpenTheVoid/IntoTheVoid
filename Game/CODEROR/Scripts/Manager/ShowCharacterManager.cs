// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Manager.ShowCharacterManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UI.ThreeDimensional;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Manager;

public class ShowCharacterManager
{
  private readonly Dictionary<int, IObject3DLoad> _characterDataPool = new Dictionary<int, IObject3DLoad>();
  private readonly HashSet<int> _dataToShowObjectMap = new HashSet<int>();
  private readonly Dictionary<int, int> _referenceCount = new Dictionary<int, int>();
  private readonly Dictionary<int, float> _lastAccessTime = new Dictionary<int, float>();
  private readonly HashSet<int> _currentlyDisplayedCharacters = new HashSet<int>();
  private readonly Queue<ShowCharacterManager.LoadRequestByID> _loadQueue = new Queue<ShowCharacterManager.LoadRequestByID>();
  private ShowCharacterManager.LoadRequestByID _loadRequestByID;
  private bool _isProcessingQueue;
  private const float CACHE_EXPIRE_TIME = 60f;
  private const float CLEANUP_INTERVAL = 10f;

  public ShowCharacterManager() => GameEntry.Base.StartCoroutine(this.PeriodicCleanup());

  private IEnumerator PeriodicCleanup()
  {
    while (true)
    {
      yield return (object) new WaitForSeconds(10f);
      this.CleanupExpiredCache();
    }
  }

  public void LoadCharacterByID(
    int resID,
    string resPath,
    Vector3? angle,
    UIObject3DBase uiObject,
    IUIObject3DAnimInter animData,
    I3DOtherLoadInfo otherLoadInfo,
    Action<GameObject> callBack,
    Action onLoadBefore,
    Action<IObject3DLoad> onLoaded,
    Action<string> onError = null)
  {
    this._loadQueue.Enqueue(new ShowCharacterManager.LoadRequestByID()
    {
      resID = resID,
      resPath = resPath,
      angle = angle,
      uiObject = uiObject,
      animData = animData,
      otherLoadInfo = otherLoadInfo,
      onLoadedBefore = onLoadBefore,
      callBack = callBack,
      onLoaded = onLoaded,
      onError = onError
    });
    if (this._isProcessingQueue)
      return;
    this.ProcessLoadQueue();
  }

  private bool ShouldCreateNewDataType(
    IUIObject3DAnimInter animData,
    IObject3DLoad existingData,
    I3DOtherLoadInfo otherLoadInfo)
  {
    if (animData != null && existingData is UIObject3DItemData || animData == null && existingData is UIObject3DCharacterData)
      return true;
    System.Type createCharacterType = this.GetCreateCharacterType(otherLoadInfo, animData);
    return existingData.GetType() != createCharacterType;
  }

  public IObject3DLoad GetOrCreateCharacterData(
    int resID,
    string resPath,
    Vector3? angle,
    UIObject3DBase d3Script,
    IUIObject3DAnimInter animData,
    I3DOtherLoadInfo otherLoadInfo,
    Action<GameObject> callBack)
  {
    IObject3DLoad characterDataByType;
    if (this._characterDataPool.TryGetValue(resID, out characterDataByType))
    {
      if (this.ShouldCreateNewDataType(animData, characterDataByType, otherLoadInfo))
      {
        characterDataByType.Release();
        characterDataByType = this.CreateCharacterDataByType(otherLoadInfo, animData);
        this._characterDataPool[resID] = characterDataByType;
      }
      characterDataByType.SetLoadData(resID, resPath, angle, d3Script, animData, otherLoadInfo, callBack);
      this._referenceCount[resID] = CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this._referenceCount, resID, 0) + 1;
      this._lastAccessTime[resID] = Time.time;
    }
    else
    {
      characterDataByType = this.CreateCharacterDataByType(otherLoadInfo, animData);
      characterDataByType.SetLoadData(resID, resPath, angle, d3Script, animData, otherLoadInfo, callBack);
      this._characterDataPool[resID] = characterDataByType;
      this._referenceCount[resID] = 1;
      this._lastAccessTime[resID] = Time.time;
    }
    return characterDataByType;
  }

  private IObject3DLoad CreateCharacterDataByType(
    I3DOtherLoadInfo otherLoadInfo,
    IUIObject3DAnimInter animData)
  {
    return Activator.CreateInstance(this.GetCreateCharacterType(otherLoadInfo, animData)) as IObject3DLoad;
  }

  private System.Type GetCreateCharacterType(
    I3DOtherLoadInfo otherLoadInfo,
    IUIObject3DAnimInter animData)
  {
    if (otherLoadInfo is PetHelpData)
      return typeof (UIObject3DPetData);
    return animData != null ? typeof (UIObject3DCharacterData) : typeof (UIObject3DItemData);
  }

  public void MarkCharacterAsDisplayed(int resID)
  {
    this._currentlyDisplayedCharacters.Add(resID);
    if (!this._lastAccessTime.ContainsKey(resID))
      return;
    this._lastAccessTime[resID] = Time.time;
  }

  public void UnmarkCharacterAsDisplayed(int resID)
  {
    this._currentlyDisplayedCharacters.Remove(resID);
  }

  private async UniTask ProcessLoadQueue()
  {
    ShowCharacterManager manager = this;
    if (manager._isProcessingQueue || manager._loadQueue.Count == 0)
      return;
    manager._isProcessingQueue = true;
    try
    {
      while (manager._loadQueue.Count > 0)
      {
        ShowCharacterManager.LoadRequestByID loadRequestById = manager._loadQueue.Dequeue();
        if (manager._loadQueue.Count > 0)
        {
          Action<string> onError = loadRequestById.onError;
          if (onError != null)
            onError("Cancelled due to newer request");
        }
        else
        {
          manager._loadRequestByID = loadRequestById;
          break;
        }
      }
      if (manager._loadRequestByID == null)
        return;
      try
      {
        manager._loadRequestByID.onLoadedBefore();
        manager._loadRequestByID.InitData(manager);
        manager._loadRequestByID.characterData.StartLoad();
        await manager.WaitForCharacterLoadComplete(manager._loadRequestByID.characterData, manager._loadRequestByID.onLoaded, manager._loadRequestByID.onError);
      }
      catch (Exception ex)
      {
        Action<string> onError = manager._loadRequestByID.onError;
        if (onError == null)
          return;
        onError(ex.Message);
      }
    }
    finally
    {
      manager._isProcessingQueue = false;
      manager._loadRequestByID = (ShowCharacterManager.LoadRequestByID) null;
      if (manager._loadQueue.Count > 0)
        manager.ProcessLoadQueue();
    }
  }

  private async UniTask WaitForCharacterLoadComplete(
    IObject3DLoad characterData,
    Action<IObject3DLoad> onLoaded,
    Action<string> onError)
  {
    if (characterData == null)
    {
      Action<string> action = onError;
      if (action == null)
        return;
      action("Character data is null");
    }
    else
    {
      float elapsed = 0.0f;
      bool isCompleted = false;
      float startTime = Time.time;
      while ((double) Time.time - (double) startTime < 10.0)
      {
        if ((UnityEngine.Object) characterData.GetBeObject != (UnityEngine.Object) null && characterData.IsLoadingComplete)
        {
          if (isCompleted)
            return;
          isCompleted = true;
          if (this._lastAccessTime.ContainsKey(characterData.ResID))
            this._lastAccessTime[characterData.ResID] = Time.time;
          onLoaded(characterData);
          return;
        }
        await UniTask.Delay(TimeSpan.FromSeconds(0.10000000149011612));
        elapsed += 0.1f;
      }
      if (isCompleted)
        return;
      string str = $"Character {characterData.ResID} load timeout after {(ValueType) 10f} seconds";
      Action<string> action = onError;
      if (action == null)
        return;
      action(str);
    }
  }

  private void CleanupExpiredCache()
  {
    float time = Time.time;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, float> keyValuePair in this._lastAccessTime)
    {
      int key = keyValuePair.Key;
      float num = keyValuePair.Value;
      if ((double) time - (double) num > 60.0 && !this._currentlyDisplayedCharacters.Contains(key) && CollectionExtensions.GetValueOrDefault<int, int>((IReadOnlyDictionary<int, int>) this._referenceCount, key, 0) <= 0)
        intList.Add(key);
    }
    foreach (int key in intList)
    {
      IObject3DLoad object3Dload;
      if (this._characterDataPool.TryGetValue(key, out object3Dload))
      {
        if (this._dataToShowObjectMap.Contains(object3Dload.GetUid))
          this._dataToShowObjectMap.Remove(object3Dload.GetUid);
        object3Dload.Release();
        this._characterDataPool.Remove(key);
        this._lastAccessTime.Remove(key);
        this._referenceCount.Remove(key);
        this._currentlyDisplayedCharacters.Remove(key);
      }
    }
    int count = intList.Count;
  }

  public void ManualCleanupExpiredCache() => this.CleanupExpiredCache();

  public void ClearAll()
  {
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, IObject3DLoad> keyValuePair in this._characterDataPool)
    {
      if (keyValuePair.Value.IsLoadingComplete)
        intList.Add(keyValuePair.Key);
    }
    foreach (int key in intList)
    {
      IObject3DLoad object3Dload;
      if (this._characterDataPool.TryGetValue(key, out object3Dload))
      {
        if (this._dataToShowObjectMap.Contains(object3Dload.GetUid))
          this._dataToShowObjectMap.Remove(object3Dload.GetUid);
        object3Dload.Release();
        this._characterDataPool.Remove(key);
        this._lastAccessTime.Remove(key);
        this._referenceCount.Remove(key);
        this._currentlyDisplayedCharacters.Remove(key);
      }
    }
    this.ReleaseCurrentRequest();
    this._isProcessingQueue = false;
    this._loadQueue.Clear();
  }

  public bool IsPetManager()
  {
    if (this._characterDataPool == null)
      return false;
    foreach (KeyValuePair<int, IObject3DLoad> keyValuePair in this._characterDataPool)
    {
      if (keyValuePair.Value is UIObject3DPetData)
        return true;
    }
    return false;
  }

  private void ReleaseCurrentRequest()
  {
    if (this._loadRequestByID != null && !this._loadRequestByID.characterData.IsLoadingComplete)
      this._loadRequestByID.characterData.Recycle();
    this._loadRequestByID = (ShowCharacterManager.LoadRequestByID) null;
  }

  public class LoadRequestByID
  {
    public int resID;
    public string resPath;
    public Vector3? angle;
    public UIObject3DBase uiObject;
    public IUIObject3DAnimInter animData;
    public I3DOtherLoadInfo otherLoadInfo;
    public Action<GameObject> callBack;
    public Action onLoadedBefore;
    public Action<IObject3DLoad> onLoaded;
    public Action<string> onError;
    public IObject3DLoad characterData;

    public void InitData(ShowCharacterManager manager)
    {
      this.characterData = manager.GetOrCreateCharacterData(this.resID, this.resPath, this.angle, this.uiObject, this.animData, this.otherLoadInfo, this.callBack);
    }
  }
}
