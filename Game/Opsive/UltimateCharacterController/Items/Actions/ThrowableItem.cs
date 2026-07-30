// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.ThrowableItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.SurfaceSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public class ThrowableItem : UsableItem
{
  [Tooltip("The object that is thrown.")]
  [SerializeField]
  protected GameObject m_ThrownObject;
  [Tooltip("Should the visible object be disabled?")]
  [SerializeField]
  protected bool m_DisableVisibleObject;
  [Tooltip("Specifies if the item should wait for the OnAnimatorActivateThrowableObject animation event or wait for the specified duration before activating the throwable object.")]
  [SerializeField]
  protected AnimationEventTrigger m_ActivateThrowableObjectEvent;
  [Tooltip("Should the object be thrown when the stop use method is called?")]
  [SerializeField]
  protected bool m_ThrowOnStopUse;
  [Tooltip("The starting velocity of the thrown object.")]
  [SerializeField]
  protected Vector3 m_Velocity = new Vector3(0.0f, 5f, 10f);
  [Tooltip("The layer that the item should occupy when initially spawned.")]
  [SerializeField]
  protected int m_StartLayer = LayerManager.IgnoreRaycast;
  [Tooltip("The layer that the thrown object should change to after being thrown.")]
  [SerializeField]
  protected int m_ThrownLayer = LayerManager.Default;
  [Tooltip("The amount of time after the object has been thrown to change the layer.")]
  [SerializeField]
  protected float m_LayerChangeDelay = 0.1f;
  [Tooltip("The amount of damage applied to the object hit by the thrown object.")]
  [SerializeField]
  protected float m_DamageAmount = 10f;
  [Tooltip("The layers that the thrown object can collide with.")]
  [SerializeField]
  protected LayerMask m_ImpactLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.Overlay | 1 << LayerManager.UI | 1 << LayerManager.Overlay);
  [Tooltip("The Surface Impact triggered when the object hits another object.")]
  [SerializeField]
  protected SurfaceImpact m_SurfaceImpact;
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
  [Tooltip("Specifies if the item should wait for the OnAnimatorReequipThrowableItem animation event or wait for the specified duration before requipping.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReequipEvent = new AnimationEventTrigger(false, 0.5f);
  [Tooltip("The value of the Item Substate Animator parameter when the item is being reequipped.")]
  [SerializeField]
  protected int m_ReequipItemSubstateParameterValue = 10;
  [Tooltip("Should the item's trajectory be shown when the character aims?")]
  [SerializeField]
  protected bool m_ShowTrajectoryOnAim;
  [Tooltip("The offset of the trajectory visualization relative to the trajectory transform set on the Throwable Item Properties.")]
  [SerializeField]
  protected Vector3 m_TrajectoryOffset;
  private TrajectoryObject m_TrajectoryObject;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  protected Transform m_CharacterTransform;
  private GameObject m_Object;
  private Transform m_ObjectTransform;
  private Renderer[] m_FirstPersonObjectRenderers;
  private Renderer[] m_ThirdPersonObjectRenderers;
  private IThrowableItemPerspectiveProperties m_ThrowableItemPerpectiveProperties;
  private GameObject m_InstantiatedThrownObject;
  protected TrajectoryObject m_InstantiatedTrajectoryObject;
  private RaycastHit m_RaycastHit;
  private bool m_Aiming;
  protected bool m_Throwing;
  private bool m_Thrown;
  private bool m_Reequipping;
  private bool m_Reequipped;
  private int m_ReequipFrame;
  private bool m_ActivateVisibleObject;
  private ScheduledEventBase m_ReequipEventBase;
  private bool m_NextItemSet;

  public GameObject ThrownObject
  {
    get => this.m_ThrownObject;
    set => this.m_ThrownObject = value;
  }

  public bool DisableVisibleObject
  {
    get => this.m_DisableVisibleObject;
    set
    {
      this.m_DisableVisibleObject = value;
      if (!((UnityEngine.Object) this.m_Item != (UnityEngine.Object) null))
        return;
      this.m_Item.SetVisibleObjectActive(this.m_Item.VisibleObjectActive);
      this.EnableObjectMeshRenderers(this.CanActivateVisibleObject());
    }
  }

  public AnimationEventTrigger ActivateThrowableObjectEvent
  {
    get => this.m_ActivateThrowableObjectEvent;
    set => this.m_ActivateThrowableObjectEvent = value;
  }

  public bool ThrowOnStopUse
  {
    get => this.m_ThrowOnStopUse;
    set => this.m_ThrowOnStopUse = value;
  }

  public int StartLayer
  {
    get => this.m_StartLayer;
    set
    {
      this.m_StartLayer = value;
      if (!((UnityEngine.Object) this.m_InstantiatedThrownObject != (UnityEngine.Object) null) || this.m_Thrown)
        return;
      this.m_InstantiatedThrownObject.layer = this.m_StartLayer;
    }
  }

  public int ThrownLayer
  {
    get => this.m_ThrownLayer;
    set => this.m_ThrownLayer = value;
  }

  public float LayerChangeDelay
  {
    get => this.m_LayerChangeDelay;
    set => this.m_LayerChangeDelay = value;
  }

  public Vector3 Velocity
  {
    get => this.m_Velocity;
    set => this.m_Velocity = value;
  }

  public float DamageAmount
  {
    get => this.m_DamageAmount;
    set => this.m_DamageAmount = value;
  }

  public LayerMask ImpactLayers
  {
    get => this.m_ImpactLayers;
    set => this.m_ImpactLayers = value;
  }

  public SurfaceImpact SurfaceImpact
  {
    get => this.m_SurfaceImpact;
    set => this.m_SurfaceImpact = value;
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

  public AnimationEventTrigger ReequipEvent
  {
    get => this.m_ReequipEvent;
    set => this.m_ReequipEvent = value;
  }

  public int ReequipItemSubstateParameterValue
  {
    get => this.m_ReequipItemSubstateParameterValue;
    set => this.m_ReequipItemSubstateParameterValue = value;
  }

  public bool ShowTrajectoryOnAim
  {
    get => this.m_ShowTrajectoryOnAim;
    set
    {
      this.m_ShowTrajectoryOnAim = value;
      if (!Application.isPlaying || !this.m_ShowTrajectoryOnAim || !((UnityEngine.Object) this.m_ThrownObject == (UnityEngine.Object) null))
        return;
      Debug.LogError((object) "Error: A TrajectoryObject must be added in order for the trajectory to be shown.");
    }
  }

  public Vector3 TrajectoryOffset
  {
    get => this.m_TrajectoryOffset;
    set => this.m_TrajectoryOffset = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_TrajectoryObject = this.GetComponent<TrajectoryObject>();
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    this.m_CharacterTransform = this.m_CharacterLocomotion.transform;
    if ((UnityEngine.Object) this.m_ThrownObject != (UnityEngine.Object) null && (UnityEngine.Object) this.m_TrajectoryObject != (UnityEngine.Object) null)
    {
      GameObject gameObject = ObjectPoolBase.Instantiate(this.m_ThrownObject);
      Collider component = gameObject.GetComponent<Collider>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        switch (component)
        {
          case SphereCollider _:
            SphereCollider sphereCollider1 = component as SphereCollider;
            SphereCollider sphereCollider2 = this.m_GameObject.AddComponent<SphereCollider>();
            sphereCollider2.center = sphereCollider1.center;
            sphereCollider2.radius = sphereCollider1.radius;
            sphereCollider2.enabled = false;
            break;
          case CapsuleCollider _:
            CapsuleCollider capsuleCollider1 = component as CapsuleCollider;
            CapsuleCollider capsuleCollider2 = this.m_GameObject.AddComponent<CapsuleCollider>();
            capsuleCollider2.center = capsuleCollider1.center;
            capsuleCollider2.radius = capsuleCollider1.radius;
            capsuleCollider2.height = capsuleCollider1.height;
            capsuleCollider2.direction = capsuleCollider1.direction;
            capsuleCollider2.enabled = false;
            break;
          default:
            Debug.LogError((object) ($"Error: The collider of type {component.GetType()} is not supported on the trajectory object " + this.m_ThrownObject.name));
            break;
        }
        this.m_GameObject.layer = LayerManager.SubCharacter;
      }
      ObjectPoolBase.Destroy(gameObject);
    }
    this.m_ThrowableItemPerpectiveProperties = this.m_ActivePerspectiveProperties as IThrowableItemPerspectiveProperties;
    if (this.m_ShowTrajectoryOnAim && (UnityEngine.Object) this.m_TrajectoryObject == (UnityEngine.Object) null)
      Debug.LogError((object) $"Error: A TrajectoryObject must be added to the {this.m_GameObject.name} GameObject in order for the trajectory to be shown.");
    if ((UnityEngine.Object) this.m_ThrownObject == (UnityEngine.Object) null)
      Debug.LogError((object) $"Error: A ThrownObject must be assigned to the {this.m_GameObject.name} GameObject.");
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorReequipThrowableItem", new Action(this.ReequipThrowableItem));
  }

  protected override void Start()
  {
    this.m_Object = (this.m_CharacterLocomotion.FirstPersonPerspective ? this.m_Item.FirstPersonPerspectiveItem : this.m_Item.ThirdPersonPerspectiveItem).GetVisibleObject();
    this.m_ObjectTransform = this.m_Object.transform;
    PerspectiveItem personPerspectiveItem1 = this.m_Item.FirstPersonPerspectiveItem;
    if ((UnityEngine.Object) personPerspectiveItem1 != (UnityEngine.Object) null)
    {
      GameObject visibleObject = personPerspectiveItem1.GetVisibleObject();
      if ((UnityEngine.Object) visibleObject != (UnityEngine.Object) null)
        this.m_FirstPersonObjectRenderers = visibleObject.GetComponentsInChildren<Renderer>(true);
    }
    PerspectiveItem personPerspectiveItem2 = this.m_Item.ThirdPersonPerspectiveItem;
    if ((UnityEngine.Object) personPerspectiveItem2 != (UnityEngine.Object) null)
    {
      GameObject visibleObject = personPerspectiveItem2.GetVisibleObject();
      if ((UnityEngine.Object) visibleObject != (UnityEngine.Object) null)
        this.m_ThirdPersonObjectRenderers = visibleObject.GetComponentsInChildren<Renderer>(true);
    }
    if (this.m_ThrowableItemPerpectiveProperties == null)
    {
      this.m_ThrowableItemPerpectiveProperties = this.m_ActivePerspectiveProperties as IThrowableItemPerspectiveProperties;
      if (this.m_ThrowableItemPerpectiveProperties == null)
        Debug.LogError((object) $"Error: The First/Third Person Throwable Item Properties component cannot be found for the Item {this.name}.{$"Ensure the component exists and the component's Action ID matches the Action ID of the Item ({this.m_ID})."}");
    }
    this.EnableObjectMeshRenderers(!this.m_Throwing && this.CanActivateVisibleObject());
  }

  public void EnableObjectMeshRenderers(bool enable)
  {
    Renderer[] rendererArray = this.m_CharacterLocomotion.FirstPersonPerspective ? this.m_FirstPersonObjectRenderers : this.m_ThirdPersonObjectRenderers;
    if (rendererArray == null)
      return;
    for (int index = 0; index < rendererArray.Length; ++index)
      rendererArray[index].enabled = enable;
  }

  public override IItemIdentifier GetConsumableItemIdentifier() => this.m_Item.ItemIdentifier;

  public override int GetConsumableItemIdentifierAmount() => -1;

  public override void Equip()
  {
    base.Equip();
    this.m_NextItemSet = false;
    this.EnableObjectMeshRenderers(this.CanActivateVisibleObject());
  }

  public override bool CanActivateVisibleObject()
  {
    return !this.m_DisableVisibleObject || this.m_ActivateVisibleObject;
  }

  public override int GetItemSubstateIndex()
  {
    if (this.m_Reequipping)
      return this.m_ReequipItemSubstateParameterValue;
    return this.m_Throwing ? Mathf.Max(1, base.GetItemSubstateIndex()) : -1;
  }

  private void LateUpdate()
  {
    if (!this.m_Aiming || !this.m_ShowTrajectoryOnAim || this.m_Throwing || this.m_Reequipping || this.m_NextItemSet || !((UnityEngine.Object) this.m_TrajectoryObject != (UnityEngine.Object) null))
      return;
    Transform transform = (UnityEngine.Object) this.m_ThrowableItemPerpectiveProperties.TrajectoryLocation != (UnityEngine.Object) null ? this.m_ThrowableItemPerpectiveProperties.TrajectoryLocation : this.m_CharacterTransform;
    Vector3 vector3 = MathUtility.TransformDirection(this.m_Velocity, Quaternion.LookRotation(this.m_LookSource.LookDirection(transform.TransformPoint(this.m_TrajectoryOffset), false, (int) this.m_ImpactLayers, true), this.m_CharacterLocomotion.Up));
    if ((double) Vector3.Dot(vector3.normalized, this.m_CharacterTransform.forward) < 0.0)
      vector3 = this.m_CharacterTransform.up * vector3.magnitude;
    this.m_TrajectoryObject.SimulateTrajectory(this.m_Character, transform.TransformPoint(this.m_TrajectoryOffset), Quaternion.identity, vector3 + this.m_CharacterTransform.forward * this.m_CharacterLocomotion.LocalVelocity.z, Vector3.zero);
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
    if (this.m_Aiming || !this.m_ShowTrajectoryOnAim || !((UnityEngine.Object) this.m_TrajectoryObject != (UnityEngine.Object) null))
      return;
    this.m_TrajectoryObject.ClearTrajectory();
  }

  public override bool CanUseItem(ItemAbility itemAbility, UsableItem.UseAbilityState abilityState)
  {
    return base.CanUseItem(itemAbility, abilityState) && (abilityState != UsableItem.UseAbilityState.Start || !this.m_Throwing && !this.m_Reequipping) && (!((UnityEngine.Object) this.m_Inventory != (UnityEngine.Object) null) || this.m_Inventory.GetItemIdentifierAmount(this.m_Item.ItemIdentifier) != 0) && (abilityState != UsableItem.UseAbilityState.Update || this.m_Throwing && !this.m_Reequipping && !this.m_Reequipped) && Time.frameCount != this.m_ReequipFrame;
  }

  public override void StartItemUse(ItemAbility itemAbility)
  {
    base.StartItemUse(itemAbility);
    if (!this.IsItemInUse())
      return;
    if (!this.m_ThrowOnStopUse)
      this.StartThrow();
    Transform throwLocation = this.m_ThrowableItemPerpectiveProperties.ThrowLocation;
    this.m_InstantiatedThrownObject = ObjectPoolBase.Instantiate(this.m_ThrownObject, throwLocation.position, throwLocation.rotation, this.m_ObjectTransform.parent);
    this.m_InstantiatedThrownObject.transform.localScale = throwLocation.localScale;
    this.m_InstantiatedThrownObject.transform.SetLayerRecursively(this.m_StartLayer);
    this.m_InstantiatedTrajectoryObject = GameObjectExtensions.GetCachedComponent<TrajectoryObject>(this.m_InstantiatedThrownObject);
    if ((UnityEngine.Object) this.m_InstantiatedTrajectoryObject == (UnityEngine.Object) null)
    {
      Debug.LogError((object) $"Error: {this.m_TrajectoryObject.name} must contain the TrajectoryObject component.");
    }
    else
    {
      if (this.m_InstantiatedTrajectoryObject is Destructible)
        (this.m_InstantiatedTrajectoryObject as Destructible).InitializeDestructibleProperties(this.m_DamageAmount, this.m_ImpactForce, this.m_ImpactForceFrames, this.m_ImpactLayers, this.m_ImpactStateName, this.m_ImpactStateDisableTimer, this.m_SurfaceImpact);
      this.m_InstantiatedTrajectoryObject.enabled = false;
      this.EnableObjectMeshRenderers(false);
      if (!this.m_DisableVisibleObject)
        return;
      this.m_InstantiatedThrownObject.SetActive(false);
      this.m_ActivateVisibleObject = false;
      this.m_Item.SetVisibleObjectActive(false);
      if (this.m_ActivateThrowableObjectEvent.WaitForAnimationEvent)
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorActivateThrowableObject", new Action(this.ActivateThrowableObject));
      else
        SchedulerBase.ScheduleFixed(this.m_ActivateThrowableObjectEvent.Duration, new Action(this.ActivateThrowableObject));
    }
  }

  private void ActivateThrowableObject()
  {
    this.m_InstantiatedThrownObject.SetActive(true);
    this.m_ActivateVisibleObject = true;
    if (!this.m_Item.IsActive())
      this.m_Item.SetVisibleObjectActive(true);
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorActivateThrowableObject", new Action(this.ActivateThrowableObject));
  }

  protected virtual void StartThrow()
  {
    if (this.m_Throwing)
      return;
    this.m_Throwing = true;
    this.m_Thrown = false;
    this.m_Reequipping = false;
    this.m_Reequipped = false;
    if (this.m_Aiming && this.m_ShowTrajectoryOnAim && (UnityEngine.Object) this.m_TrajectoryObject != (UnityEngine.Object) null)
      this.m_TrajectoryObject.ClearTrajectory();
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
  }

  public override void UseItem()
  {
    base.UseItem();
    this.ThrowItem();
    if ((UnityEngine.Object) this.m_Inventory != (UnityEngine.Object) null)
      this.m_Inventory.AdjustItemIdentifierAmount(this.m_Item.ItemIdentifier, -1);
    this.m_Thrown = true;
  }

  public void ThrowItem()
  {
    this.m_InstantiatedThrownObject.transform.parent = (Transform) null;
    GameObjectExtensions.GetCachedComponent<Collider>(this.m_InstantiatedThrownObject).enabled = true;
    if (!this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(false) && Physics.Linecast(this.m_CharacterLocomotion.LookSource.LookPosition(), this.m_InstantiatedTrajectoryObject.transform.position, out this.m_RaycastHit, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore))
      this.m_InstantiatedTrajectoryObject.transform.position = this.m_RaycastHit.point;
    Vector3 vector3 = MathUtility.TransformDirection(this.m_Velocity, Quaternion.LookRotation(this.m_LookSource.LookDirection(((UnityEngine.Object) this.m_ThrowableItemPerpectiveProperties.TrajectoryLocation != (UnityEngine.Object) null ? this.m_ThrowableItemPerpectiveProperties.TrajectoryLocation : this.m_CharacterTransform).TransformPoint(this.m_TrajectoryOffset), false, (int) this.m_ImpactLayers, true), this.m_CharacterLocomotion.Up));
    if ((double) Vector3.Dot(vector3.normalized, this.m_CharacterTransform.forward) < 0.0 && (double) this.m_CharacterTransform.InverseTransformDirection(vector3.normalized).y > 0.0)
      vector3 = this.m_CharacterTransform.up * vector3.magnitude;
    this.m_InstantiatedTrajectoryObject.Initialize(vector3 + this.m_CharacterTransform.forward * this.m_CharacterLocomotion.LocalVelocity.z, Vector3.zero, this.m_Character, false);
    if (this.m_StartLayer == this.m_ThrownLayer)
      return;
    SchedulerBase.ScheduleFixed<GameObject>(this.m_LayerChangeDelay, new Action<GameObject>(this.ChangeThrownLayer), this.m_InstantiatedThrownObject);
  }

  private void ChangeThrownLayer(GameObject thrownObject)
  {
    thrownObject.transform.SetLayerRecursively(this.m_ThrownLayer);
  }

  public override void ItemUseComplete()
  {
    base.ItemUseComplete();
    this.m_Throwing = false;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    if (this.m_DisableVisibleObject || this.m_Inventory.GetItemIdentifierAmount(this.m_Item.ItemIdentifier) <= 0)
      return;
    this.m_Reequipping = true;
    if (this.m_ReequipEvent.WaitForAnimationEvent)
      return;
    this.m_ReequipEventBase = SchedulerBase.ScheduleFixed(this.m_ReequipEvent.Duration, new Action(this.ReequipThrowableItem));
  }

  public override void TryStopItemUse()
  {
    if (!this.m_ThrowOnStopUse || this.m_Thrown)
      return;
    this.StartThrow();
  }

  public override bool CanStopItemUse() => this.m_Thrown && !this.m_Reequipping;

  public override void StopItemUse()
  {
    base.StopItemUse();
    if ((UnityEngine.Object) this.m_Inventory != (UnityEngine.Object) null && this.m_Inventory.GetItemIdentifierAmount(this.m_Item.ItemIdentifier) == 0)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, bool>((object) this.m_Character, "OnNextItemSet", this.m_Item, true);
      this.m_NextItemSet = true;
    }
    this.m_Throwing = this.m_Thrown = false;
    this.m_Reequipping = this.m_Reequipped = false;
    this.m_ActivateVisibleObject = false;
    this.m_InstantiatedThrownObject = (GameObject) null;
    if (!this.m_DisableVisibleObject)
      return;
    this.m_Item.SetVisibleObjectActive(false);
  }

  private void ReequipThrowableItem()
  {
    if (!this.m_Reequipping)
      return;
    SchedulerBase.Cancel(this.m_ReequipEventBase);
    this.m_ReequipEventBase = (ScheduledEventBase) null;
    this.m_Reequipping = false;
    this.m_Reequipped = true;
    this.m_ReequipFrame = Time.frameCount;
    if ((UnityEngine.Object) this.m_Inventory != (UnityEngine.Object) null && this.m_Inventory.GetItemIdentifierAmount(this.m_Item.ItemIdentifier) == 0 || this.m_DisableVisibleObject)
      return;
    this.EnableObjectMeshRenderers(true);
  }

  public override void Unequip()
  {
    base.Unequip();
    if (!this.m_ShowTrajectoryOnAim || !((UnityEngine.Object) this.m_TrajectoryObject != (UnityEngine.Object) null))
      return;
    this.m_TrajectoryObject.ClearTrajectory();
  }

  protected override void OnChangePerspectives(bool firstPersonPerspective)
  {
    base.OnChangePerspectives(firstPersonPerspective);
    this.m_Object = (firstPersonPerspective ? this.m_Item.FirstPersonPerspectiveItem : this.m_Item.ThirdPersonPerspectiveItem).GetVisibleObject();
    this.m_ObjectTransform = this.m_Object.transform;
    this.m_ThrowableItemPerpectiveProperties = this.m_ActivePerspectiveProperties as IThrowableItemPerspectiveProperties;
    if (!this.m_Item.IsActive())
      return;
    if ((UnityEngine.Object) this.m_InstantiatedThrownObject != (UnityEngine.Object) null)
      this.EnableObjectMeshRenderers(this.m_InstantiatedThrownObject.activeSelf);
    else
      this.EnableObjectMeshRenderers(!this.m_Thrown);
    if (!this.m_Throwing || this.m_Thrown)
      return;
    Transform transform = this.m_InstantiatedThrownObject.transform;
    transform.parent = this.m_ObjectTransform.parent;
    Transform throwLocation = this.m_ThrowableItemPerpectiveProperties.ThrowLocation;
    transform.position = throwLocation.position;
    transform.rotation = throwLocation.rotation;
    transform.localScale = throwLocation.localScale;
    this.m_InstantiatedThrownObject.transform.SetLayerRecursively(this.m_StartLayer);
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorReequipThrowableItem", new Action(this.ReequipThrowableItem));
  }
}
