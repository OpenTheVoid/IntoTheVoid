// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerByArrangementFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityComposerByArrangementFunc : EntityComposerFuncBase
{
  public int index;

  public override IEntityComposerFunc Copy()
  {
    EntityComposerByArrangementFunc byArrangementFunc = ReferencePool.Acquire<EntityComposerByArrangementFunc>();
    byArrangementFunc.index = this.index;
    byArrangementFunc.StartPosFunc = this.StartPosFunc?.Copy();
    byArrangementFunc.Offset = this.Offset?.Copy();
    byArrangementFunc.StartRotFunc = this.StartRotFunc?.Copy();
    byArrangementFunc.StartScaleFunc = this.StartScaleFunc?.Copy();
    byArrangementFunc.AfterRotFunc = this.AfterRotFunc?.Copy();
    byArrangementFunc.CountFunc = this.CountFunc?.Copy();
    return (IEntityComposerFunc) byArrangementFunc;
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
    EntityArrangementData arrangementData = Singleton<EntityManager>.instance.GetArrangementData(this.index);
    if (arrangementData == null)
      return entityComposition;
    if (arrangementData.Entities == null)
      return new EntityComposition();
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    for (int index1 = 0; index1 < 1; ++index1)
    {
      if (arrangementData.Entities.Length == 0)
      {
        int index2 = (index1 - arrangementData.Entities.Length) % arrangementData.Entities.Length;
        entityComposition.Position = rotation * arrangementData.Entities[index2].Position + vector3_2 + vector3_1;
        entityComposition.Rotation = rotation * Quaternion.Euler(arrangementData.Entities[index2].eulerAngles);
        entityComposition.Scale = new Vector3(arrangementData.Entities[index2].Scale.x * vector3_3.x, arrangementData.Entities[index2].Scale.y * vector3_3.y, arrangementData.Entities[index2].Scale.z * vector3_3.z);
        entityComposition.DelayTimer = arrangementData.Entities[index2].delayTimer;
        entityComposition.ValArray = arrangementData.Entities[index2].ValArray;
      }
      else
      {
        entityComposition.Position = rotation * arrangementData.Entities[index1].Position + vector3_2 + vector3_1;
        entityComposition.Rotation = rotation * Quaternion.Euler(arrangementData.Entities[index1].eulerAngles);
        entityComposition.Scale = new Vector3(arrangementData.Entities[index1].Scale.x * vector3_3.x, arrangementData.Entities[index1].Scale.y * vector3_3.y, arrangementData.Entities[index1].Scale.z * vector3_3.z);
        entityComposition.DelayTimer = arrangementData.Entities[index1].delayTimer;
        entityComposition.ValArray = arrangementData.Entities[index1].ValArray;
      }
    }
    return entityComposition;
  }

  protected override void InternalCompose(int count)
  {
    base.InternalCompose(count);
    EntityArrangementData arrangementData = Singleton<EntityManager>.instance.GetArrangementData(this.index);
    if (arrangementData == null || arrangementData.Entities == null)
      return;
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    for (int index1 = 0; index1 < this.finalCount; ++index1)
    {
      if (index1 >= arrangementData.Entities.Length)
      {
        int index2 = (index1 - arrangementData.Entities.Length) % arrangementData.Entities.Length;
        this.m_PosArray[index1] = rotation * arrangementData.Entities[index2].Position + vector3_2 + vector3_1;
        this.m_RotationArray[index1] = rotation * Quaternion.Euler(arrangementData.Entities[index2].eulerAngles);
        this.m_ScaleArray[index1] = new Vector3(arrangementData.Entities[index2].Scale.x * vector3_3.x, arrangementData.Entities[index2].Scale.y * vector3_3.y, arrangementData.Entities[index2].Scale.z * vector3_3.z);
        this.m_TimerArray[index1] = arrangementData.Entities[index2].delayTimer;
        this.ValArray[index1] = arrangementData.Entities[index2].ValArray;
      }
      else
      {
        this.m_PosArray[index1] = rotation * arrangementData.Entities[index1].Position + vector3_2 + vector3_1;
        this.m_RotationArray[index1] = rotation * Quaternion.Euler(arrangementData.Entities[index1].eulerAngles);
        this.m_ScaleArray[index1] = new Vector3(arrangementData.Entities[index1].Scale.x * vector3_3.x, arrangementData.Entities[index1].Scale.y * vector3_3.y, arrangementData.Entities[index1].Scale.z * vector3_3.z);
        this.m_TimerArray[index1] = arrangementData.Entities[index1].delayTimer;
        this.ValArray[index1] = arrangementData.Entities[index1].ValArray;
      }
    }
  }
}
