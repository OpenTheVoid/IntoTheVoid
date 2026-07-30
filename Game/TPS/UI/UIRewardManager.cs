// Decompiled with JetBrains decompiler
// Type: TPS.UI.UIRewardManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace TPS.UI;

public static class UIRewardManager
{
  private const int MaxCount = 3;
  private static readonly int CharacterLayer = LayerMask.NameToLayer("Character");
  private static readonly int CameraIgnoreLayer = LayerMask.NameToLayer("CameraIgnore");
  private static Camera _camera;
  private static Transform _boxParent;
  private static GameObject _rewardChestInterface;
  private static PlayableDirector _enterPlayableDirector;
  private static RewardChestEntityData _lastRewardChestEntityData;
  private static Transform _rewardChestWindow;
  private static bool _hasChanged;
  private static readonly Dictionary<int, Material> MaterialDict = new Dictionary<int, Material>();
  private static readonly Dictionary<int, RewardChestEntityData> ChestEntityDataDict = new Dictionary<int, RewardChestEntityData>();
  private static Action<PlayableDirector> _initCb;
  private static bool _skipped;
  private static bool _isProcessingQueue;
  private static readonly Queue<int> LoadQueue = new Queue<int>();

  private static Transform RewardChestWindow
  {
    get
    {
      return (UnityEngine.Object) UIRewardManager._rewardChestWindow == (UnityEngine.Object) null ? (UIRewardManager._rewardChestWindow = GameEntry.Lua.GetWindowByID(LuaWindowConfig.RewardChestWindow)) : UIRewardManager._rewardChestWindow;
    }
  }

  public static void InitRewardChest(
    GameObject prefab,
    PlayableDirector enterTimeline,
    Action<PlayableDirector> endCb = null)
  {
    UIRewardManager._skipped = false;
    UIRewardManager._hasChanged = false;
    UIRewardManager._initCb = endCb;
    UIRewardManager._rewardChestInterface = prefab;
    UIRewardManager._enterPlayableDirector = enterTimeline;
    UIRewardManager._camera = prefab.gameObject.GetComponentInChildren<Camera>();
    Light componentInChildren = UIRewardManager._rewardChestInterface.GetComponentInChildren<Light>();
    if ((bool) (UnityEngine.Object) componentInChildren)
      componentInChildren.enabled = true;
    if ((bool) (UnityEngine.Object) prefab)
      UIRewardManager._boxParent = prefab.transform.Find("Middle/Levels/Background/Interactor105/Bone002/Bone001/Box");
    if (!(bool) (UnityEngine.Object) enterTimeline || !(bool) (UnityEngine.Object) enterTimeline.playableAsset || !(bool) (UnityEngine.Object) UIRewardManager.RewardChestWindow)
      return;
    enterTimeline.stopped += new Action<PlayableDirector>(UIRewardManager.OnEnterRewardChestFinishedEvent);
    foreach (PlayableBinding output in enterTimeline.playableAsset.outputs)
    {
      if (!(output.streamName != "RewardChestWindow"))
      {
        Animator cachedComponent = GameObjectExtensions.GetCachedComponent<Animator>(UIRewardManager.RewardChestWindow.gameObject);
        if ((bool) (UnityEngine.Object) cachedComponent)
          UIRewardManager._enterPlayableDirector.SetGenericBinding(output.sourceObject, (UnityEngine.Object) cachedComponent);
      }
    }
  }

  public static void EnterRewardChest()
  {
    if ((UnityEngine.Object) UIRewardManager._enterPlayableDirector == (UnityEngine.Object) null)
      return;
    UIRewardManager._enterPlayableDirector.time = 0.0;
    UIRewardManager._enterPlayableDirector.Play();
  }

  private static void OnEnterRewardChestFinishedEvent(PlayableDirector playable)
  {
    Action<PlayableDirector> initCb = UIRewardManager._initCb;
    if (initCb != null)
      initCb(playable);
    playable.stopped -= new Action<PlayableDirector>(UIRewardManager.OnEnterRewardChestFinishedEvent);
  }

