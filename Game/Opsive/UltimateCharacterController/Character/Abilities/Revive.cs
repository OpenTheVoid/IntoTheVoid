// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Revive
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Traits;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultState("Death")]
[DefaultAbilityIndex(5)]
public class Revive : Ability
{
  [Tooltip("Should the ability start when the character dies?")]
  [SerializeField]
  protected bool m_StartOnDeath;
  [Tooltip("Specifies the number of seconds after the character dies that the ability should start.")]
  [SerializeField]
  protected float m_DeathStartDelay = 3f;
  private Respawner m_Respawner;
  private int m_ReviveTypeIndex;

  public bool StartOnDeath
  {
    get => this.m_StartOnDeath;
    set => this.m_StartOnDeath = value;
  }

  public float DeathStartDelay
  {
    get => this.m_DeathStartDelay;
    set => this.m_DeathStartDelay = value;
  }

  public override bool CanStayActivatedOnDeath => true;

  public override int AbilityIntData => this.m_ReviveTypeIndex;

  public override void Awake()
  {
    base.Awake();
    this.m_Respawner = GameObjectExtensions.GetCachedComponent<Respawner>(this.m_GameObject);
    if (!(bool) (UnityEngine.Object) this.m_Respawner)
    {
      Debug.LogError((object) "Error: The Revive ability requires the Respawner component to be added to the character.");
    }
    else
    {
      if (this.m_StartOnDeath && this.Enabled)
      {
        this.m_Respawner.PositioningMode = Respawner.SpawnPositioningMode.None;
        this.m_Respawner.ScheduleRespawnOnDeath = false;
        this.m_Respawner.ScheduleRespawnOnDisable = false;
      }
      Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnAnimatorReviveComplete", new Action(this.OnReviveComplete));
    }
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.m_StartOnDeath)
      return;
    this.m_ReviveTypeIndex = this.GetReviveTypeIndex(position, force, attacker);
    SchedulerBase.ScheduleFixed(this.m_DeathStartDelay, new Action(this.StartRevive));
  }

  protected virtual int GetReviveTypeIndex(Vector3 position, Vector3 force, GameObject attacker)
  {
    return (double) this.m_Transform.InverseTransformPoint(position).z <= 0.0 ? 1 : 0;
  }

  private void StartRevive() => this.StartAbility();

  private void OnReviveComplete()
  {
    this.StopAbility();
    if (!this.m_StartOnDeath)
      return;
    this.m_Respawner.Respawn();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnAnimatorReviveComplete", new Action(this.OnReviveComplete));
  }

  private enum ReviveType
  {
    Forward,
    Backward,
  }
}
