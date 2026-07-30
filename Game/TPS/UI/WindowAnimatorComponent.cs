// Decompiled with JetBrains decompiler
// Type: TPS.UI.WindowAnimatorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JetBrains.Annotations;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

#nullable disable
namespace TPS.UI;

[RequireComponent(typeof (Animator))]
public class WindowAnimatorComponent : MonoBehaviour, IWindowAni
{
  [SerializeField]
  private string openTriggerName;
  [SerializeField]
  private string openEndClipName;
  [SerializeField]
  [DefaultValue(-1f)]
  private float openEndFrameTime = -1f;
  [SerializeField]
  private string closeTriggerName;
  [SerializeField]
  private string closeEndClipName;
  [SerializeField]
  private string closeLogicEndClipName;
  [SerializeField]
  private float closeLogicFrameTime;
  private Animator animator;
  private Action onCompleteFun;
  private Action onLogicCloseCompleteFun;
  private Action onLogicOpenCompleteFun;
  private AnimationClip[] animationClips;
  private int openTriggerHash;
  private int closeTriggerHash;
  private readonly float TimeOffset = 0.01f;
  private readonly float MinAniTimer = 0.03f;
  private AnimationEvent openAddEvent;
  private AnimationEvent closeAddEvent;
  private AnimationEvent openLogicAddEvent;
  private AnimationEvent closeLogicAddEvent;
  private const string OpenPlayEndEventFunName = "OpenPlayEndEvent";
  private const string ClosePlayEndEventFunName = "ClosePlayEndEvent";
  private const string CloseLogicEndEventFunName = "CloseLogicEndEvent";
  private AniStageType aniStageType;
  private AniStageTriggerEventType hadTriggedStageType;
  private float openClipTime;
  private float closeClipTime;
  private float startPlayAnimTime;
  private const float MaxPlayTime = 3f;
  private static object lockObj = new object();
  private float currentPlayingStartTime;
  private float lastUpdateTime;
  private const float UPDATE_INTERVAL = 0.1f;

  public string OpenEndClipName => this.openEndClipName;

  private void Awake()
  {
    this.aniStageType = AniStageType.Null;
    this.hadTriggedStageType = AniStageTriggerEventType.Null;
    this.PrepareForAnimator();
    this.AddOpenEndClipEvent();
    this.AddCloseEndClipEvent();
    this.AddCloseLogicEndEvent();
  }

  private void PrepareForAnimator()
  {
    this.animator = this.GetComponent<Animator>();
    if ((UnityEngine.Object) this.animator.runtimeAnimatorController == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@吴思越 {this.name} Animator 缺少AnimatorCtrl");
    }
    else
    {
      this.animationClips = this.animator.runtimeAnimatorController.animationClips;
      if (LinqExtensions.IsNullOrEmpty<AnimationClip>((IList<AnimationClip>) this.animationClips))
      {
        LogManager.LogError($"@吴思越 {this.name} Animator 缺少动画clip");
      }
      else
      {
        this.animator.speed = 0.0f;
        this.openTriggerHash = Animator.StringToHash(this.openTriggerName);
        this.closeTriggerHash = Animator.StringToHash(this.closeTriggerName);
      }
    }
  }

  private void AddOpenEndClipEvent()
  {
    this.openAddEvent = this.AddAnimEvent(this.openEndClipName, "OpenPlayEndEvent", this.openEndFrameTime);
    if (this.openAddEvent == null)
      return;
    this.openClipTime = this.openAddEvent.time + this.TimeOffset;
  }

  private void AddCloseEndClipEvent()
  {
    this.closeAddEvent = this.AddAnimEvent(this.closeEndClipName, "ClosePlayEndEvent");
    this.closeClipTime = this.closeAddEvent.time + this.TimeOffset;
  }

  private void AddCloseLogicEndEvent()
  {
    if ((double) this.closeLogicFrameTime < 0.0)
      return;
    this.closeLogicAddEvent = this.AddAnimEvent(this.closeLogicEndClipName, "CloseLogicEndEvent", this.closeLogicFrameTime);
  }

