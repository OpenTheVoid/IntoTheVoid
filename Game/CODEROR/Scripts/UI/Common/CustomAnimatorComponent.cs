// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.UI.Common.CustomAnimatorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.UI.Common;

public class CustomAnimatorComponent : MonoBehaviour
{
  private Animator _animator;
  private Action _eventCallBack;
  private AnimationClip _defaultClip;
  public string eventName = "OnAnimationEvent";
  private List<AnimationEvent> _newEventsList;

  private void Awake() => this._animator = this.transform.GetComponent<Animator>();

  public void BindEvent(Action callBack)
  {
    this._eventCallBack = callBack;
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
    {
      LogManager.LogError($"[CustomAnimatorComponent]节点{this.transform.name}没有找到Animator组件");
    }
    else
    {
      this._defaultClip = this.GetDefaultLayerClip();
      if ((UnityEngine.Object) this._defaultClip != (UnityEngine.Object) null)
        this.AddAnimationEvent(this.eventName);
      else
        LogManager.LogError("[CustomAnimatorComponent]Animator未找到默认Clip");
    }
  }

  private AnimationClip GetDefaultLayerClip()
  {
    AnimatorClipInfo[] animatorClipInfo = this._animator.GetCurrentAnimatorClipInfo(0);
    return animatorClipInfo.Length != 0 ? animatorClipInfo[0].clip : (AnimationClip) null;
  }

  private void AddAnimationEvent(string methodName)
  {
    if (!this.CheckEvent())
      return;
    this._defaultClip.AddEvent(new AnimationEvent()
    {
      time = 0.0f,
      functionName = methodName
    });
  }

  private bool CheckEvent()
  {
    foreach (AnimationEvent animationEvent in this._defaultClip.events)
    {
      if (animationEvent.functionName == this.eventName)
        return false;
    }
    return true;
  }

  private void OnAnimationEvent()
  {
    Action eventCallBack = this._eventCallBack;
    if (eventCallBack == null)
      return;
    eventCallBack();
  }

  public void RemoveEvent()
  {
    if (this._newEventsList == null)
      this._newEventsList = new List<AnimationEvent>();
    this._newEventsList.Clear();
    foreach (AnimationEvent animationEvent in this._defaultClip.events)
    {
      if (animationEvent.functionName != this.eventName)
        this._newEventsList.Add(animationEvent);
    }
    this._defaultClip.events = this._newEventsList.ToArray();
  }
}
