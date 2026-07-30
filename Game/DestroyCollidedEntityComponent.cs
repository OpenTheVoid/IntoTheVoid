// Decompiled with JetBrains decompiler
// Type: DestroyCollidedEntityComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class DestroyCollidedEntityComponent : EntityComponentBase
{
  public DestroyCollidedEntityComponent.CollisionTiming m_Timing;
  public EntityFlag m_Flag;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    DestroyCollidedEntityComponent collidedEntityComponent = ReferencePool.Acquire<DestroyCollidedEntityComponent>();
    collidedEntityComponent.m_Timing = this.m_Timing;
    collidedEntityComponent.m_Flag = this.m_Flag;
    return (IComponent) collidedEntityComponent;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if ((this.m_Timing & DestroyCollidedEntityComponent.CollisionTiming.OnCollision) != (DestroyCollidedEntityComponent.CollisionTiming) 0)
    {
      EventParams.OnCollision onCollision;
      if (!this.m_Entity.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision))
        return false;
      foreach (CollisionInfo collisionInfo in onCollision.CollisionCache)
      {
        if (collisionInfo != null)
        {
          GameObject hitGameObject = collisionInfo.hitGameObject;
          if (!((UnityEngine.Object) hitGameObject == (UnityEngine.Object) null) && hitGameObject.TryGetBeUnit() is EntityUnit beUnit)
            this.DestroyEntity(beUnit);
        }
      }
    }
    if ((this.m_Timing & DestroyCollidedEntityComponent.CollisionTiming.OnEnter) != (DestroyCollidedEntityComponent.CollisionTiming) 0)
    {
      EventParams.OnTrigger onTrigger;
      if (!this.m_Entity.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger))
        return false;
      foreach (Collider cacheCollider in onTrigger.CacheColliders)
      {
        if (!((UnityEngine.Object) cacheCollider == (UnityEngine.Object) null) && cacheCollider.gameObject.TryGetBeUnit() is EntityUnit beUnit)
          this.DestroyEntity(beUnit);
      }
    }
    return true;
  }

  private void DestroyEntity(EntityUnit entityUnit)
  {
    if (!entityUnit.HasEntityFlag(this.m_Flag))
      return;
    entityUnit.SetDestroyed();
  }

  [Flags]
  public enum CollisionTiming : byte
  {
    OnCollision = 1,
    OnEnter = 2,
  }
}
