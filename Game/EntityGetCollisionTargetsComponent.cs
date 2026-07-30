// Decompiled with JetBrains decompiler
// Type: EntityGetCollisionTargetsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class EntityGetCollisionTargetsComponent : EntityComponentBase
{
  public SharedPBeUnitList R_CollisionTargets;

  public override void OnAwake(int uid) => this.R_CollisionTargets?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    EntityGetCollisionTargetsComponent targetsComponent = ReferencePool.Acquire<EntityGetCollisionTargetsComponent>();
    targetsComponent.R_CollisionTargets = this.R_CollisionTargets?.Copy();
    return (IComponent) targetsComponent;
  }

  public override void Clear()
  {
    SharedPBeUnitList collisionTargets = this.R_CollisionTargets;
    if (collisionTargets == null)
      return;
    ((IReference) collisionTargets).Release();
  }

  public override bool OnEnter()
  {
    this.EntityGetCollisionTargetsComponent_OnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();

  private void EntityGetCollisionTargetsComponent_OnEnter(EntityGetCollisionTargetsComponent com)
  {
    EventParams.OnCollision onCollision;
    if (!this.m_Entity.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision))
      return;
    List<BeUnit> beUnitList = new List<BeUnit>();
    foreach (CollisionInfo collisionInfo in onCollision.CollisionCache)
    {
      BeUnit beUnit = collisionInfo.hitGameObject.TryGetBeUnit();
      beUnitList.Add(beUnit);
    }
    com.R_CollisionTargets?.SetValue(beUnitList);
  }
}
