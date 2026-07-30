// Decompiled with JetBrains decompiler
// Type: TriggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class TriggerComponent : EntityComponentBase
{
  public CollisionType pCollisionType;
  public SharedPBool ForceUpdate;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (TriggerComponent));

  public override void EditorInit()
  {
    this.ForceUpdate = SharedPBool.Acquire();
    this.pCollisionType.EditorInit();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter((BaseUnit) this.m_Entity);
    return base.OnEnter();
  }

  public override void OnEnter(BaseUnit context)
  {
    if (!(context is EntityUnit entity))
      return;
    using (TriggerComponent.s_PreparePerfMarker.Auto())
      this.TriggerComponentOnEnter(entity, this);
  }

  public override bool OnExit() => base.OnExit();

  private void TriggerComponentOnEnter(EntityUnit entity, TriggerComponent com)
  {
    int uid = entity.UID;
    if ((Object) entity.beObject == (Object) null)
      return;
    if ((Object) entity.beObject.TriggerCollider != (Object) null)
    {
      if (this.ForceUpdate == null || !this.ForceUpdate.GetValue(uid))
        return;
      Object.DestroyImmediate((Object) entity.beObject.TriggerCollider);
    }
    EntityObject beObject = entity.beObject;
    CollisionType pCollisionType = com.pCollisionType;
    Vector3 center = pCollisionType.GetCenter(uid);
    Collider collider;
    switch (pCollisionType.type)
    {
      case ColliderType.BoxCollider:
        collider = (Collider) beObject.gameObject.SafeAddComponent<BoxCollider>();
        collider.enabled = true;
        collider.isTrigger = true;
        (collider as BoxCollider).center = center;
        (collider as BoxCollider).size = pCollisionType.GetSize(uid);
        break;
      case ColliderType.CapsuleCollider:
        collider = (Collider) beObject.gameObject.SafeAddComponent<CapsuleCollider>();
        collider.enabled = true;
        collider.isTrigger = true;
        (collider as CapsuleCollider).center = center;
        (collider as CapsuleCollider).radius = pCollisionType.GetRadius(uid);
        (collider as CapsuleCollider).height = pCollisionType.GetHeight(uid);
        (collider as CapsuleCollider).direction = pCollisionType.direction;
        break;
      case ColliderType.SphereCollider:
        collider = (Collider) beObject.gameObject.SafeAddComponent<SphereCollider>();
        collider.enabled = true;
        collider.isTrigger = true;
        (collider as SphereCollider).center = center;
        (collider as SphereCollider).radius = pCollisionType.GetRadius(uid);
        break;
      default:
        return;
    }
    entity.beObject.TriggerCollider = collider;
  }
}
