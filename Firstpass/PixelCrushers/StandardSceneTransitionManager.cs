// Decompiled with JetBrains decompiler
// Type: PixelCrushers.StandardSceneTransitionManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class StandardSceneTransitionManager : SceneTransitionManager
{
  [Tooltip("Pause time during the transition.")]
  public bool pauseDuringTransition = true;
  [Tooltip("Transition to play before leaving the current scene.")]
  public StandardSceneTransitionManager.TransitionInfo leaveSceneTransition = new StandardSceneTransitionManager.TransitionInfo();
  [Tooltip("If set, show this loading scene while loading the real destination scene asynchronously.")]
  public string loadingSceneName;
  [Tooltip("Transition to play after entering the new scene.")]
  public StandardSceneTransitionManager.TransitionInfo enterSceneTransition = new StandardSceneTransitionManager.TransitionInfo();

  public override IEnumerator LeaveScene()
  {
    this.leaveSceneTransition.onTransitionStart.Invoke();
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    float minAnimationTime = realtimeSinceStartup + this.leaveSceneTransition.animationDuration;
    float minEndTime = realtimeSinceStartup + Mathf.Max(this.leaveSceneTransition.minTransitionDuration, this.leaveSceneTransition.animationDuration);
    if (this.pauseDuringTransition)
      Time.timeScale = 0.0f;
    this.leaveSceneTransition.TriggerAnimation();
    while ((double) Time.realtimeSinceStartup < (double) minAnimationTime)
      yield return (object) null;
    if (!string.IsNullOrEmpty(this.loadingSceneName))
      yield return (object) SceneManager.LoadSceneAsync(this.loadingSceneName);
    while ((double) Time.realtimeSinceStartup < (double) minEndTime)
      yield return (object) null;
    this.leaveSceneTransition.onTransitionEnd.Invoke();
  }

  public override IEnumerator EnterScene()
  {
    this.enterSceneTransition.onTransitionStart.Invoke();
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    float minAnimationTime = realtimeSinceStartup + this.enterSceneTransition.animationDuration;
    float minEndTime = realtimeSinceStartup + Mathf.Max(this.enterSceneTransition.minTransitionDuration, this.enterSceneTransition.animationDuration);
    this.enterSceneTransition.TriggerAnimation();
    while ((double) Time.realtimeSinceStartup < (double) minAnimationTime)
      yield return (object) null;
    while ((double) Time.realtimeSinceStartup < (double) minEndTime)
      yield return (object) null;
    if (this.pauseDuringTransition)
      Time.timeScale = 1f;
    this.enterSceneTransition.onTransitionEnd.Invoke();
  }

  [Serializable]
  public class TransitionInfo
  {
    [Tooltip("Animator for this transition.")]
    public Animator animator;
    [Tooltip("Trigger parameter to set.")]
    public string trigger;
    [Tooltip("Duration to wait for the animation.")]
    public float animationDuration;
    [Tooltip("Total duration to wait for the transition.")]
    public float minTransitionDuration;
    public UnityEvent onTransitionStart = new UnityEvent();
    public UnityEvent onTransitionEnd = new UnityEvent();

    public void TriggerAnimation()
    {
      if ((UnityEngine.Object) this.animator == (UnityEngine.Object) null || string.IsNullOrEmpty(this.trigger))
        return;
      this.animator.SetTrigger(this.trigger);
    }
  }
}
