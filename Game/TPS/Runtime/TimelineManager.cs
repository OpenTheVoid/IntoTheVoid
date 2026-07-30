// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TimelineManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPS.UI;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

#nullable disable
namespace TPS.RunTime;

public class TimelineManager : BattleSingletonBase<TimelineManager>
{
  public static bool LandLock;
  private Dictionary<int, BindingData> _bindingDataDic;
  private Dictionary<int, TimelineBase> _timelines;
  private Dictionary<int, List<TimelineBase>> _timelineInRoom;
  private bool _roomSwitchCutsceneIsPlaying;
  private bool _roomVideoIsPlaying;
  private PlayableDirector _roomSwitchPlayable;
  private CommonEntityObject _roomSwitchEntity;
  private const int DEFAULT_FRAME_DELAY = 1;
  private const int CINEMACHINE_BRAIN_DELAY = 5;
  private static CharacterManager _characterManager;
  private static AlliedManager _alliedManager;
  private static InteractiveManager _interactiveManager;
  private static CameraManager _cameraManager;
  private static CutSceneManager _cutSceneManager;

  private uint WindowSerID { set; get; }

  public override void OnEnter()
  {
    TimelineManager.LandLock = false;
    this.WindowSerID = 0U;
    this._timelines = new Dictionary<int, TimelineBase>();
    this._bindingDataDic = new Dictionary<int, BindingData>();
    this._timelineInRoom = new Dictionary<int, List<TimelineBase>>();
    this.ResetDelegates();
    this.RegisterEvent();
  }

  protected override void OnExit()
  {
    TimelineManager.LandLock = false;
    this.WindowSerID = 0U;
    this._timelines?.Clear();
    this._timelines = (Dictionary<int, TimelineBase>) null;
    this._timelineInRoom?.Clear();
    this._timelineInRoom = (Dictionary<int, List<TimelineBase>>) null;
    this._bindingDataDic?.Clear();
    this._bindingDataDic = (Dictionary<int, BindingData>) null;
    this.UnregisterEvent();
    this.ResetDelegates();
    this.ReleaseTimelineWindow();
    TimelineManager.ClearManagerCache();
  }

  private void RegisterEvent()
  {
    this.RegisterDelegateEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, ISpawnerAppear>("EnemyAppearEvent", new Action<int, int, ISpawnerAppear>(this.OnEnterEnemyAppearTimeline));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int?>("ExitRoom", new Action<int?>(this.ExitLastRoomTimeline));
  }

  private void UnregisterEvent()
  {
    this.UnregisterDelegateEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, ISpawnerAppear>("EnemyAppearEvent", new Action<int, int, ISpawnerAppear>(this.OnEnterEnemyAppearTimeline));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int?>("ExitRoom", new Action<int?>(this.ExitLastRoomTimeline));
  }

  public void EnterTimeline(int timelineID, Action onLoadSuccessCB = null, Action stoppedCB = null)
  {
    if (timelineID <= 0)
    {
      LogManager.LogError($"[EnterTimeline]=>播放失败，TimelineID={timelineID}");
      if (onLoadSuccessCB != null)
        onLoadSuccessCB();
      if (stoppedCB == null)
        return;
      stoppedCB();
    }
    else
      this.EnterTimeline(Singleton<ExcelDataLoader>.instance.Get<TimelineSht>(timelineID), onLoadSuccessCB, stoppedCB);
  }

  public void EnterTimeline(TimelineSht timelineSht, Action onLoadSuccessCB = null, Action stoppedCB = null)
  {
    if (timelineSht == null)
    {
      LogManager.LogError("[EnterTimeline]=>播放失败，未找到TimelineSht");
      if (onLoadSuccessCB != null)
        onLoadSuccessCB();
      if (stoppedCB == null)
        return;
      stoppedCB();
    }
    else
    {
      TimelineBase timelineInterface = TimelineManager.GetTimelineInterface(timelineSht, onLoadSuccessCB, stoppedCB);
      if (timelineInterface == null)
      {
        LogManager.LogError("[EnterTimeline]=>播放失败，未找到TimelineSht");
        if (onLoadSuccessCB != null)
          onLoadSuccessCB();
        if (stoppedCB == null)
          return;
        stoppedCB();
      }
      else
      {
        timelineInterface.EnterTimeline();
        this._timelines?.TryAdd(timelineSht.LinkPrefab, timelineInterface);
        this.RecordTimelineBase(timelineInterface);
      }
    }
  }

  public TimelineBase NewEnterTimeline(int timelineID, Action onLoadSuccessCB = null, Action stoppedCB = null)
  {
    if (timelineID > 0)
      return this.NewEnterTimeline(Singleton<ExcelDataLoader>.instance.Get<TimelineSht>(timelineID), onLoadSuccessCB, stoppedCB);
    LogManager.LogError($"[EnterTimeline]=>播放失败，TimelineID={timelineID}");
    if (onLoadSuccessCB != null)
      onLoadSuccessCB();
    if (stoppedCB != null)
      stoppedCB();
    return (TimelineBase) null;
  }

  public TimelineBase NewEnterTimeline(
    TimelineSht timelineSht,
    Action onLoadSuccessCB = null,
    Action stoppedCB = null)
  {
    if (timelineSht == null)
    {
      LogManager.LogError("[EnterTimeline]=>播放失败，未找到TimelineSht");
      if (onLoadSuccessCB != null)
        onLoadSuccessCB();
      if (stoppedCB != null)
        stoppedCB();
      return (TimelineBase) null;
    }
    TimelineBase timelineInterface = TimelineManager.GetTimelineInterface(timelineSht, onLoadSuccessCB, stoppedCB);
    if (timelineInterface == null)
    {
      LogManager.LogError("[EnterTimeline]=>播放失败，未找到TimelineSht");
      if (onLoadSuccessCB != null)
        onLoadSuccessCB();
      if (stoppedCB != null)
        stoppedCB();
      return (TimelineBase) null;
    }
    timelineInterface.EnterTimeline();
    this._timelines?.TryAdd(timelineSht.LinkPrefab, timelineInterface);
    this.RecordTimelineBase(timelineInterface);
    return timelineInterface;
  }

