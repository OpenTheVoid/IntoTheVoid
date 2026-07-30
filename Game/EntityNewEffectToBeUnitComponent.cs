// Decompiled with JetBrains decompiler
// Type: EntityNewEffectToBeUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class EntityNewEffectToBeUnitComponent : EntityComponentBase
{
  public SharedPInt m_EffectID;
  public SharedPBeUnit m_BeUnit;
  public SharedPBeUnitList m_BeUnitList;
  public TPSData.PointType m_PointType;
  public SharedPVector3 m_PositionOffset;
  public EntityNewEffectToBeUnitComponent.EffectRotationType m_RotationType;
  public SharedPVector3 m_RotationOffset;
  public DynSharedPFixedVector3 m_Scale;
  public SharedPFloat m_LifeTime;

  public override void EditorInit()
  {
    this.m_EffectID = SharedPInt.Acquire();
    this.m_PositionOffset = SharedPVector3.Acquire();
    this.m_RotationOffset = SharedPVector3.Acquire();
    this.m_Scale = DynSharedPFixedVector3.Acquire();
    this.m_LifeTime = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_EffectID?.SafeSetReferenceID(uid);
    this.m_BeUnit?.SafeSetReferenceID(uid);
    this.m_BeUnitList?.SafeSetReferenceID(uid);
    this.m_PositionOffset?.SafeSetReferenceID(uid);
    this.m_RotationOffset?.SafeSetReferenceID(uid);
    this.m_Scale?.SafeSetReferenceID(uid);
    this.m_LifeTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityNewEffectToBeUnitComponent toBeUnitComponent = ReferencePool.Acquire<EntityNewEffectToBeUnitComponent>();
    toBeUnitComponent.m_EffectID = this.m_EffectID?.Copy();
    toBeUnitComponent.m_BeUnit = this.m_BeUnit?.Copy();
    toBeUnitComponent.m_BeUnitList = this.m_BeUnitList?.Copy();
    toBeUnitComponent.m_PointType = this.m_PointType;
    toBeUnitComponent.m_PositionOffset = this.m_PositionOffset?.Copy();
    toBeUnitComponent.m_RotationOffset = this.m_RotationOffset?.Copy();
    toBeUnitComponent.m_Scale = (DynSharedPFixedVector3) this.m_Scale?.Copy();
    toBeUnitComponent.m_LifeTime = this.m_LifeTime?.Copy();
    return (IComponent) toBeUnitComponent;
  }

  public override void Clear()
  {
    SharedPInt effectId = this.m_EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPBeUnit beUnit = this.m_BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.m_BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPVector3 positionOffset = this.m_PositionOffset;
    if (positionOffset != null)
      ((IReference) positionOffset).Release();
    SharedPVector3 rotationOffset = this.m_RotationOffset;
    if (rotationOffset != null)
      ((IReference) rotationOffset).Release();
    DynSharedPFixedVector3 scale = this.m_Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPFloat lifeTime = this.m_LifeTime;
    if (lifeTime == null)
      return;
    ((IReference) lifeTime).Release();
  }

  public override bool OnEnter()
  {
    if ((Object) this.m_BeUnit?.Value?.beObject != (Object) null)
    {
      Vector3 posByBeUnit = this.GetPosByBeUnit(this.m_BeUnit.Value);
      if (!posByBeUnit.IsNaN())
        this.NewEffect(posByBeUnit);
    }
    if (this.m_BeUnitList?.Value != null)
    {
      foreach (BeUnit beUnit in this.m_BeUnitList.Value)
      {
        if (beUnit.UID != 0 && !((Object) beUnit.beObject == (Object) null))
        {
          Vector3 posByBeUnit = this.GetPosByBeUnit(beUnit);
          if (!posByBeUnit.IsNaN())
            this.NewEffect(posByBeUnit);
        }
      }
    }
    return true;
  }

  private void NewEffect(Vector3 pos)
  {
    if (this.m_Entity == null)
      return;
    if (this.m_EffectID == null || this.m_EffectID.Value <= 0)
    {
      LogManager.ECLogError((EntityComponentBase) this, "特效ID错误");
    }
    else
    {
      EffectCompose effectCompose = new EffectCompose();
      effectCompose.ExcelID = this.m_EffectID.Value;
      ref EffectCompose local = ref effectCompose;
      Vector3 vector3_1 = pos;
      Vector3? nullable = this.m_PositionOffset?.Value;
      Vector3 vector3_2 = (nullable.HasValue ? new Vector3?(vector3_1 + nullable ?? default) : new Vector3?()) ?? Vector3.zero;
      local.Position = vector3_2;
      effectCompose.Rotation = this.m_RotationType == EntityNewEffectToBeUnitComponent.EffectRotationType.玩家准星朝向 ? Quaternion.LookRotation(Utility.CrossDirection()) : Quaternion.identity;
      effectCompose.Scale = this.m_Scale.Value;
      effectCompose.Independent = true;
      effectCompose.ForceFollow = true;
      effectCompose.Parent = (GameObject) null;
      effectCompose.ForceFollowObject = (GameObject) null;
      effectCompose.PosOffset = Vector3.zero;
      effectCompose.DurationTime = this.m_LifeTime.Value / 1000f;
      effectCompose.FollowRotation = false;
      effectCompose.OriginalCreator = this.m_Entity.OriginalCreator;
      EffectCompose compose = effectCompose;
      Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
    }
  }

  private Vector3 GetPosByBeUnit(BeUnit beUnit)
  {
    Vector3 zero = Vector3.zero;
    zero.SetNaN();
    if (beUnit == null || (Object) beUnit.beObject == (Object) null)
      return zero;
    Vector3 pointPos = beUnit.beObject.GetPointPos(this.m_PointType);
    if (beUnit is EnemyUnit enemyUnit && enemyUnit.BSupportMultPoint())
    {
      Vector3? targetAimPos = enemyUnit.GetTargetAimPos();
      if (targetAimPos.HasValue)
        pointPos = targetAimPos.Value;
    }
    return pointPos;
  }

  public enum EffectRotationType : byte
  {
    固定0,
    玩家准星朝向,
  }
}
