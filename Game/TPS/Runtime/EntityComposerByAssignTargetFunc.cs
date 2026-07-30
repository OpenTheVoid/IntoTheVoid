// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityComposerByAssignTargetFunc
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityComposerByAssignTargetFunc : EntityComposerFuncBase
{
  public SharedPBeUnitList InputTargetList;
  public IEntityGetTarget GetTargetFunc;
  public EntityComposerByAssignTargetFunc.CountCompare Compare;

  public override void Init(int excelID, BeUnit owner, BeUnit caster)
  {
    base.Init(excelID, owner, caster);
    this.GetTargetFunc?.Init(excelID, owner, caster);
  }

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.GetTargetFunc?.SafeSetReferenceID(uid);
    this.InputTargetList?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    base.Clear();
    IEntityGetTarget getTargetFunc = this.GetTargetFunc;
    if (getTargetFunc != null)
      ((IReference) getTargetFunc).Release();
    SharedPBeUnitList inputTargetList = this.InputTargetList;
    if (inputTargetList == null)
      return;
    ((IReference) inputTargetList).Release();
  }

  public override IEntityComposerFunc Copy()
  {
    EntityComposerByAssignTargetFunc assignTargetFunc = ReferencePool.Acquire<EntityComposerByAssignTargetFunc>();
    assignTargetFunc.StartPosFunc = this.StartPosFunc?.Copy();
    assignTargetFunc.Offset = this.Offset?.Copy();
    assignTargetFunc.StartRotFunc = this.StartRotFunc?.Copy();
    assignTargetFunc.AfterRotFunc = this.AfterRotFunc?.Copy();
    assignTargetFunc.StartScaleFunc = this.StartScaleFunc?.Copy();
    assignTargetFunc.CountFunc = this.CountFunc?.Copy();
    assignTargetFunc.GetTargetFunc = this.GetTargetFunc?.Copy();
    assignTargetFunc.InputTargetList = this.InputTargetList?.Copy();
    return (IEntityComposerFunc) assignTargetFunc;
  }

  public override int GetRealCount()
  {
    IEntityGetCount countFunc = this.CountFunc;
    this.finalCount = countFunc != null ? countFunc.GetCount() : 0;
    int y = this.NoTargetList() ? 0 : this.CullingTargetCount(this.InputTargetList.Value);
    switch (this.Compare)
    {
      case EntityComposerByAssignTargetFunc.CountCompare.取固定目标数量:
        this.finalCount = y;
        break;
      case EntityComposerByAssignTargetFunc.CountCompare.取最大值:
        this.finalCount = math.max(this.finalCount, y);
        break;
      case EntityComposerByAssignTargetFunc.CountCompare.取最小值:
        this.finalCount = math.min(this.finalCount, y);
        break;
    }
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
    entityComposition.Position = vector3_1 + vector3_2;
    entityComposition.Rotation = rotation;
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
    List<BeUnit> beUnitList = IPool<BeUnit>.Get();
    this.CullingTarget(this.InputTargetList.Value, beUnitList);
    for (int index = 0; index < this.finalCount; ++index)
    {
      this.m_PosArray[index] = vector3_1 + vector3_2;
      this.m_RotationArray[index] = rotation;
      this.m_ScaleArray[index] = new Vector3(vector3_3.x, vector3_3.y, vector3_3.z);
    }
    this.m_TargetArray = this.GetTargetFunc?.GetTarget(beUnitList, this.finalCount);
    IPool<BeUnit>.Release(beUnitList);
  }

  private bool NoTargetList()
  {
    return this.InputTargetList == null || this.InputTargetList.Value == null || this.InputTargetList.Value.Count == 0;
  }

  protected int CullingTargetCount(List<BeUnit> sourceList)
  {
    int num = 0;
    if (sourceList == null)
      return 0;
    for (int index = 0; index < sourceList.Count; ++index)
    {
      BeUnit source = sourceList[index];
      if (source != null && !source.Invalid())
        ++num;
    }
    return num;
  }

  protected void CullingTarget(List<BeUnit> sourceList, List<BeUnit> resultList)
  {
    if (sourceList == null)
    {
      resultList.Clear();
    }
    else
    {
      resultList.Clear();
      for (int index = 0; index < sourceList.Count; ++index)
      {
        BeUnit source = sourceList[index];
        if (source != null && !source.Invalid())
          resultList.Add(source);
      }
    }
  }

  public enum CountCompare : byte
  {
    取固定目标数量,
    取最大值,
    取最小值,
  }
}
