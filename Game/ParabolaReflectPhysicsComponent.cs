// Decompiled with JetBrains decompiler
// Type: ParabolaReflectPhysicsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
public class ParabolaReflectPhysicsComponent : ParabolaPhysicsComponent
{
  public SharedPBool IsReflect;
  public SharedPFloat BaseSpeedMult;
  public SharedPFloat ReflectDamp;
  public MyLayerMask ReflectLayer;
  public SharedPFloat Speed;
  public SharedPBool FixedSpeed;
  public SharedPBool FireIgnoreGravity;

  public override void EditorInit()
  {
    this.TargetPosition = SharedPVector3.Acquire();
    this.Angle = SharedPFloat.Acquire();
    this.Gravity = SharedPFloat.Acquire();
    this.R_Time = SharedPFloat.Acquire();
    this.IsReflect = SharedPBool.Acquire();
    this.BaseSpeedMult = SharedPFloat.Acquire();
    this.ReflectDamp = SharedPFloat.Acquire();
    this.IsReflect = SharedPBool.Acquire();
    this.Speed = SharedPFloat.Acquire();
    this.FireIgnoreGravity = SharedPBool.Acquire();
    this.FixedSpeed = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.IsReflect?.SafeSetReferenceID(uid);
    this.BaseSpeedMult?.SafeSetReferenceID(uid);
    this.ReflectDamp?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.FixedSpeed?.SafeSetReferenceID(uid);
    this.FireIgnoreGravity?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ParabolaReflectPhysicsComponent com = ReferencePool.Acquire<ParabolaReflectPhysicsComponent>();
    this.CopySelf((ParabolaPhysicsComponent) com);
    com.IsReflect = this.IsReflect?.Copy();
    com.BaseSpeedMult = this.BaseSpeedMult?.Copy();
    com.ReflectDamp = this.ReflectDamp?.Copy();
    com.ReflectLayer = this.ReflectLayer;
    com.Speed = this.Speed?.Copy();
    com.FixedSpeed = this.FixedSpeed?.Copy();
    com.FireIgnoreGravity = this.FireIgnoreGravity?.Copy();
    return (IComponent) com;
  }

  public override void Clear()
  {
    SharedPBool isReflect = this.IsReflect;
    if (isReflect != null)
      ((IReference) isReflect).Release();
    SharedPFloat baseSpeedMult = this.BaseSpeedMult;
    if (baseSpeedMult != null)
      ((IReference) baseSpeedMult).Release();
    SharedPFloat reflectDamp = this.ReflectDamp;
    if (reflectDamp != null)
      ((IReference) reflectDamp).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPBool fixedSpeed = this.FixedSpeed;
    if (fixedSpeed != null)
      ((IReference) fixedSpeed).Release();
    SharedPBool fireIgnoreGravity = this.FireIgnoreGravity;
    if (fireIgnoreGravity != null)
      ((IReference) fireIgnoreGravity).Release();
    base.Clear();
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_EntityObj == (Object) null || this.TargetPosition == null || this.Angle == null)
      return false;
    float initialAngle = this.AngleInputValidate(this.Angle.GetValue());
    Transform transform1 = this.m_EntityObj.transform;
    SharedPBool isReflect = this.IsReflect;
    bool flag1 = isReflect != null && isReflect.Value;
    SharedPFloat baseSpeedMult = this.BaseSpeedMult;
    float num1 = baseSpeedMult != null ? baseSpeedMult.Value : 1f;
    SharedPFloat reflectDamp = this.ReflectDamp;
    float num2 = reflectDamp != null ? reflectDamp.Value : 0.6f;
    bool flag2 = false;
    SharedPBool fireIgnoreGravity = this.FireIgnoreGravity;
    bool flag3 = fireIgnoreGravity != null && fireIgnoreGravity.Value;
    SharedPBool fixedSpeed = this.FixedSpeed;
    bool flag4 = fixedSpeed != null && fixedSpeed.Value;
    float num3 = 0.0f;
    if (this.Speed != null)
    {
      flag2 = true;
      num3 = this.Speed.Value;
    }
    float num4 = 0.0f;
    if (this.m_EntityObj.PhysicalCollider is SphereCollider physicalCollider)
      num4 = physicalCollider.radius;
    Vector3 windDir;
    bool flag5 = this.UseWind(out windDir);
    ParabolaManager instance = Singleton<ParabolaManager>.GetInstance();
    ParabolaCreateData parabolaCreateData = new ParabolaCreateData();
    parabolaCreateData.uid = this.UID;
    parabolaCreateData.startPosition = transform1.position;
    parabolaCreateData.endPosition = this.TargetPosition.Value;
    parabolaCreateData.initialAngle = initialAngle;
    parabolaCreateData.gravity = this.Gravity.Value;
    parabolaCreateData.speedMulti = 1f;
    parabolaCreateData.lookAtMoveDir = this.ParabolaLookAt == ProjectileNoPhysicsComponent.LookAt.朝向运动方向 ? (byte) 1 : (byte) 0;
    parabolaCreateData.IsReflect = flag1 ? (byte) 1 : (byte) 0;
    parabolaCreateData.BaseSpeedMult = num1;
    parabolaCreateData.ReflectDamp = num2;
    parabolaCreateData.SetStartVelocity = flag2 ? (byte) 1 : (byte) 0;
    parabolaCreateData.FixedSpeed = flag4 ? (byte) 1 : (byte) 0;
    parabolaCreateData.StartVelocity = num3;
    parabolaCreateData.impactLayers = this.ReflectLayer.value;
    parabolaCreateData.fireIgnoreGravity = flag3 ? (byte) 1 : (byte) 0;
    parabolaCreateData.radius = num4;
    ref ParabolaCreateData local1 = ref parabolaCreateData;
    SharedPFloat stopVelocity = this.StopVelocity;
    double num5 = stopVelocity != null ? (double) stopVelocity.Value : 0.0;
    local1.stopVelocity = (float) num5;
    parabolaCreateData.windDirection = windDir;
    parabolaCreateData.applyWind = flag5 ? (byte) 1 : (byte) 0;
    ref ParabolaCreateData local2 = ref parabolaCreateData;
    SharedPFloat baseSpeed = this.BaseSpeed;
    double num6 = baseSpeed != null ? (double) baseSpeed.Value : 0.0;
    local2.baseSpeed = (float) num6;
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
}
