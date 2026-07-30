// Decompiled with JetBrains decompiler
// Type: RotateAroundComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RotateAroundComponent : EntityComponentBase
{
  public SharedPBeUnit target;
  public PointConfig pointConfig;
  public SharedPBool UseEntityOffset;
  public SharedPVector3 centerOffset;
  public SharedPVector3 RangeOffset;
  public SharedPBool FollowRotation;
  public AnimationCurve mControlCurve;
  [Tooltip("旋转轴")]
  public SharedPVector3 axis;
  [Tooltip("旋转角度")]
  public SharedPFloat angle;
  public SharedPInt timeR;
  private CoroutineHandle _timerHandle;
  private Vector3 _originOffset;
  private Vector3 _currentOffset;
  private Quaternion _initialTargetRotation;
  private Transform _sourceTrans;
  private bool _followRotation = true;
  private Vector3 _startOffset;
  private Vector3 _rangeOffset;
  private Vector3 _initialRelativeAxis;

  public override void EditorInit()
  {
    base.EditorInit();
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  }

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.centerOffset?.SafeSetReferenceID(uid);
    this.RangeOffset?.SafeSetReferenceID(uid);
    this.axis?.SafeSetReferenceID(uid);
    this.angle?.SafeSetReferenceID(uid);
    this.timeR?.SafeSetReferenceID(uid);
    this.UseEntityOffset?.SafeSetReferenceID(uid);
    this.FollowRotation?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RotateAroundComponent rotateAroundComponent = ReferencePool.Acquire<RotateAroundComponent>();
    rotateAroundComponent.target = this.target?.Copy();
    rotateAroundComponent.pointConfig = this.pointConfig;
    rotateAroundComponent.centerOffset = this.centerOffset?.Copy();
    rotateAroundComponent.RangeOffset = this.RangeOffset?.Copy();
    rotateAroundComponent.mControlCurve = this.mControlCurve;
    rotateAroundComponent.axis = this.axis?.Copy();
    rotateAroundComponent.angle = this.angle?.Copy();
    rotateAroundComponent.timeR = this.timeR?.Copy();
    rotateAroundComponent.UseEntityOffset = this.UseEntityOffset?.Copy();
    rotateAroundComponent.FollowRotation = this.FollowRotation?.Copy();
    return (IComponent) rotateAroundComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPVector3 centerOffset = this.centerOffset;
    if (centerOffset != null)
      ((IReference) centerOffset).Release();
    SharedPVector3 rangeOffset = this.RangeOffset;
    if (rangeOffset != null)
      ((IReference) rangeOffset).Release();
    SharedPVector3 axis = this.axis;
    if (axis != null)
      ((IReference) axis).Release();
    SharedPFloat angle = this.angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPInt timeR = this.timeR;
    if (timeR != null)
      ((IReference) timeR).Release();
    SharedPBool useEntityOffset = this.UseEntityOffset;
    if (useEntityOffset != null)
      ((IReference) useEntityOffset).Release();
    SharedPBool followRotation = this.FollowRotation;
    if (followRotation == null)
      return;
    ((IReference) followRotation).Release();
  }

  public override bool OnEnter()
  {
    if (this.target.Value == null)
      return false;
    this._sourceTrans = this.pointConfig.GetPointObject(this.target.Value.beObject)?.transform ?? this.target.Value.beObject.transform;
    this._initialRelativeAxis = this.axis.Value.normalized;
    this._initialTargetRotation = this._sourceTrans.rotation;
    SharedPVector3 centerOffset = this.centerOffset;
    this._startOffset = centerOffset != null ? centerOffset.Value : Vector3.zero;
    SharedPVector3 rangeOffset = this.RangeOffset;
    this._rangeOffset = rangeOffset != null ? rangeOffset.Value : Vector3.zero;
    SharedPBool followRotation = this.FollowRotation;
    this._followRotation = followRotation != null && followRotation.Value;
    SharedPInt timeR = this.timeR;
    int num = timeR != null ? timeR.Value : 0;
    float duration = num > 0 ? (float) num / 1000f : 0.0f;
    SharedPBool useEntityOffset = this.UseEntityOffset;
    if ((useEntityOffset != null ? (useEntityOffset.Value ? 1 : 0) : 0) != 0)
      this._startOffset = this.m_EntityObj.transform.position - this._sourceTrans.position;
    this._currentOffset = this._startOffset;
    this._originOffset = this._currentOffset;
    if ((double) duration <= 0.0)
      duration = float.MaxValue;
    this._timerHandle = Timing.RunCoroutine(this.RotateAroundCoroutine(duration), MEC.Segment.LateUpdate);
    return base.OnEnter();
  }

  private IEnumerator<float> RotateAroundCoroutine(float duration)
  {
    RotateAroundComponent rotateAroundComponent = this;
    float timer = 0.0f;
    float totalAngle = 0.0f;
    while ((double) timer < (double) duration && rotateAroundComponent.m_Entity != null && rotateAroundComponent.target.Value != null && !((Object) rotateAroundComponent.target.Value.beObject == (Object) null))
    {
      GameObject pointObject = rotateAroundComponent.pointConfig.GetPointObject(rotateAroundComponent.target.Value.beObject);
      rotateAroundComponent._sourceTrans = pointObject?.transform ?? rotateAroundComponent.target.Value.beObject.transform;
      timer += Time.deltaTime;
      float num = (double) duration > 0.0 ? rotateAroundComponent.mControlCurve.Evaluate(timer / duration) : 1f;
      rotateAroundComponent._currentOffset = rotateAroundComponent._startOffset + num * rotateAroundComponent._rangeOffset;
      totalAngle += rotateAroundComponent.angle.Value;
      Vector3 currAxis = rotateAroundComponent._sourceTrans.TransformDirection(rotateAroundComponent._initialRelativeAxis);
      rotateAroundComponent.HandlePositionFollow(totalAngle, currAxis);
      if (rotateAroundComponent._followRotation)
        rotateAroundComponent.HandleRotationFollow(totalAngle, currAxis);
      yield return float.NegativeInfinity;
    }
  }

  private void HandlePositionFollow(float currentAngle, Vector3 currAxis)
  {
    if ((Object) this._sourceTrans == (Object) null)
      return;
    Quaternion quaternion1 = Quaternion.identity;
    if (this._followRotation)
      quaternion1 = this._sourceTrans.rotation * Quaternion.Inverse(this._initialTargetRotation);
    Vector3 lhs = this._followRotation ? quaternion1 * this._currentOffset : this._currentOffset;
    Quaternion quaternion2 = Quaternion.AngleAxis(currentAngle, currAxis);
    Vector3 normalized = currAxis.normalized;
    float num = Vector3.Dot(lhs, normalized);
    Vector3 vector3 = lhs - num * normalized;
    this.m_EntityObj.transform.position = this._sourceTrans.position + (quaternion2 * vector3 + num * normalized);
  }

  private void HandleRotationFollow(float currentAngle, Vector3 currAxis)
  {
    if ((Object) this._sourceTrans == (Object) null)
      return;
    this.m_EntityObj.transform.rotation = this._sourceTrans.rotation * Quaternion.AngleAxis(currentAngle, currAxis);
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timerHandle);
    return base.OnExit();
  }
}
