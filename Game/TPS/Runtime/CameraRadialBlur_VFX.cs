// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraRadialBlur_VFX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using MEC;
using System;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraRadialBlur_VFX : EffectComponent
{
  public int Priority;
  private PriorityVector4Int data;
  public Vector4 TargetValue;
  public int TargetValue2;
  public Vector4 EndValue;
  public int EndValue2;
  public bool IsAdditive;
  public float Delay;
  public float Duration;
  public float BlendIn;
  public float BlendOut;
  public Ease BlendInEase = Ease.Linear;
  public Ease BlendOutEase = Ease.Linear;
  private Sequence mSequence;

  protected new virtual bool CanStart(GameObject effectOwner) => true;

  private void OnComplete(GameObject effectOwner) => this.UnInit();

  private void OnKill(GameObject effectOwner) => this.UnInit();

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    this.UnInit();
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (QualityManager.EffectLevel <= EffectLevel.Middle)
      return;
    if ((double) this.Delay == 0.0)
    {
      this.TakeEffectDel(ownerObj);
      this.InitRadialBlur();
    }
    else
      Timing.CallDelayed(this.Delay, (Action) (() =>
      {
        this.TakeEffectDel(ownerObj);
        this.InitRadialBlur();
      }));
  }

  private void TakeEffectDel(GameObject ownerObj)
  {
    if (this.mSequence != null && TweenExtensions.IsActive((Tween) this.mSequence))
      TweenExtensions.Kill((Tween) this.mSequence);
    Vector4 endValue1 = this.IsAdditive ? this.Getter() + this.TargetValue : this.TargetValue;
    Vector4 endValue2 = this.IsAdditive ? this.Getter() + this.EndValue : this.EndValue;
    int endValue3 = this.IsAdditive ? this.Getter2() + this.TargetValue2 : this.TargetValue2;
    int endValue4 = this.IsAdditive ? this.Getter2() + this.EndValue2 : this.EndValue2;
    float atPosition = Mathf.Max(this.BlendIn + this.BlendOut, this.Duration) - this.BlendOut;
    this.mSequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    TweenSettingsExtensions.Append(this.mSequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Vector4, Vector4, VectorOptions>>(DOTween.To(new DOGetter<Vector4>(this.Getter), new DOSetter<Vector4>(this.Setter), endValue1, this.BlendIn), this.BlendInEase));
    TweenSettingsExtensions.Append(this.mSequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<int, int, NoOptions>>(DOTween.To(new DOGetter<int>(this.Getter2), new DOSetter<int>(this.Setter2), endValue3, this.BlendIn), this.BlendInEase));
    TweenSettingsExtensions.Insert(this.mSequence, atPosition, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<Vector4, Vector4, VectorOptions>>(DOTween.To(new DOGetter<Vector4>(this.Getter), new DOSetter<Vector4>(this.Setter), endValue2, this.BlendOut), this.BlendOutEase));
    TweenSettingsExtensions.Insert(this.mSequence, atPosition, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<int, int, NoOptions>>(DOTween.To(new DOGetter<int>(this.Getter2), new DOSetter<int>(this.Setter2), endValue4, this.BlendOut), this.BlendOutEase));
    TweenSettingsExtensions.OnComplete<Sequence>(this.mSequence, (TweenCallback) (() =>
    {
      if (this.mSequence != null && TweenExtensions.IsActive((Tween) this.mSequence))
        TweenExtensions.Kill((Tween) this.mSequence);
      this.mSequence = (Sequence) null;
      this.OnComplete(ownerObj);
    }));
    TweenSettingsExtensions.OnKill<Sequence>(this.mSequence, (TweenCallback) (() => this.OnKill(ownerObj)));
    TweenExtensions.Play<Sequence>(this.mSequence);
  }

  public Vector4 Getter() => this.data == null ? Vector4.zero : this.data.value1;

  public void Setter(Vector4 val)
  {
    if (this.data == null)
      return;
    this.data.value1 = val;
  }

  public int Getter2() => this.data == null ? 0 : this.data.value2;

  public void Setter2(int val)
  {
    if (this.data == null)
      return;
    this.data.value2 = val;
  }

  private void InitRadialBlur()
  {
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (instance == null)
      return;
    if (!instance.HasEffectComponent<RadialBlur>())
    {
      Debug.LogWarning((object) "RadialBlur component not found in current volume");
    }
    else
    {
      RadialBlur effectComponent = instance.GetEffectComponent<RadialBlur>();
      if ((UnityEngine.Object) effectComponent == (UnityEngine.Object) null)
        return;
      if (this.data != null)
      {
        this.data.value1 = new Vector4(effectComponent.radialCenterX.value, effectComponent.radialCenterY.value, effectComponent.blurRadius.value, effectComponent.blurRange.value);
        this.data.value2 = effectComponent.loopStep.value;
      }
      else
      {
        PriorityVector4Int priorityVector4Int = new PriorityVector4Int();
        priorityVector4Int.priority = this.Priority;
        priorityVector4Int.value1 = new Vector4(effectComponent.radialCenterX.value, effectComponent.radialCenterY.value, effectComponent.blurRadius.value, effectComponent.blurRange.value);
        priorityVector4Int.value2 = effectComponent.loopStep.value;
        this.data = priorityVector4Int;
        instance.AddRadialBlur(this.data);
      }
    }
  }

  private void UnInit()
  {
    if (this.data == null)
      return;
    Singleton<VolumeManager>.GetInstance()?.RemoveRadialBlur(this.data);
    this.data = (PriorityVector4Int) null;
  }
}
