// Decompiled with JetBrains decompiler
// Type: CutSceneManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TPS.RunTime;
using TPS.RunTime.Quest;
using TPS.Spawner;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

#nullable disable
public class CutSceneManager : Singleton<CutSceneManager>
{
  private Volume _Volume;
  private GameObject _VolumeGroup;
  private List<CommonEntityData> _commonEntityData = new List<CommonEntityData>();
  private CutSceneManager.CutsceneFlag _cutFlag;
  private CommonEntityData _cutScenePrefab;
  private Camera _cutSceneCamera;
  private Action _startEvent;
  private Action _stopped;
  private int _LastCutscenesID;
  private bool isHideEntity = true;
  private Dictionary<int, BindingData> _bindingDataDic;
  private Material _curSkyBox;
  private Dictionary<int, TimelineRegister> _timelineRegisterDic;
  private Dictionary<int, Animator> _animatorDic;
  private List<GrassComputeScript> _grassComputeScriptList;

  public Volume Volume
  {
    get
    {
      if ((UnityEngine.Object) this._Volume == (UnityEngine.Object) null)
        this._Volume = GameObject.Find("MaincameraGlobal Volume")?.GetComponent<Volume>();
      return this._Volume;
    }
    private set => this._Volume = value;
  }

  public GameObject VolumeGroup
  {
    get
    {
      if ((UnityEngine.Object) this._VolumeGroup == (UnityEngine.Object) null)
        this._VolumeGroup = GameObject.Find("Global Volume")?.gameObject;
      return this._VolumeGroup;
    }
    private set => this._VolumeGroup = value;
  }

  private void ChangeFlag(CutSceneManager.CutsceneFlag flag) => this._cutFlag = flag;

  public void InitData()
  {
    this._commonEntityData = new List<CommonEntityData>();
    this._timelineRegisterDic = new Dictionary<int, TimelineRegister>();
    this._animatorDic = new Dictionary<int, Animator>();
    this._bindingDataDic = new Dictionary<int, BindingData>();
    this._grassComputeScriptList = new List<GrassComputeScript>();
    this._LastCutscenesID = 0;
  }

  protected override void OnExit()
  {
    if (this._bindingDataDic != null)
      this._bindingDataDic.Clear();
    this._bindingDataDic = (Dictionary<int, BindingData>) null;
    this.UnRegisterTimeline();
    this.UnRegisterAnimator();
    this.UnRegisterGrassComputeScript();
    this.ClearCommonEntityData();
  }

  private void ClearCommonEntityData()
  {
    if (this._commonEntityData == null || this._commonEntityData.Count == 0)
      return;
    foreach (CommonEntityData commonEntityData in this._commonEntityData)
    {
      if (commonEntityData != null)
        EntityExtension.HideCommonEntity(commonEntityData.Id);
    }
    this._commonEntityData.Clear();
  }

