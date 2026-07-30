// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.Health
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

[DisallowMultipleComponent]
public class Health : StateBehavior
{
  [SerializeField]
  protected bool m_Invincible;
  [SerializeField]
  protected float m_TimeInvincibleAfterSpawn;
  [SerializeField]
  protected Hitbox[] m_Hitboxes;
  [SerializeField]
  protected int m_MaxHitboxCollisionCount = 10;
  [SerializeField]
  protected GameObject[] m_SpawnedObjectsOnDeath;
  [SerializeField]
  protected GameObject[] m_DestroyedObjectsOnDeath;
  [SerializeField]
  protected bool m_DeactivateOnDeath;
  [SerializeField]
  protected float m_DeactivateOnDeathDelay;
  [SerializeField]
  protected LayerMask m_DeathLayer;
  [HideInInspector]
  [SerializeField]
  protected AudioClipSet m_TakeDamageAudioClipSet = new AudioClipSet();
  [HideInInspector]
  [SerializeField]
  protected AudioClipSet m_HealAudioClipSet = new AudioClipSet();
  [HideInInspector]
  [SerializeField]
  protected AudioClipSet m_DeathAudioClipSet = new AudioClipSet();
  [SerializeField]
  protected UnityFloatVector3Vector3GameObjectEvent m_OnDamageEvent;
  [SerializeField]
  protected UnityFloatEvent m_OnHealEvent;
  [SerializeField]
  protected UnityVector3Vector3GameObjectEvent m_OnDeathEvent;
  protected GameObject m_GameObject;
  protected Transform m_Transform;
  private IForceObject m_ForceObject;
  private Rigidbody m_Rigidbody;
  private RTAttributeManager m_AttributeManager;
  private RTAttribute m_HealthAttribute;
  private RTAttribute m_ShieldAttribute;
  private float m_SpawnTime;
  private int m_AliveLayer;
  protected Dictionary<Collider, Hitbox> m_ColliderHitboxMap;
  protected RaycastHit[] m_RaycastHits;
  protected UnityEngineUtility.RaycastHitComparer m_RaycastHitComparer;
  private BeObject _beObject;

  public bool Invincible
  {
    get => this.m_Invincible;
    set => this.m_Invincible = value;
  }

  public float TimeInvincibleAfterSpawn
  {
    get => this.m_TimeInvincibleAfterSpawn;
    set => this.m_TimeInvincibleAfterSpawn = value;
  }

  public string HealthAttributeName => "";

  public string ShieldAttributeName => "";

  [@NonSerialized]
  public Hitbox[] Hitboxes
  {
    get => this.m_Hitboxes;
    set => this.m_Hitboxes = value;
  }

  public int MaxHitboxCollisionCount
  {
    get => this.m_MaxHitboxCollisionCount;
    set => this.m_MaxHitboxCollisionCount = value;
  }

  public GameObject[] SpawnedObjectsOnDeath
  {
    get => this.m_SpawnedObjectsOnDeath;
    set => this.m_SpawnedObjectsOnDeath = value;
  }

  public GameObject[] DestroyedObjectsOnDeath
  {
    get => this.m_DestroyedObjectsOnDeath;
    set => this.m_DestroyedObjectsOnDeath = value;
  }

  public bool DeactivateOnDeath
  {
    get => this.m_DeactivateOnDeath;
    set => this.m_DeactivateOnDeath = value;
  }

  public float DeactivateOnDeathDelay
  {
    get => this.m_DeactivateOnDeathDelay;
    set => this.m_DeactivateOnDeathDelay = value;
  }

  public LayerMask DeathLayer
  {
    get => this.m_DeathLayer;
    set => this.m_DeathLayer = value;
  }

  public AudioClipSet TakeDamageAudioClipSet
  {
    get => this.m_TakeDamageAudioClipSet;
    set => this.m_TakeDamageAudioClipSet = value;
  }

