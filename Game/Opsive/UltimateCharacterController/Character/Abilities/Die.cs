// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Die
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultState("Death")]
[DefaultAbilityIndex(4)]
public class Die : Ability
{
  [Tooltip("The amount of force to add to the camera. This value will be multiplied by the death force magnitude.")]
  [SerializeField]
  protected Vector3 m_CameraRotationalForce = new Vector3(0.0f, 0.0f, 0.75f);
  private int m_DeathTypeIndex;
  private Vector3 m_Force;
  private Vector3 m_Position;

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

  public override int AbilityIntData => this.m_DeathTypeIndex;

  public override bool CanStayActivatedOnDeath => true;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.Enabled)
      return;
    this.m_Force = force;
    this.m_Position = position;
    this.m_DeathTypeIndex = this.GetDeathTypeIndex(position, force, attacker);
    this.StartAbility();
  }

  protected virtual int GetDeathTypeIndex(Vector3 position, Vector3 force, GameObject attacker)
  {
    return (double) this.m_Transform.InverseTransformPoint(position).z <= 0.0 ? 1 : 0;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_CharacterLocomotion.ResetRotationPosition();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector3>((object) this.m_GameObject, "OnCameraRotationalForce", this.m_CameraRotationalForce * this.m_Force.magnitude);
  }

  private void OnRespawn()
  {
    if (!this.Enabled)
      return;
    this.StopAbility();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }

  private enum DeathType
  {
    Forward,
    Backward,
  }
}
