// Decompiled with JetBrains decompiler
// Type: EntityComposerFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class EntityComposerFactory : Singleton<EntityComposerFactory>
{
  public EntityComposer Create(
    EntityGroupType permutation,
    CommonNewEntityGroupComponent com,
    BeUnit origin,
    EntityObject selfEntity,
    int count,
    float radius,
    int loopSize,
    float rotationConstraint,
    float normalDistributionFactor,
    Vector3 targetPoint)
  {
    EntityComposer entityComposer1 = (EntityComposer) null;
    if (count <= 0)
    {
      Debug.LogError((object) $"[count] {com.OwnerExcelID} (旧版)创建实体组组件 数量为 0 !!");
      return (EntityComposer) null;
    }
    switch (permutation)
    {
      case EntityGroupType.JointDistribution:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<JointDistributionFire>();
        break;
      case EntityGroupType.Sector:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<SectorFire>();
        break;
      case EntityGroupType.LockTargetCountWithTarget:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<LockTargetCountWithTargetFire>();
        break;
      case EntityGroupType.LockTargetCountFixed:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<LockTargetCountFixedFire>();
        break;
      case EntityGroupType.RandomSector:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<RandomSectorFire>();
        break;
      case EntityGroupType.RegularHorizontally:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<RegularHorizontallyFire>();
        break;
      case EntityGroupType.RegularSector:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<RegularSector>();
        break;
      case EntityGroupType.LockTargetBezierLerpMoverFixed:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<LockTargetBezierLerpMoverFixed>();
        break;
      case EntityGroupType.LockTargetBezierLerpMoverWithTargetCount:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<LockTargetBezierLerpMoverWithTargetCount>();
        break;
      case EntityGroupType.PositioningBlowWithTargetCount:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<PositioningBlowWithTargetCount>();
        break;
      case EntityGroupType.PositioningBlowWithFixedCount:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<PositioningBlowWithFixedCount>();
        break;
      case EntityGroupType.RandomPositioningBlowWithFixedCount:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<RandomPositioningBlowWithFixedCount>();
        break;
      case EntityGroupType.Circle:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<RandomCircle>();
        ((RandomCircle) entityComposer1).Init(radius, loopSize, rotationConstraint, normalDistributionFactor, targetPoint);
        break;
      case EntityGroupType.XFire:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<XFire>();
        ((XFire) entityComposer1).Init(radius, targetPoint);
        break;
      case EntityGroupType.JointDistributionRandom:
        entityComposer1 = (EntityComposer) ReferencePool.Acquire<JointDistributionRandomFire>();
        break;
    }
    entityComposer1.permutation = permutation;
    entityComposer1.com = com;
    entityComposer1.m_CasterObj = origin?.beObject;
    entityComposer1.m_EntityCreatorObj = selfEntity;
    EntityComposer entityComposer2 = entityComposer1;
    SharedPBool bCustomPoint = com.bCustomPoint;
    int num1 = bCustomPoint != null ? (bCustomPoint.Value ? 1 : 0) : 0;
    entityComposer2.m_bCustomPoint = num1 != 0;
    entityComposer1.m_PointType = com.PointType;
    EntityComposer entityComposer3 = entityComposer1;
    SharedPInt maxCount = com.maxCount;
    int num2 = maxCount != null ? maxCount.Value : 0;
    entityComposer3.m_MaxCount = num2;
    EntityComposer entityComposer4 = entityComposer1;
    SharedPBool loop = com.loop;
    int num3 = loop != null ? (loop.Value ? 1 : 0) : 0;
    entityComposer4.m_Loop = num3 != 0;
    return entityComposer1;
  }
}
