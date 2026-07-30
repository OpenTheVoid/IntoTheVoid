// Decompiled with JetBrains decompiler
// Type: PolygonTriggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PolygonTriggerComponent : EntityComponentBase
{
  public CollisionTypeList pCollisionList;

  public override void OnAwake(int uid) => this.pCollisionList.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    PolygonTriggerComponent triggerComponent = ReferencePool.Acquire<PolygonTriggerComponent>();
    triggerComponent.pCollisionList = this.pCollisionList.Copy();
    return (IComponent) triggerComponent;
  }

  public override void Clear() => this.pCollisionList.Release();

  public override bool OnEnter()
  {
    this.TriggerComponentOnEnter();
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();

  private void TriggerComponentOnEnter()
  {
    if (this.m_Entity.initPolygonCollider)
      return;
    EntityObject mEntityObj = this.m_EntityObj;
    for (int index = 0; index < this.pCollisionList.list.Length; ++index)
    {
      CollisionType collisionType = this.pCollisionList.list[index];
      SharedPVector3 dynamicCenter = collisionType.dynamicCenter;
      Vector3 vector3 = dynamicCenter != null ? dynamicCenter.Value : collisionType.center;
      switch (collisionType.type)
      {
        case ColliderType.BoxCollider:
          BoxCollider boxCollider = mEntityObj.gameObject.AddComponent<BoxCollider>();
          boxCollider.isTrigger = true;
          boxCollider.center = vector3;
          boxCollider.size = collisionType.Size;
          break;
        case ColliderType.CapsuleCollider:
          CapsuleCollider capsuleCollider = mEntityObj.gameObject.AddComponent<CapsuleCollider>();
          capsuleCollider.isTrigger = true;
          capsuleCollider.center = vector3;
          capsuleCollider.radius = collisionType.radius;
          capsuleCollider.height = collisionType.height.Value;
          capsuleCollider.direction = collisionType.direction;
          break;
        case ColliderType.SphereCollider:
          SphereCollider sphereCollider = mEntityObj.gameObject.AddComponent<SphereCollider>();
          sphereCollider.isTrigger = true;
          sphereCollider.center = vector3;
          sphereCollider.radius = collisionType.radius;
          break;
        default:
          return;
      }
    }
    this.m_Entity.initPolygonCollider = true;
  }
}
