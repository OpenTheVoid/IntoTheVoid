// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.ObjectPickup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public abstract class ObjectPickup : MonoBehaviour
{
  [Tooltip("The amount of time to enable the trigger after the object has been enabled and the rigidbody has stopped moving.")]
  [SerializeField]
  protected float m_TriggerEnableDelay = 4f;
  [Tooltip("Should the item be picked up when the character enters the trigger?")]
  [SerializeField]
  protected bool m_PickupOnTriggerEnter = true;
  [Tooltip("The amount that the object should rotate while waiting to be picked up.")]
  [SerializeField]
  protected Vector3 m_RotationSpeed;
  [Tooltip("A set of AudioClips that can be played when the object is picked up.")]
  [SerializeField]
  protected AudioClipSet m_PickupAudioClipSet = new AudioClipSet();
  [Tooltip("The text that should be shown by the message monitor when the object is picked up.")]
  [SerializeField]
  protected string m_PickupMessageText;
  [Tooltip("The sprite that should be drawn by the message monitor when the object is picked up.")]
  [SerializeField]
  protected Sprite m_PickupMessageIcon;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private Rigidbody m_Rigidbody;
  private Collider m_Trigger;
  private int m_StartLayer;
  private bool m_IsDepleted = true;
  private ScheduledEventBase m_TriggerEnableEvent;
  private bool m_Initialized;

  public float TriggerEnableDelay
  {
    get => this.m_TriggerEnableDelay;
    set => this.m_TriggerEnableDelay = value;
  }

  public bool PickupOnTriggerEnter
  {
    get => this.m_PickupOnTriggerEnter;
    set => this.m_PickupOnTriggerEnter = value;
  }

  public Vector3 RotationSpeed
  {
    get => this.m_RotationSpeed;
    set
    {
      this.m_RotationSpeed = value;
      this.enabled = (double) this.m_RotationSpeed.sqrMagnitude > 0.0;
    }
  }

  public AudioClipSet PickupAudioClipSet
  {
    get => this.m_PickupAudioClipSet;
    set => this.m_PickupAudioClipSet = value;
  }

  public string PickupMessageText
  {
    get => this.m_PickupMessageText;
    set => this.m_PickupMessageText = value;
  }

  public Sprite PickupMessageIcon
  {
    get => this.m_PickupMessageIcon;
    set => this.m_PickupMessageIcon = value;
  }

  public bool IsDepleted => this.m_IsDepleted;

  protected virtual void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_Rigidbody = this.GetComponent<Rigidbody>();
    this.m_StartLayer = this.m_GameObject.layer;
    Collider[] components = this.GetComponents<Collider>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (components[index].isTrigger)
      {
        this.m_Trigger = components[index];
        break;
      }
    }
    if (!((UnityEngine.Object) this.m_Trigger == (UnityEngine.Object) null))
      return;
    Debug.LogError((object) $"Error: A trigger must exist on the ObjectPickup component on the GameObject {this.name}.");
  }

  private void OnEnable() => this.Initialize(false);

  public void Initialize(bool forceInitialization)
  {
    if (!this.m_IsDepleted && !forceInitialization)
      return;
    this.m_IsDepleted = false;
    if ((double) this.m_TriggerEnableDelay > 0.0)
    {
      this.m_Trigger.enabled = false;
      this.m_GameObject.layer = LayerManager.IgnoreRaycast;
      if (this.m_Initialized | forceInitialization)
      {
        if ((UnityEngine.Object) this.m_Rigidbody != (UnityEngine.Object) null)
        {
          if (this.m_TriggerEnableEvent != null)
          {
            SchedulerBase.Cancel(this.m_TriggerEnableEvent);
            this.m_TriggerEnableEvent = (ScheduledEventBase) null;
          }
          SchedulerBase.Schedule(0.2f, new Action(this.CheckVelocity));
        }
        else
          this.m_TriggerEnableEvent = SchedulerBase.Schedule(this.m_TriggerEnableDelay, new Action(this.EnableTrigger));
      }
      else
        this.EnableTrigger();
    }
    this.m_Initialized = true;
  }

  private void CheckVelocity()
  {
    if ((double) this.m_Rigidbody.velocity.sqrMagnitude < 0.0099999997764825821)
      this.m_TriggerEnableEvent = SchedulerBase.Schedule(this.m_TriggerEnableDelay, new Action(this.EnableTrigger));
    else
      SchedulerBase.Schedule(0.2f, new Action(this.CheckVelocity));
  }

  private void EnableTrigger()
  {
    this.m_Trigger.enabled = true;
    this.m_TriggerEnableEvent = (ScheduledEventBase) null;
    this.m_GameObject.layer = this.m_StartLayer;
  }

  private void Update() => this.m_Transform.rotation *= Quaternion.Euler(this.m_RotationSpeed);

  public virtual void OnTriggerEnter(Collider other)
  {
    if (this.m_IsDepleted)
      return;
    this.TriggerEnter(other.gameObject);
  }

  public abstract void TriggerEnter(GameObject other);

  protected virtual void ObjectPickedUp(GameObject pickedUpBy)
  {
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
      return;
    this.m_IsDepleted = true;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ObjectPickup>((object) pickedUpBy, "OnObjectPickedUp", this);
    if ((UnityEngine.Object) UnityEngineUtility.FindCamera(pickedUpBy) != (UnityEngine.Object) null)
      this.m_PickupAudioClipSet.PlayAudioClip((GameObject) null);
    if (ObjectPoolBase.InstantiatedWithPool(this.m_GameObject))
      ObjectPoolBase.Destroy(this.m_GameObject);
    else
      this.m_GameObject.SetActive(false);
  }
}
