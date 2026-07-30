// Decompiled with JetBrains decompiler
// Type: CommonVec3RandomComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
[Serializable]
public class CommonVec3RandomComponent : CommonComponentBase
{
  public CommonVec3RandomComponent.RandomRule m_RuleType;
  public CommonVec3RandomComponent.ConeRule m_ConeRule;
  public SharedPVector3 InputVec3;
  public SharedPVector3 OutVec3;
  public SharedPFloat Radius;
  public SharedPVector3 NormalLine;
  public SharedPVector3 ConeVertex;
  public SharedPFloat ConeAngle;
  public SharedPVector3 BoxCenterPoint;
  public SharedPVector3 BoxScale;

  public override void EditorInit()
  {
    this.InputVec3 = SharedPVector3.Acquire();
    this.OutVec3 = SharedPVector3.Acquire();
    this.Radius = SharedPFloat.Acquire();
    this.NormalLine = SharedPVector3.Acquire();
    this.ConeVertex = SharedPVector3.Acquire();
    this.ConeAngle = SharedPFloat.Acquire();
    this.BoxCenterPoint = SharedPVector3.Acquire();
    this.BoxScale = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.InputVec3?.SafeSetReferenceID(uid);
    this.OutVec3?.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.NormalLine?.SafeSetReferenceID(uid);
    this.ConeVertex?.SafeSetReferenceID(uid);
    this.ConeAngle?.SafeSetReferenceID(uid);
    this.BoxCenterPoint?.SafeSetReferenceID(uid);
    this.BoxScale?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonVec3RandomComponent vec3RandomComponent = ReferencePool.Acquire<CommonVec3RandomComponent>();
    vec3RandomComponent.m_RuleType = this.m_RuleType;
    vec3RandomComponent.m_ConeRule = this.m_ConeRule;
    vec3RandomComponent.InputVec3 = this.InputVec3?.Copy();
    vec3RandomComponent.OutVec3 = this.OutVec3?.Copy();
    vec3RandomComponent.Radius = this.Radius?.Copy();
    vec3RandomComponent.NormalLine = this.NormalLine?.Copy();
    vec3RandomComponent.ConeVertex = this.ConeVertex?.Copy();
    vec3RandomComponent.ConeAngle = this.ConeAngle?.Copy();
    vec3RandomComponent.BoxCenterPoint = this.BoxCenterPoint?.Copy();
    vec3RandomComponent.BoxScale = this.BoxScale?.Copy();
    return (IComponent) vec3RandomComponent;
  }

  public override void Clear()
  {
    SharedPVector3 inputVec3 = this.InputVec3;
    if (inputVec3 != null)
      ((IReference) inputVec3).Release();
    SharedPVector3 outVec3 = this.OutVec3;
    if (outVec3 != null)
      ((IReference) outVec3).Release();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPVector3 normalLine = this.NormalLine;
    if (normalLine != null)
      ((IReference) normalLine).Release();
    SharedPVector3 coneVertex = this.ConeVertex;
    if (coneVertex != null)
      ((IReference) coneVertex).Release();
    SharedPFloat coneAngle = this.ConeAngle;
    if (coneAngle != null)
      ((IReference) coneAngle).Release();
    SharedPVector3 boxCenterPoint = this.BoxCenterPoint;
    if (boxCenterPoint != null)
      ((IReference) boxCenterPoint).Release();
    SharedPVector3 boxScale = this.BoxScale;
    if (boxScale == null)
      return;
    ((IReference) boxScale).Release();
  }

  public override bool OnEnter()
  {
    if (this.InputVec3 == null)
      Debug.LogError((object) $"{this.OwnerExcelID}vec3随机组件，输入vec3值为0！");
    if (this.m_RuleType == CommonVec3RandomComponent.RandomRule.RandomInXZCircle)
    {
      float y = UnityEngine.Random.Range(0.0f, 360f);
      Vector3 vector3 = new Vector3(0.0f, 0.0f, UnityEngine.Random.Range(0.0f, this.Radius.Value));
      this.OutVec3.Value = Quaternion.Euler(0.0f, y, 0.0f) * vector3 + this.InputVec3.Value;
      return true;
    }
    if (this.m_RuleType == CommonVec3RandomComponent.RandomRule.RandomInSphere)
    {
      double a = (double) UnityEngine.Random.Range(0.0f, 360f) * 3.1415927410125732 / 180.0;
      float num1 = (float) ((double) UnityEngine.Random.Range(0.0f, 180f) * 3.1415927410125732 / 180.0);
      double num2 = (double) UnityEngine.Random.Range(0.0f, this.Radius.Value);
      this.OutVec3.Value = new Vector3((float) (Math.Sin(a) * Math.Cos((double) num1)), (float) (Math.Sin(a) * Math.Sin((double) num1)), (float) Math.Cos((double) num1));
      return true;
    }
    if (this.m_RuleType == CommonVec3RandomComponent.RandomRule.RandomInBox)
    {
      this.OutVec3.Value = this.InputVec3.Value + (new Vector3(UnityEngine.Random.Range((float) (-(double) this.BoxScale.Value.x / 2.0), this.BoxScale.Value.x / 2f), UnityEngine.Random.Range((float) (-(double) this.BoxScale.Value.y / 2.0), this.BoxScale.Value.y / 2f), UnityEngine.Random.Range((float) (-(double) this.BoxScale.Value.z / 2.0), this.BoxScale.Value.z / 2f)) + this.BoxCenterPoint.Value);
      return true;
    }
    if (this.m_RuleType == CommonVec3RandomComponent.RandomRule.RandomInCone && this.m_ConeRule == CommonVec3RandomComponent.ConeRule.通过法线和半径)
    {
      Vector3 vector3_1 = this.NormalLine.Value == Vector3.zero ? new Vector3(0.0f, 0.0f, 1f) : this.NormalLine.Value.normalized;
      Vector3 vector3_2 = Quaternion.Euler(90f, 0.0f, 0.0f) * vector3_1;
      UnityEngine.Random.Range(0, 360);
      double num = (double) UnityEngine.Random.Range(0.0f, this.Radius.Value);
    }
    return true;
  }

  public override bool OnExit() => true;

  public enum RandomRule : byte
  {
    RandomByXYZ,
    RandomInXZCircle,
    RandomInBox,
    RandomInSphere,
    RandomInCone,
  }

  public enum ConeRule : byte
  {
    通过法线和半径,
    通过顶点和夹角,
  }
}
