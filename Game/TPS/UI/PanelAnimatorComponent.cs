// Decompiled with JetBrains decompiler
// Type: TPS.UI.PanelAnimatorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JetBrains.Annotations;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.UI;

[RequireComponent(typeof (Animator))]
public class PanelAnimatorComponent : SerializedMonoBehaviour, IPanelAni, IWindowAni, IUIStepEvent
{
  [SerializeField]
  private AnimatorControllerParameterType parametersType = AnimatorControllerParameterType.Trigger;
  [SerializeField]
  private string openTriggerName;
  [SerializeField]
  private string closeTriggerName;
  [SerializeField]
  private string closeEndClipName;
  [OdinSerialize]
  private List<StepEventConfig> stepConfigs;
  private Action<int> stepEvent;
  private Action onCloseCompleteFun;
  private Animator animator;
  private int openTriggerHash;
  private int closeTriggerHash;
  private AnimationEvent closeAddEvent;
  private AnimationClip[] animationClips;
  private const string ClosePlayEndEventFunName = "PanelCloseEndEvent";
  private bool hadInit;
  private readonly float timeOffset = 0.01f;

  private bool isValid
  {
    get
    {
      return (UnityEngine.Object) this.animator != (UnityEngine.Object) null && !LinqExtensions.IsNullOrEmpty<AnimationClip>((IList<AnimationClip>) this.animationClips);
    }
  }

  private void Awake()
  {
    if (this.hadInit)
      return;
    this.Init();
  }

  private void Init()
  {
    this.hadInit = true;
    this.animator = ((Component) this).GetComponent<Animator>();
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
      LogManager.LogError("@吴思樾 Cant Find Panel Animator ObjName=" + ((UnityEngine.Object) this).name);
    else if ((UnityEngine.Object) this.animator.runtimeAnimatorController == (UnityEngine.Object) null)
    {
      LogManager.LogError($"@吴思越 {((UnityEngine.Object) this).name} Animator 缺少AnimatorCtrl");
    }
    else
    {
      this.animationClips = this.animator.runtimeAnimatorController.animationClips;
      if (LinqExtensions.IsNullOrEmpty<AnimationClip>((IList<AnimationClip>) this.animationClips))
      {
        LogManager.LogError($"@吴思越 {((UnityEngine.Object) this).name} Animator 缺少动画clip");
      }
      else
      {
        this.openTriggerHash = Animator.StringToHash(this.openTriggerName);
        this.closeTriggerHash = Animator.StringToHash(this.closeTriggerName);
        this.animator.speed = 0.0f;
        this.AddCloseEndClipEvent();
        this.AddStepClipEvent();
      }
    }
  }

  private void AddStepClipEvent()
  {
    if (!(bool) (UnityEngine.Object) this.animator)
      return;
    List<StepEventConfig> stepConfigs = this.stepConfigs;
    // ISSUE: explicit non-virtual call
    int count = stepConfigs != null ? (stepConfigs.Count) : 0;
    if (count == 0)
      return;
    for (int index = 1; index <= count; ++index)
    {
      string clipName = this.stepConfigs[index - 1]?.clipName;
      if (string.IsNullOrEmpty(clipName))
      {
        Debug.LogError((object) $"@wsy [PanelAnimatorComponent] =>panel:{((UnityEngine.Object) this).name} index={index - 1}  配置有问题");
      }
      else
      {
        AnimationClip clip = WindowAnimatorUtility.GetClip(clipName, this.animationClips);
        if ((UnityEngine.Object) clip == (UnityEngine.Object) null)
        {
          Debug.LogError((object) $"@wsy [PanelAnimatorComponent] panel:{((UnityEngine.Object) this).name}nimator 缺少动画clip:{clipName}");
          break;
        }
        string str;
        switch (index)
        {
          case 1:
            str = "OpenStep1FunName";
            break;
          case 2:
            str = "OpenStep2FunName";
            break;
          default:
            str = "OpenStep3FunName";
            break;
        }
        string eventName = str;
        float triggerTime = this.stepConfigs[index - 1].triggerTime;
        WindowAnimatorUtility.AddConfigEvent(clip, eventName, triggerTime);
      }
    }
  }

