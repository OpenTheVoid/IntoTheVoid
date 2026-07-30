// Decompiled with JetBrains decompiler
// Type: TimelineRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.Spawner;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[RequireComponent(typeof (PlayableDirector))]
public class TimelineRegister : MonoBehaviour
{
  public int index;
  public int resID;
  public bool registerOnAwake;
  public bool hideTimeline;
  [HideInInspector]
  public PlayableDirector playableDirector;
  private TimelineAsset m_TimelineAsset;
  private Dictionary<string, SpawnerPerformerGroup> m_enemyUIDs;

  public bool IsPlaying { private set; get; }

  private void Start()
  {
    this.IsPlaying = false;
    this.m_enemyUIDs = new Dictionary<string, SpawnerPerformerGroup>();
    this.playableDirector = GameObjectExtensions.GetCachedComponent<PlayableDirector>(this.gameObject);
    if (!((UnityEngine.Object) this.playableDirector != (UnityEngine.Object) null))
      return;
    ((Behaviour) this.playableDirector).enabled = true;
    this.playableDirector.playOnAwake = false;
  }

  private void Awake()
  {
    if (this.registerOnAwake)
      Singleton<CutSceneManager>.instance.RegisterTimeline(this);
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<GameState>("GameStateChange", new Action<GameState>(this.Init));
    GlobalEvent.AddEvent("TimelineQTEEnd", new EventHandle(this.ResetTimelineQTE));
  }

  private void Init(GameState gameState)
  {
    if (gameState != GameState.GameFight || this.registerOnAwake)
      return;
    Singleton<CutSceneManager>.instance.RegisterTimeline(this);
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameState>("GameStateChange", new Action<GameState>(this.Init));
    GlobalEvent.RemoveEvent("TimelineQTEEnd", new EventHandle(this.ResetTimelineQTE));
  }

  public bool TryPlayTimeline(int idx, bool isPlay, bool pauseGame)
  {
    if (this.CheckIndex(idx) || !this.CheckPlayableExist())
      return false;
    return this.StopPlayableIfNeed(isPlay, this.playableDirector) || this.CheckPlayState(this.playableDirector, pauseGame);
  }

