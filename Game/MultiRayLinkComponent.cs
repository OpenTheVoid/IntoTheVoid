// Decompiled with JetBrains decompiler
// Type: MultiRayLinkComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class MultiRayLinkComponent : CommonComponentBase
{
  public SharedPBool m_SetStartUnit;
  public SharedPVector3 m_StartPosOffset;
  public SharedPBeUnit m_StartUnit;
  public TPSData.PointType m_StartPointType;
  public SharedPBeUnitList m_NodeUnitList;
  public TPSData.PointType m_PointType;
  public MutliRayType m_MutliRayType;
  public RayLinkType m_RayLinkType;
  public SharedPInt m_LineEffectId;
  public SharedPVector2 m_LinkEffectScale;
  public SharedPInt m_NodeEffectId;
  public SharedPVector3 m_NodeEffectDirection;
  public SharedPVector3 m_NodeEffectScale;
  public SharedPFloat m_NodeEffectLifeTime;
  public SharedPFloat m_LifeTime;
  public SharedPFloat m_RefreshUnitIntervalTime;
  public SharedPBool m_RefreshSnapshot;
  public SharedPFloat m_MultipleDamage;
  public SingleDamageComponent SingleDamage;
  public CommonBeUnitAddBaseAttrComponent AttrComponent;
  public SharedPBool m_StartUnitInflictDmg;
  public SharedPFloat m_DmgInterval;
  public SharedPBool m_RepeatNodeEffect;
  public SharedPBool m_ShowBolt;
  public SharedPInt m_BoltGenerations;
  public SharedPFloat m_BoltDuration;
  public SharedPFloat m_BoltChaosFactor;
  public MyLayerMask m_RayCollisionLayer;
  public SharedPBool m_FinalPosWithOutRaycast;
  public ILaserTrigger m_LaserTrigger;
  public MultiRayLinkComponent.NodeType nodeType;
  public SharedPVector3 m_RayCollisionRadius;
  private List<IRayLinkData> linkDataList;

  public override void EditorInit()
  {
    this.m_NodeUnitList = SharedPBeUnitList.Acquire();
    this.m_LifeTime = SharedPFloat.Acquire();
    this.m_LineEffectId = SharedPInt.Acquire();
    this.m_NodeEffectId = SharedPInt.Acquire();
    this.m_LinkEffectScale = SharedPVector2.Acquire();
    this.m_NodeEffectScale = SharedPVector3.Acquire();
    this.m_NodeEffectDirection = SharedPVector3.Acquire();
    this.m_StartUnit = SharedPBeUnit.Acquire();
    this.m_SetStartUnit = SharedPBool.Acquire();
    this.m_StartPosOffset = SharedPVector3.Acquire();
    this.m_StartUnitInflictDmg = SharedPBool.EditorAcquire();
    this.m_DmgInterval = SharedPFloat.EditorAcquire(1000f);
    this.m_RepeatNodeEffect = SharedPBool.Acquire();
    this.m_NodeEffectLifeTime = SharedPFloat.Acquire();
    this.m_RefreshUnitIntervalTime = SharedPFloat.Acquire();
    this.m_BoltGenerations = SharedPInt.Acquire();
    this.m_BoltDuration = SharedPFloat.Acquire();
    this.m_BoltChaosFactor = SharedPFloat.Acquire();
    this.m_ShowBolt = SharedPBool.Acquire();
    this.m_RefreshSnapshot = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_NodeUnitList?.SafeSetReferenceID(uid);
    this.m_LifeTime?.SafeSetReferenceID(uid);
    this.m_LineEffectId?.SafeSetReferenceID(uid);
    this.m_NodeEffectId?.SafeSetReferenceID(uid);
    this.m_LinkEffectScale?.SafeSetReferenceID(uid);
    this.m_NodeEffectScale?.SafeSetReferenceID(uid);
    this.m_NodeEffectDirection?.SafeSetReferenceID(uid);
    this.m_StartUnit?.SafeSetReferenceID(uid);
    this.m_SetStartUnit?.SafeSetReferenceID(uid);
    this.m_StartPosOffset?.SafeSetReferenceID(uid);
    this.m_StartUnitInflictDmg?.SafeSetReferenceID(uid);
    this.m_DmgInterval?.SafeSetReferenceID(uid);
    this.m_RepeatNodeEffect?.SafeSetReferenceID(uid);
    this.m_NodeEffectLifeTime?.SafeSetReferenceID(uid);
    this.m_RefreshUnitIntervalTime?.SafeSetReferenceID(uid);
    this.m_BoltGenerations?.SafeSetReferenceID(uid);
    this.m_BoltDuration?.SafeSetReferenceID(uid);
    this.m_BoltChaosFactor?.SafeSetReferenceID(uid);
    this.m_ShowBolt?.SafeSetReferenceID(uid);
    this.m_RefreshSnapshot?.SafeSetReferenceID(uid);
    this.m_FinalPosWithOutRaycast?.SafeSetReferenceID(uid);
    this.m_LaserTrigger?.SafeSetReferenceID(uid);
    this.m_RayCollisionRadius?.SafeSetReferenceID(uid);
    this.m_MultipleDamage?.SafeSetReferenceID(uid);
    if (this.SingleDamage != null)
    {
      this.SingleDamage.UID = uid;
      this.SingleDamage.Type = ComponentType.Entity;
      this.SingleDamage.OwnerExcelID = this.OwnerExcelID;
      this.SingleDamage.OnAwake(uid);
    }
    if (this.AttrComponent == null)
      return;
    this.AttrComponent.UID = uid;
    this.AttrComponent.Type = ComponentType.Entity;
    this.AttrComponent.OwnerExcelID = this.OwnerExcelID;
    this.AttrComponent.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    MultiRayLinkComponent rayLinkComponent = ReferencePool.Acquire<MultiRayLinkComponent>();
    rayLinkComponent.m_LifeTime = this.m_LifeTime?.Copy();
    rayLinkComponent.m_LineEffectId = this.m_LineEffectId?.Copy();
    rayLinkComponent.m_NodeEffectId = this.m_NodeEffectId?.Copy();
    rayLinkComponent.m_NodeUnitList = this.m_NodeUnitList?.Copy();
    rayLinkComponent.m_LinkEffectScale = this.m_LinkEffectScale?.Copy();
    rayLinkComponent.m_NodeEffectScale = this.m_NodeEffectScale?.Copy();
    rayLinkComponent.m_NodeEffectDirection = this.m_NodeEffectDirection?.Copy();
    rayLinkComponent.m_SetStartUnit = this.m_SetStartUnit?.Copy();
    rayLinkComponent.m_StartPosOffset = this.m_StartPosOffset?.Copy();
    rayLinkComponent.m_StartUnit = this.m_StartUnit?.Copy();
    rayLinkComponent.m_StartUnitInflictDmg = this.m_StartUnitInflictDmg?.Copy();
    rayLinkComponent.m_DmgInterval = this.m_DmgInterval?.Copy();
    rayLinkComponent.m_RepeatNodeEffect = this.m_RepeatNodeEffect?.Copy();
    rayLinkComponent.m_NodeEffectLifeTime = this.m_NodeEffectLifeTime?.Copy();
    rayLinkComponent.m_RefreshUnitIntervalTime = this.m_RefreshUnitIntervalTime?.Copy();
    rayLinkComponent.m_PointType = this.m_PointType;
    rayLinkComponent.m_MutliRayType = this.m_MutliRayType;
    rayLinkComponent.m_RayLinkType = this.m_RayLinkType;
    rayLinkComponent.m_StartPointType = this.m_StartPointType;
    rayLinkComponent.SingleDamage = (SingleDamageComponent) this.SingleDamage?.Copy();
    rayLinkComponent.AttrComponent = (CommonBeUnitAddBaseAttrComponent) this.AttrComponent?.Copy();
    rayLinkComponent.m_BoltGenerations = this.m_BoltGenerations?.Copy();
    rayLinkComponent.m_BoltDuration = this.m_BoltDuration?.Copy();
    rayLinkComponent.m_BoltChaosFactor = this.m_BoltChaosFactor?.Copy();
    rayLinkComponent.m_ShowBolt = this.m_ShowBolt?.Copy();
    rayLinkComponent.m_RefreshSnapshot = this.m_RefreshSnapshot?.Copy();
    rayLinkComponent.m_RayCollisionLayer = this.m_RayCollisionLayer;
    rayLinkComponent.m_FinalPosWithOutRaycast = this.m_FinalPosWithOutRaycast?.Copy();
    rayLinkComponent.m_LaserTrigger = this.m_LaserTrigger?.Copy();
    rayLinkComponent.m_RayCollisionRadius = this.m_RayCollisionRadius?.Copy();
    rayLinkComponent.m_MultipleDamage = this.m_MultipleDamage?.Copy();
    rayLinkComponent.nodeType = this.nodeType;
    return (IComponent) rayLinkComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList nodeUnitList = this.m_NodeUnitList;
    if (nodeUnitList != null)
      ((IReference) nodeUnitList).Release();
    SharedPInt nodeEffectId = this.m_NodeEffectId;
    if (nodeEffectId != null)
      ((IReference) nodeEffectId).Release();
    SharedPInt lineEffectId = this.m_LineEffectId;
    if (lineEffectId != null)
      ((IReference) lineEffectId).Release();
    SharedPFloat lifeTime = this.m_LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPVector2 linkEffectScale = this.m_LinkEffectScale;
    if (linkEffectScale != null)
      ((IReference) linkEffectScale).Release();
    SharedPVector3 nodeEffectScale = this.m_NodeEffectScale;
    if (nodeEffectScale != null)
      ((IReference) nodeEffectScale).Release();
    SharedPVector3 nodeEffectDirection = this.m_NodeEffectDirection;
    if (nodeEffectDirection != null)
      ((IReference) nodeEffectDirection).Release();
    SharedPBeUnit startUnit = this.m_StartUnit;
    if (startUnit != null)
      ((IReference) startUnit).Release();
    SharedPBool setStartUnit = this.m_SetStartUnit;
    if (setStartUnit != null)
      ((IReference) setStartUnit).Release();
    SharedPVector3 startPosOffset = this.m_StartPosOffset;
    if (startPosOffset != null)
      ((IReference) startPosOffset).Release();
    SingleDamageComponent singleDamage = this.SingleDamage;
    if (singleDamage != null)
      ((IReference) singleDamage).Release();
    this.AttrComponent?.Release();
    SharedPBool startUnitInflictDmg = this.m_StartUnitInflictDmg;
    if (startUnitInflictDmg != null)
      ((IReference) startUnitInflictDmg).Release();
    SharedPFloat dmgInterval = this.m_DmgInterval;
    if (dmgInterval != null)
      ((IReference) dmgInterval).Release();
    SharedPBool repeatNodeEffect = this.m_RepeatNodeEffect;
    if (repeatNodeEffect != null)
      ((IReference) repeatNodeEffect).Release();
    SharedPFloat nodeEffectLifeTime = this.m_NodeEffectLifeTime;
    if (nodeEffectLifeTime != null)
      ((IReference) nodeEffectLifeTime).Release();
    SharedPFloat unitIntervalTime = this.m_RefreshUnitIntervalTime;
    if (unitIntervalTime != null)
      ((IReference) unitIntervalTime).Release();
    SharedPInt boltGenerations = this.m_BoltGenerations;
    if (boltGenerations != null)
      ((IReference) boltGenerations).Release();
    SharedPFloat boltDuration = this.m_BoltDuration;
    if (boltDuration != null)
      ((IReference) boltDuration).Release();
    SharedPFloat boltChaosFactor = this.m_BoltChaosFactor;
    if (boltChaosFactor != null)
      ((IReference) boltChaosFactor).Release();
    SharedPBool showBolt = this.m_ShowBolt;
    if (showBolt != null)
      ((IReference) showBolt).Release();
    SharedPBool refreshSnapshot = this.m_RefreshSnapshot;
    if (refreshSnapshot != null)
      ((IReference) refreshSnapshot).Release();
    SharedPBool posWithOutRaycast = this.m_FinalPosWithOutRaycast;
    if (posWithOutRaycast != null)
      ((IReference) posWithOutRaycast).Release();
    ILaserTrigger laserTrigger = this.m_LaserTrigger;
    if (laserTrigger != null)
      ((IReference) laserTrigger).Release();
    SharedPVector3 rayCollisionRadius = this.m_RayCollisionRadius;
    if (rayCollisionRadius != null)
      ((IReference) rayCollisionRadius).Release();
    SharedPFloat multipleDamage = this.m_MultipleDamage;
    if (multipleDamage == null)
      return;
    ((IReference) multipleDamage).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt nodeEffectId = this.m_NodeEffectId;
    if (nodeEffectId == null || nodeEffectId.Value <= 0)
      return false;
    SharedPInt lineEffectId = this.m_LineEffectId;
    if (lineEffectId == null || lineEffectId.Value <= 0)
    {
      LogManager.LogError($"ownerID{this.OwnerExcelID} 射线多连接 m_LineEffectId <= 0");
      return false;
    }
    if (this.linkDataList == null)
      this.linkDataList = new List<IRayLinkData>();
    IRayLinkData rayLinkData = this.m_MutliRayType == MutliRayType.LineLink ? (IRayLinkData) new LineLinkData() : (IRayLinkData) new TreeLinkData();
    this.linkDataList.Add(rayLinkData);
    rayLinkData.OnEnter(this);
    return true;
  }

  public override bool OnExit()
  {
    if (!LinqExtensions.IsNullOrEmpty<IRayLinkData>((IList<IRayLinkData>) this.linkDataList))
    {
      foreach (IRayLinkData linkData in this.linkDataList)
        linkData?.OnExit();
    }
    this.linkDataList = (List<IRayLinkData>) null;
    return true;
  }

  public enum NodeType
  {
    None,
    StartNode,
    EndNode,
    StartAndEndNode,
  }
}
