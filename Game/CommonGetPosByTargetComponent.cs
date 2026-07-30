// Decompiled with JetBrains decompiler
// Type: CommonGetPosByTargetComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonGetPosByTargetComponent : CommonComponentBase
{
  public TargetType m_TargetType;
  public TPSData.PointType m_TargetPoint;
  public SharedPVector3 m_Offset;
  public SharedPBool m_ProjectionOnGround;
  public SharedPVector3 R_Pos;

  public override void OnAwake(int uid)
  {
    this.m_Offset?.SafeSetReferenceID(uid);
    this.R_Pos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetPosByTargetComponent byTargetComponent = ReferencePool.Acquire<CommonGetPosByTargetComponent>();
    byTargetComponent.m_TargetType = this.m_TargetType;
    byTargetComponent.m_TargetPoint = this.m_TargetPoint;
    byTargetComponent.m_Offset = this.m_Offset?.Copy();
    byTargetComponent.m_ProjectionOnGround = this.m_ProjectionOnGround?.Copy();
    byTargetComponent.R_Pos = this.R_Pos?.Copy();
    return (IComponent) byTargetComponent;
  }

  public override void Clear()
  {
    SharedPVector3 offset = this.m_Offset;
    if (offset != null)
      ((IReference) offset).Release();
    SharedPVector3 rPos = this.R_Pos;
    if (rPos == null)
      return;
    ((IReference) rPos).Release();
  }

  public override bool OnEnter()
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        this.Invoke(this.Self.OriginalCreator, this.Self);
        break;
      case ComponentType.SKill:
        this.Invoke(this.Self.OriginalCreator, this.Self);
        break;
      case ComponentType.Buff:
        this.Invoke(this.Self.OriginalCreator, this.Self);
        break;
    }
    return base.OnEnter();
  }

  public bool Invoke(BeUnit caster, BaseUnit self)
  {
    if (caster == null)
    {
      Debug.LogError((object) "目标选择组件没有owner");
      return false;
    }
    BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(caster, self, this.m_TargetType);
    if (unitByType == null || (Object) unitByType.beObject == (Object) null)
      return false;
    GameObject pointGameObject = unitByType.beObject.GetPointGameObject(this.m_TargetPoint);
    if ((Object) pointGameObject == (Object) null)
      return false;
    BeUnit caster1 = caster;
    int targetType = (int) this.m_TargetType;
    Transform transform = pointGameObject.transform;
    SharedPVector3 offset1 = this.m_Offset;
    Vector3 offset2 = offset1 != null ? offset1.Value : Vector3.zero;
    Vector3 pos = CommonGetPosComponent.OffsetPos(caster1, (TargetType) targetType, transform, offset2);
    bool? nullable = this.m_ProjectionOnGround?.Value;
    if (1 == (nullable ?? default ? 1 : 0) & nullable.HasValue)
      Utility.ProjectionOnGround(ref pos);
    this.R_Pos.Value = pos;
    return true;
  }
}
