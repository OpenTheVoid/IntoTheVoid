// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.Respawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using UnityEngine;
using UnityEngine.Events;



#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class Respawner : StateBehavior
{
  [Tooltip("Specifies the location the object should spawn.")]
  [SerializeField]
  protected Respawner.SpawnPositioningMode m_PositioningMode = Respawner.SpawnPositioningMode.StartLocation;
  [Tooltip("The grouping index to use when spawning to a spawn point. A value of -1 will ignore the grouping value.")]
  [SerializeField]
  protected int m_Grouping = -1;
  [Tooltip("The minimum amount of time before the object respawns after death or after being disabled.")]
  [SerializeField]
  protected float m_MinRespawnTime = 2f;
  [Tooltip("The maximum amount of time before the object respawns after death or after being disabled.")]
  [SerializeField]
  protected float m_MaxRespawnTime = 3f;
  [Tooltip("Should a respawn be scheduled when the object dies?")]
  [SerializeField]
  protected bool m_ScheduleRespawnOnDeath = true;
  [Tooltip("Should a respawn be scheduled when the component is disabled?")]
  [SerializeField]
  protected bool m_ScheduleRespawnOnDisable = true;
  [Tooltip("A set of AudioClips that can be played when the object is respawned.")]
  [HideInInspector]
  [SerializeField]
  protected AudioClipSet m_RespawnAudioClipSet = new AudioClipSet();
  [Tooltip("Unity event invoked when the object respawns.")]
  [SerializeField]
  protected UnityEvent m_OnRespawnEvent;
  protected GameObject m_GameObject;
  private Transform m_Transform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private Vector3 m_StartPosition;
  private Quaternion m_StartRotation;
  private ScheduledEventBase m_ScheduledRespawnEvent;

  public Respawner.SpawnPositioningMode PositioningMode
  {
    get => this.m_PositioningMode;
    set => this.m_PositioningMode = value;
  }

  public int Grouping
  {
    get => this.m_Grouping;
    set => this.m_Grouping = value;
  }

  public float MinRespawnTime
  {
    get => this.m_MinRespawnTime;
    set => this.m_MinRespawnTime = value;
  }

  public float MaxRespawnTime
  {
    get => this.m_MaxRespawnTime;
    set => this.m_MaxRespawnTime = value;
  }

  public bool ScheduleRespawnOnDeath
  {
    get => this.m_ScheduleRespawnOnDeath;
    set => this.m_ScheduleRespawnOnDeath = value;
  }

  public bool ScheduleRespawnOnDisable
  {
    get => this.m_ScheduleRespawnOnDisable;
    set => this.m_ScheduleRespawnOnDisable = value;
  }

  public AudioClipSet RespawnAudioClipSet
  {
    get => this.m_RespawnAudioClipSet;
    set => this.m_RespawnAudioClipSet = value;
  }

  public UnityEvent OnRespawnEvent
  {
    get => this.m_OnRespawnEvent;
    set => this.m_OnRespawnEvent = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    this.m_StartPosition = this.m_Transform.position;
    this.m_StartRotation = this.m_Transform.rotation;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.m_ScheduleRespawnOnDeath)
      return;
    if (this.m_ScheduledRespawnEvent != null)
    {
      SchedulerBase.Cancel(this.m_ScheduledRespawnEvent);
      this.m_ScheduledRespawnEvent = (ScheduledEventBase) null;
    }
    this.m_ScheduledRespawnEvent = SchedulerBase.Schedule(UnityEngine.Random.Range(this.m_MinRespawnTime, this.m_MaxRespawnTime), new Action(this.Respawn));
  }

  protected virtual void OnDisable()
  {
    if (!this.ScheduleRespawnOnDisable || this.m_ScheduledRespawnEvent != null)
      return;
    this.m_ScheduledRespawnEvent = SchedulerBase.Schedule(UnityEngine.Random.Range(this.m_MinRespawnTime, this.m_MaxRespawnTime), new Action(this.Respawn));
  }

  public void Respawn()
  {
    this.m_ScheduledRespawnEvent = (ScheduledEventBase) null;
    if (this.m_PositioningMode != Respawner.SpawnPositioningMode.None)
    {
      Vector3 position;
      Quaternion rotation;
      if (this.m_PositioningMode == Respawner.SpawnPositioningMode.SpawnPoint)
      {
        position = this.m_Transform.position;
        rotation = this.m_Transform.rotation;
        if (!SpawnPointManager.GetPlacement(this.m_GameObject, this.m_Grouping, ref position, ref rotation))
        {
          this.m_ScheduledRespawnEvent = SchedulerBase.Schedule(UnityEngine.Random.Range(this.m_MinRespawnTime, this.m_MaxRespawnTime), new Action(this.Respawn));
          return;
        }
      }
      else
      {
        position = this.m_StartPosition;
        rotation = this.m_StartRotation;
      }
      this.Respawn(position, rotation, true);
    }
    else
      this.Respawn(this.m_Transform.position, this.m_Transform.rotation, false);
  }

  public virtual void Respawn(Vector3 position, Quaternion rotation, bool transformChange)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnWillRespawn");
    if (transformChange)
    {
      if ((UnityEngine.Object) this.m_CharacterLocomotion != (UnityEngine.Object) null)
      {
        this.m_CharacterLocomotion.SetPositionAndRotation(position, rotation);
      }
      else
      {
        this.m_Transform.position = position;
        this.m_Transform.rotation = rotation;
      }
    }
    this.m_GameObject.SetActive(true);
    this.m_RespawnAudioClipSet.PlayAudioClip(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_GameObject, "OnRespawn");
    if (this.m_OnRespawnEvent == null)
      return;
    this.m_OnRespawnEvent.Invoke();
  }

  protected virtual void OnDestroy()
  {
    if (this.m_ScheduledRespawnEvent != null)
    {
      SchedulerBase.Cancel(this.m_ScheduledRespawnEvent);
      this.m_ScheduledRespawnEvent = (ScheduledEventBase) null;
    }
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
  }

  public enum SpawnPositioningMode
  {
    None,
    StartLocation,
    SpawnPoint,
  }
}
