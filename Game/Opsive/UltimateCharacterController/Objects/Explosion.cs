// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.Explosion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using Opsive.UltimateCharacterController.Traits;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class Explosion : MonoBehaviour
{
  [Tooltip("Should the object explode when the object is enabled?")]
  [SerializeField]
  protected bool m_ExplodeOnEnable;
  [Tooltip("Determines how far out the explosion affects other objects.")]
  [SerializeField]
  protected float m_Radius = 5f;
  [Tooltip("The maximum amount of damage the explosion applies to objects with the Health component.")]
  [SerializeField]
  protected float m_DamageAmount = 10f;
  [Tooltip("The maximum amount of force the explosion applies to nearby Rigidbody/IForceObject objects.")]
  [SerializeField]
  protected float m_ImpactForce = 2f;
  [Tooltip("The number of frames to add the impact force to.")]
  [SerializeField]
  protected int m_ImpactForceFrames = 1;
  [Tooltip("The layers that the explosion can affect.")]
  [SerializeField]
  protected LayerMask m_ImpactLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.Water | 1 << LayerManager.SubCharacter | 1 << LayerManager.Overlay | 1 << LayerManager.VisualEffect);
  [Tooltip("Does the explosion require line of sight in order to damage the hit object?")]
  [SerializeField]
  protected bool m_LineOfSight;
  [Tooltip("The duration of the explosion.")]
  [SerializeField]
  protected float m_Lifespan = 3f;
  [Tooltip("The maximum number of objects that the explosions can detect.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 100;
  [Tooltip("A set of AudioClips that can be played when the explosion occurs.")]
  [SerializeField]
  protected AudioClipSet m_ExplosionAudioClipSet = new AudioClipSet();
  [Tooltip("Unity event invoked when the explosion hits another object.")]
  [SerializeField]
  protected UnityFloatVector3Vector3GameObjectEvent m_OnImpactEvent;
  private GameObject m_GameObject;
  private Transform m_Transform;
  private HashSet<object> m_ObjectExplosions = new HashSet<object>();
  private Collider[] m_CollidersHit;
  private RaycastHit m_RaycastHit;

  public bool ExplodeOnEnable
  {
    get => this.m_ExplodeOnEnable;
    set => this.m_ExplodeOnEnable = value;
  }

  public float Radius
  {
    get => this.m_Radius;
    set => this.m_Radius = value;
  }

  public float DamageAmount
  {
    get => this.m_DamageAmount;
    set => this.m_DamageAmount = value;
  }

  public float ImpactForce
  {
    get => this.m_ImpactForce;
    set => this.m_ImpactForce = value;
  }

  public int ImpactForceFrames
  {
    get => this.m_ImpactForceFrames;
    set => this.m_ImpactForceFrames = value;
  }

  public LayerMask ImpactLayers
  {
    get => this.m_ImpactLayers;
    set => this.m_ImpactLayers = value;
  }

  public bool LineOfSight
  {
    get => this.m_LineOfSight;
    set => this.m_LineOfSight = value;
  }

  public float Lifespan
  {
    get => this.m_Lifespan;
    set => this.m_Lifespan = value;
  }

  public AudioClipSet ExplosionAudioClipSet
  {
    get => this.m_ExplosionAudioClipSet;
    set => this.m_ExplosionAudioClipSet = value;
  }

  public UnityFloatVector3Vector3GameObjectEvent OnImpactEvent
  {
    get => this.m_OnImpactEvent;
    set => this.m_OnImpactEvent = value;
  }

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_Transform = this.transform;
    this.m_CollidersHit = new Collider[this.m_MaxCollisionCount];
    AudioManager.Register(this.m_GameObject);
  }

  private void OnEnable()
  {
    if (!this.m_ExplodeOnEnable)
      return;
    this.Explode(this.m_DamageAmount, this.m_ImpactForce, this.m_ImpactForceFrames, (GameObject) null);
  }

  public void Explode()
  {
    this.Explode(this.m_DamageAmount, this.m_ImpactForce, this.m_ImpactForceFrames, (GameObject) null);
  }

  public void Explode(GameObject originator)
  {
    this.Explode(this.m_DamageAmount, this.m_ImpactForce, this.m_ImpactForceFrames, originator);
  }

  public void Explode(
    float damageAmount,
    float impactForce,
    int impactForceFrames,
    GameObject originator)
  {
    int num1 = Physics.OverlapSphereNonAlloc(this.m_Transform.position, this.m_Radius, this.m_CollidersHit, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore);
    for (int index = 0; index < num1; ++index)
    {
      if (!this.m_ObjectExplosions.Contains((object) this.m_CollidersHit[index].gameObject))
      {
        this.m_ObjectExplosions.Add((object) this.m_CollidersHit[index].gameObject);
        IForceObject cachedParentComponent1;
        if ((cachedParentComponent1 = GameObjectExtensions.GetCachedParentComponent<IForceObject>(this.m_CollidersHit[index].gameObject)) != null)
        {
          if (!this.m_ObjectExplosions.Contains((object) cachedParentComponent1))
            this.m_ObjectExplosions.Add((object) cachedParentComponent1);
          else
            continue;
        }
        if (this.m_LineOfSight)
        {
          Vector3 origin = this.m_Transform.TransformPoint(0.0f, 0.1f, 0.0f);
          Vector3 direction1 = this.m_CollidersHit[index].transform.position - origin;
          if (Physics.Raycast(origin - direction1.normalized * 0.1f, direction1, out this.m_RaycastHit, direction1.magnitude, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore) && !this.m_RaycastHit.transform.IsChildOf(this.m_CollidersHit[index].transform))
          {
            Animator cachedParentComponent2 = GameObjectExtensions.GetCachedParentComponent<Animator>(this.m_CollidersHit[index].transform.gameObject);
            if ((UnityEngine.Object) cachedParentComponent2 != (UnityEngine.Object) null && cachedParentComponent2.isHuman)
            {
              Vector3 direction2 = cachedParentComponent2.GetBoneTransform(HumanBodyBones.Head).position - origin;
              if (Physics.Raycast(origin, direction2, out this.m_RaycastHit, direction2.magnitude, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore) && !this.m_RaycastHit.transform.IsChildOf(this.m_CollidersHit[index].transform) && !this.m_CollidersHit[index].transform.IsChildOf(this.m_RaycastHit.transform) && this.m_RaycastHit.transform.IsChildOf(this.m_Transform))
                continue;
            }
            else
              continue;
          }
        }
        float amount = damageAmount;
        ShieldCollider cachedComponent1;
        if ((UnityEngine.Object) (cachedComponent1 = GameObjectExtensions.GetCachedComponent<ShieldCollider>(this.m_CollidersHit[index].transform.gameObject)) != (UnityEngine.Object) null)
          amount = cachedComponent1.Shield.Damage((object) this, amount);
        Vector3 vector3_1 = this.m_CollidersHit[index] is BoxCollider || this.m_CollidersHit[index] is SphereCollider || this.m_CollidersHit[index] is CapsuleCollider || this.m_CollidersHit[index] is MeshCollider && (this.m_CollidersHit[index] as MeshCollider).convex ? this.m_CollidersHit[index].ClosestPoint(this.m_Transform.position) : this.m_CollidersHit[index].ClosestPointOnBounds(this.m_Transform.position);
        Vector3 vector3_2 = vector3_1 - this.m_Transform.position;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<float, Vector3, Vector3, GameObject, object, Collider>((object) this.m_CollidersHit[index].transform.gameObject, "OnObjectImpact", amount, vector3_1, vector3_2 * this.m_ImpactForce, originator, (object) this, this.m_CollidersHit[index]);
        if (this.m_OnImpactEvent != null)
          this.m_OnImpactEvent.Invoke(amount, vector3_1, vector3_2 * this.m_ImpactForce, originator);
        if ((double) amount > 0.0)
        {
          Health cachedParentComponent3;
          if ((UnityEngine.Object) (cachedParentComponent3 = GameObjectExtensions.GetCachedParentComponent<Health>(this.m_CollidersHit[index].gameObject)) != (UnityEngine.Object) null)
          {
            float num2 = Mathf.Max((float) (1.0 - (double) vector3_2.magnitude / (double) this.m_Radius), 0.01f);
            cachedParentComponent3.Damage(amount * num2, this.m_Transform.position, vector3_2.normalized, impactForce * num2, impactForceFrames, this.m_Radius, originator, (object) this, (Collider) null);
          }
          else if (cachedParentComponent1 != null)
          {
            float num3 = Mathf.Max((float) (1.0 - (double) vector3_2.magnitude / (double) this.m_Radius), 0.01f);
            cachedParentComponent1.AddForce(vector3_2.normalized * impactForce * num3);
          }
          else
          {
            Rigidbody cachedComponent2;
            if ((UnityEngine.Object) (cachedComponent2 = GameObjectExtensions.GetCachedComponent<Rigidbody>(this.m_CollidersHit[index].gameObject)) != (UnityEngine.Object) null)
              cachedComponent2.AddExplosionForce(impactForce * 50f, this.m_Transform.position, this.m_Radius);
          }
        }
      }
    }
    this.m_ObjectExplosions.Clear();
    this.m_ExplosionAudioClipSet.PlayAudioClip(this.m_GameObject);
    SchedulerBase.Schedule(this.m_Lifespan, new Action(this.Destroy));
  }

  private void Destroy() => ObjectPoolBase.Destroy(this.gameObject);
}
