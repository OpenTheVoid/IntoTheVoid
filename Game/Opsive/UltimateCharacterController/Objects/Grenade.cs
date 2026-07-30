// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.Grenade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.SurfaceSystem;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class Grenade : Destructible
{
  [Tooltip("The length of time before the grenade destructs.")]
  [SerializeField]
  protected float m_Lifespan = 5f;
  [Tooltip("A reference to the pin that is removed.")]
  [SerializeField]
  protected Transform m_Pin;
  protected ScheduledEventBase m_ScheduledDeactivation;
  private Transform m_PinParent;
  private Vector3 m_PinLocalPosition;
  private Quaternion m_PinLocalRotation;

  public float Lifespan
  {
    get => this.m_Lifespan;
    set => this.m_Lifespan = value;
  }

  public Transform Pin
  {
    get => this.m_Pin;
    set => this.m_Pin = value;
  }

  protected override void Awake()
  {
    base.Awake();
    if ((UnityEngine.Object) this.m_Pin != (UnityEngine.Object) null)
    {
      this.m_PinParent = this.m_Pin.parent;
      this.m_PinLocalPosition = this.m_Pin.localPosition;
      this.m_PinLocalRotation = this.m_Pin.localRotation;
    }
    this.InitializeComponentReferences();
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.DetachAttachPin((Transform) null);
  }

  public override void Initialize(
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
    bool originatorCollisionCheck)
  {
    this.InitializeDestructibleProperties(damageAmount, impactForce, impactForceFrames, impactLayers, impactStateName, impactStateDisableTimer, surfaceImpact);
    this.Initialize(velocity, torque, originator, originatorCollisionCheck);
  }

  public void StartCooking(GameObject originator)
  {
    this.SetOriginator(originator, Vector3.up);
    this.m_ScheduledDeactivation = SchedulerBase.Schedule(this.m_Lifespan, new Action(this.Deactivate));
  }

  public void DetachAttachPin(Transform attachTransform)
  {
    if ((UnityEngine.Object) this.m_Pin == (UnityEngine.Object) null || (UnityEngine.Object) this.m_PinParent == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) attachTransform != (UnityEngine.Object) null)
    {
      this.m_Pin.parent = attachTransform;
    }
    else
    {
      this.m_Pin.parent = this.m_PinParent;
      this.m_Pin.localPosition = this.m_PinLocalPosition;
      this.m_Pin.localRotation = this.m_PinLocalRotation;
    }
  }

  protected void Deactivate()
  {
    SchedulerBase.Cancel(this.m_ScheduledDeactivation);
    this.InitializeComponentReferences();
    int layer = this.m_GameObject.layer;
    this.m_GameObject.layer = LayerManager.IgnoreRaycast;
    this.Destruct(new RaycastHit?());
    this.m_GameObject.layer = layer;
  }
}