  public void ExitLastRoomTimeline(int? roomID)
  {
    if (this._timelineInRoom == null || this._timelineInRoom.Count == 0 || !roomID.HasValue)
      return;
    foreach (KeyValuePair<int, List<TimelineBase>> keyValuePair in this._timelineInRoom)
    {
      int key = keyValuePair.Key;
      int? nullable = roomID;
      int valueOrDefault = nullable ?? default;
      if (key == valueOrDefault & nullable.HasValue && keyValuePair.Value != null && keyValuePair.Value.Count != 0)
      {
        foreach (TimelineBase timelineBase in keyValuePair.Value)
        {
          if (timelineBase.IsPlaying)
            timelineBase.ForceExitTimeline();
        }
      }
    }
  }

  public bool TryEnterTimeline(int resID, ValuePars pars)
  {
    if (!Singleton<ExcelDataLoader>.GetInstance().CheckIDIsInResource(resID) || Singleton<ExcelDataLoader>.GetInstance().Get<ResourceSht>(resID) == null || this._timelines == null)
      return false;
    TimelineBase timelineBase;
    if (this._timelines.TryGetValue(resID, out timelineBase))
    {
      if (pars.val2 == 0)
        timelineBase.PauseTimeline();
      else
        timelineBase.ResumeTimeline();
    }
    else
    {
      RealTimeline realTimeline;
      if (pars.val3 == 0)
      {
        realTimeline = new RealTimeline(resID);
        realTimeline.RegisterPlayTimelineBeforeEvent((Action) (() => this.SetTimelineBind(realTimeline.BindingDataDic)));
      }
      else
        realTimeline = new RealTimeline(resID, onLoadTimelineCb: new Action(TimelineManager.TimelineBlock), onStopTimelineCb: new Action(TimelineManager.TimelineResume));
      realTimeline.EnterTimeline();
      this._timelines.Add(resID, (TimelineBase) realTimeline);
    }
    return true;
  }

  public bool TryGetTimeline(int resID, out TimelineBase timelineBase)
  {
    timelineBase = (TimelineBase) null;
    return this._timelines != null && this._timelines.Count != 0 && this._timelines.TryGetValue(resID, out timelineBase);
  }

  private static TimelineBase GetTimelineInterface(
    TimelineSht timelineSht,
    Action onLoadSuccessCb = null,
    Action onStopCb = null)
  {
    if (timelineSht == null)
      return (TimelineBase) null;
    switch (timelineSht.TimelineType)
    {
      case TimelineType.Start:
        return (TimelineBase) new EntryTimeline(timelineSht, onLoadSuccessCb, onStopCb);
      case TimelineType.Dialogue:
        return (TimelineBase) new DialogueTimeline(timelineSht, onLoadSuccessCb, onStopCb);
      case TimelineType.Story:
        return (TimelineBase) new StoryTimeline(timelineSht, onLoadSuccessCb, onStopCb);
      case TimelineType.CameraMove:
        return (TimelineBase) new CommonTimeline(timelineSht, onLoadSuccessCb, onStopCb);
      default:
        LogManager.LogError($"[EnterTimeline]=>播放失败，TimelineID={timelineSht.ID}，TimelineType={timelineSht.TimelineType}");
        return (TimelineBase) null;
    }
  }

  public bool GetIsPlaying()
  {
    if (this._roomSwitchCutsceneIsPlaying)
      return true;
    if (this._timelines == null)
      return false;
    foreach (KeyValuePair<int, TimelineBase> timeline in this._timelines)
    {
      TimelineBase timelineBase = timeline.Value;
      if (!(timelineBase is EnemyAppearTimeline) && !(timelineBase is RealTimeline) && timeline.Value.IsPlaying)
        return true;
    }
    return false;
  }

  public void CreateTimelineWindow(bool canSkip = true)
  {
    this.WindowSerID = Singleton<UIResManager>.instance.LoadAssets("Assets/ABResources/UI/Windows/TimelineWindow/TimelineWindow.prefab", (Action<uint, GameObject>) ((serID, obj) => obj.SafeAddComponent<TimelinePlayUI>().SetCanSkip(canSkip)), (GameObject) null, true);
  }

  public void ReleaseTimelineWindow()
  {
    if (this.WindowSerID == 0U)
      return;
    Singleton<UIResManager>.instance.ReleaseAsset(this.WindowSerID);
    this.WindowSerID = 0U;
  }

  public void ReleaseTimelineBind(int uid)
  {
    BindingData bindingData;
    if (this._bindingDataDic == null || !this._bindingDataDic.Remove(uid, out bindingData) || ((UnityEngine.Object) bindingData.Director).IsNull() || !((Behaviour) bindingData.Director).isActiveAndEnabled)
      return;
    bindingData.Director.SetGenericBinding(bindingData.Binding.sourceObject, (UnityEngine.Object) null);
  }

  private void SetTimelineBind(Dictionary<int, BindingData> bindingDataDic)
  {
    if (bindingDataDic == null)
      return;
    foreach (KeyValuePair<int, BindingData> keyValuePair in bindingDataDic)
      this._bindingDataDic.TryAdd(keyValuePair.Key, keyValuePair.Value);
  }

