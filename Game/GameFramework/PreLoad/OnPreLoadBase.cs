// Decompiled with JetBrains decompiler
// Type: GameFramework.PreLoad.OnPreLoadBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Event;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityGameFramework.Editor;
using UnityGameFramework.Runtime;

#nullable disable
namespace GameFramework.PreLoad;

public class OnPreLoadBase : IPreLoadInterface
{
  public GameFrameworkAction<float> StartLoadEvent;
  public GameFrameworkAction<float> LoadingEvent;
  public GameFrameworkAction<float> EndLoadEvent;
  protected PreLoadState _loadState;
  protected int _totalCount;
  protected int _finishCount;
  protected Dictionary<int, UnityGameFramework.Runtime.Entity> preloadEntity;
  protected Queue<string> _needLoadClip;
  protected Queue<int> _needLoadAllEffect;
  protected Queue<int> _needLoadAllEntity;
  protected Queue<PreLoadEntityData> _needLoadCommonEntity;
  private UniTaskCompletionSource<bool> tcs;
  protected Queue<ScriptData> _entityScriptObjectPath;
  protected Queue<ScriptData> _skillScriptObjectPath;
  protected Queue<ScriptData> _buffScriptObjectPath;
  protected Queue<ScriptData> _effectScriptObjectPath;
  protected int index;
  private float _waitVideoTime;
  private const float MaxWaitVideoTime = 1f;

  protected virtual int loadLimit { get; set; } = PreLoadConfig.BaseLoadLimit;

