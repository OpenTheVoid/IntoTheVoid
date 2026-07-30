// Decompiled with JetBrains decompiler
// Type: RotationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RotationComponent : EntityComponentBase
{
  public SharedPVector3 rotationR;
  public SharedPFloat speedR;
  public SharedPInt timeR;
  public SharedPFloat rotationDamping;
  public SharedPFloat accelerationTime;
  public SharedPFloat decelerationTime;
  public UnityEngine.Space rotationSpace;
  private Tween _tween;

  public override void OnAwake(int uid)
  {
    this.rotationR?.SafeSetReferenceID(uid);
    this.speedR?.SafeSetReferenceID(uid);
    this.timeR?.SafeSetReferenceID(uid);
    this.rotationDamping?.SafeSetReferenceID(uid);
    this.accelerationTime?.SafeSetReferenceID(uid);
    this.decelerationTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RotationComponent rotationComponent = ReferencePool.Acquire<RotationComponent>();
    rotationComponent.rotationR = this.rotationR?.Copy();
    rotationComponent.speedR = this.speedR?.Copy();
    rotationComponent.timeR = this.timeR?.Copy();
    rotationComponent.rotationDamping = this.rotationDamping?.Copy();
    rotationComponent.accelerationTime = this.accelerationTime?.Copy();
    rotationComponent.decelerationTime = this.decelerationTime?.Copy();
    rotationComponent.rotationSpace = this.rotationSpace;
    return (IComponent) rotationComponent;
  }

  public override void Clear()
  {
    SharedPVector3 rotationR = this.rotationR;
    if (rotationR != null)
      ((IReference) rotationR).Release();
    SharedPFloat speedR = this.speedR;
    if (speedR != null)
      ((IReference) speedR).Release();
    SharedPInt timeR = this.timeR;
    if (timeR != null)
      ((IReference) timeR).Release();
    SharedPFloat rotationDamping = this.rotationDamping;
    if (rotationDamping != null)
      ((IReference) rotationDamping).Release();
    SharedPFloat accelerationTime = this.accelerationTime;
    if (accelerationTime != null)
      ((IReference) accelerationTime).Release();
    SharedPFloat decelerationTime = this.decelerationTime;
    if (decelerationTime == null)
      return;
    ((IReference) decelerationTime).Release();
  }

  public override bool OnEnter()
  {
    GameObject entity = this.m_EntityGO;
    float num = this.speedR.Value;
    Vector3 axis = this.rotationR.Value;
    int allTimer = this.timeR.Value;
    if (allTimer == -1)
      allTimer = int.MaxValue;
    float duration = 0.0f;
    if (this.accelerationTime != null)
      duration = this.accelerationTime.Value;
    float decTimer = 0.0f;
    if (this.decelerationTime != null)
      decTimer = this.decelerationTime.Value;
    float maxAngle = (float) (360.0 / ((double) num / 1000.0));
    this._tween = (Tween) TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => 0.0f), new DOSetter<float>(firstStage), maxAngle, duration), new TweenCallback(secondStage));
    return base.OnEnter();

    void firstStage(float accAngle) => UpdateRotate(accAngle);

    void secondStage()
    {
      this._tween = (Tween) TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => maxAngle), new DOSetter<float>(UpdateRotate), maxAngle, (float) (((double) allTimer - (double) decTimer) / 1000.0)), new TweenCallback(thirdStage));
    }

    void thirdStage()
    {
      if ((double) decTimer <= 0.0)
        return;
      this._tween = (Tween) DOTween.To((DOGetter<float>) (() => maxAngle), new DOSetter<float>(UpdateRotate), 0.0f, decTimer / 1000f);
    }

    void UpdateRotate(float accAngle)
    {
      if ((Object) entity == (Object) null || (Object) entity.gameObject == (Object) null)
        return;
      entity.transform.Rotate(axis, accAngle * this.DeltaTime, this.rotationSpace);
    }
  }

  public override bool OnExit()
  {
    Tween tween = this._tween;
    if (tween != null)
      TweenExtensions.Kill(tween);
    this._tween = (Tween) null;
    return base.OnExit();
  }
}
