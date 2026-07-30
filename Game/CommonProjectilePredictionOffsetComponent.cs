// Decompiled with JetBrains decompiler
// Type: CommonProjectilePredictionOffsetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonProjectilePredictionOffsetComponent : CommonComponentBase
{
  public SharedPVector3 Start;
  public SharedPVector3 End;
  public CommonProjectilePredictionOffsetComponent.TrackType Type;
  public SharedPBool PrecisionOnlyEffectPlane;
  public SharedPVector3 R_End;

  public override void OnAwake(int uid)
  {
    this.Start?.SafeSetReferenceID(uid);
    this.End?.SafeSetReferenceID(uid);
    this.PrecisionOnlyEffectPlane?.SafeSetReferenceID(uid);
    this.R_End?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonProjectilePredictionOffsetComponent predictionOffsetComponent = ReferencePool.Acquire<CommonProjectilePredictionOffsetComponent>();
    predictionOffsetComponent.Start = this.Start?.Copy();
    predictionOffsetComponent.End = this.End?.Copy();
    predictionOffsetComponent.Type = this.Type;
    predictionOffsetComponent.PrecisionOnlyEffectPlane = this.PrecisionOnlyEffectPlane?.Copy();
    predictionOffsetComponent.R_End = this.R_End?.Copy();
    return (IComponent) predictionOffsetComponent;
  }

  public override void Clear()
  {
    SharedPVector3 start = this.Start;
    if (start != null)
      ((IReference) start).Release();
    SharedPVector3 end = this.End;
    if (end != null)
      ((IReference) end).Release();
    SharedPBool precisionOnlyEffectPlane = this.PrecisionOnlyEffectPlane;
    if (precisionOnlyEffectPlane != null)
      ((IReference) precisionOnlyEffectPlane).Release();
    SharedPVector3 rEnd = this.R_End;
    if (rEnd == null)
      return;
    ((IReference) rEnd).Release();
  }

  public override bool OnEnter()
  {
    if (this.Start == null || this.End == null || this.Caster == null)
      return false;
    BeUnit caster = this.Caster;
    Vector3 vector3_1 = this.Start.GetValue();
    Vector3 vector3_2 = this.End.GetValue();
    Vector3 vector3_3 = vector3_2 - vector3_1;
    float magnitude1 = vector3_3.magnitude;
    if ((double) magnitude1 == 0.0)
    {
      LogManager.UnitLogError(this.Self, "@策划 新弹道预测偏移组件： 起点和终点相同");
      return false;
    }
    float attrValue = caster.GetAttrValue(AttributeType.Precision, AttributeStateType.Final, false);
    float num1 = 1f;
    switch (this.Type)
    {
      case CommonProjectilePredictionOffsetComponent.TrackType.Default:
        float num2 = attrValue * num1;
        float num3 = 1f;
        if ((double) magnitude1 > 0.0 && (double) magnitude1 <= 10.0)
          num3 = (float) (0.079999998211860657 * (double) magnitude1 + 0.20000000298023224);
        else if ((double) magnitude1 > 10.0 && (double) magnitude1 <= 30.0)
          num3 = 1f;
        else if ((double) magnitude1 > 30.0)
          num3 = (float) (0.019999999552965164 * (double) magnitude1 + 0.40000000596046448);
        float num4 = 0.0f;
        float num5 = UnityEngine.Random.Range(0.0f, 100f);
        if ((double) num5 >= 0.0 && (double) num5 < (double) num2)
        {
          this.R_End?.SetValue(vector3_2);
          return true;
        }
        if ((double) num5 > (double) num2 && (double) num5 <= (double) num2 + 25.0)
          num4 = num3;
        else if ((double) num5 > (double) num2 + 25.0 && (double) num5 <= (double) num2 + 50.0)
          num4 = num3 * 2f;
        else if ((double) num5 > (double) num2 + 50.0 && (double) num5 <= (double) num2 + 75.0)
          num4 = num3 * 3f;
        else if ((double) num5 > (double) num2 + 75.0 && (double) num5 <= (double) num2 + 100.0)
          num4 = num3 * 4f;
        SharedPBool precisionOnlyEffectPlane = this.PrecisionOnlyEffectPlane;
        int num6 = precisionOnlyEffectPlane != null ? (precisionOnlyEffectPlane.GetValue() ? 1 : 0) : 0;
        Quaternion quaternion1 = Quaternion.LookRotation(vector3_3);
        float f = UnityEngine.Random.Range(0.0f, 360f) * ((float) Math.PI / 180f);
        Vector3 vector3_4 = new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0.0f) * num4;
        Vector3 vector3_5 = (num6 != 0 ? Quaternion.LookRotation(Vector3.up) : quaternion1) * vector3_4;
        Quaternion quaternion2 = Quaternion.FromToRotation(vector3_3, vector3_3 + vector3_5) * quaternion1;
        float magnitude2 = (vector3_3 + vector3_5).magnitude;
        this.R_End?.SetValue(this.Start.GetValue() + quaternion2 * Vector3.forward * magnitude2);
        return true;
      case CommonProjectilePredictionOffsetComponent.TrackType.Pistol:
        if ((double) magnitude1 > 0.0 && (double) magnitude1 <= 6.0)
        {
          num1 = (float) (0.51999998092651367 + 0.079999998211860657 * (double) magnitude1);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 6.0 && (double) magnitude1 <= 12.0)
        {
          num1 = (float) (1.4800000190734863 - 0.079999998211860657 * (double) magnitude1);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 12.0 && (double) magnitude1 <= 30.0)
        {
          num1 = (float) (0.69199997186660767 + 0.016000000759959221 * (double) magnitude1);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 30.0)
        {
          num1 = 0.212f;
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
      case CommonProjectilePredictionOffsetComponent.TrackType.Rifle:
        if ((double) magnitude1 > 0.0 && (double) magnitude1 <= 12.0)
        {
          num1 = (float) (0.2199999988079071 + 0.064999997615814209 * (double) magnitude1);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 12.0 && (double) magnitude1 <= 35.0)
        {
          num1 = (float) (1.3600000143051147 - 0.029999999329447746 * (double) magnitude1);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 35.0)
        {
          num1 = 0.31f;
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
      case CommonProjectilePredictionOffsetComponent.TrackType.Sniper:
        if ((double) magnitude1 > 0.0 && (double) magnitude1 <= 10.0)
        {
          num1 = 0.36f;
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 10.0 && (double) magnitude1 <= 18.0)
        {
          num1 = (float) (0.054999999701976776 * (double) magnitude1 - 0.18999999761581421);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 18.0 && (double) magnitude1 <= 26.0)
        {
          num1 = (float) (0.02500000037252903 * (double) magnitude1 + 0.34999999403953552);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 26.0 && (double) magnitude1 <= 46.0)
        {
          num1 = (float) (2.0399999618530273 - 0.039999999105930328 * (double) magnitude1);
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        if ((double) magnitude1 > 46.0)
        {
          num1 = 0.2f;
          goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
        }
        goto case CommonProjectilePredictionOffsetComponent.TrackType.Default;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public override bool OnExit() => true;

  public enum TrackType
  {
    Default,
    Pistol,
    Rifle,
    Sniper,
  }
}