  public static void EnterRewardChest(int voidRelicID, bool isEnd)
  {
    if (voidRelicID <= 0)
      return;
    UniRx.Async.UniTaskExtensions.Forget(UIRewardManager.AsyncEnterRewardChest(voidRelicID, isEnd));
  }

  private static async UniTask AsyncEnterRewardChest(int voidRelicID, bool isEnd)
  {
    VoidRelicSht voidRelicSht = Singleton<ExcelDataLoader>.instance.Get<VoidRelicSht>(voidRelicID);
    RewardChestEntityData chestEntityData;
    if (voidRelicSht == null)
    {
      voidRelicSht = (VoidRelicSht) null;
      chestEntityData = new RewardChestEntityData();
    }
    else
    {
      chestEntityData = await UIRewardManager.AsyncLoadChestEntityData(voidRelicSht);
      if (chestEntityData.Entity == null)
      {
        voidRelicSht = (VoidRelicSht) null;
        chestEntityData = new RewardChestEntityData();
      }
      else if ((UnityEngine.Object) chestEntityData.SkinnedMeshRenderer == (UnityEngine.Object) null)
      {
        voidRelicSht = (VoidRelicSht) null;
        chestEntityData = new RewardChestEntityData();
      }
      else
      {
        Material[] materialArray = await UIRewardManager.AsyncLoadMaterialAsset(voidRelicSht);
        try
        {
          chestEntityData.SkinnedMeshRenderer.materials = materialArray;
          chestEntityData.Open.time = isEnd ? chestEntityData.Open.duration : 0.0;
          chestEntityData.Entity.BeObject.gameObject.SetLayer(UIRewardManager._hasChanged ? UIRewardManager.CameraIgnoreLayer : UIRewardManager.CharacterLayer);
          UIRewardManager._lastRewardChestEntityData = chestEntityData;
          voidRelicSht = (VoidRelicSht) null;
          chestEntityData = new RewardChestEntityData();
        }
        catch (Exception ex)
        {
          LogManager.LogError("[RewardChestComponent] => 设置材质时发生异常: " + ex.Message);
          voidRelicSht = (VoidRelicSht) null;
          chestEntityData = new RewardChestEntityData();
        }
        finally
        {
          if ((bool) (UnityEngine.Object) UIRewardManager._enterPlayableDirector)
            UIRewardManager._enterPlayableDirector.Play();
        }
      }
    }
  }

  public static void OpenChest()
  {
    if (UIRewardManager._lastRewardChestEntityData.Entity == null)
      return;
    Singleton<AudioManager>.instance.RoomAudioPause();
    UIRewardManager._lastRewardChestEntityData.Open.time = 0.0;
    UIRewardManager._lastRewardChestEntityData.Open.Play();
    UIRewardManager._skipped = false;
  }

  public static void SkipOpeningChest()
  {
    if (UIRewardManager._lastRewardChestEntityData.Entity == null)
      return;
    PlayableDirector open = UIRewardManager._lastRewardChestEntityData.Open;
    if (((UnityEngine.Object) open).IsNull() || !((Behaviour) open).isActiveAndEnabled || open.state != PlayState.Playing || UIRewardManager._skipped)
      return;
    open.time = open.duration - 0.1;
    UIRewardManager._skipped = true;
  }

  public static void SwitchRewardChest(int voidRelicID)
  {
    if (voidRelicID <= 0)
      return;
    UIRewardManager._hasChanged = true;
    UIRewardManager.LoadQueue.Enqueue(voidRelicID);
    UniRx.Async.UniTaskExtensions.Forget(UIRewardManager.ProcessLoadQueue());
  }

