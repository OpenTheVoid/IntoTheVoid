// Decompiled with JetBrains decompiler
// Type: ProjectileNoPhysicsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ProjectileNoPhysicsComponent : 
  EntityComponentBase,
  IEntityMoveProject,
  IComponent,
  IReference
{
  public SharedPVector3 TargetPosition;
  public ProjectileNoPhysicsComponent.MoveBy _MoveBy;
  public SharedPFloat DurationTime;
  public SharedPFloat Speed;
  public SharedPFloat UpAcc;
  public SharedPFloat FallAcc;
  public SharedPFloat MinSpeed;
  public SharedPFloat BendDegree;
  public SharedPBool DynamicChangeDegree;
  public SharedPFloat DynamicBendDegree;
  public SharedPFloat RotateAngleOnForwardAxis;
  public ProjectileNoPhysicsComponent.LookAt BezierLookAt;
  public SharedPBool CheckMaxDistance;
  public SharedPFloat MaxDistance;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.TargetPosition?.SafeSetReferenceID(uid);
    this.DurationTime?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.UpAcc?.SafeSetReferenceID(uid);
    this.FallAcc?.SafeSetReferenceID(uid);
    this.MinSpeed?.SafeSetReferenceID(uid);
    this.BendDegree?.SafeSetReferenceID(uid);
    this.DynamicChangeDegree?.SafeSetReferenceID(uid);
    this.DynamicBendDegree?.SafeSetReferenceID(uid);
    this.RotateAngleOnForwardAxis?.SafeSetReferenceID(uid);
    this.CheckMaxDistance?.SafeSetReferenceID(uid);
    this.MaxDistance?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ProjectileNoPhysicsComponent physicsComponent = ReferencePool.Acquire<ProjectileNoPhysicsComponent>();
    physicsComponent.TargetPosition = this.TargetPosition?.Copy();
    physicsComponent._MoveBy = this._MoveBy;
    physicsComponent.DurationTime = this.DurationTime?.Copy();
    physicsComponent.Speed = this.Speed?.Copy();
    physicsComponent.UpAcc = this.UpAcc?.Copy();
    physicsComponent.FallAcc = this.FallAcc?.Copy();
    physicsComponent.MinSpeed = this.MinSpeed?.Copy();
    physicsComponent.BendDegree = this.BendDegree?.Copy();
    physicsComponent.DynamicChangeDegree = this.DynamicChangeDegree?.Copy();
    physicsComponent.DynamicBendDegree = this.DynamicBendDegree?.Copy();
    physicsComponent.RotateAngleOnForwardAxis = this.RotateAngleOnForwardAxis?.Copy();
    physicsComponent.BezierLookAt = this.BezierLookAt;
    physicsComponent.CheckMaxDistance = this.CheckMaxDistance?.Copy();
    physicsComponent.MaxDistance = this.MaxDistance?.Copy();
    return (IComponent) physicsComponent;
  }

  public override void Clear()
  {
    SharedPVector3 targetPosition = this.TargetPosition;
    if (targetPosition != null)
      ((IReference) targetPosition).Release();
    SharedPFloat durationTime = this.DurationTime;
    if (durationTime != null)
      ((IReference) durationTime).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat upAcc = this.UpAcc;
    if (upAcc != null)
      ((IReference) upAcc).Release();
    SharedPFloat fallAcc = this.FallAcc;
    if (fallAcc != null)
      ((IReference) fallAcc).Release();
    SharedPFloat minSpeed = this.MinSpeed;
    if (minSpeed != null)
      ((IReference) minSpeed).Release();
    SharedPFloat bendDegree = this.BendDegree;
    if (bendDegree != null)
      ((IReference) bendDegree).Release();
    SharedPBool dynamicChangeDegree = this.DynamicChangeDegree;
    if (dynamicChangeDegree != null)
      ((IReference) dynamicChangeDegree).Release();
    SharedPFloat dynamicBendDegree = this.DynamicBendDegree;
    if (dynamicBendDegree != null)
      ((IReference) dynamicBendDegree).Release();
    SharedPFloat angleOnForwardAxis = this.RotateAngleOnForwardAxis;
    if (angleOnForwardAxis != null)
      ((IReference) angleOnForwardAxis).Release();
    SharedPBool checkMaxDistance = this.CheckMaxDistance;
    if (checkMaxDistance != null)
      ((IReference) checkMaxDistance).Release();
    SharedPFloat maxDistance = this.MaxDistance;
    if (maxDistance == null)
      return;
    ((IReference) maxDistance).Release();
  }

  IEntityMoveProject IEntityMoveProject.Copy()
  {
    return (IEntityMoveProject) new ProjectileNoPhysicsComponent()
    {
      TargetPosition = this.TargetPosition?.Copy(),
      _MoveBy = this._MoveBy,
      DurationTime = this.DurationTime?.Copy(),
      Speed = this.Speed?.Copy(),
      UpAcc = this.UpAcc?.Copy(),
      FallAcc = this.FallAcc?.Copy(),
      MinSpeed = this.MinSpeed?.Copy(),
      BendDegree = this.BendDegree?.Copy(),
      DynamicChangeDegree = this.DynamicChangeDegree?.Copy(),
      DynamicBendDegree = this.DynamicBendDegree?.Copy(),
      RotateAngleOnForwardAxis = this.RotateAngleOnForwardAxis?.Copy(),
      BezierLookAt = this.BezierLookAt,
      CheckMaxDistance = this.CheckMaxDistance?.Copy(),
      MaxDistance = this.MaxDistance?.Copy()
    };
  }

  public override bool OnEnter() => true;

  private float CalBendDegree(Vector3 startPos, Vector3 targetPos, float degree)
  {
    SharedPBool dynamicChangeDegree = this.DynamicChangeDegree;
    if ((dynamicChangeDegree != null ? (dynamicChangeDegree.Value ? 1 : 0) : 0) != 0)
    {
      float num1 = (float) (90.0 - (double) Vector3.Angle(targetPos - startPos, Vector3.up) - 45.0);
      double num2 = (double) degree;
      double num3 = (double) num1;
      SharedPFloat dynamicBendDegree = this.DynamicBendDegree;
      double num4 = dynamicBendDegree != null ? (double) dynamicBendDegree.Value : 0.0;
      double num5 = num3 * num4;
      degree = (float) (num2 + num5);
      degree = Mathf.Max(0.0f, degree);
    }
    return degree;
  }

  private Vector3 CalMediumPos(
    Vector3 startPos,
    Vector3 targetPos,
    float bendDegree,
    float rotateAngle)
  {
    Vector3 vector3_1 = targetPos - startPos;
    float magnitude = vector3_1.magnitude;
    Vector3 axis = new Vector3(vector3_1.x, 0.0f, vector3_1.z);
    Vector3 vector3_2 = Quaternion.AngleAxis(rotateAngle, axis) * Vector3.up;
    return (targetPos + startPos) / 2f + magnitude * vector3_2 * bendDegree;
  }

  private float CalDurationSecond(Vector3 startPos, Vector3 targetPos, float bendDegree)
  {
    switch (this._MoveBy)
    {
      case ProjectileNoPhysicsComponent.MoveBy.固定时间:
        return this.DurationTime.Value / 1000f;
      case ProjectileNoPhysicsComponent.MoveBy.指定速度:
        return (targetPos - startPos).magnitude * (float) ((double) bendDegree * 0.5 + 1.0) / this.Speed.Value;
      default:
        return 0.0f;
    }
  }

  public enum LookAt : byte
  {
    朝向运动方向,
    Null,
  }

  public enum MoveBy : byte
  {
    固定时间,
    指定速度,
  }
}
