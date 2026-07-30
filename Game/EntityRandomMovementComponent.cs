// Decompiled with JetBrains decompiler
// Type: EntityRandomMovementComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
public class EntityRandomMovementComponent : EntityComponentBase
{
  public IPoint Start;
  public IPoint End;
  public SharedPFloat MaxRange;
  public SharedPFloat Speed;
  public SharedPFloat Radius;
  public SharedPVector2 PointRange;
  public SharedPInt LoopSize;
  public SharedPFloat RotationConstraint;
  public SharedPFloat NormalDistributionFactor;

  public override void EditorInit()
  {
    this.MaxRange = SharedPFloat.Acquire(0.0f);
    this.Speed = SharedPFloat.Acquire(0.5f);
    this.Radius = SharedPFloat.Acquire(1f);
    this.PointRange = SharedPVector2.Acquire(new Vector2(1f, 2f));
    this.LoopSize = SharedPInt.Acquire(5);
    this.RotationConstraint = SharedPFloat.Acquire(0.8f);
    this.NormalDistributionFactor = SharedPFloat.Acquire(0.5f);
  }

  public override void OnAwake(int uid)
  {
    this.Start?.SafeSetReferenceID(uid);
    this.End?.SafeSetReferenceID(uid);
    this.MaxRange?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.PointRange?.SafeSetReferenceID(uid);
    this.LoopSize?.SafeSetReferenceID(uid);
    this.RotationConstraint?.SafeSetReferenceID(uid);
    this.NormalDistributionFactor?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityRandomMovementComponent movementComponent = ReferencePool.Acquire<EntityRandomMovementComponent>();
    movementComponent.Start = this.Start?.Copy();
    movementComponent.End = this.End?.Copy();
    movementComponent.MaxRange = this.MaxRange?.Copy();
    movementComponent.Speed = this.Speed?.Copy();
    movementComponent.Radius = this.Radius?.Copy();
    movementComponent.PointRange = this.PointRange?.Copy();
    movementComponent.LoopSize = this.LoopSize?.Copy();
    movementComponent.RotationConstraint = this.RotationConstraint?.Copy();
    movementComponent.NormalDistributionFactor = this.NormalDistributionFactor?.Copy();
    return (IComponent) movementComponent;
  }

  public override void Clear()
  {
    IPoint start = this.Start;
    if (start != null)
      ((IReference) start).Release();
    IPoint end = this.End;
    if (end != null)
      ((IReference) end).Release();
    SharedPFloat maxRange = this.MaxRange;
    if (maxRange != null)
      ((IReference) maxRange).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPVector2 pointRange = this.PointRange;
    if (pointRange != null)
      ((IReference) pointRange).Release();
    SharedPInt loopSize = this.LoopSize;
    if (loopSize != null)
      ((IReference) loopSize).Release();
    SharedPFloat rotationConstraint = this.RotationConstraint;
    if (rotationConstraint != null)
      ((IReference) rotationConstraint).Release();
    SharedPFloat distributionFactor = this.NormalDistributionFactor;
    if (distributionFactor == null)
      return;
    ((IReference) distributionFactor).Release();
  }

