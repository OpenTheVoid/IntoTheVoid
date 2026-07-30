// Decompiled with JetBrains decompiler
// Type: ComposeProjectileNoPhysicsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ComposeProjectileNoPhysicsComponent : EntityComponentBase
{
  public SharedPBeUnitList m_Targets;
  public TPSData.PointType m_TargetPoint;
  public SharedPVector3 m_CenterDir;
  public ComposeProjectileNoPhysicsComponent.ComposeResult[] m_Result;
  private Dictionary<Vector3, float> _targetPosSingleAngle;

  public override void OnAwake(int uid)
  {
    this.m_Targets?.SafeSetReferenceID(uid);
    this.m_CenterDir?.SafeSetReferenceID(uid);
    ComposeProjectileNoPhysicsComponent.ComposeResult[] result = this.m_Result;
    if (result == null)
      return;
    result.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ComposeProjectileNoPhysicsComponent physicsComponent = ReferencePool.Acquire<ComposeProjectileNoPhysicsComponent>();
    physicsComponent.m_Targets = this.m_Targets?.Copy();
    physicsComponent.m_TargetPoint = this.m_TargetPoint;
    physicsComponent.m_CenterDir = this.m_CenterDir?.Copy();
    ComposeProjectileNoPhysicsComponent.ComposeResult[] result = this.m_Result;
    physicsComponent.m_Result = result != null ? result.Copy() : (ComposeProjectileNoPhysicsComponent.ComposeResult[]) null;
    return (IComponent) physicsComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList targets = this.m_Targets;
    if (targets != null)
      ((IReference) targets).Release();
    SharedPVector3 centerDir = this.m_CenterDir;
    if (centerDir != null)
      ((IReference) centerDir).Release();
    ComposeProjectileNoPhysicsComponent.ComposeResult[] result = this.m_Result;
    if (result == null)
      return;
    result.Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Result == null || this.m_Result.Length == 0)
      return true;
    if (this.m_Targets?.Value == null || this.m_Targets.Value.Count <= 0)
    {
      LogManager.ECLogError((EntityComponentBase) this, "检测目标数量为空");
      return true;
    }
    this.ComposeTarget();
    double num1 = (double) Mathf.Max(this._targetPosSingleAngle.Values.Max(), 90f);
    float num2 = Mathf.Min(this._targetPosSingleAngle.Values.Min(), -90f);
    double num3 = (double) num2;
    float num4 = (float) (num1 - num3) / (float) (this.m_Result.Length + 1);
    float maxInclusive = num4 / 2f;
    for (int index = 0; index < this.m_Result.Length; ++index)
    {
      float num5 = UnityEngine.Random.Range(-maxInclusive, maxInclusive);
      float num6 = num2 + (float) (index + 1) * num4 + num5;
      this.m_Result[index].m_RotateAngleOnForwardAxis.Value = -num6;
    }
    foreach (ComposeProjectileNoPhysicsComponent.ComposeResult composeResult in this.m_Result)
      composeResult.m_Degree.Value = UnityEngine.Random.Range(0.2f, 0.5f);
    return true;
  }

  private void ComposeTarget()
  {
    Vector3 position = this.m_Entity.OriginalCreator.beObject.transform.position;
    Vector3 fromDir = this.m_CenterDir.Value with
    {
      y = 0.0f
    };
    Dictionary<float, Vector3> source = new Dictionary<float, Vector3>();
    this._targetPosSingleAngle = new Dictionary<Vector3, float>();
    foreach (BeUnit beUnit in (IEnumerable<BeUnit>) this.m_Targets?.Value ?? Enumerable.Empty<BeUnit>())
    {
      float angle;
      if (this.SingledAngle(fromDir, position, beUnit, out angle))
      {
        float key = Mathf.Abs(angle);
        while (source.ContainsKey(key))
          key += 1f / 1000f;
        Vector3 pointPos = beUnit.beObject.GetPointPos(this.m_TargetPoint);
        source[key] = pointPos;
        this._targetPosSingleAngle[pointPos] = angle;
      }
    }
    IEnumerable<float> topMinisAngles = source.Keys.OrderBy<float, float>((Func<float, float>) (x => x)).Take<float>(this.m_Result.Length);
    IEnumerable<Vector3> topKPos = source.Where<KeyValuePair<float, Vector3>>((Func<KeyValuePair<float, Vector3>, bool>) (kv => topMinisAngles.Contains<float>(kv.Key))).Select<KeyValuePair<float, Vector3>, Vector3>((Func<KeyValuePair<float, Vector3>, Vector3>) (x => x.Value));
    this._targetPosSingleAngle = this._targetPosSingleAngle.Where<KeyValuePair<Vector3, float>>((Func<KeyValuePair<Vector3, float>, bool>) (kv => topKPos.Contains<Vector3>(kv.Key))).ToDictionary<KeyValuePair<Vector3, float>, Vector3, float>((Func<KeyValuePair<Vector3, float>, Vector3>) (kv => kv.Key), (Func<KeyValuePair<Vector3, float>, float>) (kv => kv.Value));
    double num1 = (double) this._targetPosSingleAngle.Values.Max();
    float num2 = this._targetPosSingleAngle.Values.Min();
    double num3 = (double) num2;
    float num4 = (float) (num1 - num3) / (float) this.m_Result.Length;
    int index1 = 0;
    Vector3 vector3 = Vector3.zero;
    for (int index2 = 0; index2 < this.m_Result.Length; ++index2)
    {
      float num5 = num2 + (float) index2 * num4;
      float num6 = num2 + (float) (index2 + 1) * num4;
      foreach (KeyValuePair<Vector3, float> keyValuePair in this._targetPosSingleAngle)
      {
        if ((double) keyValuePair.Value <= (double) num6 && (double) keyValuePair.Value >= (double) num5)
        {
          this.m_Result[index1].m_Pos.Value = keyValuePair.Key;
          ++index1;
          vector3 = keyValuePair.Key;
        }
      }
    }
    for (; index1 < this.m_Result.Length; ++index1)
      this.m_Result[index1].m_Pos.Value = vector3;
  }

  private bool SingledAngle(Vector3 fromDir, Vector3 startPos, BeUnit beUnit, out float angle)
  {
    angle = 0.0f;
    if (beUnit == null || beUnit.IsDead || beUnit.isDestroyed)
      return false;
    if (beUnit.UID == 0)
    {
      LogManager.ECLogError((EntityComponentBase) this, "@策划：目标列表的uid为0，一般情况为动态参数配置错误，检查配置");
      return false;
    }
    Vector3 to = (beUnit.beObject.transform.position - startPos) with
    {
      y = 0.0f
    };
    angle = Vector3.SignedAngle(fromDir, to, Vector3.up);
    return true;
  }

  public class ComposeResult : IReference
  {
    public SharedPVector3 m_Pos;
    public SharedPFloat m_Degree;
    public SharedPFloat m_RotateAngleOnForwardAxis;

    public void SafeSetReferenceID(int uid)
    {
      this.m_Pos?.SafeSetReferenceID(uid);
      this.m_Degree?.SafeSetReferenceID(uid);
      this.m_RotateAngleOnForwardAxis?.SafeSetReferenceID(uid);
    }

    public ComposeProjectileNoPhysicsComponent.ComposeResult Copy()
    {
      return new ComposeProjectileNoPhysicsComponent.ComposeResult()
      {
        m_Pos = this.m_Pos?.Copy(),
        m_Degree = this.m_Degree?.Copy(),
        m_RotateAngleOnForwardAxis = this.m_RotateAngleOnForwardAxis?.Copy()
      };
    }

    public void Clear()
    {
      SharedPVector3 pos = this.m_Pos;
      if (pos != null)
        ((IReference) pos).Release();
      SharedPFloat degree = this.m_Degree;
      if (degree != null)
        ((IReference) degree).Release();
      SharedPFloat angleOnForwardAxis = this.m_RotateAngleOnForwardAxis;
      if (angleOnForwardAxis == null)
        return;
      ((IReference) angleOnForwardAxis).Release();
    }
  }
}
