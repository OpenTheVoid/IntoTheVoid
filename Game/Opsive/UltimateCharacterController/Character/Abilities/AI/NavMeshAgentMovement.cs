// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.AI.NavMeshAgentMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.AI;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.AI;

[RequireComponent(typeof (NavMeshAgent))]
public class NavMeshAgentMovement : PathfindingMovement
{
  [Tooltip("The agent has arrived at the destination when the remaining distance is less than the arrived distance.")]
  [SerializeField]
  protected float m_ArrivedDistance = 0.2f;
  private NavMeshAgent m_NavMeshAgent;
  private Jump m_JumpAbility;
  private Fall m_FallAbility;
  private bool m_PrevEnabled = true;
  private Vector2 m_InputVector;
  private Vector3 m_DeltaRotation;
  private bool m_UpdateRotation;
  private int m_LastPathPendingFrame;
  private int m_NavMeshJumpArea;

  public float ArrivedDistance
  {
    get => this.m_ArrivedDistance;
    set => this.m_ArrivedDistance = value;
  }

  public override Vector2 InputVector => this.m_InputVector;

  public override Vector3 DeltaRotation => this.m_DeltaRotation;

  public override bool Enabled
  {
    set
    {
      base.Enabled = value;
      if (!Application.isPlaying)
        return;
      ((Behaviour) this.m_NavMeshAgent).enabled = value;
    }
  }

  public override void Awake()
  {
    base.Awake();
    this.m_NavMeshAgent = this.GetComponent<NavMeshAgent>();
    this.m_NavMeshAgent.autoTraverseOffMeshLink = false;
    this.m_NavMeshAgent.updatePosition = false;
    this.m_LastPathPendingFrame = int.MinValue;
    this.m_NavMeshJumpArea = NavMesh.GetAreaFromName("Jump");
    this.m_JumpAbility = this.m_CharacterLocomotion.GetAbility<Jump>();
    this.m_FallAbility = this.m_CharacterLocomotion.GetAbility<Fall>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
    if (this.Enabled)
      return;
    ((Behaviour) this.m_NavMeshAgent).enabled = false;
  }

  public override bool SetDestination(Vector3 target)
  {
    if (this.m_NavMeshAgent.hasPath && this.IsActive)
      return this.m_NavMeshAgent.SetDestination(target);
    this.m_PrevEnabled = this.Enabled;
    this.Enabled = true;
    if (this.m_NavMeshAgent.isOnNavMesh && this.m_NavMeshAgent.SetDestination(target))
    {
      this.StartAbility();
      return true;
    }
    this.Enabled = this.m_PrevEnabled;
    return false;
  }

  public override void Update()
  {
    this.m_InputVector = Vector2.zero;
    Quaternion rotation = Quaternion.LookRotation(this.m_Transform.forward, this.m_CharacterLocomotion.Up);
    if (this.m_NavMeshAgent.isOnOffMeshLink)
    {
      this.UpdateOffMeshLink();
    }
    else
    {
      if (this.m_NavMeshAgent.pathPending)
        this.m_LastPathPendingFrame = Time.frameCount;
      if ((double) this.m_NavMeshAgent.desiredVelocity.sqrMagnitude > 0.0099999997764825821 && (double) this.m_NavMeshAgent.remainingDistance > 0.0099999997764825821 && this.m_LastPathPendingFrame + 2 < Time.frameCount)
      {
        Vector3 vector3;
        if (this.m_NavMeshAgent.updateRotation)
        {
          rotation = Quaternion.LookRotation(this.m_NavMeshAgent.desiredVelocity, this.m_CharacterLocomotion.Up);
          vector3 = Quaternion.Inverse(rotation) * this.m_NavMeshAgent.desiredVelocity;
        }
        else
          vector3 = this.m_Transform.InverseTransformDirection(this.m_NavMeshAgent.desiredVelocity);
        if ((double) vector3.sqrMagnitude > 1.0)
          vector3.Normalize();
        this.m_InputVector.x = vector3.x;
        this.m_InputVector.y = vector3.z;
      }
    }
    this.m_DeltaRotation.y = MathUtility.ClampInnerAngle((rotation * Quaternion.Inverse(this.m_Transform.rotation)).eulerAngles.y);
    base.Update();
  }