  public void SetOnCloseEndEvent(Action endFun) => this.onCloseCompleteFun = endFun;

  private void AddCloseEndClipEvent()
  {
    if (string.IsNullOrEmpty(this.closeEndClipName))
      return;
    AnimationClip clip = WindowAnimatorUtility.GetClip(this.closeEndClipName, this.animationClips);
    if (!(bool) (UnityEngine.Object) clip)
    {
      LogManager.LogError($"@吴思越 window={((Component) this).gameObject.name} 没有发现配置的Clip,clipName={this.closeEndClipName}");
    }
    else
    {
      WindowAnimatorUtility.AddConfigEvent(clip, "PanelCloseEndEvent", clip.length - this.timeOffset);
      foreach (AnimationEvent animationEvent in clip.events)
      {
        if (animationEvent.functionName == "PanelCloseEndEvent")
        {
          animationEvent.time = clip.length - this.timeOffset;
          return;
        }
      }
      AnimationEvent evt = new AnimationEvent()
      {
        functionName = "PanelCloseEndEvent",
        time = clip.length - this.timeOffset
      };
      clip.AddEvent(evt);
    }
  }

  private void PlayAnimDel(Action cbFun, int triggerHash, int triggerIntNum)
  {
    this.animator.speed = 1f;
    if (this.parametersType == AnimatorControllerParameterType.Int)
      this.animator.SetInteger(triggerHash, triggerIntNum);
    else
      this.animator.SetTrigger(triggerHash);
  }

  public void RegisterStepEvent(Action<int> stepTriggerEvent) => this.stepEvent = stepTriggerEvent;

  public void PlayOpenAnim(Action cbFun, Action openLogicEndFun = null)
  {
    if (!this.hadInit)
      this.Init();
    if (!this.isValid)
      return;
    this.PlayAnimDel(cbFun, this.openTriggerHash, 1);
  }

  public void PlayCloseAnim(Action endFun, Action closeLogicEndFun = null)
  {
    if (!this.isValid)
      return;
    this.PlayAnimDel(endFun, this.closeTriggerHash, 0);
  }

  public void StopAnim()
  {
    if (!(bool) (UnityEngine.Object) this.animator)
      return;
    this.animator.speed = 0.0f;
  }

  public bool ExitStepConfig()
  {
    List<StepEventConfig> stepConfigs = this.stepConfigs;
    // ISSUE: explicit non-virtual call
    return stepConfigs != null && (stepConfigs.Count) > 0;
  }

  [UsedImplicitly]
  private void PanelCloseEndEvent()
  {
    Action closeCompleteFun = this.onCloseCompleteFun;
    if (closeCompleteFun == null)
      return;
    closeCompleteFun();
  }

  [UsedImplicitly]
  private void OpenStep1FunName() => this.TriggerStep(1);

  [UsedImplicitly]
  private void OpenStep2FunName() => this.TriggerStep(2);

  [UsedImplicitly]
  private void OpenStep3FunName() => this.TriggerStep(3);

  private void TriggerStep(int step)
  {
    List<StepEventConfig> stepConfigs = this.stepConfigs;
    // ISSUE: explicit non-virtual call
    int count = stepConfigs != null ? (stepConfigs.Count) : 0;
    if (this.stepConfigs != null && step <= count)
    {
      Transform ctrlTarget = this.stepConfigs[step - 1].ctrlTarget;
      if ((bool) (UnityEngine.Object) ctrlTarget)
        ctrlTarget.gameObject.CustomActive(true);
    }
    this.stepEvent(step);
  }

  private void OnDisable()
  {
    Action closeCompleteFun = this.onCloseCompleteFun;
    if (closeCompleteFun == null)
      return;
    closeCompleteFun();
  }

  private void OnDestroy()
  {
    this.animator = (Animator) null;
    this.onCloseCompleteFun = (Action) null;
    this.stepEvent = (Action<int>) null;
  }
}
