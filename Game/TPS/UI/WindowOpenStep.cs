// Decompiled with JetBrains decompiler
// Type: TPS.UI.WindowOpenStep
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JetBrains.Annotations;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Threading;
using UniRx.Async;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.UI;

[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class WindowOpenStep : SerializedMonoBehaviour, IWindowStep
{
  private const int StepCount = 3;
  private const float SafetyMargin = 0.03f;
  private const float BackupTriggerDelay = 2f;
  [OdinSerialize]
  private List<StepEventConfig> configs;
  private bool existAnimEvent;
  private int windowID;
  private bool hadInit;
  private bool[] stepTriggered = new bool[3];
  private bool isAnimationPlaying;
  private CancellationTokenSource backupTriggerCts;
  private WeakReference weakThis;

  public Animator animator { get; private set; }

  public void Init(int winID)
  {
    if (this.hadInit)
      return;
    this.hadInit = true;
    this.windowID = winID;
    this.weakThis = new WeakReference((object) this);
    this.ResetStepStates();
    this.animator = ((Component) this).GetComponent<Animator>();
    if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null)
    {
      this.existAnimEvent = false;
    }
    else
    {
      WindowAnimatorComponent component = ((Component) this).GetComponent<WindowAnimatorComponent>();
      if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      {
        this.existAnimEvent = false;
      }
      else
      {
        AnimationClip[] animationClips = this.animator.runtimeAnimatorController.animationClips;
        if (LinqExtensions.IsNullOrEmpty<AnimationClip>((IList<AnimationClip>) animationClips))
        {
          this.existAnimEvent = false;
          LogManager.LogError($"@吴思越 {((UnityEngine.Object) this).name} Animator 缺少动画clip");
        }
        else
        {
          string openEndClipName = component.OpenEndClipName;
          AnimationClip clip = WindowAnimatorUtility.GetClip(openEndClipName, animationClips);
          if ((UnityEngine.Object) clip == (UnityEngine.Object) null)
          {
            LogManager.LogError($"@wsy  window:{((UnityEngine.Object) this).name} 没有找到名字为{openEndClipName}的打开结束动画clip");
            this.existAnimEvent = false;
          }
          else
          {
            List<StepEventConfig> configs = this.configs;
            // ISSUE: explicit non-virtual call
            if ((configs != null ? (configs.Count) : 0) <= 0)
              this.existAnimEvent = false;
            else
              this.AddStepEvent(openEndClipName, clip, animationClips);
          }
        }
      }
    }
  }

  public void SetAnimatorState(bool isEnable)
  {
    if (!(bool) (UnityEngine.Object) this.animator)
      return;
    this.animator.enabled = isEnable;
  }

  private void AddStepEvent(
    string openEndClipName,
    AnimationClip openEndClip,
    AnimationClip[] animationClips)
  {
    float lastTime = 0.0f;
    List<StepEventConfig> configs = this.configs;
    // ISSUE: explicit non-virtual call
    int count = configs != null ? (configs.Count) : 0;
    for (int stepNum = 1; stepNum <= 3; ++stepNum)
    {
      string clipName = stepNum > count ? openEndClipName : this.configs[stepNum - 1].clipName;
      if (string.IsNullOrEmpty(clipName))
      {
        LogManager.LogError($"@wsy  window:{((UnityEngine.Object) this).name} [WindowOpenStep]组件配置有问题");
        this.existAnimEvent = false;
        break;
      }
      AnimationClip animationClip = stepNum > count ? openEndClip : WindowAnimatorUtility.GetClip(clipName, animationClips);
      if ((UnityEngine.Object) animationClip == (UnityEngine.Object) null)
      {
        this.existAnimEvent = false;
        LogManager.LogError($"@wsy window:{((UnityEngine.Object) this).name}{((UnityEngine.Object) this).name} Animator 缺少动画clip:{clipName}");
        break;
      }
      string str;
      switch (stepNum)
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
      float eventTime = stepNum > count ? this.GetOpenEndClipEventTime(stepNum, animationClip, lastTime) : this.configs[stepNum - 1].triggerTime;
      lastTime = eventTime;
      WindowAnimatorUtility.AddConfigEvent(animationClip, eventName, eventTime);
      this.existAnimEvent = true;
    }
  }

  private float GetOpenEndClipEventTime(int stepNum, AnimationClip animationClip, float lastTime)
  {
    float length = animationClip.length;
    float a1 = Mathf.Max(0.1f, length - 0.03f);
    float a2 = a1 / 3f * (float) stepNum;
    if ((double) a2 <= (double) lastTime)
      a2 = Mathf.Min(a1, lastTime + 0.02f);
    if (stepNum == 3)
      a2 = Mathf.Min(a2, length - 0.03f);
    return a2;
  }

  public void ReadyStartAnimatorStep() => this.StartAnimationProtection();

  public void PlayIfNotConfig()
  {
    if (this.existAnimEvent)
      return;
    this.ResetStepStates();
    UniRx.Async.UniTaskExtensions.Forget(this.PlayDefaultTask());
  }

  public void StartAnimationProtection()
  {
    this.ResetStepStates();
    this.isAnimationPlaying = true;
    UniRx.Async.UniTaskExtensions.Forget(this.StartBackupTrigger());
  }

  private void ResetStepStates()
  {
    this.backupTriggerCts?.Cancel();
    this.backupTriggerCts?.Dispose();
    this.backupTriggerCts = new CancellationTokenSource();
    for (int index = 0; index < this.stepTriggered.Length; ++index)
      this.stepTriggered[index] = false;
    this.isAnimationPlaying = false;
  }

  private async UniTask PlayDefaultTask()
  {
    this.isAnimationPlaying = true;
    this.TriggerStep(1);
    UniTask<int> uniTask = UniTask.DelayFrame(3, cancellationToken: this.backupTriggerCts.Token);
    int num1 = await uniTask;
    if (this.WaitIsInvalid())
      return;
    this.TriggerStep(2);
    uniTask = UniTask.DelayFrame(3, cancellationToken: this.backupTriggerCts.Token);
    int num2 = await uniTask;
    if (this.WaitIsInvalid())
      return;
    this.TriggerStep(3);
  }

  private async UniTask StartBackupTrigger()
  {
    WindowOpenStep windowOpenStep = this;
    try
    {
      await UniTask.Delay(2000, cancellationToken: windowOpenStep.backupTriggerCts.Token);
      if (windowOpenStep.WaitIsInvalid() || !windowOpenStep.isAnimationPlaying)
        return;
      for (int i = 0; i < 3; ++i)
      {
        windowOpenStep.backupTriggerCts?.Token.ThrowIfCancellationRequested();
        if (!windowOpenStep.weakThis.IsAlive)
          return;
        if (!windowOpenStep.stepTriggered[i])
        {
          windowOpenStep.TriggerStep(i + 1);
          await UniTask.Delay(1000, cancellationToken: windowOpenStep.backupTriggerCts.Token);
        }
      }
      windowOpenStep.isAnimationPlaying = false;
    }
    catch (OperationCanceledException ex)
    {
    }
    catch (Exception ex)
    {
      if (!windowOpenStep.weakThis.IsAlive || !((UnityEngine.Object) windowOpenStep != (UnityEngine.Object) null))
        return;
      LogManager.LogError("WindowOpenStep备用触发器异常: " + ex.Message);
    }
  }

  private bool WaitIsInvalid()
  {
    return this.backupTriggerCts == null || this.backupTriggerCts.IsCancellationRequested || !this.weakThis.IsAlive;
  }

  [UsedImplicitly]
  private void OpenStep1FunName() => this.TriggerStepSafely(1);

  [UsedImplicitly]
  private void OpenStep2FunName() => this.TriggerStepSafely(2);

  [UsedImplicitly]
  private void OpenStep3FunName() => this.TriggerStepSafely(3);

  private void TriggerStepSafely(int step)
  {
    if (step < 1 || step > 3 || this.stepTriggered[step - 1])
      return;
    this.TriggerStep(step);
  }

  private void TriggerStep(int step)
  {
    if (step < 1 || step > 3)
      return;
    this.stepTriggered[step - 1] = true;
    List<StepEventConfig> configs = this.configs;
    // ISSUE: explicit non-virtual call
    int count = configs != null ? (configs.Count) : 0;
    if (this.configs != null && step <= count)
    {
      Transform ctrlTarget = this.configs[step - 1].ctrlTarget;
      List<Transform> ctrlTargetList = this.configs[step - 1].ctrlTargetList;
      if ((bool) (UnityEngine.Object) ctrlTarget)
        ctrlTarget.gameObject.CustomActive(true);
      if (!LinqExtensions.IsNullOrEmpty<Transform>((IList<Transform>) ctrlTargetList))
      {
        foreach (Transform transform in ctrlTargetList)
        {
          if ((bool) (UnityEngine.Object) transform)
            transform.gameObject.CustomActive(true);
        }
      }
    }
    GameEntry.Lua.WindowOpenStepTrigger(this.windowID, step);
    this.CheckAllStepsCompleted();
  }

  private void CheckAllStepsCompleted()
  {
    bool flag = true;
    for (int index = 0; index < 3; ++index)
    {
      if (!this.stepTriggered[index])
      {
        flag = false;
        break;
      }
    }
    if (!flag)
      return;
    this.isAnimationPlaying = false;
  }

  private void OnDestroy()
  {
    this.isAnimationPlaying = false;
    this.backupTriggerCts?.Cancel();
    this.backupTriggerCts?.Dispose();
    this.backupTriggerCts = (CancellationTokenSource) null;
  }
}
