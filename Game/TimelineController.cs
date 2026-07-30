// Decompiled with JetBrains decompiler
// Type: TimelineController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

#nullable disable
[RequireComponent(typeof (SignalReceiver))]
public class TimelineController : MonoBehaviour
{
  [SerializeField]
  private PlayableDirector playableDirector;
  private int m_CurSplitIndex;
  private bool m_Paused;
  private List<SignalEmitter> m_SignalEmitterList;
  private int m_SkippedCount;
  private Action OnSplitPauseCallback;

  private void Start()
  {
    this.RegisterEvent();
    this.m_SignalEmitterList = new List<SignalEmitter>();
    this.m_Paused = false;
    this.m_SkippedCount = 0;
    this.m_CurSplitIndex = 0;
    this.OnSplitPauseCallback = (Action) null;
    this.GetNodeEmitterList();
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("DialogueCameraMoveEvent", new Action<bool>(this.CameraMoveEvent));
  }

  private void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("DialogueCameraMoveEvent", new Action<bool>(this.CameraMoveEvent));
  }

  public void RegisterSplitPauseCallback(Action callback) => this.OnSplitPauseCallback += callback;

  public void UnregisterSplitPauseCallback() => this.OnSplitPauseCallback = (Action) null;

  public void SetSplitPause()
  {
    ++this.m_CurSplitIndex;
    if (this.m_SkippedCount > 0)
    {
      --this.m_SkippedCount;
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this.playableDirector)
        return;
      PlayableExtensions.SetSpeed<Playable>(this.playableDirector.playableGraph.GetRootPlayable(0), 0.0);
      this.m_Paused = true;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("Dialogue_Tag_CameraShow", false);
      Action splitPauseCallback = this.OnSplitPauseCallback;
      if (splitPauseCallback == null)
        return;
      splitPauseCallback();
    }
  }

  public void SetSplitPause(bool isPause = true)
  {
    if (!(bool) (UnityEngine.Object) this.playableDirector)
      return;
    this.m_Paused = isPause;
    int num = isPause ? 0 : 1;
    PlayableExtensions.SetSpeed<Playable>(this.playableDirector.playableGraph.GetRootPlayable(0), (double) num);
    if (!isPause)
      return;
    ++this.m_CurSplitIndex;
  }

  public void SetLastSplit()
  {
    if ((UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null || this.m_SignalEmitterList == null || this.m_SignalEmitterList.Count <= 0)
      return;
    this.m_SkippedCount = this.m_SignalEmitterList.Count;
    List<SignalEmitter> signalEmitterList = this.m_SignalEmitterList;
    this.playableDirector.time = ((Marker) signalEmitterList[signalEmitterList.Count - 1]).time;
    this.playableDirector.Evaluate();
    PlayableExtensions.SetSpeed<Playable>(this.playableDirector.playableGraph.GetRootPlayable(0), 1.0);
  }

  public void SetShowRewardSplit() => GlobalEvent.DispatchEvent("ChestShowReward");

  public void Exit()
  {
    this.UnRegisterEvent();
    this.UnregisterSplitPauseCallback();
    if (this.m_SignalEmitterList == null)
      return;
    this.m_SignalEmitterList.Clear();
    this.m_SignalEmitterList = (List<SignalEmitter>) null;
  }

  public void StopTimeline()
  {
    if ((UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null)
      return;
    this.playableDirector.Stop();
    this.playableDirector.time = this.playableDirector.duration;
  }

  private void GetNodeEmitterList()
  {
    if ((UnityEngine.Object) this.playableDirector == (UnityEngine.Object) null)
      return;
    TimelineAsset playableAsset = this.playableDirector.playableAsset as TimelineAsset;
    if ((UnityEngine.Object) playableAsset == (UnityEngine.Object) null)
      return;
    foreach (TrackAsset outputTrack in playableAsset.GetOutputTracks())
    {
      if (outputTrack is SignalTrack signalTrack)
      {
        foreach (IMarker marker in ((TrackAsset) signalTrack).GetMarkers())
        {
          if (marker is SignalEmitter signalEmitter && ((UnityEngine.Object) signalEmitter.asset).name == "Split")
            this.m_SignalEmitterList.Add(signalEmitter);
        }
      }
    }
    this.m_SignalEmitterList.Sort((Comparison<SignalEmitter>) ((a, b) => ((Marker) a).time >= ((Marker) b).time ? 1 : -1));
  }

  private void CameraMoveEvent(bool isPlayCamShow = false)
  {
    if (!(bool) (UnityEngine.Object) this.playableDirector || this.m_SignalEmitterList.Count <= this.m_CurSplitIndex || this.m_Paused)
      return;
    if (isPlayCamShow)
    {
      if (this.m_CurSplitIndex != 0)
        ++this.m_SkippedCount;
    }
    else
      ++this.m_SkippedCount;
    this.playableDirector.time = ((Marker) this.m_SignalEmitterList[this.m_CurSplitIndex]).time;
    this.playableDirector.Evaluate();
    PlayableExtensions.SetSpeed<Playable>(this.playableDirector.playableGraph.GetRootPlayable(0), 1.0);
  }
}