  public void PauseTimeline()
  {
    if (!this.IsPlaying || (UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null)
      return;
    this.playableDirector.Pause();
  }

  public void ResumeTimeline()
  {
    if (!this.IsPlaying || (UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null)
      return;
    this.playableDirector.Play();
  }

  private bool CheckIndex(int idx) => idx != this.index;

  private bool CheckPlayableExist()
  {
    if ((UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null)
    {
      this.playableDirector = GameObjectExtensions.GetCachedComponent<PlayableDirector>(this.gameObject);
      if ((UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null)
      {
        this.FailureEvent(TimelineLogEnum.PlayableDirectorNotFound, "PlayableDirector");
        return false;
      }
    }
    return true;
  }

  private bool StopPlayableIfNeed(bool isPlay, PlayableDirector playable)
  {
    if (isPlay)
      return false;
    if (playable.state != PlayState.Playing)
      return true;
    playable.Stop();
    this.IsPlaying = false;
    return true;
  }

  private bool CheckPlayState(PlayableDirector playable, bool pauseGame)
  {
    this.PauseGameIfNeed(pauseGame);
    if (this.CheckResIDZero(playable))
      return this.CheckHaveAsset(playable);
    this._AsyncOnPlayLevelTimeline(playable);
    return true;
  }

  private void PauseGameIfNeed(bool pauseGame)
  {
    if (!pauseGame)
      return;
    TimelineManager.TimelineBlock();
  }

  private bool CheckResIDZero(PlayableDirector playable) => this.resID == 0;

  private bool CheckHaveAsset(PlayableDirector playable)
  {
    if ((UnityEngine.Object) playable.playableAsset != (UnityEngine.Object) null)
    {
      this.PlayAgain(playable);
      return true;
    }
    this.FailureEvent(TimelineLogEnum.IDIsIllegal, "PlayableAsset");
    return false;
  }

  private void PlayAgain(PlayableDirector playable) => this.Play(playable);

  private void _AsyncOnPlayLevelTimeline(PlayableDirector playable)
  {
    string path = AssetPathUtility.GetTimelineFullPath(this.resID);
    ResourceManager.LoadAsset<TimelineAsset>(path, (CallBack<TimelineAsset>) (asset => this.Play(playable, asset)), (CallBack) (() => this.FailureEvent(TimelineLogEnum.PathNotFound, path)));
  }

  private void Play(PlayableDirector playable, TimelineAsset asset = null)
  {
    if ((UnityEngine.Object) playable == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) asset != (UnityEngine.Object) null)
    {
      this.m_TimelineAsset = asset;
      playable.playableAsset = (PlayableAsset) asset;
    }
    if ((UnityEngine.Object) playable.playableAsset != (UnityEngine.Object) null)
      this.UpdatePlayableAsset(playable);
    playable.timeUpdateMode = DirectorUpdateMode.GameTime;
    playable.stopped += new Action<PlayableDirector>(this.OnStopTimelineCB);
    playable.Play();
    this.IsPlaying = true;
  }

  private void UpdatePlayableAsset(PlayableDirector playable)
  {
    SpawnerPerformerGroup performerGroup = TimelineManager.GetPerformerGroup();
    foreach (PlayableBinding output in playable.playableAsset.outputs)
    {
      TimelineManager.SetTrackBinding(playable, output);
      if (!((UnityEngine.Object) performerGroup == (UnityEngine.Object) null))
      {
        Match match = Regex.Match(output.streamName, "^P_(.*)");
        if (match.Success && match.Groups.Count > 1)
        {
          string uid = match.Groups[1].Value;
          this.m_enemyUIDs.TryAdd(uid, performerGroup);
          TimelineManager.SetEnemyBinding(playable, output, uid, performerGroup);
        }
      }
    }
  }

  private void OnStopTimelineCB(PlayableDirector playable)
  {
    this.StopEvent();
    playable.stopped -= new Action<PlayableDirector>(this.OnStopTimelineCB);
    ((Behaviour) playable).enabled = false;
  }

  private void StopEvent()
  {
    this.IsPlaying = false;
    this.ResumeGame();
    this.QuestEvent(this.index);
    this.OnStopTimelineAfter();
    this.UnLoadTimeLineAsset();
  }

  private void FailureEvent(TimelineLogEnum type, string message)
  {
    switch (type)
    {
      case TimelineLogEnum.PlayableDirectorNotFound:
        LogManager.LogError($"[OnFailureEvent] => Register运镜加载TimelineAsset失败，未找到{message}，ResID={this.resID}");
        break;
      case TimelineLogEnum.IDIsIllegal:
        LogManager.LogError($"[OnFailureEvent] => Register运镜加载TimelineAsset失败，未找到{message}，ResID={this.resID}");
        break;
      case TimelineLogEnum.PathNotFound:
        LogManager.LogError($"[OnFailureEvent] => Register运镜加载TimelineAsset失败，未找到资源，ResID={this.resID}，path={message}");
        break;
    }
    this.ResumeGame();
    this.QuestEvent(this.index);
  }

  private void UnLoadTimeLineAsset()
  {
    if ((UnityEngine.Object) this.m_TimelineAsset != (UnityEngine.Object) null)
      ResourceManager.UnloadAsset((object) this.m_TimelineAsset);
    this.m_TimelineAsset = (TimelineAsset) null;
  }

  private void OnStopTimelineAfter()
  {
    this.ActiveEnemy();
    TimelineManager.SetCinemachineBrainEnabled(false);
    if (!this.hideTimeline)
      return;
    Transform parent = this.transform.parent;
    if (!((UnityEngine.Object) parent != (UnityEngine.Object) null))
      return;
    parent.gameObject.CustomActive(false);
  }

  private void ActiveEnemy()
  {
    if (this.m_enemyUIDs == null)
      return;
    foreach (KeyValuePair<string, SpawnerPerformerGroup> enemyUiD in this.m_enemyUIDs)
    {
      if ((UnityEngine.Object) enemyUiD.Value == (UnityEngine.Object) null)
        LogManager.LogError("[OnStopTimelineAfter]=>激活怪物AI失败，当前SpawnerPerformerGroup已销毁");
      else
        enemyUiD.Value.ShowObjectByID(enemyUiD.Key, true);
    }
    this.m_enemyUIDs.Clear();
    this.m_enemyUIDs = (Dictionary<string, SpawnerPerformerGroup>) null;
  }

  private void ResumeGame()
  {
    TimelineManager.TimelineResume();
    UniRx.Async.UniTaskExtensions.Forget(TimelineManager.AsyncSetTeamVisible(true));
  }

  private void QuestEvent(int index)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("TimelineEnd", index);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("PlayLevelTimeline", index, 0, 0, 0, 0);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int, int, int, int>("TimelinePlayIndex", index, 0, 0, 0, 0);
  }

  private void ResetTimelineQTE(object[] pars)
  {
    if ((UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null)
      return;
    PlayableGraph playableGraph = this.playableDirector.playableGraph;
    if (!playableGraph.IsValid())
      return;
    playableGraph = this.playableDirector.playableGraph;
    PlayableExtensions.SetSpeed<Playable>(playableGraph.GetRootPlayable(0), 1.0);
  }
}