  public AudioClipSet HealAudioClipSet
  {
    get => this.m_HealAudioClipSet;
    set => this.m_HealAudioClipSet = value;
  }

  public AudioClipSet DeathAudioClipSet
  {
    get => this.m_DeathAudioClipSet;
    set => this.m_DeathAudioClipSet = value;
  }

  public UnityFloatVector3Vector3GameObjectEvent OnDamageEvent
  {
    get => this.m_OnDamageEvent;
    set => this.m_OnDamageEvent = value;
  }

  public UnityFloatEvent OnHealEvent
  {
    get => this.m_OnHealEvent;
    set => this.m_OnHealEvent = value;
  }

  public UnityVector3Vector3GameObjectEvent OnDeathEvent
  {
    get => this.m_OnDeathEvent;
    set => this.m_OnDeathEvent = value;
  }

  public float HealthValue => this.m_HealthAttribute == null ? 0.0f : this.m_HealthAttribute.Value;

  public float ShieldValue => this.m_ShieldAttribute == null ? 0.0f : this.m_ShieldAttribute.Value;

  public float Value => this.HealthValue + this.ShieldValue;

  public virtual void Init()
  {
    this._beObject = this.GetComponent<BeObject>();
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_ForceObject = GameObjectExtensions.GetCachedComponent<IForceObject>(this.m_GameObject);
    this.m_Rigidbody = GameObjectExtensions.GetCachedComponent<Rigidbody>(this.m_GameObject);
    this.m_HealthAttribute = this.m_AttributeManager.GetAttribute(2);
    this.m_ShieldAttribute = this.m_AttributeManager.GetAttribute(4);
    this.SetHitMap();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }

  protected override void Awake()
  {
  }

  protected virtual void SetHitMap()
  {
    if (this.m_Hitboxes == null || this.m_Hitboxes.Length == 0)
      return;
    this.m_ColliderHitboxMap = new Dictionary<Collider, Hitbox>();
    for (int index = 0; index < this.m_Hitboxes.Length; ++index)
      this.m_ColliderHitboxMap.Add(this.m_Hitboxes[index].Collider, this.m_Hitboxes[index]);
    this.m_RaycastHits = new RaycastHit[this.m_MaxHitboxCollisionCount];
    this.m_RaycastHitComparer = new UnityEngineUtility.RaycastHitComparer();
  }

  public void Damage(float amount)
  {
    this.Damage(amount, this.m_Transform.position, Vector3.zero, 1f, 0, 0.0f, (GameObject) null, (Collider) null);
  }

  public void Damage(DamageProcessInfo damageProcessInfo)
  {
    if (this.m_Invincible || !this.IsAlive())
      return;
    double num = (double) this.m_SpawnTime + (double) this.m_TimeInvincibleAfterSpawn;
    double time = (double) Time.time;
  }

  public void Damage(float amount, Vector3 position, Vector3 direction, float forceMagnitude)
  {
    this.Damage(amount, position, direction, forceMagnitude, 1, 0.0f, (GameObject) null, (Collider) null);
  }

  public void Damage(
    float amount,
    Vector3 position,
    Vector3 direction,
    float forceMagnitude,
    float radius)
  {
    this.Damage(amount, position, direction, forceMagnitude, 1, radius, (GameObject) null, (Collider) null);
  }

  public void Damage(
    float amount,
    Vector3 position,
    Vector3 direction,
    float forceMagnitude,
    GameObject attacker)
  {
    this.Damage(amount, position, direction, forceMagnitude, 1, 0.0f, attacker, (Collider) null);
  }

  public void Damage(
    float amount,
    Vector3 position,
    Vector3 direction,
    float forceMagnitude,
    int frames,
    float radius,
    GameObject attacker)
  {
    this.Damage(amount, position, direction, forceMagnitude, frames, radius, attacker, (Collider) null);
  }

  public void Damage(
    float amount,
    Vector3 position,
    Vector3 direction,
    float forceMagnitude,
    int frames,
    float radius,
    GameObject attacker,
    Collider hitCollider)
  {
    this.Damage(amount, position, direction, forceMagnitude, frames, radius, attacker, (object) null, hitCollider);
  }