  private static async UniTask ProcessLoadQueue()
  {
    if (UIRewardManager._isProcessingQueue || UIRewardManager.LoadQueue.Count == 0)
      return;
    UIRewardManager._isProcessingQueue = true;
    try
    {
      int voidRelicID = 0;
      while (UIRewardManager.LoadQueue.Count > 0)
      {
        int num = UIRewardManager.LoadQueue.Dequeue();
        if (UIRewardManager.LoadQueue.Count <= 0)
        {
          voidRelicID = num;
          break;
        }
      }
      if (voidRelicID <= 0)
        return;
      try
      {
        CommonEntityData entity = UIRewardManager._lastRewardChestEntityData.Entity;
        if (entity != null)
        {
          CommonEntityObject beObject = entity.BeObject;
          if (beObject != null)
            beObject.gameObject.SetLayer(UIRewardManager.CameraIgnoreLayer);
        }
        await UIRewardManager.AsyncSwitchRewardChest(voidRelicID);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"Error loading rewardchest: {ex.Message} \n {ex.StackTrace}");
      }
    }
    finally
    {
      UIRewardManager._isProcessingQueue = false;
      if (UIRewardManager.LoadQueue.Count > 0)
        UIRewardManager.ProcessLoadQueue();
    }
  }

  private static async UniTask AsyncSwitchRewardChest(int voidRelicID)
  {
    VoidRelicSht voidRelicSht = Singleton<ExcelDataLoader>.instance.Get<VoidRelicSht>(voidRelicID);
    RewardChestEntityData chestEntityData;
    if (voidRelicSht == null)
    {
      voidRelicSht = (VoidRelicSht) null;
      chestEntityData = new RewardChestEntityData();
    }
    else
    {
      chestEntityData = await UIRewardManager.AsyncLoadChestEntityData(voidRelicSht);
      if (chestEntityData.Entity == null)
      {
        voidRelicSht = (VoidRelicSht) null;
        chestEntityData = new RewardChestEntityData();
      }
      else if ((UnityEngine.Object) chestEntityData.SkinnedMeshRenderer == (UnityEngine.Object) null)
      {
        voidRelicSht = (VoidRelicSht) null;
        chestEntityData = new RewardChestEntityData();
      }
      else
      {
        Material[] materialArray = await UIRewardManager.AsyncLoadMaterialAsset(voidRelicSht);
        try
        {
          chestEntityData.SkinnedMeshRenderer.materials = materialArray;
          chestEntityData.Switch.time = 0.0;
          UIRewardManager._lastRewardChestEntityData = chestEntityData;
          chestEntityData.Entity.BeObject.gameObject.SetLayer(UIRewardManager.CharacterLayer);
          voidRelicSht = (VoidRelicSht) null;
          chestEntityData = new RewardChestEntityData();
        }
        catch (Exception ex)
        {
          LogManager.LogError("[RewardChestComponent] => 设置材质时发生异常: " + ex.Message);
          voidRelicSht = (VoidRelicSht) null;
          chestEntityData = new RewardChestEntityData();
        }
        finally
        {
          if ((bool) (UnityEngine.Object) chestEntityData.Switch)
            chestEntityData.Switch.Play();
        }
      }
    }
  }

  private static async UniTask<RewardChestEntityData> AsyncLoadChestEntityData(
    VoidRelicSht voidRelicSht)
  {
    RewardChestEntityData chestEntityData = new RewardChestEntityData();
    if (voidRelicSht == null || UIRewardManager.ChestEntityDataDict.TryGetValue(voidRelicSht.ID, out chestEntityData))
      return chestEntityData;
    CommonEntityData commonEntityData = await UIRewardManager.AsyncLoadChestPrefab(voidRelicSht);
    if (commonEntityData == null)
      return chestEntityData;
    PlayableDirector component1 = commonEntityData.BeObject.transform.FindComponent("Open", "PlayableDirector") as PlayableDirector;
    PlayableDirector component2 = commonEntityData.BeObject.transform.FindComponent("Switch", "PlayableDirector") as PlayableDirector;
    UIRewardManager.ResetPlayableDirector(component1, new Action<PlayableDirector>(UIRewardManager.OnChestOpenFinishCB));
    UIRewardManager.ResetPlayableDirector(component2);
    chestEntityData.Entity = commonEntityData;
    chestEntityData.Open = component1;
    chestEntityData.Switch = component2;
    chestEntityData.SkinnedMeshRenderer = commonEntityData.BeObject.transform.Find("DrawingBox/DrawingBox_Material")?.GetComponent<SkinnedMeshRenderer>();
    UIRewardManager.ChestEntityDataDict.TryAdd(voidRelicSht.ID, chestEntityData);
    if ((bool) (UnityEngine.Object) component1 && (bool) (UnityEngine.Object) component1.playableAsset && (bool) (UnityEngine.Object) UIRewardManager.RewardChestWindow)
    {
      foreach (PlayableBinding output in component1.playableAsset.outputs)
      {
        switch (output.streamName)
        {
          case "RewardChestWindow":
            Animator cachedComponent = GameObjectExtensions.GetCachedComponent<Animator>(UIRewardManager.RewardChestWindow.gameObject);
            if ((bool) (UnityEngine.Object) cachedComponent)
            {
              component1.SetGenericBinding(output.sourceObject, (UnityEngine.Object) cachedComponent);
              continue;
            }
            continue;
          case "Camera":
            Animator component3 = UIRewardManager._camera?.GetComponent<Animator>();
            if ((bool) (UnityEngine.Object) component3)
            {
              component1.SetGenericBinding(output.sourceObject, (UnityEngine.Object) component3);
              continue;
            }
            continue;
          default:
            continue;
        }
      }
    }
    return chestEntityData;
  }

  private static async UniTask<CommonEntityData> AsyncLoadChestPrefab(VoidRelicSht voidRelicSht)
  {
    if (voidRelicSht == null)
      return (CommonEntityData) null;
    bool loaded = false;
    CommonEntityData entityData = EntityExtension.ShowCutSceneEntity(voidRelicSht.ModelResource, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      loaded = true;
      if ((bool) (UnityEngine.Object) UIRewardManager._boxParent)
        entity.transform.SetParent(UIRewardManager._boxParent);
      entity.transform.localPosition = Vector3.zero;
      entity.transform.localRotation = Quaternion.identity;
      entity.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
    }));
    await UniTask.WaitUntil((Func<bool>) (() => loaded));
    return entityData;
  }

  private static async UniTask<Material[]> AsyncLoadMaterialAsset(VoidRelicSht voidRelicSht)
  {
    if (voidRelicSht?.RewardBoxTextures == null || voidRelicSht.RewardBoxTextures.Length < 2)
      return (Material[]) null;
    Material[] materials = new Material[2];
    for (int i = 0; i < voidRelicSht.RewardBoxTextures.Length; ++i)
    {
      int resID = voidRelicSht.RewardBoxTextures[i];
      Material material;
      if (UIRewardManager.MaterialDict.TryGetValue(resID, out material))
      {
        materials[i] = material;
      }
      else
      {
        string resPath;
        UIRewardManager.GetMaterialPathName(resID, out resPath);
        if (string.IsNullOrEmpty(resPath))
        {
          LogManager.LogError($"[UIRewardChestManager]=>无法获取材质路径，ResID={resID}");
          return (Material[]) null;
        }
        material = await ResourceManager.LoadAssetsAsync<Material>(resPath);
        if ((bool) (UnityEngine.Object) material)
        {
          UIRewardManager.MaterialDict[resID] = material;
          materials[i] = material;
        }
      }
    }
    return materials;
  }

  private static void ResetPlayableDirector(
    PlayableDirector playableDirector,
    Action<PlayableDirector> stopped = null)
  {
    if ((UnityEngine.Object) playableDirector == (UnityEngine.Object) null)
      return;
    playableDirector.playOnAwake = false;
    ((Behaviour) playableDirector).enabled = true;
    playableDirector.time = 0.0;
    playableDirector.stopped += stopped;
  }

  private static void GetMaterialPathName(int resID, out string resPath)
  {
    resPath = string.Empty;
    if (resID == 0)
      return;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    resPath = AssetPathUtility.GetMaterialAsset(empty);
  }

  private static void OnChestOpenFinishCB(PlayableDirector playable)
  {
    UIRewardManager.EnterRewardChest();
    Singleton<AudioManager>.GetInstance().RoomAudioResume();
    GlobalEvent.DispatchEvent("ChestOpenFinish");
  }

  private static void RecordAndCleanChestData(int resID, RewardChestEntityData chestEntityData)
  {
    if (UIRewardManager.ChestEntityDataDict == null || chestEntityData.Entity == null)
      return;
    if (UIRewardManager.ChestEntityDataDict.Count >= 3)
    {
      foreach (KeyValuePair<int, RewardChestEntityData> keyValuePair in UIRewardManager.ChestEntityDataDict)
      {
        if (keyValuePair.Value.Entity != null)
          EntityExtension.HideEntityWithLoading(keyValuePair.Value.Entity.Id);
      }
      UIRewardManager.ChestEntityDataDict.Clear();
    }
    UIRewardManager.ChestEntityDataDict.TryAdd(resID, chestEntityData);
  }

  public static void HideCurrentChest()
  {
    CommonEntityData entity = UIRewardManager._lastRewardChestEntityData.Entity;
    if (entity == null)
      return;
    entity.BeObject.gameObject.SetLayer(UIRewardManager.CameraIgnoreLayer);
  }

  public static void ShowCurrentChest()
  {
    CommonEntityData entity = UIRewardManager._lastRewardChestEntityData.Entity;
    if (entity == null)
      return;
    entity.BeObject.gameObject.SetLayer(UIRewardManager.CharacterLayer);
  }

  public static void ExitRewardChest(UIDisplayRTComponent displayRTComponent)
  {
    UniRx.Async.UniTaskExtensions.Forget(UIRewardManager.AsyncUnloadAsset(displayRTComponent));
    UIRewardManager._camera = (Camera) null;
    UIRewardManager._boxParent = (Transform) null;
    UIRewardManager._hasChanged = false;
    UIRewardManager._rewardChestInterface = (GameObject) null;
    UIRewardManager._enterPlayableDirector = (PlayableDirector) null;
    UIRewardManager._lastRewardChestEntityData.Clear();
  }

  private static async UniTask AsyncUnloadAsset(UIDisplayRTComponent displayRTComponent)
  {
    UniTask uniTask = UIRewardManager.AsyncUnloadMaterials();
    await uniTask;
    uniTask = UIRewardManager.AsyncUnloadChestEntityData();
    await uniTask;
    if (!(bool) (UnityEngine.Object) displayRTComponent)
      return;
    displayRTComponent.Dispose();
  }

  private static async UniTask AsyncUnloadMaterials()
  {
    if (UIRewardManager.MaterialDict == null || UIRewardManager.MaterialDict.Count == 0)
      return;
    foreach (KeyValuePair<int, Material> keyValuePair in UIRewardManager.MaterialDict.Where<KeyValuePair<int, Material>>((Func<KeyValuePair<int, Material>, bool>) (pair => (UnityEngine.Object) pair.Value != (UnityEngine.Object) null)))
      ResourceManager.UnloadAsset((object) keyValuePair.Value);
    UIRewardManager.MaterialDict.Clear();
  }

  private static async UniTask AsyncUnloadChestEntityData()
  {
    if (UIRewardManager.ChestEntityDataDict == null || UIRewardManager.ChestEntityDataDict.Count == 0)
      return;
    foreach (KeyValuePair<int, RewardChestEntityData> keyValuePair in UIRewardManager.ChestEntityDataDict)
    {
      if (keyValuePair.Value.Entity != null)
        EntityExtension.HideEntityWithLoading(keyValuePair.Value.Entity.Id);
    }
    UIRewardManager.ChestEntityDataDict.Clear();
    int num = await UniTask.DelayFrame(1);
  }
}