  public override void ApplyPosition()
  {
    if ((double) this.m_NavMeshAgent.remainingDistance < (double) this.m_NavMeshAgent.stoppingDistance)
    {
      Vector3 vector3 = this.m_Transform.InverseTransformPoint(this.m_NavMeshAgent.destination);
      Vector3 direction = this.m_Transform.InverseTransformDirection(this.m_CharacterLocomotion.MoveDirection);
      if ((double) Mathf.Abs(direction.x) > (double) Mathf.Abs(vector3.x))
        direction.x = vector3.x;
      if ((double) Mathf.Abs(direction.z) > (double) Mathf.Abs(vector3.z))
        direction.z = vector3.z;
      this.m_CharacterLocomotion.MoveDirection = this.m_Transform.TransformDirection(direction);
    }
    this.m_NavMeshAgent.nextPosition = this.m_Transform.position + this.m_CharacterLocomotion.MoveDirection;
  }

  protected virtual void UpdateOffMeshLink()
  {
    OffMeshLinkData currentOffMeshLinkData1 = this.m_NavMeshAgent.currentOffMeshLinkData;
    OffMeshLinkData currentOffMeshLinkData2;
    if ((currentOffMeshLinkData1).linkType != (OffMeshLinkType)1)
    {
      OffMeshLinkData currentOffMeshLinkData3 = this.m_NavMeshAgent.currentOffMeshLinkData;
      if ((currentOffMeshLinkData3).linkType != (OffMeshLinkType)2)
      {
        currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
        if ((currentOffMeshLinkData2).linkType != 0)
          return;
        currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
        if ((currentOffMeshLinkData2).offMeshLink.area != this.m_NavMeshJumpArea)
          return;
      }
    }
    currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
    if ((double) (((currentOffMeshLinkData2).endPos - this.m_Transform.position) with
    {
      y = 0.0f
    }).sqrMagnitude > 0.10000000149011612 || this.m_CharacterLocomotion.Grounded)
    {
      Transform transform = this.m_Transform;
      currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
      Vector3 endPos = (currentOffMeshLinkData2).endPos;
      Vector3 vector3 = transform.InverseTransformPoint(endPos) with
      {
        y = 0.0f
      };
      vector3.Normalize();
      this.m_InputVector.x = vector3.x;
      this.m_InputVector.y = vector3.z;
    }
    if (this.m_JumpAbility == null)
      return;
    currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
    if ((currentOffMeshLinkData2).linkType != (OffMeshLinkType)2)
    {
      currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
      if ((currentOffMeshLinkData2).linkType != 0)
        return;
      currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
      if ((currentOffMeshLinkData2).offMeshLink.area != this.m_NavMeshJumpArea)
        return;
    }
    if (this.m_JumpAbility.IsActive || this.m_FallAbility != null && this.m_FallAbility.IsActive)
      return;
    this.m_CharacterLocomotion.TryStartAbility((Ability) this.m_JumpAbility);
  }

  public override bool CanStopAbility()
  {
    return base.CanStopAbility() && this.m_NavMeshAgent.hasPath && (double) this.m_NavMeshAgent.remainingDistance <= (double) this.m_ArrivedDistance;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    if (this.m_PrevEnabled)
      return;
    this.Enabled = false;
  }

  protected virtual void OnGrounded(bool grounded)
  {
    if (!grounded || !((Behaviour) this.m_NavMeshAgent).enabled)
      return;
    if (this.m_NavMeshAgent.isOnOffMeshLink)
    {
      OffMeshLinkData currentOffMeshLinkData1 = this.m_NavMeshAgent.currentOffMeshLinkData;
      if ((currentOffMeshLinkData1).linkType != (OffMeshLinkType)1)
      {
        OffMeshLinkData currentOffMeshLinkData2 = this.m_NavMeshAgent.currentOffMeshLinkData;
        if ((currentOffMeshLinkData2).linkType != (OffMeshLinkType)2)
          goto label_5;
      }
      this.m_NavMeshAgent.CompleteOffMeshLink();
    }
label_5:
    Vector3 destination = this.m_NavMeshAgent.destination;
    this.m_NavMeshAgent.Warp(this.m_Transform.position);
    if (!(this.m_NavMeshAgent.destination != destination))
      return;
    this.m_NavMeshAgent.SetDestination(destination);
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.m_UpdateRotation = this.m_NavMeshAgent.updateRotation;
    this.m_NavMeshAgent.updateRotation = false;
  }

  private void OnRespawn()
  {
    this.m_NavMeshAgent.Warp(this.m_Transform.position);
    if (this.m_NavMeshAgent.isOnOffMeshLink)
      this.m_NavMeshAgent.ActivateCurrentOffMeshLink(false);
    this.m_NavMeshAgent.updateRotation = this.m_UpdateRotation;
    this.m_LastPathPendingFrame = int.MinValue;
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_GameObject, "OnCharacterGrounded", new Action<bool>(this.OnGrounded));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }
}
