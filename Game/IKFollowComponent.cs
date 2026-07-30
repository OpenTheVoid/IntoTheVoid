// Decompiled with JetBrains decompiler
// Type: IKFollowComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class IKFollowComponent : EntityComponentBase
{
  public SharedPGameObject m_FollowObject;
  public SharedPBeUnit m_FollowTarget;
  public PointConfig pointConfig;
  public SharedPVector3 pointPositionOffset;
  public SharedPVector3 pointRotationOffset;
  public UnityEngine.Animations.Axis rotateAxis;
  public SharedPInt Duration;
  public SharedPFloat positionSmoothing;
  public SharedPFloat rotationSmoothing;
  private CoroutineHandle timerHandle;
  private Follower followerComp;

  public override void OnAwake(int uid)
  {
    this.m_FollowTarget?.SafeSetReferenceID(uid);
    this.pointPositionOffset?.SafeSetReferenceID(uid);
    this.pointRotationOffset?.SafeSetReferenceID(uid);
    this.positionSmoothing?.SafeSetReferenceID(uid);
    this.rotationSmoothing?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.m_FollowObject?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    IKFollowComponent ikFollowComponent = ReferencePool.Acquire<IKFollowComponent>();
    ikFollowComponent.m_FollowTarget = this.m_FollowTarget?.Copy();
    ikFollowComponent.pointConfig = this.pointConfig;
    ikFollowComponent.pointPositionOffset = this.pointPositionOffset?.Copy();
    ikFollowComponent.pointRotationOffset = this.pointRotationOffset?.Copy();
    ikFollowComponent.rotateAxis = this.rotateAxis;
    ikFollowComponent.Duration = this.Duration?.Copy();
    ikFollowComponent.positionSmoothing = this.positionSmoothing?.Copy();
    ikFollowComponent.rotationSmoothing = this.rotationSmoothing?.Copy();
    ikFollowComponent.m_FollowObject = this.m_FollowObject?.Copy();
    return (IComponent) ikFollowComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit followTarget = this.m_FollowTarget;
    if (followTarget != null)
      ((IReference) followTarget).Release();
    SharedPVector3 pointPositionOffset = this.pointPositionOffset;
    if (pointPositionOffset != null)
      ((IReference) pointPositionOffset).Release();
    SharedPVector3 pointRotationOffset = this.pointRotationOffset;
    if (pointRotationOffset != null)
      ((IReference) pointRotationOffset).Release();
    SharedPFloat positionSmoothing = this.positionSmoothing;
    if (positionSmoothing != null)
      ((IReference) positionSmoothing).Release();
    SharedPFloat rotationSmoothing = this.rotationSmoothing;
    if (rotationSmoothing != null)
      ((IReference) rotationSmoothing).Release();
    SharedPInt duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPGameObject followObject = this.m_FollowObject;
    if (followObject == null)
      return;
    ((IReference) followObject).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.m_FollowTarget?.Value ?? this.m_Entity.OriginalCreator;
    BeObject beObject = beUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return false;
    Transform follow = (this.m_FollowObject?.Value ?? this.pointConfig.GetPointObject(beObject))?.transform ?? beUnit.beObject.transform;
    this.followerComp = this.m_EntityGO.SafeAddComponent<Follower>();
    this.followerComp.SetFollow(follow);
    SharedPVector3 pointRotationOffset = this.pointRotationOffset;
    Vector3 forward = pointRotationOffset != null ? pointRotationOffset.Value : Vector3.zero;
    if ((double) forward.sqrMagnitude > (double) Mathf.Epsilon)
      this.followerComp.SetRotationOffset(Quaternion.LookRotation(forward));
    else
      this.followerComp.SetRotationOffset(Quaternion.identity);
    Follower followerComp1 = this.followerComp;
    SharedPVector3 pointPositionOffset = this.pointPositionOffset;
    Vector3 offset = pointPositionOffset != null ? pointPositionOffset.Value : Vector3.zero;
    followerComp1.SetTranslationOffset(offset);
    (bool, bool, bool) tuple = this.Axis2RotLock(this.rotateAxis);
    this.followerComp.SetRotLock(tuple.Item1, tuple.Item2, tuple.Item3);
    this.followerComp.SetPosLock(false, false, false);
    Follower followerComp2 = this.followerComp;
    SharedPFloat positionSmoothing1 = this.positionSmoothing;
    double positionSmoothing2 = positionSmoothing1 != null ? (double) positionSmoothing1.Value : -1.0;
    followerComp2.SetPositionSmoothing((float) positionSmoothing2);
    Follower followerComp3 = this.followerComp;
    SharedPFloat rotationSmoothing1 = this.rotationSmoothing;
    double rotationSmoothing2 = rotationSmoothing1 != null ? (double) rotationSmoothing1.Value : -1.0;
    followerComp3.SetRotationSmoothing((float) rotationSmoothing2);
    this.followerComp.constraintActive = true;
    this.followerComp.enabled = true;
    SharedPInt duration = this.Duration;
    int num = duration != null ? duration.Value : -1;
    if (num != -1)
      this.timerHandle = Timing.CallDelayed((float) num / 1000f, (Action) (() => this.followerComp.enabled = false));
    return base.OnEnter();
  }

  private (bool, bool, bool) Axis2RotLock(UnityEngine.Animations.Axis axis)
  {
    int num1 = (axis & UnityEngine.Animations.Axis.X) == UnityEngine.Animations.Axis.None ? 1 : 0;
    bool flag1 = (axis & UnityEngine.Animations.Axis.Y) == UnityEngine.Animations.Axis.None;
    bool flag2 = (axis & UnityEngine.Animations.Axis.Z) == UnityEngine.Animations.Axis.None;
    int num2 = flag1 ? 1 : 0;
    int num3 = flag2 ? 1 : 0;
    return (num1 != 0, num2 != 0, num3 != 0);
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this.timerHandle);
    if ((UnityEngine.Object) this.followerComp != (UnityEngine.Object) null)
      this.followerComp.enabled = false;
    return base.OnExit();
  }
}