  private AnimationEvent AddAnimEvent(string clipName, string eventName, float eventTime = -1f)
  {
    if (string.IsNullOrEmpty(clipName))
      return (AnimationEvent) null;
    if (LinqExtensions.IsNullOrEmpty<AnimationClip>((IList<AnimationClip>) this.animationClips))
      return (AnimationEvent) null;
    AnimationClip animationClip1 = (AnimationClip) null;
    foreach (AnimationClip animationClip2 in this.animationClips)
    {
      if (animationClip2.name.Equals(clipName))
      {
        animationClip1 = animationClip2;
        break;
      }
    }
    if ((UnityEngine.Object) animationClip1 == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@吴思越 window={this.gameObject.name} 没有发现配置的Clip,clipName={clipName}");
      return (AnimationEvent) null;
    }
    foreach (AnimationEvent animationEvent in animationClip1.events)
    {
      if (animationEvent.functionName == eventName)
      {
        if ((double) animationClip1.length <= (double) this.MinAniTimer)
        {
          LogManager.LogError($"@wsy Window动画配置有问题 clipName={clipName}，length={animationClip1.length},length必须大于{this.MinAniTimer}");
          return (AnimationEvent) null;
        }
        animationEvent.time = (double) eventTime < 0.0 ? animationClip1.length - this.TimeOffset : eventTime;
        return animationEvent;
      }
    }
    AnimationEvent evt = new AnimationEvent()
    {
      functionName = eventName,
      time = (double) eventTime < 0.0 ? animationClip1.length - this.TimeOffset : eventTime
    };
    animationClip1.AddEvent(evt);
    return evt;
  }

  [UsedImplicitly]
  private void OpenPlayEndEvent()
  {
    if ((this.hadTriggedStageType & AniStageTriggerEventType.OpenEnd) != AniStageTriggerEventType.Null)
      return;
    this.aniStageType = AniStageType.Null;
    this.hadTriggedStageType = AniStageTriggerEventType.OpenEnd;
    this.PlayEndDel();
  }

  [UsedImplicitly]
  private void ClosePlayEndEvent()
  {
    if ((this.hadTriggedStageType & AniStageTriggerEventType.CloseEnd) != AniStageTriggerEventType.Null)
      return;
    this.hadTriggedStageType = AniStageTriggerEventType.CloseEnd;
    this.aniStageType = AniStageType.Null;
    this.PlayEndDel();
  }

  [UsedImplicitly]
  private void CloseLogicEndEvent()
  {
    if ((this.hadTriggedStageType & AniStageTriggerEventType.CloseLogic) != AniStageTriggerEventType.Null)
      return;
    this.hadTriggedStageType = AniStageTriggerEventType.CloseLogic;
    this.aniStageType = AniStageType.CloseLogicStart;
    Action closeCompleteFun = this.onLogicCloseCompleteFun;
    if (closeCompleteFun == null)
      return;
    closeCompleteFun();
  }

  private void PlayEndDel()
  {
    Action onCompleteFun = this.onCompleteFun;
    if (onCompleteFun == null)
      return;
    onCompleteFun();
  }

  private void PlayAnimDel(Action cbFun, int triggerHash)
  {
    this.hadTriggedStageType = AniStageTriggerEventType.Null;
    this.startPlayAnimTime = Time.time;
    this.currentPlayingStartTime = 0.0f;
    this.onCompleteFun = cbFun;
    this.animator.speed = 1f;
    this.animator.SetTrigger(triggerHash);
  }

  public void PlayOpenAnim(Action cbFun, Action openLogicEndFun = null)
  {
    lock (WindowAnimatorComponent.lockObj)
    {
      if (this.openAddEvent == null)
      {
        if (cbFun == null)
          return;
        cbFun();
      }
      else
      {
        if (!this.CheckEnterNewAniState(AniStageType.OpenStart))
          return;
        this.aniStageType = AniStageType.OpenStart;
        this.PlayAnimDel(cbFun, this.openTriggerHash);
      }
    }
  }

  public void PlayCloseAnim(Action endFun, Action closeLogicEndFun = null)
  {
    lock (WindowAnimatorComponent.lockObj)
    {
      if (this.closeAddEvent == null)
      {
        if (endFun == null)
          return;
        endFun();
      }
      else
      {
        if (!this.CheckEnterNewAniState(AniStageType.CloseStart))
          return;
        this.aniStageType = AniStageType.CloseStart;
        this.onLogicCloseCompleteFun = closeLogicEndFun;
        this.PlayAnimDel(endFun, this.closeTriggerHash);
      }
    }
  }