  public override bool OnEnter()
  {
    if (this.Start == null)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, "[随机轨道移动] 参数不合法，起点为空");
      return false;
    }
    if (this.End == null)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, "[随机轨道移动] 参数不合法，终点为空");
      return false;
    }
    SharedPFloat maxRange = this.MaxRange;
    float num1 = maxRange != null ? maxRange.GetValue() : 0.0f;
    if ((double) num1 <= 0.0)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, $"[随机轨道移动] 参数不合法，需 射程 > 0 : [maxRange = {num1}]");
      return false;
    }
    SharedPFloat speed = this.Speed;
    float num2 = speed != null ? speed.GetValue() : 0.0f;
    if ((double) num2 <= 0.0)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, $"[随机轨道移动] 参数不合法，需 速度 > 0 : [speed = {num2}]");
      return false;
    }
    SharedPFloat radius = this.Radius;
    float num3 = radius != null ? radius.GetValue() : 0.0f;
    if ((double) num3 <= 0.0)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, $"[随机轨道移动] 参数不合法，需 半径 > 0 : [radius = {num3}]");
      return false;
    }
    SharedPVector2 pointRange = this.PointRange;
    Vector2 vector2 = pointRange != null ? pointRange.GetValue() : Vector2.zero;
    if ((double) vector2.x <= 0.0 || (double) vector2.y <= 0.0)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, $"[随机轨道移动] 参数不合法，需 距离间隔区间均为正数 : [pointRange = {vector2}]");
      return false;
    }
    SharedPInt loopSize = this.LoopSize;
    int a = loopSize != null ? loopSize.GetValue() : 0;
    if (a <= 0)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, $"[随机轨道移动] 参数不合法，需 随机时每次循环的点数量 > 0 : [loopSize = {a}]");
      return false;
    }
    SharedPFloat rotationConstraint = this.RotationConstraint;
    float num4 = rotationConstraint != null ? rotationConstraint.GetValue() : -1f;
    if ((double) num4 < 0.0)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, $"[随机轨道移动] 参数不合法，需 旋转约束系数 >= 0 : [rotationConstraint = {num4}]");
      return false;
    }
    SharedPFloat distributionFactor = this.NormalDistributionFactor;
    float p = distributionFactor != null ? distributionFactor.GetValue() : -1f;
    if ((double) p < 0.0)
    {
      LogManager.UnitLogError((BaseUnit) this.m_Entity, $"[随机轨道移动] 参数不合法，需 半径正态分布系数 >= 0 : [normalDistributionFactor = {p}]");
      return false;
    }
    Vector3 vector3_1 = this.Start.GetValue();
    Quaternion quaternion = Quaternion.LookRotation((this.End.GetValue() - vector3_1).normalized);
    int num5 = (int) Mathf.Ceil((float) ((double) num1 / ((double) vector2.x + (double) vector2.y) * 2.0));
    Vector3[] points = new Vector3[num5 + 1];
    points[0] = vector3_1;
    float num6 = 0.0f;
    float num7 = 360f / (float) a;
    int num8 = num5 / a + 1;
    for (int index1 = 0; index1 < num8; ++index1)
    {
      float num9 = UnityEngine.Random.Range(0.0f, 360f);
      int num10 = index1 * a;
      int b = num5 - num10;
      int num11 = Mathf.Min(a, b);
      for (int index2 = 0; index2 < num11; ++index2)
      {
        float num12 = num9 + num7 * (float) index2;
        float num13 = (float) (180.0 * (1.0 - (double) num4));
        double num14 = (double) UnityEngine.Random.Range(num12 - num13, num12 + num13);
        float num15 = Mathf.Pow(UnityEngine.Random.value, p);
        float num16 = num3 * num15 * (float) ((num11 - index2) / num11);
        float f = (float) (num14 * (Math.PI / 180.0));
        Vector3 vector3_2 = new Vector3(Mathf.Cos(f) * num16, Mathf.Sin(f) * num16, 0.0f);
        num6 += UnityEngine.Random.Range(vector2.x, vector2.y);
        points[index2 + index1 * a + 1] = vector3_1 + quaternion * (Vector3.forward * num6 + vector3_2);
      }
    }
    if (points.Length > 1)
    {
      BezeirCurveCreateData createData = new BezeirCurveCreateData()
      {
        uid = this.UID,
        startVelocity = num2,
        lookAtMoveDir = 1
      };
      Singleton<BezeirCurveManager>.GetInstance().CreateBezeirCurve(createData, points, this.m_EntityObj.transform);
    }
    return true;
  }

  public override bool OnExit()
  {
    Singleton<BezeirCurveManager>.GetInstance().CloseBezeirCurve(this.UID);
    return true;
  }
}
