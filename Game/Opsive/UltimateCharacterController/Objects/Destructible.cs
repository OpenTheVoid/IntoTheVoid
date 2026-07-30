// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.Destructible
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

[RequireComponent(typeof (Rigidbody))]
public abstract class Destructible : TrajectoryObject
{
  [Tooltip("The layers that the object can stick to.")]
  [SerializeField]
  protected LayerMask m_StickyLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.Water | 1 << LayerManager.UI | 1 << LayerManager.VisualEffect | 1 << LayerManager.Overlay | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter);
  [Tooltip("Should the projectile be destroyed when it collides with another object?")]
  [SerializeField]
  protected bool m_DestroyOnCollision = true;
  [Tooltip("The amount of time after a collision that the object should be destroyed.")]
  [SerializeField]
  protected float m_DestructionDelay;
  [Tooltip("The objects which should spawn when the object is destroyed.")]
  [SerializeField]
  protected ObjectSpawnInfo[] m_SpawnedObjectsOnDestruction;
  [Tooltip("Unity event invoked when the destructable hits another object.")]
  [SerializeField]
  protected UnityFloatVector3Vector3GameObjectEvent m_OnImpactEvent;
  public bool StopParticleSystemFlag = true;
  protected float m_DamageAmount;
  protected float m_ImpactForce;
  protected int m_ImpactForceFrames;
  protected string m_ImpactStateName;
  protected float m_ImpactStateDisableTimer;
  private TrailRenderer m_TrailRenderer;
  private ParticleSystem m_ParticleSystem;
  private UltimateCharacterLocomotion m_StickyCharacterLocomotion;

  public LayerMask StickyLayers
  {
    get => this.m_StickyLayers;
    set => this.m_StickyLayers = value;
  }

  public bool DestroyOnCollision
  {
    get => this.m_DestroyOnCollision;
    set => this.m_DestroyOnCollision = value;
  }

  public float DestructionDelay
  {
    get => this.m_DestructionDelay;
    set => this.m_DestructionDelay = value;
  }

  public ObjectSpawnInfo[] SpawnedObjectsOnDestruction
  {
    get => this.m_SpawnedObjectsOnDestruction;
    set => this.m_SpawnedObjectsOnDestruction = value;
  }

  public UnityFloatVector3Vector3GameObjectEvent OnImpactEvent
  {
    get => this.m_OnImpactEvent;
    set => this.m_OnImpactEvent = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_TrailRenderer = this.GetComponent<TrailRenderer>();
    if ((UnityEngine.Object) this.m_TrailRenderer != (UnityEngine.Object) null)
      this.m_TrailRenderer.enabled = false;
    this.m_ParticleSystem = this.GetComponent<ParticleSystem>();
    if ((UnityEngine.Object) this.m_ParticleSystem != (UnityEngine.Object) null)
      this.m_ParticleSystem.Stop();
    Rigidbody component = this.GetComponent<Rigidbody>();
    component.mass = this.m_Mass;
    component.isKinematic = true;
    component.constraints = RigidbodyConstraints.FreezeAll;
    if (!this.m_DestroyOnCollision || this.m_CollisionMode == TrajectoryObject.CollisionMode.Collide)
      return;
    this.m_CollisionMode = TrajectoryObject.CollisionMode.Collide;
  }

  public virtual void Initialize(
    Vector3 velocity,
    Vector3 torque,
    float damageAmount,
    float impactForce,
    int impactForceFrames,
    LayerMask impactLayers,
    string impactStateName,
    float impactStateDisableTimer,
    SurfaceImpact surfaceImpact,
    GameObject originator,
    bool originatorCollisionCheck = true)
  {
    this.InitializeDestructibleProperties(damageAmount, impactForce, impactForceFrames, impactLayers, impactStateName, impactStateDisableTimer, surfaceImpact);
    this.Initialize(velocity, torque, originator, originatorCollisionCheck);
  }

  public void InitializeDestructibleProperties(
    float damageAmount,
    float impactForce,
    int impactForceFrames,
    LayerMask impactLayers,
    string impactStateName,
    float impactStateDisableTimer,
    SurfaceImpact surfaceImpact)
  {
    this.m_Destroyed = false;
    this.m_DamageAmount = damageAmount;
    this.m_ImpactForce = impactForce;
    this.m_ImpactForceFrames = impactForceFrames;
    this.m_ImpactLayers = impactLayers;
    this.m_ImpactStateName = impactStateName;
    this.m_ImpactStateDisableTimer = impactStateDisableTimer;
    if ((UnityEngine.Object) this.m_SurfaceImpact == (UnityEngine.Object) null)
      this.m_SurfaceImpact = surfaceImpact;
    if ((UnityEngine.Object) this.m_TrailRenderer != (UnityEngine.Object) null)
    {
      this.m_TrailRenderer.Clear();
      this.m_TrailRenderer.enabled = true;
    }
    if ((UnityEngine.Object) this.m_ParticleSystem != (UnityEngine.Object) null)
      this.m_ParticleSystem.Play();
    if ((UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
      this.m_Collider.enabled = false;
    if ((UnityEngine.Object) this.m_StickyCharacterLocomotion != (UnityEngine.Object) null)
    {
      this.m_StickyCharacterLocomotion.RemoveIgnoredCollider(this.m_Collider);
      this.m_StickyCharacterLocomotion = (UltimateCharacterLocomotion) null;
    }
    this.StopParticleSystemFlag = true;
  }

  protected override void OnCollision(RaycastHit? hit)
  {
    bool flag = false;
    if (this.m_CollisionMode == TrajectoryObject.CollisionMode.Collide && hit.HasValue && hit.HasValue)
    {
      Vector3 vector3 = (UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null ? this.m_Collider.ClosestPoint(hit.Value.point) : hit.Value.point;
      this.m_Transform.position += hit.Value.point - vector3;
      if (MathUtility.IsUniform(hit.Value.transform.localScale))
      {
        if (MathUtility.InLayerMask(hit.Value.transform.gameObject.layer, (int) this.m_StickyLayers))
        {
          this.m_Transform.parent = hit.Value.transform;
          this.m_StickyCharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(hit.Value.transform.gameObject);
          if ((UnityEngine.Object) this.m_StickyCharacterLocomotion != (UnityEngine.Object) null && (UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
            this.m_StickyCharacterLocomotion.AddIgnoredCollider(this.m_Collider);
          this.m_StickyCharacterLocomotion = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(hit.Value.transform.gameObject);
          if ((UnityEngine.Object) this.m_StickyCharacterLocomotion != (UnityEngine.Object) null && (UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
            this.m_StickyCharacterLocomotion.AddIgnoredCollider(this.m_Collider);
        }
        else
          flag = true;
      }
    }
    if ((UnityEngine.Object) this.m_TrailRenderer != (UnityEngine.Object) null)
      this.m_TrailRenderer.enabled = false;
    if ((UnityEngine.Object) this.m_ParticleSystem != (UnityEngine.Object) null && this.StopParticleSystemFlag)
      SchedulerBase.ScheduleFixed(Time.fixedDeltaTime - 0.01f, new Action(this.StopParticleSystem));
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
      this.InitializeComponentReferences();
    if (!hit.HasValue && this.m_ColliderHit != null && this.m_ColliderHit.Length != 0)
    {
      for (int index = 0; index < this.m_ColliderHit.Length; ++index)
      {
        Collider collider = this.m_ColliderHit[index];
        if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
          Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider, Vector3, Vector3>((object) this.gameObject, "OnEntityCollision", collider, collider.transform.position, this.m_Velocity.normalized * this.m_ImpactForce);
      }
    }
    if (hit.HasValue && hit.HasValue)
    {
      RaycastHit raycastHit = hit.Value;
      GameObject gameObject = raycastHit.collider.gameObject;
      float damageAmount = this.m_DamageAmount;
      ShieldCollider cachedComponent;
      if ((UnityEngine.Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<ShieldCollider>(gameObject)) != (UnityEngine.Object) null)
        cachedComponent.Shield.Damage((object) this, damageAmount);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider, Vector3, Vector3>((object) this.gameObject, "OnEntityCollision", raycastHit.collider, raycastHit.point, this.m_Velocity.normalized * this.m_ImpactForce);
      if (!string.IsNullOrEmpty(this.m_ImpactStateName))
      {
        StateManager.SetState(gameObject, this.m_ImpactStateName, true);
        if ((double) this.m_ImpactStateDisableTimer != -1.0)
          StateManager.DeactivateStateTimer(gameObject, this.m_ImpactStateName, this.m_ImpactStateDisableTimer);
      }
    }
    if (!(this.m_DestroyOnCollision | flag))
      return;
    SchedulerBase.ScheduleFixed<RaycastHit?>(this.m_DestructionDelay, new Action<RaycastHit?>(this.Destruct), hit);
  }

  protected void Destruct(RaycastHit? hit)
  {
    if (this.m_Destroyed)
      return;
    RaycastHit raycastHit;
    Vector3 vector3_1;
    if (!hit.HasValue || !hit.HasValue)
    {
      vector3_1 = this.m_Transform.position;
    }
    else
    {
      raycastHit = hit.Value;
      vector3_1 = raycastHit.point;
    }
    Vector3 hitPosition = vector3_1;
    Vector3 vector3_2;
    if (!hit.HasValue || !hit.HasValue)
    {
      vector3_2 = this.m_Transform.up;
    }
    else
    {
      raycastHit = hit.Value;
      vector3_2 = raycastHit.normal;
    }
    Vector3 hitNormal = vector3_2;
    this.Destruct(hitPosition, hitNormal);
  }

  public void Destruct(Vector3 hitPosition, Vector3 hitNormal)
  {
    if (this.m_SpawnedObjectsOnDestruction == null)
      return;
    for (int index = 0; index < this.m_SpawnedObjectsOnDestruction.Length; ++index)
    {
      if (this.m_SpawnedObjectsOnDestruction[index] != null)
      {
        GameObject gameObject = this.m_SpawnedObjectsOnDestruction[index].Instantiate(hitPosition, hitNormal, this.m_NormalizedGravity);
        if (!((UnityEngine.Object) gameObject == (UnityEngine.Object) null))
        {
          Explosion cachedComponent = GameObjectExtensions.GetCachedComponent<Explosion>(gameObject);
          if ((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null)
            cachedComponent.Explode(this.m_DamageAmount, this.m_ImpactForce, this.m_ImpactForceFrames, this.m_Originator);
        }
      }
    }
    if ((UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
      this.m_Collider.enabled = false;
    this.m_Destroyed = true;
    ObjectPoolBase.Destroy(this.m_GameObject);
  }

  protected void StopParticleSystem() => this.m_ParticleSystem.Stop();

  public override void OnDisable()
  {
    base.OnDisable();
    if (!this.m_DestroyOnCollision || !((UnityEngine.Object) this.m_StickyCharacterLocomotion != (UnityEngine.Object) null))
      return;
    this.m_StickyCharacterLocomotion.RemoveIgnoredCollider(this.m_Collider);
    this.m_StickyCharacterLocomotion = (UltimateCharacterLocomotion) null;
  }
}
