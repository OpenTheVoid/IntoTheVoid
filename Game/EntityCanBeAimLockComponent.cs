// Decompiled with JetBrains decompiler
// Type: EntityCanBeAimLockComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class EntityCanBeAimLockComponent : EntityComponentBase
{
  public SharedPInt Threat;
  public SharedPBool IsOpenAimLock;

  public override void OnAwake(int uid)
  {
    this.Threat?.SafeSetReferenceID(uid);
    this.IsOpenAimLock?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityCanBeAimLockComponent aimLockComponent = ReferencePool.Acquire<EntityCanBeAimLockComponent>();
    aimLockComponent.Threat = this.Threat?.Copy();
    aimLockComponent.IsOpenAimLock = this.IsOpenAimLock?.Copy();
    return (IComponent) aimLockComponent;
  }

  public override void Clear()
  {
    SharedPInt threat = this.Threat;
    if (threat != null)
      ((IReference) threat).Release();
    SharedPBool isOpenAimLock = this.IsOpenAimLock;
    if (isOpenAimLock == null)
      return;
    ((IReference) isOpenAimLock).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Entity == null || !(bool) (Object) this.m_EntityObj)
      return false;
    if (this.IsOpenAimLock == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, "@策划 组件[EntityCanBeAimLockComponent] 配置错误");
      return false;
    }
    if (this.IsOpenAimLock.Value)
    {
      if (Singleton<EntityManager>.instance.SetEntityCanAimLock(this.m_Entity))
      {
        EntityUnit mEntity = this.m_Entity;
        SharedPInt threat = this.Threat;
        double num = threat != null ? (double) threat.Value : 0.0;
        mEntity.SetAttrValue(EntityAttr.AttrType.Threat, (float) num);
      }
    }
    else
      Singleton<EntityManager>.instance.SetEntityUnAimLock(this.m_Entity);
    return true;
  }

  public override bool OnExit() => true;
}