  public static void LoadTimelinePrefab(int resID, Action<CommonEntityObject> onLoadCB = null)
  {
    EntityExtension.ShowCutSceneEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      Action<CommonEntityObject> action = onLoadCB;
      if (action == null)
        return;
      action(entity);
    }));
  }

  public static CommonEntityData NewLoadTimelinePrefab(
    int resID,
    Action<CommonEntityObject> onLoadCB = null)
  {
    return EntityExtension.ShowCutSceneEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      Action<CommonEntityObject> action = onLoadCB;
      if (action == null)
        return;
      action(entity);
    }));
  }

  public static void LoadTimelineAsset(
    string resPath,
    Action<TimelineAsset> onLoadCB = null,
    Action onLoadFail = null)
  {
    ResourceManager.LoadAsset<TimelineAsset>(resPath, (CallBack<TimelineAsset>) (asset =>
    {
      Action<TimelineAsset> action = onLoadCB;
      if (action == null)
        return;
      action(asset);
    }), (CallBack) (() =>
    {
      Action action = onLoadFail;
      if (action == null)
        return;
      action();
    }));
  }

  public static void LoadAnimationClip(
    string resPath,
    Action<AnimationClip> onLoadCB = null,
    Action onLoadFail = null)
  {
    ResourceManager.LoadAsset<AnimationClip>(resPath, (CallBack<AnimationClip>) (asset =>
    {
      Action<AnimationClip> action = onLoadCB;
      if (action == null)
        return;
      action(asset);
    }), (CallBack) (() =>
    {
      Action action = onLoadFail;
      if (action == null)
        return;
      action();
    }));
  }

  public void EnterRealTimeline(int resID, bool hideEntity = true, Action onLoaded = null, Action stopped = null)
  {
    RealTimeline realTimeline = new RealTimeline(resID, hideEntity, onLoaded, stopped);
    realTimeline.RegisterPlayTimelineBeforeEvent((Action) (() => this.SetTimelineBind(realTimeline.BindingDataDic)));
    realTimeline.EnterTimeline();
    this.RecordTimelineBase((TimelineBase) realTimeline);
  }

  public void EnterRoomSwitchTimeline(
    int resID,
    Action<GameObject> onLoadSuccessCB = null,
    Action stoppedCB = null)
  {
    this._roomVideoIsPlaying = false;
    this._roomSwitchCutsceneIsPlaying = true;
    ResourceSht resourceSht = Singleton<ExcelDataLoader>.instance.Get<ResourceSht>(resID);
    if (resourceSht == null)
    {
      Action<GameObject> action1 = onLoadSuccessCB;
      if (action1 != null)
        action1((GameObject) null);
      Action action2 = stoppedCB;
      if (action2 != null)
        action2();
      LogManager.LogError($"LoadCutScene Dont Dind Res id={resID}");
    }
    else if (resourceSht.ResourceType == ResourceType.VideoClip)
    {
      this._roomVideoIsPlaying = true;
      Singleton<VideoManager>.GetInstance().PlayCommonMediaNotAutoClose(resID, (Action) (() =>
      {
        Action<GameObject> action = onLoadSuccessCB;
        if (action == null)
          return;
        action((GameObject) null);
      }), (Action) (() =>
      {
        this._roomSwitchCutsceneIsPlaying = false;
        Action action = stoppedCB;
        if (action != null)
          action();
        QuestEvent.CutsceneEnd(resID);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", resID);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("TimelinePlayIndex", resID, 0, 0, 0, 0);
      }));
    }
    else
      EntityExtension.ShowCutSceneEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (obj =>
      {
        TimelineManager.TimelineBlock();
        this.RegisterTimelineSkipFadeInFun(new TimelineManager.TimelineDelegateEvent(this.SkipRoomSwitchTimelineFadeIn));
        this.RegisterTimelineSkipFadeOutFun(new TimelineManager.TimelineDelegateEvent(this.SkipRoomSwitchTimelineFadeOut));
        this.RegisterTimelineSkipFun(new TimelineManager.TimelineDelegateEvent(this.SkipRoomSwitchTimeline));
        this.CreateTimelineWindow(false);
        this._roomSwitchEntity = obj;
        Action<GameObject> action3 = onLoadSuccessCB;
        if (action3 != null)
          action3(obj.gameObject);
        obj.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
        TimelineManager.SetBattleVirtualCameraData(obj.transform.Find("VC_Battle"));
        Dictionary<string, BeAIObject> beAIObjects = new Dictionary<string, BeAIObject>();
        PlayableDirector componentInChildren = obj.GetComponentInChildren<PlayableDirector>();
        if (!((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null) || !((UnityEngine.Object) componentInChildren.playableAsset != (UnityEngine.Object) null))
          return;
        this._roomSwitchPlayable = componentInChildren;
        ((Behaviour) componentInChildren).enabled = true;
        componentInChildren.playOnAwake = false;
        SpawnerPerformerGroup performerGroup = TimelineManager.GetPerformerGroup();
        foreach (PlayableBinding output in componentInChildren.playableAsset.outputs)
        {
          TimelineManager.SetTrackBinding(componentInChildren, output);
          if (!((UnityEngine.Object) performerGroup == (UnityEngine.Object) null))
          {
            Match match = Regex.Match(output.streamName, "^P_(.*)");
            if (match.Success && match.Groups.Count > 1)
            {
              string uid = match.Groups[1].Value;
              TimelineManager.SetEnemyBinding(componentInChildren, output, uid, performerGroup);
              BeObject objectById = performerGroup.GetObjectById(uid);
              beAIObjects.TryAdd(uid, objectById as BeAIObject);
            }
          }
        }
        TimelineManager.SetTeamVisible(false);
        componentInChildren.stopped += (Action<PlayableDirector>) (temp =>
        {
          TimelineManager.TimelineResume();
          this.UnregisterTimelineSkipFadeInFun(new TimelineManager.TimelineDelegateEvent(this.SkipRoomSwitchTimelineFadeIn));
          this.UnregisterTimelineSkipFadeOutFun(new TimelineManager.TimelineDelegateEvent(this.SkipRoomSwitchTimelineFadeOut));
          this.UnregisterTimelineSkipFun(new TimelineManager.TimelineDelegateEvent(this.SkipRoomSwitchTimeline));
          this.ReleaseTimelineWindow();
          TimelineManager.SetCinemachineBrainEnabled(false);
          TimelineManager.SetEnemyAIActive(beAIObjects);
          UniRx.Async.UniTaskExtensions.Forget(TimelineManager.AsyncSetTeamVisible(true));
          Action action4 = stoppedCB;
          if (action4 != null)
            action4();
          beAIObjects?.Clear();
          beAIObjects = (Dictionary<string, BeAIObject>) null;
          this._roomSwitchCutsceneIsPlaying = false;
          QuestEvent.CutsceneEnd(resID);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", resID);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("TimelinePlayIndex", resID, 0, 0, 0, 0);
        });
        componentInChildren.Play();
      }));
  }

  public void TryExitRoomSwitchTimeline()
  {
    if (this._roomSwitchCutsceneIsPlaying)
    {
      if (this._roomVideoIsPlaying)
      {
        GlobalEvent.DispatchEvent("AddVideoLoopEvent");
      }
      else
      {
        if (!(bool) (UnityEngine.Object) this._roomSwitchPlayable)
          return;
        Opsive.Shared.Events.EventHandler.ExecuteEvent("RoomSwitchFinished");
        this._roomSwitchPlayable.stopped += (Action<PlayableDirector>) (temp =>
        {
          if (!(bool) (UnityEngine.Object) this._roomSwitchEntity)
            return;
          EntityExtension.HideEntityWithLoading(this._roomSwitchEntity.Id);
        });
      }
    }
    else if (this._roomVideoIsPlaying)
    {
      GameEntry.Lua.CloseUIWindow(LuaWindowConfig.CutscenePlayWindow);
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this._roomSwitchEntity)
        return;
      EntityExtension.HideEntityWithLoading(this._roomSwitchEntity.Id);
    }
  }

  private void SkipRoomSwitchTimelineFadeIn()
  {
    PlayableExtensions.SetSpeed<Playable>(this._roomSwitchPlayable.playableGraph.GetRootPlayable(0), 0.0);
  }

  private void SkipRoomSwitchTimelineFadeOut()
  {
    this._roomSwitchPlayable.time = this._roomSwitchPlayable.duration;
    this._roomSwitchPlayable.Evaluate();
    this._roomSwitchPlayable.Pause();
    TimelineManager.SetCharacterVisible(true);
  }

  private void SkipRoomSwitchTimeline() => this._roomSwitchPlayable.Stop();

  private void OnEnterEnemyAppearTimeline(int uid, int waveID, ISpawnerAppear spawnerAppear)
  {
    int resID;
    if (!this.TryGetEnemyAppearTimelineID(spawnerAppear.GetAppearTimeLineIndex(waveID), out resID))
      return;
    EnemyAppearTimeline enemyAppearTimeline = new EnemyAppearTimeline(Singleton<ExcelDataLoader>.GetInstance().Get<TimelineSht>(resID), uid, waveID, spawnerAppear);
    enemyAppearTimeline.RegisterPlayTimelineBeforeEvent((Action) (() => this.SetTimelineBind(enemyAppearTimeline.BindingDataDic)));
    enemyAppearTimeline.EnterTimeline();
    this.RecordTimelineBase((TimelineBase) enemyAppearTimeline);
  }

  private bool TryGetEnemyAppearTimelineID(int index, out int resID)
  {
    resID = 0;
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (!this.CheckLevelData(levelSht, index))
      return false;
    resID = levelSht.EnemyAppearTimeline[index];
    return true;
  }

  private bool CheckLevelData(LevelSht levelSht, int index)
  {
    if (levelSht == null)
    {
      LogManager.LogError("[TryGetEnemyAppearResID] => 播放敌人登场动画失败，未找到当前LevelSht");
      return false;
    }
    if (index >= 0 && levelSht.EnemyAppearTimeline.Length > index)
      return true;
    LogManager.LogError($"[TryGetEnemyAppearResID] => 播放敌人登场动画失败，EnemyAppearTimeline数组长度={levelSht.EnemyAppearTimeline.Length}找不到index={index}对应ID");
    return false;
  }

  private void RecordTimelineBase(TimelineBase timelineBase)
  {
    if (timelineBase == null)
      return;
    RoomBase activeRoom = Singleton<MapManager>.GetInstance().activeRoom;
    if (activeRoom == null)
      return;
    RoomSht roomSht = activeRoom.roomSht;
    if (roomSht == null)
      return;
    int id = roomSht.ID;
    List<TimelineBase> timelineBaseList1;
    if (this._timelineInRoom.TryGetValue(id, out timelineBaseList1))
    {
      timelineBaseList1.Add(timelineBase);
    }
    else
    {
      List<TimelineBase> timelineBaseList2 = new List<TimelineBase>()
      {
        timelineBase
      };
      this._timelineInRoom.Add(id, timelineBaseList2);
    }
  }

  private event TimelineManager.TimelineDelegateEvent TimelineSkipFadeInEvent;

  private event TimelineManager.TimelineDelegateEvent TimelineSkipFadeOutEvent;

  private event TimelineManager.TimelineDelegateEvent TimelineSkipEvent;

  private event TimelineManager.TimelineDelegateEvent DialogueCameraMoveEvent;

  private event TimelineManager.TimelineWithDialogueTypeDelegateEvent DialogueCameraMoveEndEvent;

  private void ResetDelegates()
  {
    this.TimelineSkipEvent = (TimelineManager.TimelineDelegateEvent) null;
    this.TimelineSkipFadeInEvent = (TimelineManager.TimelineDelegateEvent) null;
    this.TimelineSkipFadeOutEvent = (TimelineManager.TimelineDelegateEvent) null;
    this.DialogueCameraMoveEvent = (TimelineManager.TimelineDelegateEvent) null;
    this.DialogueCameraMoveEndEvent = (TimelineManager.TimelineWithDialogueTypeDelegateEvent) null;
  }

  private void RegisterDelegateEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("TimelineSkipFadeIn", new Action(this.ReceiveTimelineSkipFadeInEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent("TimelineSkipFadeOut", new Action(this.ReceiveTimelineSkipFadeOutEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent("TimelineSkip", new Action(this.ReceiveTimelineSkipEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("DialogueCameraMoveEvent", new Action<bool>(this.ReceiveCameraMoveEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DialogueType>("CameraMoveEndEvent", new Action<DialogueType>(this.ReceiveDialogueCameraMoveEndEvent));
  }

  private void UnregisterDelegateEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("TimelineSkipFadeIn", new Action(this.ReceiveTimelineSkipFadeInEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("TimelineSkipFadeOut", new Action(this.ReceiveTimelineSkipFadeOutEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("TimelineSkip", new Action(this.ReceiveTimelineSkipEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("DialogueCameraMoveEvent", new Action<bool>(this.ReceiveCameraMoveEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DialogueType>("CameraMoveEndEvent", new Action<DialogueType>(this.ReceiveDialogueCameraMoveEndEvent));
  }

  private void ReceiveTimelineSkipFadeInEvent()
  {
    TimelineManager.TimelineDelegateEvent timelineSkipFadeInEvent = this.TimelineSkipFadeInEvent;
    if (timelineSkipFadeInEvent == null)
      return;
    timelineSkipFadeInEvent();
  }

  private void ReceiveTimelineSkipFadeOutEvent()
  {
    TimelineManager.TimelineDelegateEvent skipFadeOutEvent = this.TimelineSkipFadeOutEvent;
    if (skipFadeOutEvent == null)
      return;
    skipFadeOutEvent();
  }

  private void ReceiveTimelineSkipEvent()
  {
    TimelineManager.TimelineDelegateEvent timelineSkipEvent = this.TimelineSkipEvent;
    if (timelineSkipEvent == null)
      return;
    timelineSkipEvent();
  }

  private void ReceiveCameraMoveEvent(bool isPlayCamShow = false)
  {
    TimelineManager.TimelineDelegateEvent dialogueCameraMoveEvent = this.DialogueCameraMoveEvent;
    if (dialogueCameraMoveEvent == null)
      return;
    dialogueCameraMoveEvent();
  }

  private void ReceiveDialogueCameraMoveEndEvent(DialogueType dialogueType)
  {
    TimelineManager.TimelineWithDialogueTypeDelegateEvent cameraMoveEndEvent = this.DialogueCameraMoveEndEvent;
    if (cameraMoveEndEvent == null)
      return;
    cameraMoveEndEvent(dialogueType);
  }

  public void RegisterTimelineSkipFadeInFun(TimelineManager.TimelineDelegateEvent dct)
  {
    this.TimelineSkipFadeInEvent += dct;
  }

  public void RegisterTimelineSkipFadeOutFun(TimelineManager.TimelineDelegateEvent dct)
  {
    this.TimelineSkipFadeOutEvent += dct;
  }

  public void RegisterTimelineSkipFun(TimelineManager.TimelineDelegateEvent dct)
  {
    this.TimelineSkipEvent += dct;
  }

  public void RegisterDialogueCameraMoveFun(TimelineManager.TimelineDelegateEvent dct)
  {
    this.DialogueCameraMoveEvent += dct;
  }

  public void RegisterDialogueCameraMoveEndFun(
    TimelineManager.TimelineWithDialogueTypeDelegateEvent dct)
  {
    this.DialogueCameraMoveEndEvent += dct;
  }

  public void UnregisterTimelineSkipFadeInFun(TimelineManager.TimelineDelegateEvent dct)
  {
    TimelineManager.TimelineDelegateEvent timelineSkipFadeInEvent = this.TimelineSkipFadeInEvent;
    if ((timelineSkipFadeInEvent != null ? (((IEnumerable<Delegate>) timelineSkipFadeInEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) == 0)
      return;
    this.TimelineSkipFadeInEvent -= dct;
  }

  public void UnregisterTimelineSkipFadeOutFun(TimelineManager.TimelineDelegateEvent dct)
  {
    TimelineManager.TimelineDelegateEvent skipFadeOutEvent = this.TimelineSkipFadeOutEvent;
    if ((skipFadeOutEvent != null ? (((IEnumerable<Delegate>) skipFadeOutEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) == 0)
      return;
    this.TimelineSkipFadeOutEvent -= dct;
  }

  public void UnregisterTimelineSkipFun(TimelineManager.TimelineDelegateEvent dct)
  {
    TimelineManager.TimelineDelegateEvent timelineSkipEvent = this.TimelineSkipEvent;
    if ((timelineSkipEvent != null ? (((IEnumerable<Delegate>) timelineSkipEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) == 0)
      return;
    this.TimelineSkipEvent -= dct;
  }

  public void UnregisterDialogueCameraMoveFun(TimelineManager.TimelineDelegateEvent dct)
  {
    TimelineManager.TimelineDelegateEvent dialogueCameraMoveEvent = this.DialogueCameraMoveEvent;
    if ((dialogueCameraMoveEvent != null ? (((IEnumerable<Delegate>) dialogueCameraMoveEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) == 0)
      return;
    this.DialogueCameraMoveEvent -= dct;
  }

  public void UnregisterDialogueCameraMoveEndFun(
    TimelineManager.TimelineWithDialogueTypeDelegateEvent dct)
  {
    TimelineManager.TimelineWithDialogueTypeDelegateEvent cameraMoveEndEvent = this.DialogueCameraMoveEndEvent;
    if ((cameraMoveEndEvent != null ? (((IEnumerable<Delegate>) cameraMoveEndEvent.GetInvocationList()).Contains<Delegate>((Delegate) dct) ? 1 : 0) : 0) == 0)
      return;
    this.DialogueCameraMoveEndEvent -= dct;
  }

  private static CharacterManager CharacterManagerCache
  {
    get
    {
      return TimelineManager._characterManager ?? (TimelineManager._characterManager = Singleton<CharacterManager>.instance);
    }
  }

  private static AlliedManager AlliedManagerCache
  {
    get
    {
      return TimelineManager._alliedManager ?? (TimelineManager._alliedManager = Singleton<AlliedManager>.instance);
    }
  }

  private static InteractiveManager InteractiveManagerCache
  {
    get
    {
      return TimelineManager._interactiveManager ?? (TimelineManager._interactiveManager = Singleton<InteractiveManager>.instance);
    }
  }

  private static CameraManager CameraManagerCache
  {
    get
    {
      return TimelineManager._cameraManager ?? (TimelineManager._cameraManager = Singleton<CameraManager>.instance);
    }
  }

  private static CutSceneManager CutSceneManagerCache
  {
    get
    {
      return TimelineManager._cutSceneManager ?? (TimelineManager._cutSceneManager = Singleton<CutSceneManager>.instance);
    }
  }

  public static void ClearManagerCache()
  {
    TimelineManager._characterManager = (CharacterManager) null;
    TimelineManager._cutSceneManager = (CutSceneManager) null;
    TimelineManager._cameraManager = (CameraManager) null;
    TimelineManager._interactiveManager = (InteractiveManager) null;
    TimelineManager._alliedManager = (AlliedManager) null;
  }

  public static void TimelineBlock()
  {
    TimelineManager.PauseGame(true);
    TimelineManager.SetUIActive(false);
    TimelineManager.SetControlActive(false);
  }

  public static void TimelineResume()
  {
    TimelineManager.PauseGame(false);
    TimelineManager.SetUIActive(true);
    TimelineManager.SetControlActive(true);
  }

  private static void PauseGame(bool isPause)
  {
    if (isPause)
      GameGlobalManager.Pause(PauseFlag.TimeLine);
    else
      GameGlobalManager.Resume(PauseFlag.TimeLine);
  }

  private static void SetUIActive(bool isActive)
  {
    CursorManager.SetCursor(!isActive, CursorFlag.CutScene);
    GameEntry.Lua.SetLayerParentActive(LayerType.Fixed, isActive);
    GameEntry.Lua.SetLayerParentActive(LayerType.Normal, isActive);
    GameEntry.Lua.SetLayerParentActive(LayerType.TopBar, isActive);
  }

  private static void SetControlActive(bool isActive)
  {
    if (isActive)
    {
      CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayCutScene);
      SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.TimeLine);
    }
    else
    {
      CameraBlockManager.AddState(CameraBlockManager.CameraFlag.PlayCutScene);
      SkillActiveFlagEx.AddFlag(SkillActiveFlag.TimeLine);
    }
  }

  public static void SetCharacterCullingMode(AnimatorCullingMode mode)
  {
    SelfObject characterObj = TimelineManager.CharacterManagerCache.CharacterObj;
    if (!((UnityEngine.Object) characterObj?.AnimatorMonitor?.Animator != (UnityEngine.Object) null))
      return;
    characterObj.AnimatorMonitor.Animator.cullingMode = mode;
  }

  public static void SetObjectCullingMode(BeObject beObject, AnimatorCullingMode mode)
  {
    if (!((UnityEngine.Object) beObject?.AnimatorMonitor?.Animator != (UnityEngine.Object) null))
      return;
    beObject.AnimatorMonitor.Animator.cullingMode = mode;
  }

  public static void SetAnimatorCullingMode(Animator animator, AnimatorCullingMode mode)
  {
    if (!((UnityEngine.Object) animator != (UnityEngine.Object) null))
      return;
    animator.cullingMode = mode;
  }

  public static void SetCharacterAimIKEnabled(bool isEnabled)
  {
    SelfObject characterObj = TimelineManager.CharacterManagerCache.CharacterObj;
    if (!((UnityEngine.Object) characterObj != (UnityEngine.Object) null))
      return;
    characterObj.SetAimIKActive(isEnabled);
  }

  public static void SetTeamVisible(bool isVisible)
  {
    TimelineManager.SetCharacterVisible(isVisible);
    if (!(GameEntry.Procedure.CurrentProcedure is ProcedureBattle))
      return;
    TimelineManager.SetDogVisible(isVisible);
    TimelineManager.SetServantVisible(isVisible);
  }

  public static async UniTask AsyncSetTeamVisible(bool isVisible)
  {
    int num = await UniTask.DelayFrame(1);
    TimelineManager.SetTeamVisible(isVisible);
  }

  public static void SetCharacterVisible(bool isVisible)
  {
    SelfObject characterObj = TimelineManager.CharacterManagerCache.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return;
    characterObj.Visible = isVisible;
  }

  public static void SetServantVisible(bool isVisible)
  {
    List<AlliedUnit> servantList = TimelineManager.AlliedManagerCache.ServantList;
    if (servantList == null || servantList.Count == 0)
      return;
    for (int index = 0; index < servantList.Count; ++index)
    {
      AlliedUnit alliedUnit = servantList[index];
      if (alliedUnit != null && !alliedUnit.Invalid())
      {
        alliedUnit.beObject.Visible = isVisible;
        if (isVisible)
          alliedUnit.beObject?.ChangeAIState(true);
      }
    }
  }

  public static void SetDogVisible(bool isVisible)
  {
    InteractiveUnit uniqueNpc = TimelineManager.InteractiveManagerCache.GetUniqueNpc();
    if ((UnityEngine.Object) uniqueNpc?.beObject == (UnityEngine.Object) null)
      return;
    uniqueNpc.beObject.Visible = isVisible;
    if (!isVisible)
      return;
    uniqueNpc.beObject?.ChangeAIState(true);
  }

  public static void SetEnemyAIActive(Dictionary<string, SpawnerAppearEnemy> enemyUIDs)
  {
    if (enemyUIDs == null || enemyUIDs.Count == 0)
      return;
    foreach (KeyValuePair<string, SpawnerAppearEnemy> enemyUiD in enemyUIDs)
      enemyUiD.Value.Appear?.ShowAppearObject(enemyUiD.Value.WaveID, enemyUiD.Key);
  }

  public static void SetEnemyAIActive(
    Dictionary<string, SpawnerPerformerGroup> enemyUIDs)
  {
    if (enemyUIDs == null || enemyUIDs.Count == 0)
      return;
    foreach (KeyValuePair<string, SpawnerPerformerGroup> enemyUiD in enemyUIDs)
      enemyUiD.Value?.ShowObjectByID(enemyUiD.Key, true);
  }

  public static void SetEnemyAIActive(Dictionary<string, BeAIObject> enemyAIObjects)
  {
    if (enemyAIObjects == null || enemyAIObjects.Count == 0)
      return;
    foreach (BeAIObject beAiObject in enemyAIObjects.Values)
      beAiObject?.ExitAppearState();
  }

  public static SpawnerPerformerGroup GetPerformerGroup()
  {
    return Singleton<MapManager>.GetInstance().activeRoom?.performerGroup;
  }

  public static void SetCinemachineBrainEnabled(bool isEnabled)
  {
    CinemachineBrain cinemachineBrain = TimelineManager.CameraManagerCache.CinemachineBrain;
    if (!((UnityEngine.Object) cinemachineBrain != (UnityEngine.Object) null))
      return;
    ((Behaviour) cinemachineBrain).enabled = isEnabled;
  }

  public static async UniTask AsyncSetCinemachineBrainEnabled(bool isEnabled)
  {
    int num = await UniTask.DelayFrame(5);
    TimelineManager.SetCinemachineBrainEnabled(isEnabled);
  }

  public static void SetBattleVirtualCameraData(Transform battleVc)
  {
    if ((UnityEngine.Object) battleVc == (UnityEngine.Object) null)
      return;
    UnityEngine.Camera mainCamera = TimelineManager.CameraManagerCache?.MainCamera;
    if ((UnityEngine.Object) mainCamera == (UnityEngine.Object) null)
      return;
    Transform transform = mainCamera.transform;
    battleVc.SetPositionAndRotation(transform.position, transform.rotation);
    CinemachineVirtualCamera cachedComponent = GameObjectExtensions.GetCachedComponent<CinemachineVirtualCamera>(battleVc.gameObject);
    if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
      return;
    cachedComponent.m_Lens = LensSettings.FromCamera(mainCamera);
  }

  public static void ReleaseCharacterBindingTrack(PlayableDirector playableDirector)
  {
    if ((UnityEngine.Object) playableDirector == (UnityEngine.Object) null || (UnityEngine.Object) playableDirector.playableAsset == (UnityEngine.Object) null)
      return;
    foreach (PlayableBinding output in playableDirector.playableAsset.outputs)
    {
      if (string.Equals(output.streamName, "Character Animation Track", StringComparison.Ordinal))
        playableDirector.SetGenericBinding(output.sourceObject, (UnityEngine.Object) null);
    }
  }

  public static void SetTrackBinding(PlayableDirector playable, PlayableBinding bind)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || string.IsNullOrEmpty(bind.streamName))
      return;
    TrackBindingHandlerFactory.GetHandler(bind.streamName)?.Handle(playable, bind);
  }

  public static void SetCinemachineTrackBinding(PlayableDirector playable, PlayableBinding bind)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetCinemachineTrackBindingInternal(playable, bind);
  }

  public static void SetVolumeTrackBinding(PlayableDirector playable, PlayableBinding bind)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetVolumeTrackBindingInternal(playable, bind);
  }

  public static void SetCameraControlTrackBinding(PlayableDirector playable, PlayableBinding bind)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetCameraControlTrackBindingInternal(playable, bind);
  }

  public static void SetLocationTrackBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    AnimationClip animationClip)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || (UnityEngine.Object) animationClip == (UnityEngine.Object) null)
      return;
    TimelineManager.SetLocationTrackBindingInternal(playable, bind, animationClip);
  }

  public static void SetCharacterEventPlayableBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    BeObject beObject)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || (UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetCharacterEventPlayableBindingInternal(playable, bind, beObject);
  }

  public static void SetBeObjectEventTrackBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    BeObject beObject)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || (UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetBeObjectEventTrackBindingInternal(playable, bind, beObject);
  }

  public static void SetEnemyBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    string uid,
    SpawnerPerformerGroup performerGroup = null)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || string.IsNullOrEmpty(uid))
      return;
    TimelineManager.SetEnemyBindingInternal(playable, bind, uid, performerGroup);
  }

  public static void SetEffectEventTrackBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    CharacterObject characterObject)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || (UnityEngine.Object) characterObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetEffectEventTrackBindingInternal(playable, bind, characterObject);
  }

  public static void SetAnimatorTrackBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    BeObject beObject)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || (UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetAnimatorTrackBindingInternal(playable, bind, beObject);
  }

  public static void SetAnimatorTrackBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    Animator animator)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || (UnityEngine.Object) animator == (UnityEngine.Object) null)
      return;
    TimelineManager.SetAnimatorTrackBindingInternal(playable, bind, animator);
  }

  public static void SetRoomVolumeTrackBinding(
    PlayableDirector playable,
    PlayableBinding bind,
    GameObject gameObject)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null || (UnityEngine.Object) gameObject == (UnityEngine.Object) null)
      return;
    TimelineManager.SetRoomVolumeTrackBindingInternal(playable, bind, gameObject);
  }

  internal static bool SetCinemachineTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind)
  {
    CinemachineBrain cinemachineBrain = TimelineManager.CameraManagerCache.CinemachineBrain;
    if ((UnityEngine.Object) cinemachineBrain == (UnityEngine.Object) null)
      return false;
    ((Behaviour) cinemachineBrain).enabled = true;
    playable.SetGenericBinding(bind.sourceObject, (UnityEngine.Object) cinemachineBrain);
    return true;
  }

  internal static bool SetVolumeTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind)
  {
    Volume volume = TimelineManager.CutSceneManagerCache.Volume;
    if ((UnityEngine.Object) volume?.profile == (UnityEngine.Object) null || !(bind.sourceObject is TrackAsset sourceObject))
      return false;
    VolumeProfile profile = volume.profile;
    HalfTone component1;
    bool flag1 = profile.TryGet<HalfTone>(out component1);
    ColorAdjustments component2;
    bool flag2 = profile.TryGet<ColorAdjustments>(out component2);
    RadialBlur component3;
    bool flag3 = profile.TryGet<RadialBlur>(out component3);
    PostOutLine component4;
    bool flag4 = profile.TryGet<PostOutLine>(out component4);
    if (!flag1 && !flag2 && !flag3 && !flag4)
      return false;
    IEnumerable<TimelineClip> clips = sourceObject.GetClips();
    if (clips == null)
      return false;
    foreach (TimelineClip timelineClip in clips)
    {
      UnityEngine.Object asset = timelineClip.asset;
      if (!(asset == (UnityEngine.Object) null))
      {
        switch (asset)
        {
          case HalfToneEventAsset halfToneEventAsset:
            if (flag1 | flag2)
            {
              if (flag1)
                halfToneEventAsset.halfTone = component1;
              if (flag2)
              {
                halfToneEventAsset.colorAdjustments = component2;
                continue;
              }
              continue;
            }
            continue;
          case RadialBlurEventPlayable blurEventPlayable:
            if (flag3)
            {
              blurEventPlayable.radialBlur = component3;
              continue;
            }
            continue;
          case PostOutLineEventPlayable lineEventPlayable:
            if (flag4)
            {
              lineEventPlayable.postOutLine = component4;
              continue;
            }
            continue;
          default:
            continue;
        }
      }
    }
    return true;
  }

  internal static bool SetCameraControlTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind)
  {
    if (!(TimelineManager.CameraManagerCache.CameraController?.ActiveViewType is ThirdPerson activeViewType) || !(bind.sourceObject is TrackAsset sourceObject))
      return false;
    IEnumerable<TimelineClip> clips = sourceObject.GetClips();
    if (clips == null)
      return false;
    foreach (TimelineClip timelineClip in clips)
    {
      if (timelineClip?.asset is CameraControlPlayable asset)
        asset.thirdPerson = activeViewType;
    }
    return true;
  }

  internal static bool SetLocationTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    AnimationClip animationClip)
  {
    if ((UnityEngine.Object) animationClip == (UnityEngine.Object) null || !(bind.sourceObject is TrackAsset sourceObject))
      return false;
    IEnumerable<TimelineClip> clips = sourceObject.GetClips();
    if (clips == null)
      return false;
    Regex regex = new Regex("Location", RegexOptions.Compiled);
    bool flag = false;
    foreach (TimelineClip timelineClip in clips)
    {
      if (timelineClip?.asset is AnimationPlayableAsset asset && regex.IsMatch(timelineClip.displayName ?? string.Empty))
      {
        asset.clip = animationClip;
        flag = true;
      }
    }
    return flag;
  }

  internal static bool SetCharacterEventPlayableBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    BeObject beObject)
  {
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || !(bind.sourceObject is TrackAsset sourceObject))
      return false;
    IEnumerable<TimelineClip> clips = sourceObject.GetClips();
    if (clips == null)
      return false;
    bool flag = false;
    CharacterObject characterObject = beObject as CharacterObject;
    foreach (TimelineClip timelineClip in clips)
    {
      if (timelineClip?.asset is CharacterEventPlayable asset)
      {
        if ((UnityEngine.Object) characterObject != (UnityEngine.Object) null)
          asset.characterObject = characterObject;
        else
          asset.beObject = beObject;
        asset.ResetBehaviourData();
        flag = true;
      }
    }
    return flag;
  }

  internal static bool SetBeObjectEventTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    BeObject beObject)
  {
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null || !(bind.sourceObject is BeObjectEventTrack))
      return false;
    playable.SetGenericBinding(bind.sourceObject, (UnityEngine.Object) beObject);
    return true;
  }

  internal static bool SetEnemyBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    string uid,
    SpawnerPerformerGroup performerGroup = null)
  {
    if (string.IsNullOrEmpty(uid))
      return false;
    if (performerGroup == null)
      performerGroup = TimelineManager.GetPerformerGroup();
    if ((UnityEngine.Object) performerGroup == (UnityEngine.Object) null)
      return false;
    BeObject objectById = performerGroup.GetObjectById(uid);
    if ((UnityEngine.Object) objectById == (UnityEngine.Object) null)
    {
      performerGroup.ShowObjectByID(uid);
      objectById = performerGroup.GetObjectById(uid);
      if ((UnityEngine.Object) objectById == (UnityEngine.Object) null)
        return false;
    }
    bool[] flagArray = new bool[3]
    {
      TimelineManager.SetAnimatorTrackBindingInternal(playable, bind, objectById),
      TimelineManager.SetCharacterEventPlayableBindingInternal(playable, bind, objectById),
      TimelineManager.SetBeObjectEventTrackBindingInternal(playable, bind, objectById)
    };
    return flagArray[0] || flagArray[1] || flagArray[2];
  }

  internal static bool SetEffectEventTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    CharacterObject characterObject)
  {
    if ((UnityEngine.Object) characterObject == (UnityEngine.Object) null || !(bind.sourceObject is TrackAsset sourceObject))
      return false;
    IEnumerable<TimelineClip> clips = sourceObject.GetClips();
    if (clips == null)
      return false;
    bool flag = false;
    foreach (TimelineClip timelineClip in clips)
    {
      if (timelineClip.asset is EffectEventPlayable asset)
      {
        asset.characterObject = characterObject;
        flag = true;
      }
    }
    return flag;
  }

  internal static bool SetAnimatorTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    BeObject beObject)
  {
    Animator animator = beObject?.AnimatorMonitor?.Animator;
    return (UnityEngine.Object) animator != (UnityEngine.Object) null && TimelineManager.SetAnimatorTrackBindingInternal(playable, bind, animator);
  }

  internal static bool SetAnimatorTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    Animator animator)
  {
    if ((UnityEngine.Object) animator == (UnityEngine.Object) null || !(bind.sourceObject is AnimationTrack))
      return false;
    animator.enabled = true;
    playable.SetGenericBinding(bind.sourceObject, (UnityEngine.Object) animator);
    if (animator.cullingMode != AnimatorCullingMode.AlwaysAnimate)
      TimelineManager.SetAnimatorCullingMode(animator, AnimatorCullingMode.AlwaysAnimate);
    return true;
  }

  internal static bool SetRoomVolumeTrackBindingInternal(
    PlayableDirector playable,
    PlayableBinding bind,
    GameObject gameObject)
  {
    if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null || bind.sourceObject == (UnityEngine.Object) null)
      return false;
    playable.SetGenericBinding(bind.sourceObject, (UnityEngine.Object) gameObject);
    return true;
  }

  public delegate void TimelineDelegateEvent();

  public delegate void TimelineWithDialogueTypeDelegateEvent(DialogueType dialogueType);
}