  public void Damage(
    float amount,
    Vector3 position,
    Vector3 direction,
    float forceMagnitude,
    int frames,
    float radius,
    GameObject attacker,
    object attackerObject,
    Collider hitCollider)
  {
    if (this.m_Invincible || !this.IsAlive() || (double) this.m_SpawnTime + (double) this.m_TimeInvincibleAfterSpawn > (double) Time.time || (double) amount == 0.0)
      return;
    this.OnDamage(amount, position, direction, forceMagnitude, frames, radius, attacker, attackerObject, hitCollider);
  }

  public virtual void OnDamage(
    float amount,
    Vector3 position,
    Vector3 direction,
    float forceMagnitude,
    int frames,
    float radius,
    GameObject attacker,
    object attackerObject,
    Collider hitCollider,
    bool crit = false)
  {
    if ((double) radius == 0.0 && direction != Vector3.zero && (UnityEngine.Object) hitCollider != (UnityEngine.Object) null && this.m_ColliderHitboxMap != null && this.m_ColliderHitboxMap.Count > 0)
    {
      Hitbox hitbox;
      if (this.m_ColliderHitboxMap.TryGetValue(hitCollider, out hitbox))
      {
        amount *= hitbox.DamageMultiplier;
      }
      else
      {
        float maxDistance = 0.2f;
        switch (hitCollider)
        {
          case CapsuleCollider _:
            maxDistance = (hitCollider as CapsuleCollider).radius;
            break;
          case SphereCollider _:
            maxDistance = (hitCollider as SphereCollider).radius;
            break;
        }
        int arrayCount = Physics.RaycastNonAlloc(position, direction, this.m_RaycastHits, maxDistance, ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect), QueryTriggerInteraction.Ignore);
        for (int k = 0; k < arrayCount; ++k)
        {
          RaycastHit raycastHit = QuickSelect.SmallestK<RaycastHit>(this.m_RaycastHits, arrayCount, k, (IComparer<RaycastHit>) this.m_RaycastHitComparer);
          if (!((UnityEngine.Object) raycastHit.collider == (UnityEngine.Object) hitCollider) && this.m_ColliderHitboxMap.TryGetValue(raycastHit.collider, out hitbox))
          {
            amount *= hitbox.DamageMultiplier;
            hitCollider = hitbox.Collider;
            break;
          }
        }
      }
    }
    Vector3 force = direction * forceMagnitude;
    if ((double) forceMagnitude > 0.0)
    {
      if (this.m_ForceObject != null)
        this.m_ForceObject.AddForce(force, frames);
      else if ((UnityEngine.Object) this.m_Rigidbody != (UnityEngine.Object) null && !this.m_Rigidbody.isKinematic)
      {
        if ((double) radius == 0.0)
          this.m_Rigidbody.AddForceAtPosition(force * 50f, position);
        else
          this.m_Rigidbody.AddExplosionForce(force.magnitude * 50f, position, radius);
      }
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_GameObject, "OnHealthDamage", amount, position, force, attacker, hitCollider);
    if (this.m_OnDamageEvent != null)
      this.m_OnDamageEvent.Invoke(amount, position, force, attacker);
    if (!this.IsAlive())
      this.Die(position, force, attacker);
    else
      this.m_TakeDamageAudioClipSet.PlayAudioClip(this.m_GameObject);
  }

  public bool IsAlive()
  {
    return this.m_HealthAttribute != null && (double) this.m_HealthAttribute.Value > (double) this.m_HealthAttribute.MinValue;
  }

  public virtual void Die(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (this.m_SpawnedObjectsOnDeath != null)
    {
      for (int index = 0; index < this.m_SpawnedObjectsOnDeath.Length; ++index)
      {
        GameObject gameObject = ObjectPoolBase.Instantiate(this.m_SpawnedObjectsOnDeath[index], this.transform.position, this.transform.rotation);
        Explosion cachedComponent;
        if ((UnityEngine.Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<Explosion>(gameObject)) != (UnityEngine.Object) null)
          cachedComponent.Explode(this.gameObject);
        foreach (Rigidbody componentsInChild in gameObject.GetComponentsInChildren<Rigidbody>())
          componentsInChild.AddForceAtPosition(force, position);
      }
    }
    if (this.m_DestroyedObjectsOnDeath != null)
    {
      for (int index = 0; index < this.m_DestroyedObjectsOnDeath.Length; ++index)
      {
        if (ObjectPoolBase.InstantiatedWithPool(this.m_DestroyedObjectsOnDeath[index]))
          ObjectPoolBase.Destroy(this.m_DestroyedObjectsOnDeath[index]);
        else
          UnityEngine.Object.Destroy((UnityEngine.Object) this.m_DestroyedObjectsOnDeath[index]);
      }
    }
    if (this.m_DeathLayer.value != 0)
    {
      this.m_AliveLayer = this.m_GameObject.layer;
      this.m_GameObject.layer = (int) this.m_DeathLayer;
    }
    this.m_DeathAudioClipSet.PlayAtPosition(this.m_Transform.position);
    if (this.m_DeactivateOnDeath)
      SchedulerBase.Schedule(this.m_DeactivateOnDeathDelay, new Action(this.Deactivate));
    if (this.m_ShieldAttribute != null)
      this.m_ShieldAttribute.CancelAutoUpdate();
    if (this.m_HealthAttribute != null)
      this.m_HealthAttribute.CancelAutoUpdate();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", position, force, attacker);
    if (this.m_OnDeathEvent == null)
      return;
    this.m_OnDeathEvent.Invoke(position, force, attacker);
  }

  public void SetMaxHealthValue(float num) => this.m_HealthAttribute.MaxValue = num;

  public void ImmediateDeath()
  {
    this.ImmediateDeath(this.m_Transform.position, Vector3.zero, 0.0f);
  }

  public void ImmediateDeath(Vector3 position, Vector3 direction, float forceMagnitude)
  {
    float amount = 0.0f;
    if (this.m_HealthAttribute != null)
      amount += this.m_HealthAttribute.Value;
    if (this.m_ShieldAttribute != null)
      amount += this.m_ShieldAttribute.Value;
    bool invincible = this.m_Invincible;
    this.m_Invincible = false;
    this.Damage(amount, position, direction, forceMagnitude);
    this.m_Invincible = invincible;
  }

  public virtual bool Heal(float amount)
  {
    float num1 = 0.0f;
    if (this.m_ShieldAttribute != null && (double) amount > 0.0 && (double) this.m_ShieldAttribute.Value < (double) this.m_ShieldAttribute.MaxValue)
    {
      float num2 = Mathf.Min(amount, this.m_ShieldAttribute.MaxValue - this.m_ShieldAttribute.Value);
      this._beObject.beUnit.AddAttrValue(AttributeType.CurShd, num2);
      num1 += num2;
    }
    if ((double) num1 == 0.0)
      return false;
    this.m_HealAudioClipSet.PlayAudioClip(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.m_GameObject, "OnHealthHeal", num1);
    if (this.m_OnHealEvent != null)
      this.m_OnHealEvent.Invoke(num1);
    return true;
  }

  private void Deactivate() => this.m_GameObject.SetActive(false);

  protected virtual void OnRespawn()
  {
    if (this.m_HealthAttribute != null)
      this.m_HealthAttribute.ResetValue();
    if (this.m_ShieldAttribute != null)
      this.m_ShieldAttribute.ResetValue();
    if (this.m_DeathLayer.value != 0)
      this.m_GameObject.layer = this.m_AliveLayer;
    this.m_SpawnTime = Time.time;
  }

  private void OnDestroy()
  {
    if ((UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnRespawn", new Action(this.OnRespawn));
  }
}
