// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerByCircleFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityComposerByCircleFunc : EntityComposerFuncBase
{
  public SharedPFloat Radius;
  public SharedPInt LoopSize;
  public SharedPFloat RotationConstraint;
  public SharedPFloat NormalDistributionFactor;
  public SharedPVector3 TargetPoint;
  private const int Distance = 100;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Radius?.SafeSetReferenceID(uid);
    this.LoopSize?.SafeSetReferenceID(uid);
    this.RotationConstraint?.SafeSetReferenceID(uid);
    this.NormalDistributionFactor?.SafeSetReferenceID(uid);
    this.TargetPoint?.SafeSetReferenceID(uid);
  }

  public override IEntityComposerFunc Copy()
  {
    EntityComposerByCircleFunc composerByCircleFunc = ReferencePool.Acquire<EntityComposerByCircleFunc>();
    composerByCircleFunc.StartPosFunc = this.StartPosFunc?.Copy();
    composerByCircleFunc.Offset = this.Offset?.Copy();
    composerByCircleFunc.StartRotFunc = this.StartRotFunc?.Copy();
    composerByCircleFunc.AfterRotFunc = this.AfterRotFunc?.Copy();
    composerByCircleFunc.StartScaleFunc = this.StartScaleFunc?.Copy();
    composerByCircleFunc.CountFunc = this.CountFunc?.Copy();
    composerByCircleFunc.Radius = this.Radius?.Copy();
    composerByCircleFunc.LoopSize = this.LoopSize?.Copy();
    composerByCircleFunc.RotationConstraint = this.RotationConstraint?.Copy();
    composerByCircleFunc.NormalDistributionFactor = this.NormalDistributionFactor?.Copy();
    composerByCircleFunc.TargetPoint = this.TargetPoint?.Copy();
    return (IEntityComposerFunc) composerByCircleFunc;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat radius = this.Radius;
    if (radius != null)
      ((IReference) radius).Release();
    SharedPInt loopSize = this.LoopSize;
    if (loopSize != null)
      ((IReference) loopSize).Release();
    SharedPFloat rotationConstraint = this.RotationConstraint;
    if (rotationConstraint != null)
      ((IReference) rotationConstraint).Release();
    SharedPFloat distributionFactor = this.NormalDistributionFactor;
    if (distributionFactor != null)
      ((IReference) distributionFactor).Release();
    SharedPVector3 targetPoint = this.TargetPoint;
    if (targetPoint == null)
      return;
    ((IReference) targetPoint).Release();
  }

  public override int GetRealCount()
  {
    IEntityGetCount countFunc = this.CountFunc;
    this.finalCount = countFunc != null ? countFunc.GetCount() : 0;
    return this.finalCount;
  }

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    if (this.Radius == null || this.LoopSize == null || this.RotationConstraint == null || this.NormalDistributionFactor == null || this.TargetPoint == null)
    {
      LogManager.LogError("圆形均匀散布的参数为空");
    }
    else
    {
      float num1 = this.Radius.GetValue();
      int a1 = this.LoopSize.GetValue();
      if ((double) num1 < 0.0 || a1 < 1)
      {
        LogManager.LogError("圆形均匀散布的参数不合法");
      }
      else
      {
        float num2 = Mathf.Clamp(this.RotationConstraint.GetValue(), 0.0f, 1f);
        float p = Mathf.Clamp(this.NormalDistributionFactor.GetValue(), 0.0f, float.MaxValue);
        Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
        Vector3 position = mainCamera.transform.position;
        float num3 = (float) Screen.height * 0.5f / Mathf.Tan((float) ((double) mainCamera.fieldOfView * 0.5 * (Math.PI / 180.0)));
        Vector3 vector3_4 = vector3_1 + vector3_2;
        Vector3 a2 = this.TargetPoint.GetValue();
        Quaternion quaternion1 = Quaternion.LookRotation(a2 - position);
        float num4 = 360f / (float) a1;
        int num5 = this.finalCount / a1 + 1;
        for (int index1 = 0; index1 < num5; ++index1)
        {
          float num6 = UnityEngine.Random.Range(0.0f, 360f);
          int num7 = index1 * a1;
          int b = this.finalCount - num7;
          int num8 = Mathf.Min(a1, b);
          for (int index2 = 0; index2 < num8; ++index2)
          {
            float num9 = num6 + num4 * (float) index2;
            float num10 = (float) (180.0 * (1.0 - (double) num2));
            double num11 = (double) UnityEngine.Random.Range(num9 - num10, num9 + num10);
            float num12 = Mathf.Pow(UnityEngine.Random.value, p);
            float num13 = num1 * num12 * Vector3.Distance(a2, position) / num3;
            float f = (float) (num11 * (Math.PI / 180.0));
            Vector3 vector3_5 = new Vector3(Mathf.Cos(f) * num13, Mathf.Sin(f) * num13, 0.0f);
            Vector3 vector3_6 = quaternion1 * vector3_5;
            Quaternion quaternion2 = Quaternion.LookRotation(a2 + vector3_6 - vector3_4);
            int index3 = num7 + index2;
            this.m_PosArray[index3] = vector3_4;
            this.m_RotationArray[index3] = quaternion2;
            this.m_ScaleArray[index3] = vector3_3;
            if (GlobalConfig.instance.drawLine)
            {
              Vector3 end = vector3_1 + quaternion2 * Vector3.forward * 100f;
              DrawInGame.DrawLineAndHideDelayed(5f, this.m_PosArray[index2 + index1 * a1], end, Color.yellow);
            }
          }
        }
      }
    }
  }
}
