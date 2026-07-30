// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.MeleeWeapon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Items.AnimatorAudioStates;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public class MeleeWeapon : UsableItem
{
  [Tooltip("Does the weapon require the In Air Melee Use Item Ability in order to be used while in the air?")]
  [SerializeField]
  protected bool m_RequireInAirMeleeAbilityInAir = true;
  [Tooltip("Does the weapon require the Melee Counter Attack Item Ability in order to be used?")]
  [SerializeField]
  protected bool m_RequireCounterAttackAbility;
  [Tooltip("The value to add to the Item Substate Index when the character is aiming.")]
  [SerializeField]
  protected int m_AimItemSubstateIndexAddition = 100;
  [Tooltip("The maximum number of collision points which the melee weapon can make contact with.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 20;
  [Tooltip("The sensitivity amount for how much the character must be looking at the hit object in order to detect if the shield should be used (-1 is the most sensitive and 1 is least).")]
  [Range(-1f, 1f)]
  [SerializeField]
  protected float m_ForwardShieldSensitivity = -0.8f;
  [Tooltip("When the weapon attacks should only one hit be registered per use?")]
  [SerializeField]
  protected bool m_SingleHit;
  [Tooltip("If multiple hits can be registered, specifies the minimum frame count between each hit.")]
  [SerializeField]
  protected int m_MultiHitFrameCount = 50;
  [Tooltip("The delay after the weapon has been used when a hit can be valid.")]
  [SerializeField]
  protected float m_CanHitDelay = 0.2f;
  [Tooltip("Can the next use state play between the ItemUsed and ItemUseComplete events?")]
  [SerializeField]
  protected bool m_AllowAttackCombos = true;
  [Tooltip("A LayerMask of the layers that can be hit by the weapon.")]
  [SerializeField]
  protected LayerMask m_ImpactLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay);
  [Tooltip("Specifies if the melee weapon can detect triggers.")]
  [SerializeField]
  protected QueryTriggerInteraction m_TriggerInteraction = QueryTriggerInteraction.Ignore;
  [Tooltip("The amount of damage done to the object hit.")]
  [SerializeField]
  protected float m_DamageAmount = 30f;
  [Tooltip("The amount of force to apply to the object hit.")]
  [SerializeField]
  protected float m_ImpactForce = 2f;
  [Tooltip("The number of frames to add the impact force to.")]
  [SerializeField]
  protected int m_ImpactForceFrames = 15;
  [Tooltip("The name of the state to activate upon impact.")]
  [SerializeField]
  protected string m_ImpactStateName;
  [Tooltip("The number of seconds until the impact state is disabled. A value of -1 will require the state to be disabled manually.")]
  [SerializeField]
  protected float m_ImpactStateDisableTimer = 10f;
  [Tooltip("The Surface Impact triggered when the weapon hits an object.")]
  [SerializeField]
  protected SurfaceImpact m_SurfaceImpact;
  [Tooltip("Should recoil be applied when the weapon hits an object?")]
  [SerializeField]
  protected bool m_ApplyRecoil = true;
  [Tooltip("Specifies the animator and audio state from a recoil.")]
  [SerializeField]
  protected AnimatorAudioStateSet m_RecoilAnimatorAudioStateSet = new AnimatorAudioStateSet();
  [Tooltip("A reference to the trail prefab that should be spawned.")]
  [SerializeField]
  protected GameObject m_Trail;
  [Tooltip("Specifies when the melee weapon trail should be shown.")]
  [SerializeField]
  protected MeleeWeapon.TrailVisibilityType m_TrailVisibility;
  [Tooltip("The delay until the trail should be spawned after it is visible.")]
  [SerializeField]
  protected float m_TrailSpawnDelay;
  [Tooltip("Specifies if the item should wait for the OnAnimatorStopTrail animation event or wait for the specified duration before stopping the trail during an attack.")]
  [SerializeField]
  protected AnimationEventTrigger m_AttackStopTrailEvent = new AnimationEventTrigger(false, 0.5f);
  [Tooltip("Unity event invoked when the weapon hits another object.")]
  [SerializeField]
  protected UnityFloatVector3Vector3GameObjectEvent m_OnImpactEvent;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private Transform m_CharacterTransform;
  private IMeleeWeaponPerspectiveProperties m_MeleeWeaponPerspectiveProperties;
  private Collider[] m_CollidersHit;
  private RaycastHit[] m_CollisionsHit;
  private bool m_AttackHit;
  private bool m_SolidObjectHit;
  private Dictionary<GameObject, int> m_HitList = new Dictionary<GameObject, int>();
  private bool m_HasRecoil;
  private bool m_Attacking;
  private float m_AttackTime;
  private float m_NextCanAttackTime = -1f;
  private bool m_Aiming;
  private bool m_Used;
  private int m_UsedSubstateIndex = -1;
  private ScheduledEventBase m_TrailSpawnEvent;
  private ScheduledEventBase m_TrailStopEvent;
  private Opsive.UltimateCharacterController.Objects.ItemAssist.Trail m_ActiveTrail;

  public bool RequireInAirMeleeAbilityInAir
  {
    get => this.m_RequireInAirMeleeAbilityInAir;
    set => this.m_RequireInAirMeleeAbilityInAir = value;
  }

  public bool RequireCounterAttackAbility
  {
    get => this.m_RequireCounterAttackAbility;
    set => this.m_RequireCounterAttackAbility = value;
  }

  public int AimItemSubstateIndexAddition
  {
    get => this.m_AimItemSubstateIndexAddition;
    set => this.m_AimItemSubstateIndexAddition = value;
  }

  public int MaxCollisionCount => this.m_MaxCollisionCount;

  public float ForwardShieldSensitivity
  {
    get => this.m_ForwardShieldSensitivity;
    set => this.m_ForwardShieldSensitivity = value;
  }

  public bool SingleHit
  {
    get => this.m_SingleHit;
    set => this.m_SingleHit = value;
  }

  public int MultiHitFrameCount
  {
    get => this.m_MultiHitFrameCount;
    set => this.m_MultiHitFrameCount = value;
  }

  public float CanHitDelay
  {
    get => this.m_CanHitDelay;
    set => this.m_CanHitDelay = value;
  }

  public bool AllowAttackCombos
  {
    get => this.m_AllowAttackCombos;
    set => this.m_AllowAttackCombos = value;
  }

  public LayerMask ImpactLayers
  {
    get => this.m_ImpactLayers;
    set => this.m_ImpactLayers = value;
  }

  public QueryTriggerInteraction TriggerInteraction
  {
    get => this.m_TriggerInteraction;
    set => this.m_TriggerInteraction = value;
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

  public string ImpactStateName
  {
    get => this.m_ImpactStateName;
    set => this.m_ImpactStateName = value;
  }

  public float ImpactStateDisableTimer
  {
    get => this.m_ImpactStateDisableTimer;
    set => this.m_ImpactStateDisableTimer = value;
  }

  public SurfaceImpact SurfaceImpact
  {
    get => this.m_SurfaceImpact;
    set => this.m_SurfaceImpact = value;
  }

  public bool ApplyRecoil
  {
    get => this.m_ApplyRecoil;
    set => this.m_ApplyRecoil = value;
  }

  public AnimatorAudioStateSet RecoilAnimatorAudioStateSet
  {
    get => this.m_RecoilAnimatorAudioStateSet;
    set => this.m_RecoilAnimatorAudioStateSet = value;
  }

  public GameObject Trail
  {
    get => this.m_Trail;
    set => this.m_Trail = value;
  }

  public MeleeWeapon.TrailVisibilityType TrailVisibility
  {
    get => this.m_TrailVisibility;
    set => this.m_TrailVisibility = value;
  }

  public float TrailSpawnDelay
  {
    get => this.m_TrailSpawnDelay;
    set => this.m_TrailSpawnDelay = value;
  }

  public AnimationEventTrigger AttackStopTrailEvent
  {
    get => this.m_AttackStopTrailEvent;
    set => this.m_AttackStopTrailEvent = value;
  }

  public UnityFloatVector3Vector3GameObjectEvent OnImpactEvent
  {
    get => this.m_OnImpactEvent;
    set => this.m_OnImpactEvent = value;
  }

  public UltimateCharacterLocomotion CharacterLocomotion => this.m_CharacterLocomotion;

  public bool Used => this.m_Used;

  public int UsedSubstateIndex => this.m_UsedSubstateIndex;

  protected override void Awake()
  {
    base.Awake();
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    this.m_CharacterTransform = this.m_Character.transform;
    this.m_CollidersHit = new Collider[this.m_MaxCollisionCount];
    this.m_CollisionsHit = new RaycastHit[this.m_MaxCollisionCount];
    this.m_RecoilAnimatorAudioStateSet.DeserializeAnimatorAudioStateSelector(this.m_Item, this.m_CharacterLocomotion);
    this.m_RecoilAnimatorAudioStateSet.Awake(this.m_Item.gameObject);
    this.m_MeleeWeaponPerspectiveProperties = this.m_ActivePerspectiveProperties as IMeleeWeaponPerspectiveProperties;
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorStopTrail", new Action(this.AttackStopTrail));
  }

  protected override void Start()
  {
    base.Start();
    if (this.m_MeleeWeaponPerspectiveProperties != null)
      return;
    this.m_MeleeWeaponPerspectiveProperties = this.m_ActivePerspectiveProperties as IMeleeWeaponPerspectiveProperties;
    if (this.m_MeleeWeaponPerspectiveProperties != null)
      return;
    Debug.LogError((object) $"Error: The First/Third Person Melee Weapon Properties component cannot be found for the {this.name}. Ensure the component exists and the component's Action ID matches the Action ID of the Item ({this.m_ID.ToString()})");
  }

  public override int GetItemSubstateIndex()
  {
    if (this.m_HasRecoil)
      return this.m_RecoilAnimatorAudioStateSet.GetItemSubstateIndex();
    return this.m_Attacking ? (this.m_UsedSubstateIndex = base.GetItemSubstateIndex() + (this.m_Aiming ? this.m_AimItemSubstateIndexAddition : 0)) : -1;
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
  }

  public override void Equip()
  {
    base.Equip();
    if (!((UnityEngine.Object) this.m_Trail != (UnityEngine.Object) null) || this.m_TrailVisibility != MeleeWeapon.TrailVisibilityType.Always)
      return;
    this.m_TrailSpawnEvent = SchedulerBase.Schedule(this.m_TrailSpawnDelay, new Action(this.SpawnTrail));
  }

  private void SpawnTrail()
  {
    Transform parent = !this.m_CharacterLocomotion.FirstPersonPerspective ? ((UnityEngine.Object) this.m_ThirdPersonPerspectiveProperties != (UnityEngine.Object) null ? (this.m_ThirdPersonPerspectiveProperties as IMeleeWeaponPerspectiveProperties).TrailLocation : (Transform) null) : ((UnityEngine.Object) this.m_FirstPersonPerspectiveProperties != (UnityEngine.Object) null ? (this.m_FirstPersonPerspectiveProperties as IMeleeWeaponPerspectiveProperties).TrailLocation : (Transform) null);
    if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
    {
      GameObject gameObject = ObjectPoolBase.Instantiate(this.m_Trail);
      gameObject.transform.SetParentOrigin(parent);
      gameObject.layer = parent.gameObject.layer;
      this.m_ActiveTrail = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Objects.ItemAssist.Trail>(gameObject);
    }
    if (this.m_TrailVisibility != MeleeWeapon.TrailVisibilityType.Attack || this.m_AttackStopTrailEvent.WaitForAnimationEvent)
      return;
    this.m_TrailStopEvent = SchedulerBase.ScheduleFixed(this.m_AttackStopTrailEvent.Duration, new Action(this.AttackStopTrail));
  }

  public override bool CanUseItem(ItemAbility itemAbility, UsableItem.UseAbilityState abilityState)
  {
    if (!base.CanUseItem(itemAbility, abilityState) || this.m_RequireInAirMeleeAbilityInAir && !(itemAbility is InAirMeleeUse) && (this.m_CharacterLocomotion.UsingGravity && !this.m_CharacterLocomotion.Grounded || this.m_CharacterLocomotion.IsAbilityTypeActive<Jump>()) || this.m_RequireCounterAttackAbility && !(itemAbility is MeleeCounterAttack))
      return false;
    if (abilityState == UsableItem.UseAbilityState.Start)
    {
      if (this.m_Attacking)
      {
        if (!this.m_Used || !this.m_AllowAttackCombos)
          return false;
      }
      else if ((double) Time.time < (double) this.m_NextCanAttackTime)
        return false;
    }
    return true;
  }

  public override bool CanStartAbility(Ability ability)
  {
    if (!(ability is Jump))
      return true;
    int stateIndex = this.m_UseAnimatorAudioStateSet.GetStateIndex();
    return stateIndex == -1 || !this.m_UseAnimatorAudioStateSet.States[stateIndex].RequireGrounded;
  }

  public override void StartItemUse(ItemAbility itemAbility)
  {
    base.StartItemUse(itemAbility);
    if (!this.IsItemInUse())
      return;
    this.m_AttackHit = false;
    this.m_SolidObjectHit = false;
    this.m_HitList.Clear();
    this.m_HasRecoil = false;
    this.m_AttackTime = Time.time;
    this.m_Attacking = true;
    this.m_Used = false;
    if (this.m_TrailVisibility == MeleeWeapon.TrailVisibilityType.Attack)
      this.StopTrail();
    foreach (MeleeWeapon.MeleeHitbox hitbox in this.m_MeleeWeaponPerspectiveProperties.Hitboxes)
      hitbox.Reset(true);
    if (!((UnityEngine.Object) this.m_Trail != (UnityEngine.Object) null) || this.m_TrailVisibility != MeleeWeapon.TrailVisibilityType.Attack)
      return;
    this.m_TrailSpawnEvent = SchedulerBase.Schedule(this.m_TrailSpawnDelay, new Action(this.SpawnTrail));
  }

  public override void UseItemUpdate()
  {
    if (this.m_SingleHit && this.m_AttackHit || this.m_SolidObjectHit || (double) this.m_AttackTime + (double) this.m_CanHitDelay > (double) Time.time)
      return;
    MeleeWeapon.MeleeHitbox[] hitboxes = this.m_MeleeWeaponPerspectiveProperties.Hitboxes;
    for (int hitboxIndex = 0; hitboxIndex < hitboxes.Length; ++hitboxIndex)
    {
      if (hitboxes[hitboxIndex].CanUse())
      {
        Collider collider = hitboxes[hitboxIndex].Collider;
        Transform transform = hitboxes[hitboxIndex].Transform;
        this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
        collider.enabled = false;
        int hitColliderCount = 0;
        switch (collider)
        {
          case BoxCollider _:
            BoxCollider boxCollider = collider as BoxCollider;
            hitColliderCount = Physics.OverlapBoxNonAlloc(transform.TransformPoint(boxCollider.center), Vector3.Scale(boxCollider.size, boxCollider.transform.lossyScale) / 2f, this.m_CollidersHit, transform.rotation, (int) this.m_ImpactLayers, this.m_TriggerInteraction);
            break;
          case SphereCollider _:
            SphereCollider sphereCollider = collider as SphereCollider;
            hitColliderCount = Physics.OverlapSphereNonAlloc(transform.TransformPoint(sphereCollider.center), sphereCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) sphereCollider), this.m_CollidersHit, (int) this.m_ImpactLayers, this.m_TriggerInteraction);
            break;
          case CapsuleCollider _:
            CapsuleCollider capsuleCollider = collider as CapsuleCollider;
            Vector3 firstEndCap;
            Vector3 secondEndCap;
            MathUtility.CapsuleColliderEndCaps(capsuleCollider, transform.TransformPoint(capsuleCollider.center), transform.rotation, out firstEndCap, out secondEndCap);
            hitColliderCount = Physics.OverlapCapsuleNonAlloc(firstEndCap, secondEndCap, capsuleCollider.radius * MathUtility.CapsuleColliderHeightMultiplier(capsuleCollider), this.m_CollidersHit, (int) this.m_ImpactLayers, this.m_TriggerInteraction);
            break;
        }
        collider.enabled = true;
        this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
        if (hitColliderCount > 0)
        {
          for (int index = 0; index < hitColliderCount; ++index)
          {
            Collider other = this.m_CollidersHit[index];
            GameObject gameObject = other.gameObject;
            int num;
            if (!this.m_HitList.TryGetValue(gameObject, out num) || Time.frameCount - num > 1)
            {
              UltimateCharacterLocomotion cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(gameObject);
              if ((!((UnityEngine.Object) cachedParentComponent != (UnityEngine.Object) null) || !((UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) this.m_CharacterLocomotion)) && this.HitCollider(hitboxIndex, other, cachedParentComponent))
              {
                hitboxes[hitboxIndex].HitCollider();
                if (this.m_SingleHit || this.m_SolidObjectHit)
                  break;
              }
            }
          }
          if (!this.m_HasRecoil)
            break;
          AnimatorAudioStateSelector audioStateSelector = this.m_RecoilAnimatorAudioStateSet.AnimatorAudioStateSelector;
          this.m_RecoilAnimatorAudioStateSet.StartStopStateSelection(true);
          if (audioStateSelector is RecoilAnimatorAudioStateSelector)
            (audioStateSelector as RecoilAnimatorAudioStateSelector).NextState(hitColliderCount, this.m_CollidersHit, this.m_UseAnimatorAudioStateSet.GetStateIndex());
          else
            this.m_RecoilAnimatorAudioStateSet.NextState();
          this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
          this.m_RecoilAnimatorAudioStateSet.PlayAudioClip((UnityEngine.Object) this.m_Item.GetVisibleObject() != (UnityEngine.Object) null ? this.m_Item.GetVisibleObject() : this.m_Character);
          break;
        }
      }
    }
  }

  private bool HitCollider(
    int hitboxIndex,
    Collider other,
    UltimateCharacterLocomotion hitCharacterLocomotion)
  {
    MeleeWeapon.MeleeHitbox hitbox = this.m_MeleeWeaponPerspectiveProperties.Hitboxes[hitboxIndex];
    int num1 = 0;
    float distance;
    switch (other)
    {
      case BoxCollider _:
      case SphereCollider _:
      case CapsuleCollider _:
label_2:
        Vector3 direction;
        if (Physics.ComputePenetration(hitbox.Collider, hitbox.Transform.position, hitbox.Transform.rotation, other, other.transform.position, other.transform.rotation, out direction, out distance))
        {
          Vector3 vector3 = direction * (distance + this.m_CharacterLocomotion.ColliderSpacing * 2f);
          num1 = Physics.SphereCastNonAlloc(Physics.ClosestPoint(hitbox.Transform.position + vector3, other, other.transform.position, other.transform.rotation) + vector3, this.m_CharacterLocomotion.ColliderSpacing, -direction, this.m_CollisionsHit, distance + this.m_CharacterLocomotion.ColliderSpacing * 2f, 1 << other.gameObject.layer, this.m_TriggerInteraction);
          break;
        }
        goto default;
      case MeshCollider _:
        if (!(other as MeshCollider).convex)
          goto default;
        goto label_2;
      default:
        Collider collider = hitbox.Collider;
        Transform transform = hitbox.Transform;
        Vector3 position = this.m_Character.transform.InverseTransformPoint(transform.position);
        distance = position.z + this.m_CharacterLocomotion.ColliderSpacing;
        position.z = 0.0f;
        Vector3 vector3_1 = this.m_CharacterTransform.TransformPoint(position);
        switch (collider)
        {
          case BoxCollider _:
            BoxCollider boxCollider = collider as BoxCollider;
            num1 = Physics.BoxCastNonAlloc(MathUtility.TransformPoint(vector3_1, transform.rotation, boxCollider.center), boxCollider.size / 2f, this.m_CharacterTransform.forward, this.m_CollisionsHit, transform.rotation, distance, 1 << other.gameObject.layer, this.m_TriggerInteraction);
            break;
          case SphereCollider _:
            SphereCollider sphereCollider = collider as SphereCollider;
            num1 = Physics.SphereCastNonAlloc(MathUtility.TransformPoint(vector3_1, transform.rotation, sphereCollider.center), sphereCollider.radius, this.m_CharacterTransform.forward, this.m_CollisionsHit, distance, 1 << other.gameObject.layer, this.m_TriggerInteraction);
            break;
          case CapsuleCollider _:
            CapsuleCollider capsuleCollider = collider as CapsuleCollider;
            Vector3 firstEndCap;
            Vector3 secondEndCap;
            MathUtility.CapsuleColliderEndCaps(capsuleCollider, vector3_1, transform.rotation, out firstEndCap, out secondEndCap);
            num1 = Physics.CapsuleCastNonAlloc(firstEndCap, secondEndCap, capsuleCollider.radius, this.m_CharacterTransform.forward, this.m_CollisionsHit, capsuleCollider.radius + distance, 1 << other.gameObject.layer, this.m_TriggerInteraction);
            break;
        }
        break;
    }
    if (num1 > 0)
    {
      for (int index1 = 0; index1 < num1; ++index1)
      {
        if (!((UnityEngine.Object) this.m_CollisionsHit[index1].collider != (UnityEngine.Object) other))
        {
          Collider hitCollider = this.m_CollisionsHit[index1].collider;
          if ((UnityEngine.Object) hitCharacterLocomotion != (UnityEngine.Object) null && (double) Vector3.Dot(hitCharacterLocomotion.transform.forward, this.m_CharacterTransform.forward) < (double) this.m_ForwardShieldSensitivity)
          {
            InventoryBase cachedComponent1 = GameObjectExtensions.GetCachedComponent<InventoryBase>(hitCharacterLocomotion.gameObject);
            bool flag = false;
            if ((UnityEngine.Object) cachedComponent1 != (UnityEngine.Object) null)
            {
              for (int slotID = 0; slotID < cachedComponent1.SlotCount; ++slotID)
              {
                Item activeItem = cachedComponent1.GetActiveItem(slotID);
                if (!((UnityEngine.Object) activeItem == (UnityEngine.Object) null))
                {
                  for (int index2 = 0; index2 < activeItem.ItemActions.Length; ++index2)
                  {
                    ItemAction itemAction = activeItem.ItemActions[index2];
                    if (itemAction is Shield && (!(itemAction as Shield).RequireAim || this.m_CharacterLocomotion.IsAbilityTypeActive<Aim>()))
                    {
                      GameObject visibleObject = activeItem.ActivePerspectiveItem.GetVisibleObject();
                      Collider cachedComponent2;
                      if ((UnityEngine.Object) visibleObject != (UnityEngine.Object) null && (bool) (UnityEngine.Object) (cachedComponent2 = GameObjectExtensions.GetCachedComponent<Collider>(visibleObject)))
                      {
                        hitCollider = cachedComponent2;
                        break;
                      }
                    }
                  }
                  if (flag)
                    break;
                }
              }
            }
          }
          GameObject gameObject = hitCollider.gameObject;
          Health cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Health>(gameObject);
          GameObject key = !((UnityEngine.Object) cachedParentComponent != (UnityEngine.Object) null) ? (!((UnityEngine.Object) hitCharacterLocomotion != (UnityEngine.Object) null) ? gameObject : hitCharacterLocomotion.gameObject) : cachedParentComponent.gameObject;
          int num2 = -1;
          if (!this.m_HitList.TryGetValue(key, out num2) || Time.frameCount - num2 > this.m_MultiHitFrameCount)
          {
            if (num2 == -1)
              this.m_HitList.Add(key, Time.frameCount);
            else
              this.m_HitList[key] = Time.frameCount;
            this.HitCollider(hitbox, this.m_CollisionsHit[index1], gameObject, hitCollider, cachedParentComponent);
            this.m_AttackHit = true;
            this.m_HasRecoil = this.m_ApplyRecoil;
            return true;
          }
        }
      }
    }
    return false;
  }

  public void HitCollider(
    MeleeWeapon.MeleeHitbox hitbox,
    RaycastHit raycastHit,
    GameObject hitGameObject,
    Collider hitCollider,
    Health hitHealth)
  {
    float amount = this.m_DamageAmount * hitbox.DamageMultiplier;
    ShieldCollider cachedComponent;
    if ((UnityEngine.Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<ShieldCollider>(hitGameObject)) != (UnityEngine.Object) null)
    {
      amount = cachedComponent.Shield.Damage((object) this, amount);
      this.m_SolidObjectHit = this.m_ApplyRecoil;
    }
    else if ((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<RecoilObject>(hitGameObject) != (UnityEngine.Object) null)
      this.m_SolidObjectHit = this.m_ApplyRecoil;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float, Vector3, Vector3, GameObject, object, Collider>((object) hitGameObject, "OnObjectImpact", amount, raycastHit.point, raycastHit.normal * this.m_ImpactForce, this.m_Character, (object) this, hitCollider);
    if (this.m_OnImpactEvent != null)
      this.m_OnImpactEvent.Invoke(amount, raycastHit.point, raycastHit.normal * this.m_ImpactForce, this.m_Character);
    if ((double) amount > 0.0)
    {
      if ((UnityEngine.Object) hitHealth != (UnityEngine.Object) null)
        hitHealth.Damage(amount, raycastHit.point, -raycastHit.normal, this.m_ImpactForce, this.m_ImpactForceFrames, 0.0f, this.m_Character, (object) this, hitCollider);
      else if ((double) this.m_ImpactForce > 0.0 && (UnityEngine.Object) raycastHit.rigidbody != (UnityEngine.Object) null && !raycastHit.rigidbody.isKinematic)
        raycastHit.rigidbody.AddForceAtPosition(-raycastHit.normal * this.m_ImpactForce * 50f, raycastHit.point);
    }
    if (!string.IsNullOrEmpty(this.m_ImpactStateName))
    {
      StateManager.SetState(hitGameObject, this.m_ImpactStateName, true);
      if ((double) this.m_ImpactStateDisableTimer != -1.0)
        StateManager.DeactivateStateTimer(hitGameObject, this.m_ImpactStateName, this.m_ImpactStateDisableTimer);
    }
    SurfaceImpact surfaceImpact = (UnityEngine.Object) hitbox.SurfaceImpact != (UnityEngine.Object) null ? hitbox.SurfaceImpact : this.m_SurfaceImpact;
    SurfaceManager.SpawnEffect(raycastHit, hitCollider, surfaceImpact, this.m_CharacterLocomotion.GravityDirection, this.m_CharacterLocomotion.TimeScale, hitbox.GameObject);
  }

  public override void UseItem()
  {
    if (this.m_Used)
      return;
    this.m_Used = true;
    base.UseItem();
  }

  public override void ItemUseComplete()
  {
    base.ItemUseComplete();
    this.m_Attacking = false;
    if (this.m_HasRecoil)
      this.m_RecoilAnimatorAudioStateSet.StartStopStateSelection(false);
    if (this.m_AllowAttackCombos)
      return;
    this.m_NextCanAttackTime = Time.time + Time.fixedDeltaTime;
  }

  public override bool CanStopItemUse()
  {
    return (!this.m_Attacking || this.m_HasRecoil) && base.CanStopItemUse();
  }

  public override void StopItemUse()
  {
    base.StopItemUse();
    this.m_HasRecoil = false;
    this.m_Attacking = false;
    if (this.m_TrailVisibility != MeleeWeapon.TrailVisibilityType.Attack)
      return;
    this.StopTrail();
  }

  public override void Unequip()
  {
    base.Unequip();
    this.m_HasRecoil = false;
    this.m_Attacking = false;
    this.StopTrail();
  }

  private void AttackStopTrail()
  {
    if (this.m_TrailVisibility != MeleeWeapon.TrailVisibilityType.Attack || !this.m_Attacking)
      return;
    this.StopTrail();
  }

  private void StopTrail()
  {
    if ((UnityEngine.Object) this.m_Trail == (UnityEngine.Object) null)
      return;
    if (this.m_TrailSpawnEvent != null)
    {
      SchedulerBase.Cancel(this.m_TrailSpawnEvent);
      this.m_TrailSpawnEvent = (ScheduledEventBase) null;
    }
    if (this.m_TrailStopEvent != null)
    {
      SchedulerBase.Cancel(this.m_TrailStopEvent);
      this.m_TrailStopEvent = (ScheduledEventBase) null;
    }
    if (!((UnityEngine.Object) this.m_ActiveTrail != (UnityEngine.Object) null))
      return;
    this.m_ActiveTrail.StopGeneration();
    this.m_ActiveTrail = (Opsive.UltimateCharacterController.Objects.ItemAssist.Trail) null;
  }

  protected override void OnChangePerspectives(bool firstPersonPerspective)
  {
    base.OnChangePerspectives(firstPersonPerspective);
    this.m_MeleeWeaponPerspectiveProperties = this.m_ActivePerspectiveProperties as IMeleeWeaponPerspectiveProperties;
    if (this.IsItemInUse())
    {
      foreach (MeleeWeapon.MeleeHitbox hitbox in this.m_MeleeWeaponPerspectiveProperties.Hitboxes)
        hitbox.Reset(false);
    }
    if (!((UnityEngine.Object) this.m_ActiveTrail != (UnityEngine.Object) null))
      return;
    Transform parent = !firstPersonPerspective ? ((UnityEngine.Object) this.m_ThirdPersonPerspectiveProperties != (UnityEngine.Object) null ? (this.m_ThirdPersonPerspectiveProperties as IMeleeWeaponPerspectiveProperties).TrailLocation : (Transform) null) : ((UnityEngine.Object) this.m_FirstPersonPerspectiveProperties != (UnityEngine.Object) null ? (this.m_FirstPersonPerspectiveProperties as IMeleeWeaponPerspectiveProperties).TrailLocation : (Transform) null);
    if (!((UnityEngine.Object) parent != (UnityEngine.Object) null))
      return;
    this.m_ActiveTrail.transform.SetParentOrigin(parent);
    this.m_ActiveTrail.gameObject.layer = parent.gameObject.layer;
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this.m_RecoilAnimatorAudioStateSet.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorStopTrail", new Action(this.AttackStopTrail));
  }

  [Serializable]
  public class MeleeHitbox : Hitbox
  {
    [Tooltip("The ID of the Object Identifier component if the collider is null.")]
    [SerializeField]
    protected int m_ColliderObjectID = -1;
    [Tooltip("The hitbox can detect collisions if the local vertical offset is greater than the specified value relative to the character's position.")]
    [SerializeField]
    protected float m_MinimumYOffset;
    [Tooltip("The hitbox can detect collisions if the local depth offset is greater than the specified value relative to the character's position.")]
    [SerializeField]
    protected float m_MinimumZOffset;
    [Tooltip("Should the hitbox only register a hit once per use?")]
    [SerializeField]
    protected bool m_SingleHit;
    [Tooltip("The Surface Impact triggered when the hitbox collides with an object. This will override the MeleeWeapon's SurfaceImpact.")]
    [SerializeField]
    protected SurfaceImpact m_SurfaceImpact;
    private GameObject m_GameObject;
    private Transform m_Transform;
    private Transform m_CharacterTransform;
    private Vector3 m_PreviousPosition;
    private Quaternion m_PreviousRotation;
    private bool m_HitCollider;

    public int ColliderObjectID => this.m_ColliderObjectID;

    public SurfaceImpact SurfaceImpact => this.m_SurfaceImpact;

    public GameObject GameObject => this.m_GameObject;

    public Transform Transform => this.m_Transform;

    public MeleeHitbox()
    {
    }

    public MeleeHitbox(Collider collider)
      : base(collider)
    {
    }

    public bool Initialize(Transform characterTransform)
    {
      if ((UnityEngine.Object) this.m_Collider == (UnityEngine.Object) null)
      {
        if (this.m_ColliderObjectID != -1)
        {
          ObjectIdentifier[] componentsInChildren = characterTransform.GetComponentsInChildren<ObjectIdentifier>();
          for (int index = 0; index < componentsInChildren.Length; ++index)
          {
            if ((long) componentsInChildren[index].ID == (long) this.m_ColliderObjectID)
            {
              this.m_Collider = componentsInChildren[index].GetComponent<Collider>();
              if ((UnityEngine.Object) this.m_Collider != (UnityEngine.Object) null)
                break;
            }
          }
        }
        if ((UnityEngine.Object) this.m_Collider == (UnityEngine.Object) null)
          return false;
      }
      this.m_GameObject = this.m_Collider.gameObject;
      this.m_Transform = this.m_Collider.transform;
      this.m_CharacterTransform = characterTransform;
      AudioManager.Register(this.m_GameObject);
      this.Reset(true);
      return true;
    }

    public void Reset(bool startUse)
    {
      this.m_PreviousPosition = this.m_Transform.position;
      this.m_PreviousRotation = this.m_Transform.rotation;
      if (!startUse)
        return;
      this.m_HitCollider = false;
    }

    public bool CanUse()
    {
      if (this.m_SingleHit && this.m_HitCollider)
        return false;
      Vector3 vector3 = this.m_CharacterTransform.InverseTransformPoint(this.m_Transform.position);
      if ((double) vector3.y < (double) this.m_MinimumYOffset || (double) vector3.z < (double) this.m_MinimumZOffset)
        return false;
      bool flag = false;
      Vector3 position = this.m_Transform.position;
      Quaternion rotation = this.m_Transform.rotation;
      if ((double) (this.m_PreviousPosition - position).sqrMagnitude > 0.0099999997764825821)
        flag = true;
      if (!flag && (double) Quaternion.Angle(this.m_PreviousRotation, rotation) > 0.0099999997764825821)
        flag = true;
      this.m_PreviousPosition = position;
      this.m_PreviousRotation = rotation;
      return flag;
    }

    public void HitCollider() => this.m_HitCollider = true;
  }

  public enum TrailVisibilityType
  {
    Attack,
    Always,
  }
}
