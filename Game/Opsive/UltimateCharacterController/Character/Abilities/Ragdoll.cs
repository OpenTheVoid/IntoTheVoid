// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Ragdoll
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Game;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultState("Death")]
[DefaultAllowPositionalInput(false)]
[DefaultAllowRotationalInput(false)]
public class Ragdoll : Ability
{
  [Tooltip("Should the ability start when the character dies?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_StartOnDeath = true;
  [Tooltip("Specifies the delay after the ability starts that the character should turn into a ragdoll.")]
  [HideInInspector]
  [SerializeField]
  protected float m_StartDelay;
  [Tooltip("The layer that the colliders should switch to when the ragdoll is active. This should be set to VisualEffect if other characters should not step over the currentcharacter when the ability is active.")]
  [HideInInspector]
  [SerializeField]
  protected int m_RagdollLayer = LayerManager.Character;
  [Tooltip("The layer that the colliders should switch to when the ragdoll is inactive.")]
  [HideInInspector]
  [SerializeField]
  protected int m_InactiveRagdollLayer = LayerManager.SubCharacter;
  [Tooltip("The amount of force to add to the camera. This value will be multiplied by the death force magnitude.")]
  [HideInInspector]
  [SerializeField]
  protected Vector3 m_CameraRotationalForce = new Vector3(0.0f, 0.0f, 0.75f);
  private Rigidbody[] m_Rigidbodies;
  private GameObject[] m_RigidbodyGameObjects;
  private Vector3 m_Force;
  private Vector3 m_Position;
  private bool m_FromDeath;

  public bool StartOnDeath
  {
    get => this.m_StartOnDeath;
    set => this.m_StartOnDeath = value;
  }

  public float StartDelay
  {
    get => this.m_StartDelay;
    set => this.m_StartDelay = value;
  }

  public int RagdollLayer
  {
    get => this.m_RagdollLayer;
    set => this.m_RagdollLayer = value;
  }

  public int InactiveRagdollLayer
  {
    get => this.m_InactiveRagdollLayer;
    set => this.m_InactiveRagdollLayer = value;
  }

  public Vector3 CameraRotationalForce
  {
    get => this.m_CameraRotationalForce;
    set => this.m_CameraRotationalForce = value;
  }

  [@NonSerialized]
  public Vector3 Force
  {
    get => this.m_Force;
    set => this.m_Force = value;
  }

  [@NonSerialized]
  public Vector3 Position
  {
    get => this.m_Position;
    set => this.m_Position = value;
  }

  public override bool CanStayActivatedOnDeath => true;

  public override void Awake()
  {
    base.Awake();
    Rigidbody cachedComponent = GameObjectExtensions.GetCachedComponent<Rigidbody>(this.m_GameObject);
    Rigidbody[] componentsInChildren = this.m_GameObject.GetComponentsInChildren<Rigidbody>();
    int index1 = 0;
    this.m_Rigidbodies = new Rigidbody[componentsInChildren.Length - 1];
    this.m_RigidbodyGameObjects = new GameObject[this.m_Rigidbodies.Length];
    for (int index2 = 0; index2 < componentsInChildren.Length; ++index2)
    {
      if (!((UnityEngine.Object) componentsInChildren[index2] == (UnityEngine.Object) cachedComponent))
      {
        this.m_Rigidbodies[index1] = componentsInChildren[index2];
        this.m_RigidbodyGameObjects[index1] = componentsInChildren[index2].gameObject;
        ++index1;
      }
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnWillRespawn", new Action(this.OnRespawn));
    this.EnableRagdoll(false, Vector3.zero, Vector3.zero);
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector3>((object) this.m_GameObject, "OnCameraRotationalForce", this.m_CameraRotationalForce * (this.m_FromDeath ? this.m_Force.magnitude : 1f));
    SchedulerBase.ScheduleFixed<bool, Vector3, Vector3>(this.m_StartDelay, new Action<bool, Vector3, Vector3>(this.EnableRagdoll), true, this.m_Force, this.m_Position);
    this.m_FromDeath = false;
  }

  private void EnableRagdoll(bool enable, Vector3 force, Vector3 position)
  {
    if ((UnityEngine.Object) this.m_AnimatorMonitor != (UnityEngine.Object) null)
      this.m_AnimatorMonitor.EnableAnimator(!enable);
    if (enable)
      this.m_CharacterLocomotion.ResetRotationPosition();
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
    for (int index = 0; index < this.m_Rigidbodies.Length; ++index)
    {
      this.m_Rigidbodies[index].useGravity = enable;
      this.m_Rigidbodies[index].collisionDetectionMode = enable ? CollisionDetectionMode.ContinuousSpeculative : CollisionDetectionMode.Discrete;
      this.m_Rigidbodies[index].isKinematic = !enable;
      this.m_Rigidbodies[index].constraints = enable ? RigidbodyConstraints.None : RigidbodyConstraints.FreezeAll;
      this.m_RigidbodyGameObjects[index].layer = enable ? this.m_RagdollLayer : this.m_InactiveRagdollLayer;
      if (enable)
        this.m_Rigidbodies[index].AddForceAtPosition(force, position, ForceMode.Force);
    }
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    for (int index = 0; index < this.m_CharacterLocomotion.ColliderCount; ++index)
      this.m_CharacterLocomotion.Colliders[index].enabled = !enable;
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.m_StartOnDeath || !this.Enabled)
      return;
    this.m_Force = force * 50f;
    this.m_Position = position;
    this.m_FromDeath = true;
    this.StartAbility();
  }

  private void OnRespawn()
  {
    if (!this.m_StartOnDeath || !this.Enabled)
      return;
    this.StopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    this.EnableRagdoll(false, Vector3.zero, Vector3.zero);
    base.AbilityStopped(force);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnCharacterSnapAnimator");
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnWillRespawn", new Action(this.OnRespawn));
  }
}
