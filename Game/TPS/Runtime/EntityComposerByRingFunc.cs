// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerByRingFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityComposerByRingFunc : EntityComposerFuncBase
{
  public SharedPInt LoopSize;
  public SharedPFloat RotationConstraint;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.LoopSize?.SafeSetReferenceID(uid);
    this.RotationConstraint?.SafeSetReferenceID(uid);
  }

  public override IEntityComposerFunc Copy()
  {
    EntityComposerByRingFunc composerByRingFunc = ReferencePool.Acquire<EntityComposerByRingFunc>();
    composerByRingFunc.StartPosFunc = this.StartPosFunc?.Copy();
    composerByRingFunc.Offset = this.Offset?.Copy();
    composerByRingFunc.StartRotFunc = this.StartRotFunc?.Copy();
    composerByRingFunc.AfterRotFunc = this.AfterRotFunc?.Copy();
    composerByRingFunc.StartScaleFunc = this.StartScaleFunc?.Copy();
    composerByRingFunc.CountFunc = this.CountFunc?.Copy();
    composerByRingFunc.LoopSize = this.LoopSize?.Copy();
    composerByRingFunc.RotationConstraint = this.RotationConstraint?.Copy();
    return (IEntityComposerFunc) composerByRingFunc;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPInt loopSize = this.LoopSize;
    if (loopSize != null)
      ((IReference) loopSize).Release();
    SharedPFloat rotationConstraint = this.RotationConstraint;
    if (rotationConstraint == null)
      return;
    ((IReference) rotationConstraint).Release();
  }

  public override int GetRealCount()
  {
    IEntityGetCount countFunc = this.CountFunc;
    this.finalCount = countFunc != null ? countFunc.GetCount() : 0;
    return this.finalCount;
  }

  public override EntityComposition ComposeOne()
  {
    EntityComposition entityComposition = EntityComposition.New();
    if (this.LoopSize == null || this.RotationConstraint == null)
    {
      LogManager.LogError("开花分布的参数为空");
      return new EntityComposition();
    }
    int a = this.LoopSize.GetValue();
    if (a < 1)
    {
      LogManager.LogError($"开花分布的参数不合法，loopSize要大于等于1 : [loopSize = {a}]");
      return new EntityComposition();
    }
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    float num1 = Mathf.Clamp(this.RotationConstraint.GetValue(), 0.0f, 1f);
    Vector3 vector3_4 = vector3_2;
    Vector3 vector3_5 = vector3_1 + vector3_4;
    Vector3 normalized = (rotation * Vector3.forward).normalized;
    float num2 = 360f / (float) a;
    int num3 = 1 / a + 1;
    for (int index1 = 0; index1 < num3; ++index1)
    {
      float num4 = Random.Range(0.0f, 360f);
      int b = this.finalCount - index1 * a;
      int num5 = Mathf.Min(a, b);
      for (int index2 = 0; index2 < num5; ++index2)
      {
        float num6 = num4 + num2 * (float) index2;
        float num7 = (float) (180.0 * (1.0 - (double) num1));
        Quaternion quaternion = Quaternion.AngleAxis(Random.Range(num6 - num7, num6 + num7), normalized);
        entityComposition.Position = vector3_5;
        entityComposition.Rotation = quaternion;
        entityComposition.Scale = vector3_3;
      }
    }
    return entityComposition;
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
    if (this.LoopSize == null || this.RotationConstraint == null)
    {
      LogManager.LogError("开花分布的参数为空");
    }
    else
    {
      int a = this.LoopSize.GetValue();
      if (a < 1)
      {
        LogManager.LogError($"开花分布的参数不合法，loopSize要大于等于1 : [loopSize = {a}]");
      }
      else
      {
        float num1 = Mathf.Clamp(this.RotationConstraint.GetValue(), 0.0f, 1f);
        Vector3 vector3_4 = vector3_1 + vector3_2;
        Vector3 normalized = (rotation * Vector3.forward).normalized;
        float num2 = 360f / (float) a;
        int num3 = this.finalCount / a + 1;
        for (int index1 = 0; index1 < num3; ++index1)
        {
          float num4 = Random.Range(0.0f, 360f);
          int num5 = index1 * a;
          int b = this.finalCount - num5;
          int num6 = Mathf.Min(a, b);
          for (int index2 = 0; index2 < num6; ++index2)
          {
            float num7 = num4 + num2 * (float) index2;
            float num8 = (float) (180.0 * (1.0 - (double) num1));
            Quaternion quaternion = Quaternion.AngleAxis(Random.Range(num7 - num8, num7 + num8), normalized);
            int index3 = num5 + index2;
            this.m_PosArray[index3] = vector3_4;
            this.m_RotationArray[index3] = quaternion;
            this.m_ScaleArray[index3] = vector3_3;
          }
        }
      }
    }
  }
}
