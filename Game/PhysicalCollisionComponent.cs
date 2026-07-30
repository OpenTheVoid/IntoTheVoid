// Decompiled with JetBrains decompiler
// Type: PhysicalCollisionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Objects;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PhysicalCollisionComponent : EntityComponentBase
{
  public CollisionType pCollisionType;
  public SharedPBool gravityB;
  public SharedPInt quality;
  public SharedPBool bNoforce;

  public override void EditorInit()
  {
    this.pCollisionType.EditorInit();
    this.gravityB = SharedPBool.Acquire();
    this.quality = SharedPInt.Acquire();
    this.bNoforce = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.pCollisionType.SafeSetReferenceID(uid);
    this.gravityB?.SafeSetReferenceID(uid);
    this.quality?.SafeSetReferenceID(uid);
    this.bNoforce?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    PhysicalCollisionComponent collisionComponent = ReferencePool.Acquire<PhysicalCollisionComponent>();
    collisionComponent.pCollisionType = this.pCollisionType.Copy();
    collisionComponent.gravityB = this.gravityB?.Copy();
    collisionComponent.quality = this.quality?.Copy();
    collisionComponent.bNoforce = this.bNoforce?.Copy();
    return (IComponent) collisionComponent;
  }

  public override void Clear()
  {
    this.pCollisionType.Release();
    SharedPBool gravityB = this.gravityB;
    if (gravityB != null)
      ((IReference) gravityB).Release();
    SharedPInt quality = this.quality;
    if (quality != null)
      ((IReference) quality).Release();
    SharedPBool bNoforce = this.bNoforce;
    if (bNoforce == null)
      return;
    ((IReference) bNoforce).Release();
  }

  public override bool OnEnter()
  {
    this.PhysicalCollisionComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<PhysicalCollisionComponent>("PhysicalCollisionComponent_OnExit", this);
    return base.OnExit();
  }

  private void PhysicalCollisionComponentOnEnter(PhysicalCollisionComponent com)
  {
    if ((Object) com?.m_Entity?.beObject != (Object) null && (Object) com.m_EntityObj.PhysicalCollider != (Object) null)
      return;
    EntityObject mEntityObj = com.m_EntityObj;
    if ((Object) mEntityObj == (Object) null)
      return;
    CollisionType pCollisionType = com.pCollisionType;
    SharedPBool gravityB = com.gravityB;
    bool flag = gravityB != null && gravityB.Value;
    SharedPInt quality = com.quality;
    int num = quality != null ? quality.Value : 0;
    SharedPVector3 dynamicCenter = pCollisionType.dynamicCenter;
    Vector3 vector3 = dynamicCenter != null ? dynamicCenter.Value : pCollisionType.center;
    Collider collider;
    switch (pCollisionType.type)
    {
      case ColliderType.BoxCollider:
        collider = (Collider) mEntityObj.gameObject.AddComponent<BoxCollider>();
        collider.isTrigger = false;
        (collider as BoxCollider).center = vector3;
        (collider as BoxCollider).size = pCollisionType.Size;
        break;
      case ColliderType.CapsuleCollider:
        collider = (Collider) mEntityObj.gameObject.AddComponent<CapsuleCollider>();
        collider.isTrigger = false;
        (collider as CapsuleCollider).center = vector3;
        (collider as CapsuleCollider).radius = pCollisionType.radius;
        (collider as CapsuleCollider).height = pCollisionType.height.Value;
        (collider as CapsuleCollider).direction = pCollisionType.direction;
        break;
      case ColliderType.SphereCollider:
        collider = (Collider) mEntityObj.gameObject.AddComponent<SphereCollider>();
        collider.isTrigger = false;
        (collider as SphereCollider).center = vector3;
        (collider as SphereCollider).radius = pCollisionType.radius;
        break;
      default:
        return;
    }
    if (flag)
    {
      Rigidbody rigidbody = mEntityObj.gameObject.SafeAddComponent<Rigidbody>();
      rigidbody.isKinematic = false;
      rigidbody.useGravity = flag;
      rigidbody.mass = (float) num;
    }
    TrajectoryObject component = mEntityObj.gameObject.GetComponent<TrajectoryObject>();
    if ((Object) component != (Object) null)
    {
      component.ResetCollider();
      component.Mass = num == 0 ? 0.01f : (float) num;
      component.GravityMagnitude = flag ? 9.8f : 0.0f;
    }
    com.m_EntityObj.PhysicalCollider = collider;
  }
}
