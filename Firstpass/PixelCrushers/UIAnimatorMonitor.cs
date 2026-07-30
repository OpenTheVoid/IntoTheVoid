// Decompiled with JetBrains decompiler
// Type: PixelCrushers.UIAnimatorMonitor
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public class UIAnimatorMonitor
{
  public static float MaxWaitDuration = 10f;
  private MonoBehaviour m_target;
  private bool m_lookedForAnimator;
  private Animator m_animator;
  private Animation m_animation;
  private Coroutine m_coroutine;

  public string currentTrigger { get; private set; }

  public UIAnimatorMonitor(GameObject target)
  {
    this.m_target = (UnityEngine.Object) target != (UnityEngine.Object) null ? target.GetComponent<MonoBehaviour>() : (MonoBehaviour) null;
    this.currentTrigger = string.Empty;
  }

  public UIAnimatorMonitor(MonoBehaviour target)
  {
    this.m_target = target;
    this.currentTrigger = string.Empty;
  }

  public void SetTrigger(string triggerName, Action callback, bool wait = true)
  {
    if ((UnityEngine.Object) this.m_target == (UnityEngine.Object) null)
      return;
    this.m_target.gameObject.SetActive(true);
    this.CancelCurrentAnimation();
    if (!this.m_target.gameObject.activeInHierarchy)
      return;
    this.m_coroutine = this.m_target.StartCoroutine(this.WaitForAnimation(triggerName, callback, wait));
  }

  private IEnumerator WaitForAnimation(string triggerName, Action callback, bool wait)
  {
    if (this.HasAnimator() && !string.IsNullOrEmpty(triggerName))
    {
      if ((UnityEngine.Object) this.m_animator != (UnityEngine.Object) null)
      {
        this.CheckAnimatorModeAndTimescale(triggerName);
        this.m_animator.SetTrigger(triggerName);
        this.currentTrigger = triggerName;
        float timeout = Time.realtimeSinceStartup + UIAnimatorMonitor.MaxWaitDuration;
        int goalHashID = Animator.StringToHash(triggerName);
        int oldHashId = UIUtility.GetAnimatorNameHash(this.m_animator.GetCurrentAnimatorStateInfo(0));
        int num = oldHashId;
        if (wait)
        {
          for (; num != goalHashID && num == oldHashId && (double) Time.realtimeSinceStartup < (double) timeout; num = (UnityEngine.Object) this.m_animator != (UnityEngine.Object) null ? UIUtility.GetAnimatorNameHash(this.m_animator.GetCurrentAnimatorStateInfo(0)) : 0)
            yield return (object) null;
          if ((double) Time.realtimeSinceStartup < (double) timeout && (UnityEngine.Object) this.m_animator != (UnityEngine.Object) null)
          {
            float length = this.m_animator.GetCurrentAnimatorStateInfo(0).length;
            if (Mathf.Approximately(0.0f, Time.timeScale))
            {
              timeout = Time.realtimeSinceStartup + length;
              while ((double) Time.realtimeSinceStartup < (double) timeout)
                yield return (object) null;
            }
            else
              yield return (object) new WaitForSeconds(length);
          }
        }
      }
      else if ((UnityEngine.Object) this.m_animation != (UnityEngine.Object) null)
      {
        this.m_animation.Play(triggerName);
        if (wait)
        {
          AnimationClip clip = this.m_animation.GetClip(triggerName);
          if ((UnityEngine.Object) clip != (UnityEngine.Object) null)
            yield return (object) new WaitForSeconds(clip.length);
        }
      }
    }
    this.currentTrigger = string.Empty;
    this.m_coroutine = (Coroutine) null;
    if (callback != null)
      callback();
  }

  private bool HasAnimator()
  {
    if ((UnityEngine.Object) this.m_animator == (UnityEngine.Object) null && (UnityEngine.Object) this.m_animation == (UnityEngine.Object) null && !this.m_lookedForAnimator)
    {
      this.m_lookedForAnimator = true;
      if ((UnityEngine.Object) this.m_target != (UnityEngine.Object) null)
      {
        this.m_animator = this.m_target.GetComponent<Animator>();
        if ((UnityEngine.Object) this.m_animator == (UnityEngine.Object) null)
        {
          this.m_animation = this.m_target.GetComponent<Animation>();
          if ((UnityEngine.Object) this.m_animation == (UnityEngine.Object) null)
          {
            this.m_animator = this.m_target.GetComponentInChildren<Animator>();
            if ((UnityEngine.Object) this.m_animator == (UnityEngine.Object) null)
              this.m_animation = this.m_target.GetComponentInChildren<Animation>();
          }
        }
      }
    }
    return (UnityEngine.Object) this.m_animator != (UnityEngine.Object) null || (UnityEngine.Object) this.m_animation != (UnityEngine.Object) null;
  }

  private void CheckAnimatorModeAndTimescale(string triggerName)
  {
    if ((UnityEngine.Object) this.m_animator == (UnityEngine.Object) null || !Mathf.Approximately(0.0f, Time.timeScale) || this.m_animator.updateMode == AnimatorUpdateMode.UnscaledTime)
      return;
    this.m_animator.updateMode = AnimatorUpdateMode.UnscaledTime;
  }

  public void CancelCurrentAnimation()
  {
    if (this.m_coroutine == null || (UnityEngine.Object) this.m_target == (UnityEngine.Object) null)
      return;
    this.currentTrigger = string.Empty;
    this.m_target.StopCoroutine(this.m_coroutine);
    this.m_coroutine = (Coroutine) null;
  }
}
