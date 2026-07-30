// Decompiled with JetBrains decompiler
// Type: MultiObjectRayLinkComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class MultiObjectRayLinkComponent : EntityComponentBase
{
  public SharedPBool m_SetStartObj;
  public SharedPVector3 m_StartPosOffset;
  public SharedPGameObject m_StartObj;
  public SharedPGameObjectList m_NodeObjList;
  public MutliRayType m_MutliRayType;
  public RayLinkType m_RayLinkType;
  public SharedPInt m_LineEffectId;
  public SharedPVector2 m_LinkEffectScale;
  public SharedPInt m_NodeEffectId;
  public SharedPVector3 m_NodeEffectScale;
  public SharedPFloat m_NodeEffectLifeTime;
  public SharedPFloat m_LifeTime;
  public SharedPFloat m_RefreshUnitIntervalTime;
  public SharedPBool m_RefreshSnapshot;
  public SharedPFloat m_MultipleDamage;
  public SingleDamageComponent SingleDamage;
  public SharedPBool m_StartUnitInflictDmg;
  public SharedPFloat m_DmgInterval;
  public SharedPBool m_RepeatNodeEffect;
  public SharedPBool m_ShowBolt;
  public SharedPInt m_BoltGenerations;
  public SharedPFloat m_BoltDuration;
  public SharedPFloat m_BoltChaosFactor;
  public CommonBeUnitAddBaseAttrComponent AttrComponent;
  private IObjectRayLinkData linkData;

  public override void EditorInit()
  {
    this.m_NodeObjList = SharedPGameObjectList.Acquire();
    this.m_LifeTime = SharedPFloat.Acquire();
    this.m_LineEffectId = SharedPInt.Acquire();
    this.m_NodeEffectId = SharedPInt.Acquire();
    this.m_LinkEffectScale = SharedPVector2.Acquire();
    this.m_NodeEffectScale = SharedPVector3.Acquire();
    this.m_StartObj = SharedPGameObject.Acquire();
    this.m_SetStartObj = SharedPBool.Acquire();
    this.m_StartPosOffset = SharedPVector3.Acquire();
    this.m_StartUnitInflictDmg = SharedPBool.Acquire();
    this.m_DmgInterval = SharedPFloat.Acquire();
    this.m_RepeatNodeEffect = SharedPBool.Acquire();
    this.m_NodeEffectLifeTime = SharedPFloat.Acquire();
    this.m_RefreshUnitIntervalTime = SharedPFloat.Acquire();
    this.m_BoltGenerations = SharedPInt.Acquire();
    this.m_BoltDuration = SharedPFloat.Acquire();
    this.m_BoltChaosFactor = SharedPFloat.Acquire();
    this.m_ShowBolt = SharedPBool.Acquire();
    this.m_DmgInterval.Value = 1000f;
    this.m_StartUnitInflictDmg.Value = false;
    this.m_RefreshSnapshot = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_LifeTime?.SafeSetReferenceID(uid);
    this.m_NodeObjList?.SafeSetReferenceID(uid);
    this.m_NodeEffectId?.SafeSetReferenceID(uid);
    this.m_LineEffectId?.SafeSetReferenceID(uid);
    this.m_LinkEffectScale?.SafeSetReferenceID(uid);
    this.m_NodeEffectScale?.SafeSetReferenceID(uid);
    this.m_StartObj?.SafeSetReferenceID(uid);
    this.m_SetStartObj?.SafeSetReferenceID(uid);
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
    this.m_MultipleDamage?.SafeSetReferenceID(uid);
    if (this.SingleDamage != null)
    {
      this.SingleDamage.UID = uid;
      this.SingleDamage.Type = this.Type;
      this.SingleDamage.OwnerExcelID = this.OwnerExcelID;
      this.SingleDamage.OnAwake(uid);
    }
    if (this.AttrComponent == null)
      return;
    this.AttrComponent.UID = uid;
    this.AttrComponent.Type = this.Type;
    this.AttrComponent.OwnerExcelID = this.OwnerExcelID;
    this.AttrComponent.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    MultiObjectRayLinkComponent rayLinkComponent = ReferencePool.Acquire<MultiObjectRayLinkComponent>();
    rayLinkComponent.m_LifeTime = this.m_LifeTime?.Copy();
    rayLinkComponent.m_LineEffectId = this.m_LineEffectId?.Copy();
    rayLinkComponent.m_NodeEffectId = this.m_NodeEffectId?.Copy();
    rayLinkComponent.m_NodeObjList = this.m_NodeObjList?.Copy();
    rayLinkComponent.m_LinkEffectScale = this.m_LinkEffectScale?.Copy();
    rayLinkComponent.m_NodeEffectScale = this.m_NodeEffectScale?.Copy();
    rayLinkComponent.m_SetStartObj = this.m_SetStartObj?.Copy();
    rayLinkComponent.m_StartPosOffset = this.m_StartPosOffset?.Copy();
    rayLinkComponent.m_StartObj = this.m_StartObj?.Copy();
    rayLinkComponent.m_StartUnitInflictDmg = this.m_StartUnitInflictDmg?.Copy();
    rayLinkComponent.m_DmgInterval = this.m_DmgInterval?.Copy();
    rayLinkComponent.m_RepeatNodeEffect = this.m_RepeatNodeEffect?.Copy();
    rayLinkComponent.m_NodeEffectLifeTime = this.m_NodeEffectLifeTime?.Copy();
    rayLinkComponent.m_RefreshUnitIntervalTime = this.m_RefreshUnitIntervalTime?.Copy();
    rayLinkComponent.m_MutliRayType = this.m_MutliRayType;
    rayLinkComponent.m_RayLinkType = this.m_RayLinkType;
    rayLinkComponent.SingleDamage = (SingleDamageComponent) this.SingleDamage?.Copy();
    rayLinkComponent.m_BoltGenerations = this.m_BoltGenerations?.Copy();
    rayLinkComponent.m_BoltDuration = this.m_BoltDuration?.Copy();
    rayLinkComponent.m_BoltChaosFactor = this.m_BoltChaosFactor?.Copy();
    rayLinkComponent.m_ShowBolt = this.m_ShowBolt?.Copy();
    rayLinkComponent.m_RefreshSnapshot = this.m_RefreshSnapshot?.Copy();
    rayLinkComponent.m_MultipleDamage = this.m_MultipleDamage?.Copy();
    rayLinkComponent.AttrComponent = (CommonBeUnitAddBaseAttrComponent) this.AttrComponent?.Copy();
    return (IComponent) rayLinkComponent;
  }

  public override void Clear()
  {
    SharedPGameObjectList nodeObjList = this.m_NodeObjList;
    if (nodeObjList != null)
      ((IReference) nodeObjList).Release();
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
    SharedPBool setStartObj = this.m_SetStartObj;
    if (setStartObj != null)
      ((IReference) setStartObj).Release();
    SharedPGameObject startObj = this.m_StartObj;
    if (startObj != null)
      ((IReference) startObj).Release();
    SharedPVector3 startPosOffset = this.m_StartPosOffset;
    if (startPosOffset != null)
      ((IReference) startPosOffset).Release();
    SingleDamageComponent singleDamage = this.SingleDamage;
    if (singleDamage != null)
      ((IReference) singleDamage).Release();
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
    this.AttrComponent?.Release();
    SharedPBool refreshSnapshot = this.m_RefreshSnapshot;
    if (refreshSnapshot != null)
      ((IReference) refreshSnapshot).Release();
    SharedPFloat multipleDamage = this.m_MultipleDamage;
    if (multipleDamage == null)
      return;
    ((IReference) multipleDamage).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_NodeEffectId == null || this.m_NodeEffectId.Value <= 0)
    {
      LogManager.LogError("射线多连接 m_NodeEffectId <=0");
      return false;
    }
    if (this.m_LineEffectId == null || this.m_LineEffectId.Value <= 0)
    {
      LogManager.LogError("射线多连接 m_LineEffectId <=0");
      return false;
    }
    if (this.linkData == null)
    {
      this.linkData = this.m_MutliRayType == MutliRayType.LineLink ? (IObjectRayLinkData) new ObjectLineLinkData() : (IObjectRayLinkData) new ObjectTreeLinkData();
      this.linkData.OnEnter(this);
    }
    else
    {
      this.linkData?.OnExit();
      this.linkData = (IObjectRayLinkData) null;
      this.linkData = this.m_MutliRayType == MutliRayType.LineLink ? (IObjectRayLinkData) new ObjectLineLinkData() : (IObjectRayLinkData) new ObjectTreeLinkData();
      this.linkData.OnEnter(this);
    }
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.linkData?.OnExit();
    this.linkData = (IObjectRayLinkData) null;
    this.m_NodeObjList.Value?.Clear();
    return base.OnExit();
  }
}
