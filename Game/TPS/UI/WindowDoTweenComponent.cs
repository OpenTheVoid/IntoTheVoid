// Decompiled with JetBrains decompiler
// Type: TPS.UI.WindowDoTweenComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace TPS.UI;

[RequireComponent(typeof (DOTweenAnimation))]
public class WindowDoTweenComponent : MonoBehaviour, IWindowAni
{
  [SerializeField]
  private DOTweenAnimation[] openTweens;
  [SerializeField]
  private DOTweenAnimation[] closeTweens;
  [SerializeField]
  private bool addEndEventByConfig;
  private Action onCompleteFun;

  private void Awake()
  {
    if (!LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) this.openTweens))
    {
      foreach (DOTweenAnimation openTween in this.openTweens)
      {
        if ((bool) (UnityEngine.Object) openTween)
        {
          openTween.autoPlay = false;
          openTween.autoKill = false;
        }
      }
    }
    if (!LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) this.closeTweens))
    {
      foreach (DOTweenAnimation closeTween in this.closeTweens)
      {
        if ((bool) (UnityEngine.Object) closeTween)
        {
          closeTween.autoPlay = false;
          closeTween.autoKill = false;
        }
      }
    }
    if (this.addEndEventByConfig)
      return;
    if (!LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) this.openTweens))
      this.openTweens[0].onComplete.AddListener(new UnityAction(this.AnimPlayEnd));
    if (LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) this.closeTweens))
      return;
    this.closeTweens[0].onComplete.AddListener(new UnityAction(this.AnimPlayEnd));
  }

  private void AnimPlayEnd()
  {
    Action onCompleteFun = this.onCompleteFun;
    if (onCompleteFun == null)
      return;
    onCompleteFun();
  }

  public void PlayOpenAnim(Action cbFun, Action openLogicEndFun = null)
  {
    this.PlayTweenArray(this.openTweens, cbFun);
  }

  public void PlayCloseAnim(Action endFun, Action closeLogicEndFun = null)
  {
    this.PlayTweenArray(this.closeTweens, endFun);
  }

  public void StopAnim()
  {
    if (!LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) this.openTweens))
    {
      foreach (DOTweenAnimation openTween in this.openTweens)
      {
        if ((bool) (UnityEngine.Object) openTween)
          ((ABSAnimationComponent) openTween).DOPause();
      }
    }
    if (LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) this.closeTweens))
      return;
    foreach (DOTweenAnimation closeTween in this.closeTweens)
    {
      if ((bool) (UnityEngine.Object) closeTween)
        ((ABSAnimationComponent) closeTween).DOPause();
    }
  }

  private void PlayTweenArray(DOTweenAnimation[] array, Action cbFun)
  {
    if (LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) array))
    {
      if (cbFun == null)
        return;
      cbFun();
    }
    else
    {
      this.onCompleteFun = cbFun;
      foreach (ABSAnimationComponent animationComponent in array)
        animationComponent.DORestart();
    }
  }

  private void RmvTweenListeners(DOTweenAnimation[] array)
  {
    if (LinqExtensions.IsNullOrEmpty<DOTweenAnimation>((IList<DOTweenAnimation>) array))
      return;
    foreach (DOTweenAnimation doTweenAnimation in array)
    {
      if ((bool) (UnityEngine.Object) doTweenAnimation)
        doTweenAnimation.onComplete.RemoveAllListeners();
    }
  }

  private void OnDestroy()
  {
    this.RmvTweenListeners(this.closeTweens);
    this.RmvTweenListeners(this.openTweens);
    this.onCompleteFun = (Action) null;
  }
}
