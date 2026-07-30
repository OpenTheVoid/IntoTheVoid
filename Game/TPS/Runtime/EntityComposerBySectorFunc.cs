// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerBySectorFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Battle;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityComposerBySectorFunc : EntityComposerFuncBase
{
  public DynSharedPVector3 startRotSpaceDynamic;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.startRotSpaceDynamic?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    base.Clear();
    DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
    if (startRotSpaceDynamic == null)
      return;
    ((IReference) startRotSpaceDynamic).Release();
  }

  public override IEntityComposerFunc Copy()
  {
    EntityComposerBySectorFunc composerBySectorFunc = ReferencePool.Acquire<EntityComposerBySectorFunc>();
    composerBySectorFunc.StartPosFunc = this.StartPosFunc?.Copy();
    composerBySectorFunc.Offset = this.Offset?.Copy();
    composerBySectorFunc.StartRotFunc = this.StartRotFunc?.Copy();
    composerBySectorFunc.AfterRotFunc = this.AfterRotFunc?.Copy();
    composerBySectorFunc.StartScaleFunc = this.StartScaleFunc?.Copy();
    composerBySectorFunc.CountFunc = this.CountFunc?.Copy();
    composerBySectorFunc.startRotSpaceDynamic = this.startRotSpaceDynamic?.Copy();
    return (IEntityComposerFunc) composerBySectorFunc;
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
    IEntityGetStartPos startPosFunc = this.StartPosFunc;
    Vector3 vector3_1 = startPosFunc != null ? startPosFunc.GetPos() : Vector3.zero;
    IEntityStartPosOffset offset = this.Offset;
    Vector3 vector3_2 = offset != null ? offset.OffsetPos() : Vector3.zero;
    IEntityGetStartRotation startRotFunc = this.StartRotFunc;
    Quaternion rotation = startRotFunc != null ? startRotFunc.GetRot() : Quaternion.identity;
    this.AfterRotFunc?.ChangeRotation(ref rotation);
    IEntityGetStartScale startScaleFunc = this.StartScaleFunc;
    Vector3 vector3_3 = startScaleFunc != null ? startScaleFunc.GetScale() : Vector3.one;
    DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
    Quaternion quaternion = Quaternion.Euler(startRotSpaceDynamic != null ? startRotSpaceDynamic.Value : Vector3.zero);
    entityComposition.Position = vector3_1 + vector3_2;
    entityComposition.Rotation = quaternion * rotation;
    entityComposition.Scale = new Vector3(vector3_3.x, vector3_3.y, vector3_3.z);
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
    int num = (int) math.floor((float) this.finalCount / 2f);
    for (int index = 0; index < this.finalCount; ++index)
    {
      DynSharedPVector3 startRotSpaceDynamic = this.startRotSpaceDynamic;
      Quaternion quaternion = Quaternion.Euler((startRotSpaceDynamic != null ? startRotSpaceDynamic.Value : Vector3.zero) * (float) (index - num));
      this.m_PosArray[index] = vector3_1 + vector3_2;
      this.m_RotationArray[index] = quaternion * rotation;
      this.m_ScaleArray[index] = new Vector3(vector3_3.x, vector3_3.y, vector3_3.z);
    }
  }
}
