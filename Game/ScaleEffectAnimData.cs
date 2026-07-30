// Decompiled with JetBrains decompiler
// Type: ScaleEffectAnimData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using System;
using UnityEngine;

#nullable disable
public struct ScaleEffectAnimData : IEffectAnim
{
  public EffectAniCommonData commonAniData;
  public bool ctrlOriginScale;
  public Vector3 originScale;
  public Vector3 targetScale;
  private Sequence seque;
  private bool endRevert;
  private Transform effect;
  private Vector3 startScale;

  public void ResetData(
    Ease easeType,
    float duraTime,
    float delTime,
    bool ctrlOriScale,
    Vector3 oriScale,
    Vector3 tarScale)
  {
    this.commonAniData = new EffectAniCommonData(easeType, duraTime, delTime);
    this.ctrlOriginScale = ctrlOriScale;
    this.originScale = oriScale;
    this.targetScale = tarScale;
    this.seque = (Sequence) null;
    this.endRevert = false;
    this.effect = (Transform) null;
    this.startScale = Vector3.one;
  }

  public int uid { get; set; }

  public void Play(EffectObject obj, bool completeRevert, Action callBack)
  {
    if ((UnityEngine.Object) obj == (UnityEngine.Object) null)
      return;
    Sequence seque1 = this.seque;
    if (seque1 != null)
      TweenExtensions.Kill((Tween) seque1);
    this.seque = (Sequence) null;
    Transform transform = obj.transform;
    this.effect = transform;
    this.endRevert = completeRevert;
    Vector3 curScale = transform.localScale;
    this.startScale = new Vector3(curScale.x * this.originScale.x, curScale.y * this.originScale.y, curScale.z * this.originScale.z);
    bool flag1;
    bool flag2;
    bool flag3;
    if (this.ctrlOriginScale)
    {
      obj.transform.localScale = this.startScale;
      flag1 = (double) Math.Abs(this.originScale.x - this.targetScale.x) > 0.0099999997764825821;
      flag2 = (double) Math.Abs(this.originScale.y - this.targetScale.y) > 0.0099999997764825821;
      flag3 = (double) Math.Abs(this.originScale.z - this.targetScale.z) > 0.0099999997764825821;
    }
    else
    {
      flag1 = (double) Math.Abs(this.targetScale.x - 1f) > 0.0099999997764825821;
      flag2 = (double) Math.Abs(this.targetScale.y - 1f) > 0.0099999997764825821;
      flag3 = (double) Math.Abs(this.targetScale.z - 1f) > 0.0099999997764825821;
    }
    ScaleEffectAnimData tmpThis = this;
    Sequence seque2 = this.seque;
    if ((seque2 != null ? (seque2.active ? 1 : 0) : 0) != 0)
    {
      LogManager.LogError($"nowScale={obj.transform.localScale},obj={obj.name} seque is active ={this.seque.id}");
    }
    else
    {
      Vector3 targetScale1 = this.targetScale;
      EffectAniCommonData commonAniData1 = this.commonAniData;
      this.seque = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
      if (flag1)
        TweenSettingsExtensions.Insert(this.seque, 0.0f, UpdateScale(0));
      if (flag2)
        TweenSettingsExtensions.Insert(this.seque, 0.0f, UpdateScale(1));
      if (flag3)
        TweenSettingsExtensions.Insert(this.seque, 0.0f, UpdateScale(2));
      TweenSettingsExtensions.OnComplete<Sequence>(this.seque, new TweenCallback(Complete));
      TweenExtensions.Restart((Tween) this.seque, false);

      float GetTargetScale(int index)
      {
        float targetScale = 1f;
        switch (index)
        {
          case 0:
            targetScale = targetScale1.x * curScale.x;
            break;
          case 1:
            targetScale = targetScale1.y * curScale.y;
            break;
          case 2:
            targetScale = targetScale1.z * curScale.z;
            break;
        }
        return targetScale;
      }

      Tween UpdateScale(int index)
      {
        if ((UnityEngine.Object) obj == (UnityEngine.Object) null || (UnityEngine.Object) obj.transform == (UnityEngine.Object) null)
          return (Tween) null;
        float getNum = Getter(index);
        return (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(TweenSettingsExtensions.SetDelay<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => getNum), (DOSetter<float>) (x => Setter(index, x)), GetTargetScale(index), commonAniData1.durationTime), commonAniData1.delayTime + 0.01f), commonAniData1.easeType);
      }
    }

    void Complete()
    {
      tmpThis.EndPlay();
      Action action = callBack;
      if (action == null)
        return;
      action();
    }

    float Getter(int index)
    {
      if ((UnityEngine.Object) obj == (UnityEngine.Object) null || (UnityEngine.Object) obj.transform == (UnityEngine.Object) null)
        return 1f;
      switch (index)
      {
        case 0:
          return obj.transform.localScale.x;
        case 1:
          return obj.transform.localScale.y;
        case 2:
          return obj.transform.localScale.z;
        default:
          return 0.0f;
      }
    }

    void Setter(int index, float value)
    {
      if ((UnityEngine.Object) obj == (UnityEngine.Object) null || (UnityEngine.Object) obj.transform == (UnityEngine.Object) null)
        return;
      switch (index)
      {
        case 0:
          obj.transform.localScale = new Vector3(value, obj.transform.localScale.y, obj.transform.localScale.z);
          break;
        case 1:
          obj.transform.localScale = new Vector3(obj.transform.localScale.x, value, obj.transform.localScale.z);
          break;
        case 2:
          obj.transform.localScale = new Vector3(obj.transform.localScale.x, obj.transform.localScale.y, value);
          break;
      }
    }
  }

  private void EndPlay()
  {
    EffectResAnimationManager.EffectAniComplete((IEffectAnim) this);
    if (!this.endRevert || this.ctrlOriginScale)
      return;
    ScaleEffectAnimData tmpThis = this;
    Timing.CallDelayed(0.1f, new Action(Delay));

    void Delay()
    {
      if (!(bool) (UnityEngine.Object) tmpThis.effect)
        return;
      tmpThis.effect.transform.localScale = tmpThis.startScale;
    }
  }

  public void Stop()
  {
    Sequence seque1 = this.seque;
    if ((seque1 != null ? (seque1.active ? 1 : 0) : 0) != 0)
    {
      Sequence seque2 = this.seque;
      if (seque2 != null)
        TweenExtensions.Kill((Tween) seque2, true);
    }
    this.seque = (Sequence) null;
  }
}
