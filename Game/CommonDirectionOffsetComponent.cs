// Decompiled with JetBrains decompiler
// Type: CommonDirectionOffsetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonDirectionOffsetComponent : CommonComponentBase
{
  public SharedPVector3 Start;
  public SharedPVector3 End;
  public SharedPFloat Precision;
  public SharedPVector3 R_End;

  public override void OnAwake(int uid)
  {
    this.Start?.SafeSetReferenceID(uid);
    this.End?.SafeSetReferenceID(uid);
    this.Precision?.SafeSetReferenceID(uid);
    this.R_End?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonDirectionOffsetComponent directionOffsetComponent = ReferencePool.Acquire<CommonDirectionOffsetComponent>();
    directionOffsetComponent.Start = this.Start?.Copy();
    directionOffsetComponent.End = this.End?.Copy();
    directionOffsetComponent.Precision = this.Precision?.Copy();
    directionOffsetComponent.R_End = this.R_End?.Copy();
    return (IComponent) directionOffsetComponent;
  }

  public override void Clear()
  {
    SharedPVector3 start = this.Start;
    if (start != null)
      ((IReference) start).Release();
    SharedPVector3 end = this.End;
    if (end != null)
      ((IReference) end).Release();
    SharedPFloat precision = this.Precision;
    if (precision != null)
      ((IReference) precision).Release();
    SharedPVector3 rEnd = this.R_End;
    if (rEnd == null)
      return;
    ((IReference) rEnd).Release();
  }

  public override bool OnEnter()
  {
    if (this.Start == null || this.End == null)
      return false;
    Vector3 vector3_1 = this.Start.GetValue();
    Vector3 vector3_2 = this.End.GetValue();
    SharedPFloat precision = this.Precision;
    float num1 = (float) ((precision != null ? (double) precision.GetValue() : 0.0) / 100.0);
    Vector3 vector3_3 = vector3_1;
    Vector3 vector3_4 = vector3_2 - vector3_3;
    float magnitude = vector3_4.magnitude;
    double num2 = (double) magnitude * (double) Mathf.Tan(0.17453292f) * (1.0 - (double) num1);
    Quaternion quaternion1 = Quaternion.LookRotation(vector3_4);
    float p = Mathf.Clamp(0.5f, 0.0f, float.MaxValue);
    double num3 = (double) Mathf.Pow(UnityEngine.Random.Range(0.0f, 1f), p);
    float num4 = (float) (num2 * num3);
    float num5 = UnityEngine.Random.Range(0.0f, 360f);
    Vector3 vector3_5 = new Vector3(Mathf.Cos(num5 * ((float) Math.PI / 180f)) * num4, Mathf.Sin(num5 * ((float) Math.PI / 180f)) * num4, 0.0f);
    Vector3 vector3_6 = quaternion1 * vector3_5;
    Quaternion quaternion2 = Quaternion.FromToRotation(vector3_4, vector3_4 + vector3_6) * quaternion1;
    this.R_End?.SetValue(this.Start.GetValue() + quaternion2 * Vector3.forward * magnitude);
    return true;
  }

  public override bool OnExit() => true;
}