  private bool CheckEnterNewAniState(AniStageType newState)
  {
    switch (newState)
    {
      case AniStageType.OpenStart:
        switch (this.aniStageType)
        {
          case AniStageType.OpenStart:
            return false;
          case AniStageType.CloseStart:
            Action closeCompleteFun = this.onLogicCloseCompleteFun;
            if (closeCompleteFun != null)
              closeCompleteFun();
            Action onCompleteFun1 = this.onCompleteFun;
            if (onCompleteFun1 != null)
            {
              onCompleteFun1();
              break;
            }
            break;
          case AniStageType.CloseLogicStart:
            Action onCompleteFun2 = this.onCompleteFun;
            if (onCompleteFun2 != null)
            {
              onCompleteFun2();
              break;
            }
            break;
        }
        break;
      case AniStageType.CloseStart:
        switch (this.aniStageType)
        {
          case AniStageType.OpenStart:
            Action onCompleteFun3 = this.onCompleteFun;
            if (onCompleteFun3 != null)
            {
              onCompleteFun3();
              break;
            }
            break;
          case AniStageType.CloseStart:
            return false;
        }
        break;
    }
    return true;
  }

  public void StopAnim()
  {
    if (!(bool) (UnityEngine.Object) this.animator)
      return;
    this.animator.speed = 0.0f;
  }

  private void Update()
  {
    if (!this.IsValidForTimeoutCheck() || !this.ShouldPerformTimeoutCheck() || this.IsOverallTimeout())
      return;
    this.PerformClipTimeoutCheck();
  }

  private bool IsValidForTimeoutCheck()
  {
    return !((UnityEngine.Object) this.animator == (UnityEngine.Object) null) && this.animator.enabled && this.aniStageType != AniStageType.Null;
  }

  private bool ShouldPerformTimeoutCheck()
  {
    float time = Time.time;
    if ((double) time - (double) this.lastUpdateTime < 0.10000000149011612)
      return false;
    this.lastUpdateTime = time;
    return true;
  }

  private bool IsOverallTimeout()
  {
    float time = Time.time;
    float num = time - this.startPlayAnimTime;
    if ((double) this.startPlayAnimTime <= 0.0 || (double) num < 0.0)
    {
      this.startPlayAnimTime = time;
      return false;
    }
    if ((double) num <= 3.0)
      return false;
    this.ForceStopAnimation();
    return true;
  }

  private bool IsInDetectionState()
  {
    return this.aniStageType == AniStageType.OpenStart || this.aniStageType == AniStageType.CloseStart;
  }

  private void PerformClipTimeoutCheck()
  {
    try
    {
      AnimatorStateInfo animatorStateInfo = this.animator.GetCurrentAnimatorStateInfo(0);
      string str = this.aniStageType == AniStageType.OpenStart ? this.openEndClipName : this.closeEndClipName;
      float waitTime = this.aniStageType == AniStageType.OpenStart ? this.openClipTime : this.closeClipTime;
      if (string.IsNullOrEmpty(str))
        return;
      if ((double) waitTime <= 0.0)
        waitTime = 1.5f;
      int num = animatorStateInfo.IsName(str) ? 1 : 0;
      float time = Time.time;
      if (num != 0)
        this.HandleClipPlaying(str, waitTime, time);
      else
        this.HandleClipNotPlaying(str);
    }
    catch (Exception ex)
    {
      LogManager.LogError("WindowAnimator 执行clip超时检查时发生异常: " + ex.Message);
      this.ForceStopAnimation();
    }
  }

  private void HandleClipPlaying(string checkClipName, float waitTime, float currentTime)
  {
    if ((double) this.currentPlayingStartTime <= 0.0)
    {
      this.currentPlayingStartTime = currentTime;
    }
    else
    {
      float num = currentTime - this.currentPlayingStartTime;
      if ((double) num < 0.0)
      {
        this.currentPlayingStartTime = currentTime;
      }
      else
      {
        if ((double) num <= (double) waitTime)
          return;
        this.ForceStopAnimation();
      }
    }
  }

  private void HandleClipNotPlaying(string checkClipName)
  {
    if ((double) this.currentPlayingStartTime <= 0.0)
      return;
    this.currentPlayingStartTime = 0.0f;
  }

  private void ForceStopAnimation()
  {
    this.aniStageType = AniStageType.Null;
    this.currentPlayingStartTime = 0.0f;
    this.PlayEndDel();
  }

  private void OnDestroy()
  {
    this.animator = (Animator) null;
    this.onCompleteFun = (Action) null;
    this.onLogicCloseCompleteFun = (Action) null;
    this.onLogicOpenCompleteFun = (Action) null;
    this.aniStageType = AniStageType.Null;
  }
}
