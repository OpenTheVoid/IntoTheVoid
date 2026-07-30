// Decompiled with JetBrains decompiler
// Type: ParabolaPhysicsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
public class ParabolaPhysicsComponent : EntityComponentBase
{
  public SharedPVector3 TargetPosition;
  public SharedPFloat Angle;
  public SharedPFloat Gravity;
  public ProjectileNoPhysicsComponent.LookAt ParabolaLookAt;
  public SharedPFloat R_Time;
  public SharedPFloat StopVelocity;
  public SharedPVector3 WindDirection;
  public SharedPFloat BaseSpeed;
  public MyLayerMask m_LayerMask;

  public override void EditorInit()
  {
    this.TargetPosition = SharedPVector3.Acquire();
    this.Angle = SharedPFloat.Acquire();
    this.Gravity = SharedPFloat.Acquire();
    this.R_Time = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetPosition?.SafeSetReferenceID(uid);
    this.Angle?.SafeSetReferenceID(uid);
    this.Gravity?.SafeSetReferenceID(uid);
    this.R_Time?.SafeSetReferenceID(uid);
    this.StopVelocity?.SafeSetReferenceID(uid);
    this.WindDirection?.SafeSetReferenceID(uid);
    this.BaseSpeed?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ParabolaPhysicsComponent physicsComponent = ReferencePool.Acquire<ParabolaPhysicsComponent>();
    physicsComponent.TargetPosition = this.TargetPosition?.Copy();
    physicsComponent.Angle = this.Angle?.Copy();
    physicsComponent.Gravity = this.Gravity?.Copy();
    physicsComponent.R_Time = this.R_Time?.Copy();
    physicsComponent.ParabolaLookAt = this.ParabolaLookAt;
    physicsComponent.m_LayerMask = this.m_LayerMask;
    physicsComponent.StopVelocity = this.StopVelocity?.Copy();
    physicsComponent.WindDirection = this.WindDirection?.Copy();
    physicsComponent.BaseSpeed = this.BaseSpeed?.Copy();
    return (IComponent) physicsComponent;
  }

  public virtual IComponent CopySelf(ParabolaPhysicsComponent com)
  {
    com.TargetPosition = this.TargetPosition?.Copy();
    com.Angle = this.Angle?.Copy();
    com.Gravity = this.Gravity?.Copy();
    com.R_Time = this.R_Time?.Copy();
    com.ParabolaLookAt = this.ParabolaLookAt;
    com.StopVelocity = this.StopVelocity?.Copy();
    com.WindDirection = this.WindDirection?.Copy();
    com.BaseSpeed = this.BaseSpeed?.Copy();
    return (IComponent) com;
  }

  public override void Clear()
  {
    SharedPVector3 targetPosition = this.TargetPosition;
    if (targetPosition != null)
      ((IReference) targetPosition).Release();
    SharedPFloat angle = this.Angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPFloat gravity = this.Gravity;
    if (gravity != null)
      ((IReference) gravity).Release();
    SharedPFloat rTime = this.R_Time;
    if (rTime != null)
      ((IReference) rTime).Release();
    SharedPFloat stopVelocity = this.StopVelocity;
    if (stopVelocity != null)
      ((IReference) stopVelocity).Release();
    SharedPVector3 windDirection = this.WindDirection;
    if (windDirection != null)
      ((IReference) windDirection).Release();
    SharedPFloat baseSpeed = this.BaseSpeed;
    if (baseSpeed == null)
      return;
    ((IReference) baseSpeed).Release();
  }

  public bool UseWind(out Vector3 windDir)
  {
    bool flag = false;
    windDir = Vector3.zero;
    if (this.WindDirection != null && this.WindDirection.Value != Vector3.zero)
    {
      flag = true;
      windDir = this.WindDirection.Value;
    }
    return flag;
  }

  public override bool OnEnter()
  {
    base.OnEnter();
    if ((UnityEngine.Object) this.m_EntityObj == (UnityEngine.Object) null || this.TargetPosition == null || this.Angle == null)
      return false;
    float initialAngle = this.AngleInputValidate(this.Angle.GetValue());
    Transform transform1 = this.m_EntityObj.transform;
    Vector3 windDir;
    bool flag = this.UseWind(out windDir);
    ParabolaManager instance = Singleton<ParabolaManager>.GetInstance();
    ParabolaCreateData parabolaCreateData = new ParabolaCreateData();
    parabolaCreateData.uid = this.UID;
    parabolaCreateData.startPosition = transform1.position;
    parabolaCreateData.endPosition = this.TargetPosition.Value;
    parabolaCreateData.initialAngle = initialAngle;
    parabolaCreateData.gravity = this.Gravity.Value;
    parabolaCreateData.speedMulti = 1f;
    parabolaCreateData.BaseSpeedMult = 1f;
    parabolaCreateData.lookAtMoveDir = this.ParabolaLookAt == ProjectileNoPhysicsComponent.LookAt.朝向运动方向 ? (byte) 1 : (byte) 0;
    parabolaCreateData.windDirection = windDir;
    parabolaCreateData.impactLayers = this.m_LayerMask.value;
    parabolaCreateData.applyWind = flag ? (byte) 1 : (byte) 0;
    ref ParabolaCreateData local = ref parabolaCreateData;
    SharedPFloat baseSpeed = this.BaseSpeed;
    double num = baseSpeed != null ? (double) baseSpeed.Value : 0.0;
    local.baseSpeed = (float) num;
    ParabolaCreateData createData = parabolaCreateData;
    Transform transform2 = transform1;
    instance.CreateParabola(createData, transform2);
    this.R_Time?.SetValue((this.TargetPosition.Value.x - this.m_EntityObj.transform.position.x) / (this.BaseSpeed == null ? Parabola.JobSafe_ParabolaVelocityCalc(this.m_EntityObj.transform.position, this.TargetPosition.Value, initialAngle, this.Gravity.Value) : Parabola.JobSafe_ParabolaVelocityCalc(this.m_EntityObj.transform.position, this.TargetPosition.Value, initialAngle, this.Gravity.Value, this.BaseSpeed.Value)).x * 1000f);
    return true;
  }

  public override bool OnExit()
  {
    Singleton<ParabolaManager>.GetInstance().CloseParabola(this.UID);
    return true;
  }

  protected float AngleInputValidate(float angle)
  {
    if ((double) angle == 90.0)
      angle = 89f;
    if ((double) angle == -90.0)
      angle = -89f;
    Vector3 position = this.m_EntityObj.transform.position;
    Vector3 vector3 = this.TargetPosition.GetValue() - position;
    float y = vector3.y;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
    float num2 = Mathf.Tan(angle * ((float) Math.PI / 180f));
    return (double) y - (double) num2 * (double) num1 < 0.0 ? angle : (float) ((double) Mathf.Atan(y / num1) * 57.295780181884766 + 1.0);
  }
}
