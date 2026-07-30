// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CameraZoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameFramework;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class CameraZoom : FloatLerpEffectComponent
{
  [SerializeField]
  private float maxValue;
  [SerializeField]
  private float minValue;
  public int Priority;
  private PriorityFloat data;
  private static ThirdPerson thirdPerson;

  private static ThirdPerson ThirdPerson
  {
    get
    {
      if (Singleton<CameraManager>.instance?.CameraController?.ActiveViewType is ThirdPerson activeViewType)
        CameraZoom.thirdPerson = activeViewType;
      return CameraZoom.thirdPerson;
    }
  }

  public override void Enter(GameObject ownerObj)
  {
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
  }

  public override void OnComplete(GameObject effectOwner) => this.UnInitData();

  public override void OnKill(GameObject effectOwner) => this.UnInitData();

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (CameraZoom.ThirdPerson == null || !this.CanStart(ownerObj))
      return;
    this.InitData();
    float endValue1 = this.IsAdditive ? this.Getter() + this.TargetValue : this.TargetValue;
    float endValue2 = this.EndValue;
    float atPosition = Mathf.Max(this.BlendIn + this.BlendOut, this.Duration) - this.BlendOut;
    this.SafeKillSequence();
    this.mSequence = TweenSettingsExtensions.SetAutoKill<Sequence>(DOTween.Sequence(), false);
    this.mSequenceId = this.mSequence.GetHashCode();
    TweenSettingsExtensions.Append(this.mSequence, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTween.To(new DOGetter<float>(((LerpEffectComponent<float>) this).Getter), new DOSetter<float>(((LerpEffectComponent<float>) this).Setter), endValue1, this.BlendIn), this.BlendInEase));
    TweenSettingsExtensions.Insert(this.mSequence, atPosition, (Tween) TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(DOTween.To(new DOGetter<float>(((LerpEffectComponent<float>) this).Getter), new DOSetter<float>(((LerpEffectComponent<float>) this).Setter), endValue2, this.BlendOut), this.BlendOutEase));
    int currentSequenceId = this.mSequenceId;
    TweenSettingsExtensions.OnComplete<Sequence>(this.mSequence, (TweenCallback) (() =>
    {
      if (this.mSequence != null && this.mSequenceId == currentSequenceId && TweenExtensions.IsActive((Tween) this.mSequence))
      {
        TweenExtensions.Kill((Tween) this.mSequence);
        this.mSequence = (Sequence) null;
        this.mSequenceId = -1;
      }
      this.OnComplete(ownerObj);
    }));
    TweenSettingsExtensions.OnKill<Sequence>(this.mSequence, (TweenCallback) (() =>
    {
      if (this.mSequenceId == currentSequenceId)
      {
        this.mSequence = (Sequence) null;
        this.mSequenceId = -1;
      }
      this.OnKill(ownerObj);
    }));
    TweenExtensions.Play<Sequence>(this.mSequence);
  }

  public override float Getter() => this.data == null ? 0.0f : this.data.value;

  public override void Setter(float val)
  {
    if (this.data == null)
      return;
    this.data.value = Mathf.Clamp(val, this.minValue, this.maxValue);
  }

  private void InitData()
  {
    if (CameraZoom.ThirdPerson == null)
      return;
    if (this.data != null)
    {
      this.data.value = CameraZoom.ThirdPerson.StepZoom;
    }
    else
    {
      this.data = ReferencePool.Acquire<PriorityFloat>();
      this.data.value = CameraZoom.ThirdPerson.StepZoom;
      this.data.priority = this.Priority;
      CameraZoom.ThirdPerson.AddStepZoom(this.data);
    }
  }

  private void UnInitData()
  {
    if (this.data == null)
      return;
    CameraZoom.ThirdPerson?.RemoveStepZoom(this.data);
    PriorityFloat data = this.data;
    if (data != null)
      ((IReference) data).Release();
    this.data = (PriorityFloat) null;
  }
}
