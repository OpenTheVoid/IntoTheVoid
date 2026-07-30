// Decompiled with JetBrains decompiler
// Type: CommonCalculateDistanceBetweenUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCalculateDistanceBetweenUnitComponent : CommonComponentBase
{
  public CommonCalculateDistanceBetweenUnitComponent.PosType unitAPosType;
  public SharedPBeUnit UnitA;
  public TPSData.PointType m_TargetPointA;
  public SharedPVector3 PosA;
  public CommonCalculateDistanceBetweenUnitComponent.PosType unitBPosType;
  public SharedPBeUnit UnitB;
  public TPSData.PointType m_TargetPointB;
  public SharedPVector3 PosB;
  public SharedPBool IgnoreY;
  public SharedPFloat R_Distance;

  public override void EditorInit()
  {
    this.UnitA = SharedPBeUnit.Acquire();
    this.PosA = SharedPVector3.Acquire();
    this.UnitB = SharedPBeUnit.Acquire();
    this.PosB = SharedPVector3.Acquire();
    this.IgnoreY = SharedPBool.Acquire();
    this.R_Distance = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.UnitA?.SafeSetReferenceID(uid);
    this.PosA?.SafeSetReferenceID(uid);
    this.UnitB?.SafeSetReferenceID(uid);
    this.PosB?.SafeSetReferenceID(uid);
    this.IgnoreY?.SafeSetReferenceID(uid);
    this.R_Distance?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCalculateDistanceBetweenUnitComponent betweenUnitComponent = ReferencePool.Acquire<CommonCalculateDistanceBetweenUnitComponent>();
    betweenUnitComponent.unitAPosType = this.unitAPosType;
    betweenUnitComponent.UnitA = this.UnitA?.Copy();
    betweenUnitComponent.PosA = this.PosA?.Copy();
    betweenUnitComponent.unitBPosType = this.unitBPosType;
    betweenUnitComponent.m_TargetPointA = this.m_TargetPointA;
    betweenUnitComponent.UnitB = this.UnitB?.Copy();
    betweenUnitComponent.PosB = this.PosB?.Copy();
    betweenUnitComponent.m_TargetPointB = this.m_TargetPointB;
    betweenUnitComponent.IgnoreY = this.IgnoreY?.Copy();
    betweenUnitComponent.R_Distance = this.R_Distance?.Copy();
    return (IComponent) betweenUnitComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit unitA = this.UnitA;
    if (unitA != null)
      ((IReference) unitA).Release();
    SharedPVector3 posA = this.PosA;
    if (posA != null)
      ((IReference) posA).Release();
    SharedPBeUnit unitB = this.UnitB;
    if (unitB != null)
      ((IReference) unitB).Release();
    SharedPVector3 posB = this.PosB;
    if (posB != null)
      ((IReference) posB).Release();
    SharedPBool ignoreY = this.IgnoreY;
    if (ignoreY != null)
      ((IReference) ignoreY).Release();
    SharedPFloat rDistance = this.R_Distance;
    if (rDistance == null)
      return;
    ((IReference) rDistance).Release();
  }

  public override bool OnEnter()
  {
    SharedPBool ignoreY = this.IgnoreY;
    bool flag = ignoreY != null && ignoreY.Value;
    BeUnit beUnit1 = this.UnitA?.Value ?? (BeUnit) null;
    BeUnit beUnit2 = this.UnitB?.Value ?? (BeUnit) null;
    this.R_Distance?.SetValue(0.0f);
    if (beUnit1 == null && this.PosA == null || beUnit2 == null && this.PosB == null)
      return false;
    Vector3? nullable1 = new Vector3?();
    Vector3? nullable2 = new Vector3?();
    if (this.unitAPosType == CommonCalculateDistanceBetweenUnitComponent.PosType.Unit)
    {
      if (beUnit1 == null || (Object) beUnit1.beObject == (Object) null)
        return false;
      if (this.m_TargetPointA == TPSData.PointType.Null)
      {
        nullable1 = new Vector3?(beUnit1.beObject.GetNormalPointPos());
      }
      else
      {
        GameObject pointGameObject = beUnit1.beObject.GetPointGameObject(this.m_TargetPointA);
        if ((Object) pointGameObject == (Object) null)
          return false;
        nullable1 = new Vector3?(pointGameObject.transform.position);
      }
    }
    else
      nullable1 = this.PosA?.Value;
    if (this.unitBPosType == CommonCalculateDistanceBetweenUnitComponent.PosType.Unit)
    {
      if (beUnit2 == null || (Object) beUnit2.beObject == (Object) null)
        return false;
      if (this.m_TargetPointB == TPSData.PointType.Null)
      {
        nullable2 = beUnit2?.beObject.GetNormalPointPos();
      }
      else
      {
        GameObject pointGameObject = beUnit2?.beObject.GetPointGameObject(this.m_TargetPointB);
        if ((Object) pointGameObject == (Object) null)
          return false;
        nullable2 = new Vector3?(pointGameObject.transform.position);
      }
    }
    else
      nullable2 = this.PosB?.Value;
    if (!nullable1.HasValue || !nullable2.HasValue)
    {
      LogManager.LogError($"@策划 =》[计算两者之间距离]组件配置错误 uid={this.UID}");
      return false;
    }
    this.R_Distance?.SetValue(flag ? Vector3.Distance(new Vector3(nullable1.Value.x, 0.0f, nullable1.Value.z), new Vector3(nullable2.Value.x, 0.0f, nullable2.Value.z)) : Vector3.Distance(nullable1.Value, nullable2.Value));
    return true;
  }

  public override bool OnExit() => true;

  public enum PosType : byte
  {
    Unit,
    Pos,
  }
}