  public OnPreLoadBase()
  {
    this.StartLoadEvent = (GameFrameworkAction<float>) null;
    this.LoadingEvent = (GameFrameworkAction<float>) null;
    this.EndLoadEvent = (GameFrameworkAction<float>) null;
    this._loadState = (PreLoadState) 0;
    this.index = 0;
    this._totalCount = 0;
    this._finishCount = 0;
    this._waitVideoTime = 0.0f;
    this.tcs = new UniTaskCompletionSource<bool>();
    this.preloadEntity = new Dictionary<int, UnityGameFramework.Runtime.Entity>();
    this._needLoadAllEffect = new Queue<int>();
    this._needLoadAllEntity = new Queue<int>();
    this._needLoadCommonEntity = new Queue<PreLoadEntityData>();
    this._entityScriptObjectPath = new Queue<ScriptData>();
    this._skillScriptObjectPath = new Queue<ScriptData>();
    this._buffScriptObjectPath = new Queue<ScriptData>();
    this._effectScriptObjectPath = new Queue<ScriptData>();
    EventComponent component = UnityGameFramework.Runtime.GameEntry.GetComponent<EventComponent>();
    component.Subscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess));
    component.Subscribe(ShowEntityFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntityFailure));
    GameFrameworkEntry.GetModule<IPreLoadManager>().AddPreLoadTask((IPreLoadInterface) this);
  }

  public void Clear()
  {
    this.preloadEntity.Clear();
    this._needLoadAllEffect?.Clear();
    this._needLoadAllEntity?.Clear();
    this._needLoadCommonEntity?.Clear();
  }

  public void AddTotalCount() => ++this._totalCount;

  public UniTask<bool> Load() => this.tcs.Task;

  private void OnShowEntitySuccess(object sender, GameEventArgs e)
  {
    ShowEntitySuccessEventArgs successEventArgs = (ShowEntitySuccessEventArgs) e;
    int id = successEventArgs.Entity.Id;
    if (this.preloadEntity.ContainsKey(id))
    {
      this.preloadEntity[successEventArgs.Entity.Id] = successEventArgs.Entity;
      EntityExtension.SetEntityInstanceLocked(successEventArgs.Entity, true);
      PreloadCoordinator.Instance.RegisterLockedEntity(id, successEventArgs.Entity);
    }
    ResourceLoadMonitor.CompleteInstantiate(id, true);
    PreloadCoordinator.Instance.MarkInstanceFinished(id, true);
  }

  private void OnShowEntityFailure(object sender, GameEventArgs e)
  {
    PreloadCoordinator.Instance.MarkInstanceFinished(0, false);
    ResourceLoadMonitor.CompleteInstantiate(0, false, "ShowEntity failure");
  }

  public void Update(float elapseSeconds, float realElapseSeconds)
  {
    if (this._loadState == (PreLoadState)1)
      this._loadState = (PreLoadState) 3;
    if (this._loadState == (PreLoadState) 0)
    {
      if (VideoManager.CheckLoadingMediaIsLoaded() || (double) this._waitVideoTime >= 1.0)
      {
        this._loadState = (PreLoadState) 1;
        this.StartLoad();
      }
      else
        this._waitVideoTime += realElapseSeconds;
    }
    if (this._loadState == (PreLoadState)3)
    {
      this.LoadUpdate();
      this.Loading();
    }
    int total = PreloadCoordinator.Instance.GetTotal();
    int finished = PreloadCoordinator.Instance.GetFinished();
    if (total != 0 && finished >= total && this._loadState == (PreLoadState)3)
      this._loadState = (PreLoadState) 4;
    if (this._loadState != (PreLoadState)4)
      return;
    this.LoadEnd();
  }

  public void Shutdown()
  {
    this.tcs.TrySetCanceled();
    this.UnsubscribeEvents();
  }

  private void UnsubscribeEvents()
  {
    if (GameEntry.Event.Check(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess)))
      GameEntry.Event.Unsubscribe(ShowEntitySuccessEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntitySuccess));
    if (!GameEntry.Event.Check(ShowEntityFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntityFailure)))
      return;
    GameEntry.Event.Unsubscribe(ShowEntityFailureEventArgs.EventId, new EventHandler<GameEventArgs>(this.OnShowEntityFailure));
  }

  public void SetLoadLimit(int limit)
  {
    if (limit <= 0)
      return;
    this.loadLimit = limit;
  }

  protected virtual void StartLoad() => this.StartLoadEvent?.Invoke(0.0f);

  protected virtual void LoadUpdate()
  {
    if (!this.LoadEffect() || !this.LoadEntity())
      return;
    this.LoadCommonEntity();
  }

  private bool LoadEntity()
  {
    while (this._needLoadAllEntity.Count > 0)
    {
      int num1 = this._needLoadAllEntity.Dequeue();
      ++this.index;
      int num2 = EntityExtension.PreLoadEntity(num1);
      if (num2 != 0)
      {
        this.preloadEntity.Add(num2, (UnityGameFramework.Runtime.Entity) null);
        PreloadCoordinator.Instance.RegisterInstance(PreloadResourceType.Entity, num1, num2);
        if (this.index > this.loadLimit)
        {
          this.index -= this.loadLimit;
          return false;
        }
      }
    }
    return true;
  }

  private bool LoadCommonEntity()
  {
    while (this._needLoadCommonEntity.Count > 0)
    {
      PreLoadEntityData preLoadEntityData = this._needLoadCommonEntity.Dequeue();
      ++this.index;
      CommonEntityData commonEntityData = EntityExtension.PreloadCommonEntity(preLoadEntityData.ID, preLoadEntityData.GroupName);
      if (commonEntityData != null)
      {
        this.preloadEntity.Add(commonEntityData.Id, (UnityGameFramework.Runtime.Entity) null);
        PreloadCoordinator.Instance.RegisterInstance(PreloadResourceType.CommonEntity, preLoadEntityData.ID, commonEntityData.Id);
        if (this.index > this.loadLimit)
        {
          this.index -= this.loadLimit;
          return false;
        }
      }
    }
    return true;
  }

  private bool LoadEffect()
  {
    while (this._needLoadAllEffect.Count > 0)
    {
      int num = this._needLoadAllEffect.Dequeue();
      ++this.index;
      EffectData effectData = EntityExtension.PreloadEffectEntity(num, EffectCompose.Default(num));
      if (effectData != null)
      {
        this.preloadEntity.Add(effectData.Id, (UnityGameFramework.Runtime.Entity) null);
        PreloadCoordinator.Instance.RegisterInstance(PreloadResourceType.Effect, num, effectData.Id);
      }
      if (this.index > this.loadLimit)
      {
        this.index -= this.loadLimit;
        return false;
      }
    }
    return true;
  }

  protected virtual void LoadEnd()
  {
    this.tcs.TrySetResult(true);
    this._totalCount = 0;
    this._finishCount = 0;
    this._needLoadAllEffect.Clear();
    this._needLoadAllEntity.Clear();
    this._needLoadCommonEntity?.Clear();
    this.UnsubscribeEvents();
    GameFrameworkEntry.GetModule<IPreLoadManager>().RemovePreLoadTask((IPreLoadInterface) this);
    this.EndLoadEvent?.Invoke(100f);
  }

  protected virtual void Loading()
  {
    int total = PreloadCoordinator.Instance.GetTotal();
    int finished = PreloadCoordinator.Instance.GetFinished();
    this.LoadingEvent?.Invoke(total > 0 ? (float) ((double) finished / (double) total * 100.0) : 0.0f);
  }

  protected virtual void CollectEntity(int id, int count)
  {
    if (!EntityExtension.CheckEntity(id, out string _))
      return;
    for (int index = 0; index < count; ++index)
    {
      PreloadCoordinator.Instance.RegisterEntity(id, 1);
      this._needLoadAllEntity.Enqueue(id);
    }
  }

  protected virtual void CollectEffect(int id, int count)
  {
    if (!EntityExtension.CheckEffectEntity(id, out string _))
      return;
    for (int index = 0; index < count; ++index)
    {
      PreloadCoordinator.Instance.RegisterEffect(id, 1);
      this._needLoadAllEffect.Enqueue(id);
    }
  }

  protected virtual void CollectCommonEntity(int id, int count = 1, string groupName = "CommonEntity")
  {
    if (id <= 0)
      return;
    for (int index = 0; index < count; ++index)
    {
      PreloadCoordinator.Instance.RegisterCommonEntity(id, 1, groupName);
      this._needLoadCommonEntity.Enqueue(new PreLoadEntityData()
      {
        ID = id,
        GroupName = groupName
      });
    }
  }

  protected void UIStartLoad(float progress)
  {
    Singleton<VideoManager>.instance.PlayLoadingMedia();
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LoadingWindow);
    GameEntry.Lua.TryOpenBroadcastWindow();
    LuaCSharpBridgeUtil.UpdateLoading(0);
  }

  protected void LoadEnemyScript(EnemyUnit beUnit)
  {
    int excelID = beUnit.ExcelID;
    string enemyAssetPath = AssetPathUtility.GetEnemyAssetPath(excelID);
    if (string.IsNullOrEmpty(enemyAssetPath))
      return;
    EnemyAsset data1 = Singleton<EnemyManager>.GetInstance().GetData(excelID);
    if ((UnityEngine.Object) data1 != (UnityEngine.Object) null)
      this.OnCollectEnemyAsset(data1);
    else
      ResourceManager.LoadAsset<EnemyAsset>(enemyAssetPath, (CallBack<EnemyAsset>) (data =>
      {
        Singleton<EnemyManager>.GetInstance().AddData(excelID, data);
        this.OnCollectEnemyAsset(data);
      }));
  }

  protected virtual void OnCollectEnemyAsset(EnemyAsset asset)
  {
  }

  protected void UILoading(float progress) => LuaCSharpBridgeUtil.UpdateLoading((int) progress);
}