  public void EnterTimelineCutscene(int timelineID, Action onLoadSuccessCB = null, Action stoppedCB = null)
  {
    Singleton<TimelineManager>.GetInstance().EnterTimeline(timelineID, (Action) (() =>
    {
      Action action = onLoadSuccessCB;
      if (action != null)
        action();
      this.CommonBlock();
    }), (Action) (() =>
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("OnLoadCutSceneEnd");
      this.RevertSkyBox();
      this.CommonUnBlock();
      Action action = stoppedCB;
      if (action != null)
        action();
      QuestEvent.CutsceneEnd(timelineID);
    }));
  }

  public TimelineBase NewEnterTimelineCutscene(
    int timelineID,
    Action onLoadSuccessCB = null,
    Action stoppedCB = null)
  {
    return Singleton<TimelineManager>.GetInstance().NewEnterTimeline(timelineID, (Action) (() =>
    {
      Action action = onLoadSuccessCB;
      if (action != null)
        action();
      this.CommonBlock();
    }), (Action) (() =>
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("OnLoadCutSceneEnd");
      this.RevertSkyBox();
      this.CommonUnBlock();
      Action action = stoppedCB;
      if (action != null)
        action();
      QuestEvent.CutsceneEnd(timelineID);
    }));
  }

  public void LoadCutScene(int resID, Action onLoadSuccess = null, Action stopped = null, bool hideEntity = true)
  {
    this._LastCutscenesID = resID;
    this.isHideEntity = hideEntity;
    this.ReadyEvent(onLoadSuccess, stopped, resID);
    ResourceSht sht;
    if (!this.TryGetResourceSht(resID, out sht))
    {
      Action stopped1 = this._stopped;
      if (stopped1 != null)
        stopped1();
      LogManager.LogError($"LoadCutScene Dont Dind Res id={resID}");
    }
    else if (sht.ResourceType == ResourceType.Cutscene)
    {
      this.ChangeFlag(CutSceneManager.CutsceneFlag.Timeline);
      bool aimIKEnabled = Singleton<CharacterManager>.instance.CharacterObj.AimIKEnabled;
      TimelineManager.SetCharacterAimIKEnabled(false);
      this._cutScenePrefab = EntityExtension.ShowCutSceneEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (obj =>
      {
        obj.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
        GlobalEvent.AddEvent("SkipCutScene", new EventHandle(this.SkipCutScene));
        Opsive.Shared.Events.EventHandler.RegisterEvent<int>("CameraMoveSkipEvent", new Action<int>(this.SkipTimeline));
        TimelineManager.SetBattleVirtualCameraData(obj.transform.Find("VC_Battle"));
        Singleton<TimelineManager>.instance.CreateTimelineWindow();
        Dictionary<string, SpawnerPerformerGroup> enemyUIDs = new Dictionary<string, SpawnerPerformerGroup>();
        PlayableDirector componentInChildren = obj.GetComponentInChildren<PlayableDirector>();
        if ((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null && (UnityEngine.Object) componentInChildren.playableAsset != (UnityEngine.Object) null)
        {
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
                enemyUIDs.TryAdd(uid, performerGroup);
                TimelineManager.SetEnemyBinding(componentInChildren, output, uid, performerGroup);
              }
            }
          }
          UniRx.Async.UniTaskExtensions.Forget(TimelineManager.AsyncSetCinemachineBrainEnabled(true));
          TimelineManager.SetTeamVisible(false);
          componentInChildren.stopped += (Action<PlayableDirector>) (temp =>
          {
            TimelineManager.SetCinemachineBrainEnabled(false);
            TimelineManager.SetEnemyAIActive(enemyUIDs);
            TimelineManager.SetTeamVisible(true);
            TimelineManager.SetCharacterAimIKEnabled(aimIKEnabled);
            enemyUIDs?.Clear();
            enemyUIDs = (Dictionary<string, SpawnerPerformerGroup>) null;
            this.ChangeFlag(CutSceneManager.CutsceneFlag.Null);
            this.CloseCutScene();
            this.CommonUnBlock();
            Action action = stopped;
            if (action != null)
              action();
            QuestEvent.CutsceneEnd(resID);
            Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", resID);
          });
          componentInChildren.Play();
        }
        Action startEvent = this._startEvent;
        if (startEvent == null)
          return;
        startEvent();
      }));
      this._commonEntityData.Add(this._cutScenePrefab);
    }
    else
      this.LoadVideoClip(resID, this._startEvent, this._stopped);
  }

  public CommonEntityData NewLoadCutScene(
    int resID,
    Action<CommonEntityObject> onLoadSuccess = null,
    Action stopped = null,
    bool hideEntity = true)
  {
    this._LastCutscenesID = resID;
    this.isHideEntity = hideEntity;
    this.ReadyEvent(onLoadSuccess, stopped, resID);
    if (!this.TryGetResourceSht(resID, out ResourceSht _))
    {
      Action stopped1 = this._stopped;
      if (stopped1 != null)
        stopped1();
      LogManager.LogError($"LoadCutScene Dont Dind Res id={resID}");
      return (CommonEntityData) null;
    }
    this.ChangeFlag(CutSceneManager.CutsceneFlag.Timeline);
    CommonEntityData commonEntityData = EntityExtension.ShowCutSceneEntity(resID, (TPSFramework.CreateBeObjectSuccessCallback) (obj =>
    {
      Action<CommonEntityObject> action1 = onLoadSuccess;
      if (action1 != null)
        action1(obj);
      GlobalEvent.AddEvent("SkipCutScene", new EventHandle(this.SkipCutScene));
      Opsive.Shared.Events.EventHandler.RegisterEvent<int>("CameraMoveSkipEvent", new Action<int>(this.SkipTimeline));
      TimelineManager.SetBattleVirtualCameraData(obj.transform.Find("VC_Battle"));
      Singleton<TimelineManager>.instance.CreateTimelineWindow();
      Dictionary<string, SpawnerPerformerGroup> enemyUIDs = new Dictionary<string, SpawnerPerformerGroup>();
      PlayableDirector componentInChildren = obj.GetComponentInChildren<PlayableDirector>();
      if ((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null && (UnityEngine.Object) componentInChildren.playableAsset != (UnityEngine.Object) null)
      {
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
              enemyUIDs.TryAdd(uid, performerGroup);
              TimelineManager.SetEnemyBinding(componentInChildren, output, uid, performerGroup);
            }
          }
        }
        UniRx.Async.UniTaskExtensions.Forget(TimelineManager.AsyncSetCinemachineBrainEnabled(true));
        TimelineManager.SetTeamVisible(false);
        componentInChildren.stopped += (Action<PlayableDirector>) (temp =>
        {
          TimelineManager.SetCinemachineBrainEnabled(false);
          TimelineManager.SetEnemyAIActive(enemyUIDs);
          TimelineManager.SetTeamVisible(true);
          enemyUIDs?.Clear();
          enemyUIDs = (Dictionary<string, SpawnerPerformerGroup>) null;
          this.ChangeFlag(CutSceneManager.CutsceneFlag.Null);
          this.CloseCutScene();
          this.CommonUnBlock();
          Action action2 = stopped;
          if (action2 != null)
            action2();
          QuestEvent.CutsceneEnd(resID);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", resID);
        });
        componentInChildren.Play();
      }
      Action startEvent = this._startEvent;
      if (startEvent == null)
        return;
      startEvent();
    }));
    this._commonEntityData.Add(this._cutScenePrefab);
    this._cutScenePrefab = commonEntityData;
    return commonEntityData;
  }

  public void LoadVideoClip(int resID, Action onLoadSuccess = null, Action stopped = null)
  {
    this.ChangeFlag(CutSceneManager.CutsceneFlag.Video);
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    bool pauseRoomAudio = !((IEnumerable<int>) levelSht.BattleCutscenes).Where<int>((Func<int, int, bool>) ((t, i) => t == resID && i < levelSht.IsBattleCutsceneContinueBGM.Length && levelSht.IsBattleCutsceneContinueBGM[i] != 0)).Any<int>();
    if (((IEnumerable<int>) levelSht.EndCutscene).Where<int>((Func<int, int, bool>) ((t, i) => t == resID && i < levelSht.IsEndCutsceneContinueBGM.Length && levelSht.IsEndCutsceneContinueBGM[i] != 0)).Any<int>())
      pauseRoomAudio = false;
    Singleton<VideoManager>.instance.PlayCommonMedia(resID, onLoadSuccess, (Action) (() =>
    {
      Action action = stopped;
      if (action != null)
        action();
      this.ChangeFlag(CutSceneManager.CutsceneFlag.Null);
    }), pauseRoomAudio);
  }

  public void ReleaseTimelineBind(int uid)
  {
    Singleton<TimelineManager>.instance.ReleaseTimelineBind(uid);
    BindingData bindingData;
    if (this._bindingDataDic == null || !this._bindingDataDic.Remove(uid, out bindingData) || ((UnityEngine.Object) bindingData.Director).IsNull() || !((Behaviour) bindingData.Director).isActiveAndEnabled)
      return;
    bindingData.Director.SetGenericBinding(bindingData.Binding.sourceObject, (UnityEngine.Object) null);
  }

  private bool TryGetResourceSht(int resID, out ResourceSht sht)
  {
    sht = (ResourceSht) null;
    if (resID <= 0)
      return false;
    sht = Singleton<ExcelDataLoader>.instance.Get<ResourceSht>(resID);
    return sht != null;
  }

  private void SkipTimeline(int state)
  {
    if (this._cutScenePrefab == null || !(bool) (UnityEngine.Object) this._cutScenePrefab.BeObject || !(bool) (UnityEngine.Object) this._cutScenePrefab.BeObject.gameObject)
      return;
    PlayableDirector componentInChildren = this._cutScenePrefab.BeObject.gameObject.GetComponentInChildren<PlayableDirector>();
    if (!(bool) (UnityEngine.Object) componentInChildren || !((Behaviour) componentInChildren).isActiveAndEnabled)
      return;
    if (state != 0)
    {
      if (state == 1)
        componentInChildren.time = componentInChildren.duration;
      else
        componentInChildren.Stop();
    }
    else
      PlayableExtensions.SetSpeed<Playable>(componentInChildren.playableGraph.GetRootPlayable(0), 0.0);
  }

  private void SkipCutScene(params object[] roomBase)
  {
    this.ChangeFlag(CutSceneManager.CutsceneFlag.Null);
    this.CloseCutScene();
    Action stopped = this._stopped;
    if (stopped == null)
      return;
    stopped();
  }

  public void CloseCutScene()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent("OnLoadCutSceneEnd");
    Singleton<TimelineManager>.instance.ReleaseTimelineWindow();
    TimelineManager.SetCharacterVisible(true);
    if (this._cutScenePrefab != null && this.isHideEntity)
      EntityExtension.HideCommonEntity(this._cutScenePrefab.Id);
    this.isHideEntity = true;
    GlobalEvent.RemoveEvent("SkipCutScene", new EventHandle(this.SkipCutScene));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("CameraMoveSkipEvent", new Action<int>(this.SkipTimeline));
    this.RevertSkyBox();
  }

  private void ReadyEvent(Action startEvent, Action endEvent, int resID)
  {
    this._startEvent = (Action) null;
    this._stopped = (Action) null;
    this._startEvent += startEvent;
    this._startEvent += new Action(this.CommonBlock);
    this._startEvent += (Action) (() => this._startEvent = (Action) null);
    this._stopped += new Action(this.CommonUnBlock);
    this._stopped += endEvent;
    this._stopped += (Action) (() =>
    {
      QuestEvent.CutsceneEnd(resID);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", resID);
    });
    this._stopped += (Action) (() => this._stopped = (Action) null);
  }

  private void ReadyEvent(Action<CommonEntityObject> startEvent, Action endEvent, int resID)
  {
    this._startEvent = (Action) null;
    this._stopped = (Action) null;
    this._startEvent += new Action(this.CommonBlock);
    this._startEvent += (Action) (() => this._startEvent = (Action) null);
    this._stopped += new Action(this.CommonUnBlock);
    this._stopped += endEvent;
    this._stopped += (Action) (() =>
    {
      QuestEvent.CutsceneEnd(resID);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", resID);
    });
    this._stopped += (Action) (() => this._stopped = (Action) null);
  }

  private void CommonBlock()
  {
    CursorManager.SetCursor(true, CursorFlag.CutScene);
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.PlayCutScene);
    if (this._cutFlag == CutSceneManager.CutsceneFlag.Video)
      return;
    Singleton<AudioManager>.instance.CutsceneAudioPause(this._LastCutscenesID);
  }

  private void CommonUnBlock()
  {
    CursorManager.SetCursor(false, CursorFlag.CutScene);
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayCutScene);
    if (this._cutFlag == CutSceneManager.CutsceneFlag.Video)
      return;
    Singleton<AudioManager>.instance.InteractableAudioResume();
    Singleton<AudioManager>.instance.RoomAudioResume();
  }

  public void SetSkyBox(Material skyBox)
  {
    if ((UnityEngine.Object) skyBox == (UnityEngine.Object) null)
      return;
    RenderSettings.skybox = skyBox;
    this._curSkyBox = skyBox;
  }

  public void RevertSkyBox() => this.SetSkyBox(this._curSkyBox);

  public void RegisterTimeline(TimelineRegister register)
  {
    if ((UnityEngine.Object) register == (UnityEngine.Object) null)
      return;
    int index = register.index;
    if (this._timelineRegisterDic.TryGetValue(index, out TimelineRegister _))
      LogManager.LogError($"LevelID={Singleton<LevelManager>.GetInstance().levelID}，配置的TimelineRegister Name={register.name} Index={index}配置已存在");
    else
      this._timelineRegisterDic.Add(index, register);
  }

  private void UnRegisterTimeline()
  {
    if (this._timelineRegisterDic == null)
      return;
    this._timelineRegisterDic.Clear();
    this._timelineRegisterDic = (Dictionary<int, TimelineRegister>) null;
  }

  public bool TryPlayTimeline(int index, ValuePars pars)
  {
    TimelineRegister timelineRegister;
    return this._timelineRegisterDic.TryGetValue(index, out timelineRegister) && timelineRegister.TryPlayTimeline(index, pars.val2 > 0, pars.val3 > 0);
  }

  public bool TryGetPlayable(int index, out PlayableDirector timeline)
  {
    timeline = (PlayableDirector) null;
    TimelineRegister timelineRegister;
    if (this._timelineRegisterDic == null || !this._timelineRegisterDic.TryGetValue(index, out timelineRegister) || (UnityEngine.Object) timelineRegister.playableDirector == (UnityEngine.Object) null)
      return false;
    timeline = timelineRegister.playableDirector;
    return true;
  }

  public Dictionary<int, TimelineRegister> GetTimelineRegister() => this._timelineRegisterDic;

  public void RegisterAnimator(AnimatorRegister register)
  {
    if ((UnityEngine.Object) register == (UnityEngine.Object) null)
      return;
    int index = register.index;
    if (!this._animatorDic.ContainsKey(index))
    {
      Animator component = register.GetComponent<Animator>();
      this._animatorDic.Add(index, component);
      component.enabled = false;
    }
    else
      LogManager.LogError($"LevelID={Singleton<LevelManager>.GetInstance().levelID}，Animator{register.name}和{this._animatorDic[index].name}的编号{index}配置重复");
  }

  public void UnRegisterAnimator()
  {
    if (this._animatorDic == null)
      return;
    this._animatorDic?.Clear();
    this._animatorDic = (Dictionary<int, Animator>) null;
  }

  public bool TryGetAnimator(int index, out Animator animator)
  {
    if (this._animatorDic.TryGetValue(index, out animator))
      return true;
    LogManager.LogError($"[CutsceneManager]=>LevelID={Singleton<LevelManager>.GetInstance().levelID}，TryGetAnimator未找到编号{index}未找到对应的Animator");
    return false;
  }

  public void TryPlayAnimator(int index, ValuePars pars)
  {
    Animator animator;
    if (this._animatorDic.TryGetValue(index, out animator))
    {
      int val2 = pars.val2;
      if (val2 == -1)
      {
        animator.enabled = true;
      }
      else
      {
        AnimatorControllerParameter parameter = animator.GetParameter(val2);
        if (parameter == null)
          return;
        if (parameter.type == AnimatorControllerParameterType.Trigger)
        {
          if (pars.val3 != 1)
            return;
          animator.SetTrigger(parameter.nameHash);
        }
        else if (parameter.type == AnimatorControllerParameterType.Bool)
        {
          animator.SetBool(parameter.nameHash, pars.val4 == 1);
        }
        else
        {
          if (parameter.type != AnimatorControllerParameterType.Int)
            return;
          animator.SetInteger(parameter.nameHash, parameter.defaultInt + pars.val5);
        }
      }
    }
    else
      LogManager.LogError($"LevelID={Singleton<LevelManager>.GetInstance().levelID}，TryPlayAnimator未找到编号{index}对应的Animator");
  }

  public void RegisterGrassComputeScript(GrassComputeScript grassComputeScript)
  {
    if (grassComputeScript.IsNull() || this._grassComputeScriptList == null)
      return;
    this._grassComputeScriptList.Add(grassComputeScript);
  }

  private void UnRegisterGrassComputeScript()
  {
    this._grassComputeScriptList?.Clear();
    this._grassComputeScriptList = (List<GrassComputeScript>) null;
  }

  public void EnableAllGrassComputeScript()
  {
    List<GrassComputeScript> computeScriptList = this._grassComputeScriptList;
    if (computeScriptList == null || computeScriptList.Count <= 0)
      return;
    foreach (GrassComputeScript grassComputeScript in this._grassComputeScriptList)
      grassComputeScript.enableFrustumCulling = true;
  }

  public void DisableAllGrassComputeScript()
  {
    List<GrassComputeScript> computeScriptList = this._grassComputeScriptList;
    if (computeScriptList == null || computeScriptList.Count <= 0)
      return;
    foreach (GrassComputeScript grassComputeScript in this._grassComputeScriptList)
      grassComputeScript.enableFrustumCulling = false;
  }

  private enum CutsceneFlag
  {
    Null,
    Timeline,
    Video,
  }
}
