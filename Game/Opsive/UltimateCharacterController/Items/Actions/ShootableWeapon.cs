// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.ShootableWeapon
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Character;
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
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public class ShootableWeapon : UsableItem, IReloadableItem
{
  [Tooltip("The ItemIdentifier that is consumed by the item.")]
  [FormerlySerializedAs("m_ConsumableItemType")]
  [SerializeField]
  protected ItemDefinitionBase m_ConsumableItemDefinition;
  [Tooltip("The mode in which the weapon fires multiple shots.")]
  [SerializeField]
  protected ShootableWeapon.FireMode m_FireMode;
  [Tooltip("Specifies when the weapon should be fired.")]
  [SerializeField]
  protected ShootableWeapon.FireType m_FireType;
  [Tooltip("If using a charge FireType, the minimum amount of time that the weapon must be charged for in order to be fired.")]
  [SerializeField]
  protected float m_MinChargeLength;
  [Tooltip("If using a charge FireType, the amount of time that the weapon must be charged for in order to be fully fired.")]
  [SerializeField]
  protected float m_FullChargeLength;
  [Tooltip("The Item Substate parameter value when charging.")]
  [SerializeField]
  protected int m_ChargeItemSubstateParameterValue = 10;
  [Tooltip("If using a charge FireType, the minimum amount strength that the weapon will use if it isn't fully charged.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_MinChargeStrength = 0.5f;
  [Tooltip("A set of AudioClips that can be played when the weapon is charging.")]
  [SerializeField]
  protected AudioClipSet m_ChargeAudioClipSet = new AudioClipSet();
  [Tooltip("The number of rounds to fire in a single shot.")]
  [SerializeField]
  protected int m_FireCount = 1;
  [Tooltip("If using the Burst FireMode, specifies the number of bursts the weapon can fire.")]
  [SerializeField]
  protected int m_BurstCount = 5;
  [Tooltip("If using the Burst FireMode, specifies the delay before the next burst can occur.")]
  [SerializeField]
  protected float m_BurstDelay = 0.25f;
  [Tooltip("The random spread of the bullets once they are fired.")]
  [Range(0.0f, 360f)]
  [SerializeField]
  protected float m_Spread = 0.01f;
  [Tooltip("Should the weapon fire in the LookSource direction? If false the weapon will be fired in the direction of the weapon.")]
  [SerializeField]
  protected bool m_FireInLookSourceDirection = true;
  [Tooltip("Optionally specify a projectile that the weapon should use.")]
  [SerializeField]
  protected GameObject m_Projectile;
  [Tooltip("The magnitude of the projectile velocity when fired. The direction is determined by the fire direction.")]
  [SerializeField]
  protected float m_ProjectileFireVelocityMagnitude = 10f;
  [Tooltip("Specifies when the projectile should become visible.")]
  [SerializeField]
  protected ShootableWeapon.ProjectileVisiblityType m_ProjectileVisibility;
  [Tooltip("The layer that the projectile should occupy when initially spawned.")]
  [SerializeField]
  protected int m_ProjectileStartLayer = LayerManager.IgnoreRaycast;
  [Tooltip("The layer that the projectile object should change to after being fired.")]
  [SerializeField]
  protected int m_ProjectileFiredLayer = LayerManager.VisualEffect;
  [Tooltip("The amount of time after the object has been fired to change the layer.")]
  [SerializeField]
  protected float m_LayerChangeDelay = 0.1f;
  [Tooltip("The amount of time after another item has been used that the projectile should be enabled again.")]
  [SerializeField]
  protected float m_ProjectileEnableDelayAfterOtherUse = 0.4f;
  [Tooltip("The Item Substate parameter value when the weapon tries to fire but is out of ammo.")]
  [SerializeField]
  protected int m_DryFireItemSubstateParameterValue = 11;
  [Tooltip("A set of AudioClips that can be played when the weapon is out of ammo.")]
  [SerializeField]
  protected AudioClipSet m_DryFireAudioClipSet = new AudioClipSet();
  [Tooltip("The delay until the hitscan is performed after being fired. Set to 0 to fire immediately.")]
  [SerializeField]
  protected float m_HitscanFireDelay;
  [Tooltip("The maximum distance in which the hitscan fire can reach.")]
  [SerializeField]
  protected float m_HitscanFireRange = float.MaxValue;
  [Tooltip("The maximum number of objects the hitscan cast can collide with.")]
  [SerializeField]
  protected int m_MaxHitscanCollisionCount = 15;
  [Tooltip("A LayerMask of the layers that can be hit when fired at.")]
  [SerializeField]
  protected LayerMask m_ImpactLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay);
  [Tooltip("Specifies if the hitscan can detect triggers.")]
  [SerializeField]
  protected QueryTriggerInteraction m_HitscanTriggerInteraction = QueryTriggerInteraction.Ignore;
  [Tooltip("The amount of damage to apply to the hit object.")]
  [SerializeField]
  protected float m_DamageMult = 10f;
  [Tooltip("The amount of force to apply to the hit object.")]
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
  [Tooltip("The number of rounds in the clip.")]
  [SerializeField]
  protected int m_ClipSize = 50;
  [Tooltip("Specifies when the item should be automatically reloaded.")]
  [SerializeField]
  protected Reload.AutoReloadType m_AutoReload = Reload.AutoReloadType.Pickup | Reload.AutoReloadType.Empty;
  [Tooltip("Specifies how the clip should be reloaded.")]
  [SerializeField]
  protected ShootableWeapon.ReloadClipType m_ReloadType;
  [Tooltip("Can the camera zoom during a reload?")]
  [SerializeField]
  protected bool m_ReloadCanCameraZoom = true;
  [Tooltip("Should the crosshairs spread during a recoil?")]
  [SerializeField]
  protected bool m_ReloadCrosshairsSpread = true;
  [Tooltip("Specifies the animator and audio state from a reload.")]
  [SerializeField]
  protected AnimatorAudioStateSet m_ReloadAnimatorAudioStateSet = new AnimatorAudioStateSet();
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemReload animation event or wait for the specified duration before reloading.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReloadEvent = new AnimationEventTrigger(true, 0.0f);
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemReloadComplete animation event or wait for the specified duration before completing the reload.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReloadCompleteEvent = new AnimationEventTrigger(true, 0.0f);
  [Tooltip("The clip that should be played after the item has finished reloading.")]
  [SerializeField]
  protected AudioClipSet m_ReloadCompleteAudioClipSet;
  [Tooltip("Should the weapon clip be detached and attached when reloaded?")]
  [SerializeField]
  protected bool m_ReloadDetachAttachClip;
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemReloadDetachClip animation event or wait for the specified duration before detaching the clip from the weapon.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReloadDetachClipEvent = new AnimationEventTrigger(true, 0.4f);
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemReloadShowProjectile animation event or wait for the specified duration before showing the projectile.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReloadShowProjectileEvent = new AnimationEventTrigger(true, 0.4f);
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemReloadAttachProjectile animation event or wait for the specified duration before parenting the projectile to the fire point.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReloadAttachProjectileEvent = new AnimationEventTrigger(true, 0.6f);
  [Tooltip("The prefab that is dropped when the character is reloading.")]
  [SerializeField]
  protected GameObject m_ReloadDropClip;
  [Tooltip("The amount of time after the clip has been removed to change the layer.")]
  [SerializeField]
  protected float m_ReloadClipLayerChangeDelay = 0.1f;
  [Tooltip("The layer that the clip object should change to after being reloaded.")]
  [SerializeField]
  protected int m_ReloadClipTargetLayer = LayerManager.VisualEffect;
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemReloadDropClip animation event or wait for the specified duration before dropping the clip from the weapon.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReloadDropClipEvent = new AnimationEventTrigger(true, 0.1f);
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemReloadAttachClip animation event or wait for the specified duration before attaching the clip back to the weapon.")]
  [SerializeField]
  protected AnimationEventTrigger m_ReloadAttachClipEvent = new AnimationEventTrigger(true, 0.4f);
  [Tooltip("The amount of positional recoil to add to the item.")]
  [SerializeField]
  protected MinMaxVector3 m_PositionRecoil = new MinMaxVector3(new Vector3(0.0f, 0.0f, -0.3f), new Vector3(0.0f, 0.01f, -0.1f));
  [Tooltip("The amount of rotational recoil to add to the item.")]
  [SerializeField]
  protected MinMaxVector3 m_RotationRecoil = new MinMaxVector3(new Vector3(-0.5f, -0.5f, 0.0f), new Vector3(0.5f, 0.5f, 0.0f));
  [Tooltip("The amount of positional recoil to add to the camera.")]
  [SerializeField]
  protected MinMaxVector3 m_PositionCameraRecoil;
  [Tooltip("The amount of rotational recoil to add to the camera.")]
  [SerializeField]
  protected MinMaxVector3 m_RotationCameraRecoil = new MinMaxVector3(new Vector3(-2f, -1f, 0.0f), new Vector3(-1f, 1f, 0.0f));
  [Tooltip("The percent of the recoil to accumulate to the camera's rest value.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_CameraRecoilAccumulation;
  [Tooltip("Is the recoil force localized to the direct parent?")]
  [SerializeField]
  protected bool m_LocalizeRecoilForce;
  [Tooltip("A reference to the muzzle flash prefab.")]
  [SerializeField]
  protected GameObject m_MuzzleFlash;
  [Tooltip("Should the muzzle flash be pooled? If false a single muzzle flash object will be used.")]
  [SerializeField]
  protected bool m_PoolMuzzleFlash = true;
  [Tooltip("A reference to the shell prefab.")]
  [SerializeField]
  protected GameObject m_Shell;
  [Tooltip("The velocity that the shell should eject at.")]
  [SerializeField]
  protected MinMaxVector3 m_ShellVelocity = new MinMaxVector3(new Vector3(3f, 0.0f, 0.0f), new Vector3(4f, 2f, 0.0f));
  [Tooltip("The torque that the projectile should initialize with.")]
  [SerializeField]
  protected MinMaxVector3 m_ShellTorque = new MinMaxVector3(new Vector3(-50f, -50f, -50f), new Vector3(50f, 50f, 50f));
  [Tooltip("Eject the shell after the specified delay.")]
  [SerializeField]
  protected float m_ShellEjectDelay;
  [Tooltip("A reference to the smoke prefab.")]
  [SerializeField]
  protected GameObject m_Smoke;
  [Tooltip("Spawn the smoke after the specified delay.")]
  [SerializeField]
  protected float m_SmokeSpawnDelay;
  [Tooltip("Optionally specify a tracer that should should appear when the hitscan weapon is fired.")]
  [SerializeField]
  protected GameObject m_Tracer;
  [Tooltip("The length of the tracer if no target is hit.")]
  [SerializeField]
  protected float m_TracerDefaultLength = 100f;
  [Tooltip("Spawn the tracer after the specified delay.")]
  [SerializeField]
  protected float m_TracerSpawnDelay;
  [Tooltip("Should the camera's scope camera be disabled when the character isn't aiming?")]
  [SerializeField]
  protected bool m_DisableScopeCameraOnNoAim;
  [Tooltip("Unity event invoked when the hitscan hits another object.")]
  [SerializeField]
  protected UnityFloatVector3Vector3GameObjectEvent m_OnHitscanImpactEvent;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private Transform m_CharacterTransform;
  private IItemIdentifier m_ConsumableItemIdentifier;
  private bool m_FacingTarget;
  private bool m_Firing;
  private bool m_FireModeCanUse = true;
  private int m_ClipRemaining;
  private int m_UseCount;
  private float m_StartChargeTime = -1f;
  private bool m_WaitForCharge;
  private bool m_Charged;
  private ScheduledEventBase m_ChargeEvent;
  private ScheduledEventBase m_BurstEvent;
  private ScheduledEventBase m_ReloadDetachAttachClipEvent;
  private ScheduledEventBase m_ReloadClipEvent;
  private ScheduledEventBase m_ReloadProjectileEvent;
  private GameObject m_SpawnedProjectile;
  private RaycastHit m_RaycastHit;
  private RaycastHit[] m_HitscanRaycastHits;
  private UnityEngineUtility.RaycastHitComparer m_RaycastHitComparer = new UnityEngineUtility.RaycastHitComparer();
  private IShootableWeaponPerspectiveProperties m_ShootableWeaponPerspectiveProperties;
  private GameObject m_SpawnedMuzzleFlash;
  private bool m_Aiming;
  private bool m_Reloading;
  private bool m_SharedConsumableItemIdentifier;
  private bool m_ReloadInitialized;
  private bool m_TryStopUse;
  private bool m_CanPlayDryFireAnimation;
  private bool m_CanPlayDryFireAudio = true;
  private int m_ActiveSharedConsumableItemIdentifierAmount;
  private Dictionary<Item, int> m_SharedConsumableItemIdentifierAmountMap;
  private int m_TotalReloadAmount;
  private int m_TotalClipAmount;
  private ShootableWeapon.ShowProjectileStatus m_ShowReloadProjectile;
  private Transform m_FirstPersonReloadableClipParent;
  private Vector3 m_FirstPersonReloadableClipLocalPosition;
  private Quaternion m_FirstPersonReloadableClipLocalRotation;
  private Transform m_ThirdPersonReloadableClipParent;
  private Vector3 m_ThirdPersonReloadableClipLocalPosition;
  private Quaternion m_ThirdPersonReloadableClipLocalRotation;
  private GameObject m_FirstPersonReloadAddClip;
  private GameObject m_ThirdPersonReloadAddClip;

  public ItemDefinitionBase ConsumableItemDefinition
  {
    get => this.m_ConsumableItemDefinition;
    set => this.m_ConsumableItemDefinition = value;
  }

  public ShootableWeapon.FireMode Mode
  {
    get => this.m_FireMode;
    set => this.m_FireMode = value;
  }

  public ShootableWeapon.FireType Type
  {
    get => this.m_FireType;
    set => this.m_FireType = value;
  }

  public float MinChargeLength
  {
    get => this.m_MinChargeLength;
    set => this.m_MinChargeLength = value;
  }

  public float FullChargeLength
  {
    get => this.m_FullChargeLength;
    set => this.m_FullChargeLength = value;
  }

  public int ChargeItemSubstateParameterValue
  {
    get => this.m_ChargeItemSubstateParameterValue;
    set => this.m_ChargeItemSubstateParameterValue = value;
  }

  public float MinChargeStrength
  {
    get => this.m_MinChargeStrength;
    set => this.m_MinChargeStrength = value;
  }

  public AudioClipSet ChargeAudioClipSet
  {
    get => this.m_ChargeAudioClipSet;
    set => this.m_ChargeAudioClipSet = value;
  }

  public int FireCount
  {
    get => this.m_FireCount;
    set => this.m_FireCount = value;
  }

  public int BurstCount
  {
    get => this.m_BurstCount;
    set => this.m_BurstCount = value;
  }

  public float BurstDelay
  {
    get => this.m_BurstDelay;
    set => this.m_BurstDelay = value;
  }

  public float Spread
  {
    get => this.m_Spread;
    set => this.m_Spread = value;
  }

  public bool FireInLookSourceDirection
  {
    get => this.m_FireInLookSourceDirection;
    set => this.m_FireInLookSourceDirection = value;
  }

  public GameObject Projectile
  {
    get => this.m_Projectile;
    set => this.m_Projectile = value;
  }

  public float ProjectileFireVelocityMagnitude
  {
    get => this.m_ProjectileFireVelocityMagnitude;
    set => this.m_ProjectileFireVelocityMagnitude = value;
  }

  public ShootableWeapon.ProjectileVisiblityType ProjectileVisiblity
  {
    get => this.m_ProjectileVisibility;
    set => this.m_ProjectileVisibility = value;
  }

  public int ProjectileStartLayer
  {
    get => this.m_ProjectileStartLayer;
    set
    {
      this.m_ProjectileStartLayer = value;
      if (!((UnityEngine.Object) this.m_SpawnedProjectile != (UnityEngine.Object) null))
        return;
      this.m_SpawnedProjectile.layer = this.m_ProjectileStartLayer;
    }
  }

  public int ProjectileFiredLayer
  {
    get => this.m_ProjectileFiredLayer;
    set => this.m_ProjectileFiredLayer = value;
  }

  public float LayerChangeDelay
  {
    get => this.m_LayerChangeDelay;
    set => this.m_LayerChangeDelay = value;
  }

  public float ProjectileEnableDelayAfterOtherUse
  {
    get => this.m_ProjectileEnableDelayAfterOtherUse;
    set => this.m_ProjectileEnableDelayAfterOtherUse = value;
  }

  public int DryFireItemSubstateParameterValue
  {
    get => this.m_DryFireItemSubstateParameterValue;
    set => this.m_DryFireItemSubstateParameterValue = value;
  }

  public AudioClipSet DryFireAudioClipSet
  {
    get => this.m_DryFireAudioClipSet;
    set => this.m_DryFireAudioClipSet = value;
  }

  public float HitscanFireDelay
  {
    get => this.m_HitscanFireDelay;
    set => this.m_HitscanFireDelay = value;
  }

  public float HitscanFireRange
  {
    get => this.m_HitscanFireRange;
    set => this.m_HitscanFireRange = value;
  }

  public LayerMask ImpactLayers
  {
    get => this.m_ImpactLayers;
    set => this.m_ImpactLayers = value;
  }

  public QueryTriggerInteraction HitscanTriggerInteraction
  {
    get => this.m_HitscanTriggerInteraction;
    set => this.m_HitscanTriggerInteraction = value;
  }

  public float DamageMultiplier
  {
    get => this.m_DamageMult;
    set => this.m_DamageMult = value;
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

  public int ClipSize
  {
    get => this.m_ClipSize;
    set => this.m_ClipSize = value;
  }

  public Reload.AutoReloadType AutoReload
  {
    get => this.m_AutoReload;
    set => this.m_AutoReload = value;
  }

  public ShootableWeapon.ReloadClipType ReloadType
  {
    get => this.m_ReloadType;
    set => this.m_ReloadType = value;
  }

  public bool CanCameraZoom
  {
    get => this.m_ReloadCanCameraZoom;
    set => this.m_ReloadCanCameraZoom = value;
  }

  public bool ReloadCrosshairsSpread
  {
    get => this.m_ReloadCrosshairsSpread;
    set => this.m_ReloadCrosshairsSpread = value;
  }

  public AnimatorAudioStateSet ReloadAnimatorAudioStateSet
  {
    get => this.m_ReloadAnimatorAudioStateSet;
    set => this.m_ReloadAnimatorAudioStateSet = value;
  }

  public AnimationEventTrigger ReloadEvent
  {
    get => this.m_ReloadEvent;
    set => this.m_ReloadEvent = value;
  }

  public AnimationEventTrigger ReloadCompleteEvent
  {
    get => this.m_ReloadCompleteEvent;
    set => this.m_ReloadCompleteEvent = value;
  }

  public AudioClipSet ReloadCompleteAudioClipSet
  {
    get => this.m_ReloadCompleteAudioClipSet;
    set => this.m_ReloadCompleteAudioClipSet = value;
  }

  public bool ReloadDetachAttachClip
  {
    get => this.m_ReloadDetachAttachClip;
    set => this.m_ReloadDetachAttachClip = value;
  }

  public AnimationEventTrigger ReloadDetachClipEvent
  {
    get => this.m_ReloadDetachClipEvent;
    set => this.m_ReloadDetachClipEvent = value;
  }

  public AnimationEventTrigger ReloadShowProjectileEvent
  {
    get => this.m_ReloadShowProjectileEvent;
    set => this.m_ReloadShowProjectileEvent = value;
  }

  public AnimationEventTrigger ReloadAttachProjectileEvent
  {
    get => this.m_ReloadAttachProjectileEvent;
    set => this.m_ReloadAttachProjectileEvent = value;
  }

  public GameObject ReloadDropClip
  {
    get => this.m_ReloadDropClip;
    set => this.m_ReloadDropClip = value;
  }

  public float ReloadClipLayerChangeDelay
  {
    get => this.m_ReloadClipLayerChangeDelay;
    set => this.m_ReloadClipLayerChangeDelay = value;
  }

  public int ReloadClipTargetLayer
  {
    get => this.m_ReloadClipTargetLayer;
    set => this.m_ReloadClipTargetLayer = value;
  }

  public AnimationEventTrigger ReloadDropClipEvent
  {
    get => this.m_ReloadDropClipEvent;
    set => this.m_ReloadDropClipEvent = value;
  }

  public AnimationEventTrigger ReloadAttachClipEvent
  {
    get => this.m_ReloadAttachClipEvent;
    set => this.m_ReloadAttachClipEvent = value;
  }

  public MinMaxVector3 PositionRecoil
  {
    get => this.m_PositionRecoil;
    set => this.m_PositionRecoil = value;
  }

  public MinMaxVector3 RotationRecoil
  {
    get => this.m_RotationRecoil;
    set => this.m_RotationRecoil = value;
  }

  public MinMaxVector3 PositionCameraRecoil
  {
    get => this.m_PositionCameraRecoil;
    set => this.m_PositionCameraRecoil = value;
  }

  public MinMaxVector3 RotationCameraRecoil
  {
    get => this.m_RotationCameraRecoil;
    set => this.m_RotationCameraRecoil = value;
  }

  public float CameraRecoilAccumulation
  {
    get => this.m_CameraRecoilAccumulation;
    set => this.m_CameraRecoilAccumulation = value;
  }

  public bool LocalizeRecoilForce
  {
    get => this.m_LocalizeRecoilForce;
    set => this.m_LocalizeRecoilForce = value;
  }

  public GameObject MuzzleFlash
  {
    get => this.m_MuzzleFlash;
    set => this.m_MuzzleFlash = value;
  }

  public bool PoolMuzzleFlash
  {
    get => this.m_PoolMuzzleFlash;
    set => this.m_PoolMuzzleFlash = value;
  }

  public GameObject Shell
  {
    get => this.m_Shell;
    set => this.m_Shell = value;
  }

  public MinMaxVector3 ShellVelocity
  {
    get => this.m_ShellVelocity;
    set => this.m_ShellVelocity = value;
  }

  public MinMaxVector3 ShellTorque
  {
    get => this.m_ShellTorque;
    set => this.m_ShellTorque = value;
  }

  public float ShellEjectDelay
  {
    get => this.m_ShellEjectDelay;
    set => this.m_ShellEjectDelay = value;
  }

  public GameObject Smoke
  {
    get => this.m_Smoke;
    set => this.m_Smoke = value;
  }

  public float SmokeSpawnDelay
  {
    get => this.m_SmokeSpawnDelay;
    set => this.m_SmokeSpawnDelay = value;
  }

  public GameObject Tracer
  {
    get => this.m_Tracer;
    set => this.m_Tracer = value;
  }

  public float TracerDefaultLength
  {
    get => this.m_TracerDefaultLength;
    set => this.m_TracerDefaultLength = value;
  }

  public float TracerSpawnDelay
  {
    get => this.m_TracerSpawnDelay;
    set => this.m_TracerSpawnDelay = value;
  }

  public bool DisableScopeCameraOnNoAim
  {
    get => this.m_DisableScopeCameraOnNoAim;
    set => this.m_DisableScopeCameraOnNoAim = value;
  }

  public UnityFloatVector3Vector3GameObjectEvent OnHitscanImpactEvent
  {
    get => this.m_OnHitscanImpactEvent;
    set => this.m_OnHitscanImpactEvent = value;
  }

  private int ClipRemaining
  {
    get => this.m_ClipRemaining;
    set
    {
      this.m_ClipRemaining = value;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, IItemIdentifier, int>((object) this.m_Character, "OnItemUseConsumableItemIdentifier", this.m_Item, this.m_ConsumableItemIdentifier, this.m_ClipRemaining);
    }
  }

  public IShootableWeaponPerspectiveProperties ShootableWeaponPerspectiveProperties
  {
    get => this.m_ShootableWeaponPerspectiveProperties;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    this.m_CharacterTransform = this.m_Character.transform;
    if ((UnityEngine.Object) this.m_ConsumableItemDefinition != (UnityEngine.Object) null)
      this.m_ConsumableItemIdentifier = this.m_ConsumableItemDefinition.CreateItemIdentifier();
    if ((UnityEngine.Object) this.m_Item.ThirdPersonPerspectiveItem != (UnityEngine.Object) null)
      Opsive.UltimateCharacterController.Audio.AudioManager.SetReserveCount(this.m_Item.ThirdPersonPerspectiveItem.GetVisibleObject(), 1);
    this.m_ReloadAnimatorAudioStateSet.DeserializeAnimatorAudioStateSelector(this.m_Item, this.m_CharacterLocomotion);
    this.m_ReloadAnimatorAudioStateSet.Awake(this.m_Item.gameObject);
    this.m_ShootableWeaponPerspectiveProperties = this.m_ActivePerspectiveProperties as IShootableWeaponPerspectiveProperties;
    this.m_HitscanRaycastHits = new RaycastHit[this.m_MaxHitscanCollisionCount];
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item>((object) this.m_Character, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnInventoryUnequipItem", new Action<Item, int>(this.OnUnequipItem));
  }

  protected override void Start()
  {
    base.Start();
    if (this.m_ShootableWeaponPerspectiveProperties != null)
      return;
    this.m_ShootableWeaponPerspectiveProperties = this.m_ActivePerspectiveProperties as IShootableWeaponPerspectiveProperties;
    if (this.m_ShootableWeaponPerspectiveProperties != null)
      return;
    Debug.LogError((object) $"Error: The First/Third Person Shootable Weapon Properties component cannot be found for the Item {this.name}.{$"Ensure the component exists and the component's Action ID matches the Action ID of the Item ({this.m_ID})."}");
  }

  public override void WillEquip()
  {
    bool flag = false;
    if (this.m_ReloadInitialized)
      return;
    ItemSetManagerBase component;
    if (this.m_SharedConsumableItemIdentifier && (UnityEngine.Object) (component = this.m_Inventory.GetComponent<ItemSetManagerBase>()) != (UnityEngine.Object) null)
    {
      for (int index = 0; index < this.m_Inventory.SlotCount; ++index)
      {
        IItemIdentifier equipItemIdentifier = component.GetEquipItemIdentifier(index);
        if (equipItemIdentifier != null)
        {
          Item obj = this.m_Inventory.GetItem(equipItemIdentifier, index);
          if (!((UnityEngine.Object) obj == (UnityEngine.Object) null) && !((UnityEngine.Object) obj == (UnityEngine.Object) this.m_Item))
          {
            foreach (ItemAction itemAction in obj.ItemActions)
            {
              ShootableWeapon shootableWeapon = itemAction as ShootableWeapon;
              if (!((UnityEngine.Object) shootableWeapon == (UnityEngine.Object) null) && shootableWeapon.GetConsumableItemIdentifier() == this.m_ConsumableItemIdentifier && shootableWeapon.ClipRemaining != 0)
              {
                int identifierAmount = this.m_Inventory.GetItemIdentifierAmount(this.m_ConsumableItemIdentifier);
                if (shootableWeapon.ClipSize + this.m_ClipSize >= identifierAmount)
                {
                  int num = shootableWeapon.ClipRemaining + this.m_ClipRemaining + identifierAmount;
                  int amount = Mathf.FloorToInt((float) (shootableWeapon.ClipRemaining - (num - num / 2)));
                  if (amount > 0)
                  {
                    shootableWeapon.ClipRemaining -= amount;
                    this.m_Inventory.Pickup(this.m_ConsumableItemIdentifier, amount, -1, false, false, false);
                    flag = true;
                  }
                }
              }
            }
          }
        }
      }
    }
    if (this.CanReloadItem(false))
    {
      int identifierAmount = this.m_ActiveSharedConsumableItemIdentifierAmount;
      if (flag)
        --this.m_ActiveSharedConsumableItemIdentifierAmount;
      this.ReloadItem(true);
      this.m_ActiveSharedConsumableItemIdentifierAmount = identifierAmount;
    }
    this.m_ReloadInitialized = true;
  }

  public override void Equip()
  {
    base.Equip();
    this.DetermineVisibleProjectile(false);
    this.DetermineVisibleScopeCamera();
    this.m_CanPlayDryFireAnimation = this.ClipRemaining == 0;
    Opsive.Shared.Events.EventHandler.RegisterEvent<IUsableItem, bool>((object) this.m_Character, "OnItemStartUse", new Action<IUsableItem, bool>(this.ItemStartUse));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorItemReloadDetachClip", new Action(this.DetachClip));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorItemReloadAttachClip", new Action(this.AttachClip));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorItemReloadDropClip", new Action(this.DropClip));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorItemReloadShowProjectile", new Action(this.ShowReloadProjectile));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnAnimatorItemReloadAttachProjectile", new Action(this.AttachReloadProjectile));
  }

  public override IItemIdentifier GetConsumableItemIdentifier() => this.m_ConsumableItemIdentifier;

  public override void SetConsumableItemIdentifierAmount(int amount) => this.ClipRemaining = amount;

  public override int GetConsumableItemIdentifierAmount() => this.ClipRemaining;

  public override void RemoveConsumableItemIdentifierAmount() => this.ClipRemaining = 0;

  public override int GetItemSubstateIndex()
  {
    if (this.m_Firing)
    {
      if (this.m_ConsumableItemIdentifier != null && this.m_CanPlayDryFireAnimation)
        return this.m_DryFireItemSubstateParameterValue;
      if (this.m_FireType == ShootableWeapon.FireType.Instant)
        return Mathf.Max(1, base.GetItemSubstateIndex());
      if ((double) this.m_StartChargeTime != -1.0)
        return this.m_WaitForCharge ? this.m_ChargeItemSubstateParameterValue : Mathf.Max(1, base.GetItemSubstateIndex());
    }
    return -1;
  }

  public override bool CanUseItem(ItemAbility itemAbility, UsableItem.UseAbilityState abilityState)
  {
    return base.CanUseItem(itemAbility, abilityState) && this.m_FireModeCanUse && (!this.m_Reloading || this.m_ReloadType != ShootableWeapon.ReloadClipType.Full && this.m_ClipRemaining != 0) && this.m_ShootableWeaponPerspectiveProperties.CanFire(abilityState == UsableItem.UseAbilityState.Update, this.m_FireInLookSourceDirection && !this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(true)) && (abilityState != UsableItem.UseAbilityState.Start || !this.m_Firing);
  }

  public override void StartItemUse(ItemAbility itemAbility)
  {
    base.StartItemUse(itemAbility);
    if (!this.IsItemInUse())
      return;
    this.m_FacingTarget = false;
    this.m_UseCount = 0;
    this.m_TryStopUse = false;
    this.m_Charged = false;
    this.m_WaitForCharge = false;
    this.m_StartChargeTime = -1f;
    this.DetermineVisibleProjectile(false);
    this.BurstReset();
    this.m_CanPlayDryFireAnimation = this.ClipRemaining == 0;
    this.m_CanPlayDryFireAudio = true;
  }

  public override void UseItemUpdate()
  {
    base.UseItemUpdate();
    if (this.m_FacingTarget || !this.m_ShootableWeaponPerspectiveProperties.CanFire(true, this.m_FireInLookSourceDirection && !this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(true)))
      return;
    this.m_FacingTarget = true;
    this.m_Firing = true;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
  }

  public override void UseItem()
  {
    if (this.m_ConsumableItemIdentifier != null && this.ClipRemaining == 0)
    {
      if (!this.m_Reloading && this.m_FireModeCanUse && this.m_CanPlayDryFireAudio)
      {
        this.m_DryFireAudioClipSet.PlayAudioClip(this.m_Item.GetVisibleObject());
        this.m_CanPlayDryFireAnimation = true;
        this.m_CanPlayDryFireAudio = false;
      }
      this.m_NextAllowedUseTime = Time.time + this.m_UseRate;
      this.m_FireModeCanUse = this.m_FireMode == ShootableWeapon.FireMode.FullAuto;
    }
    else if (this.m_FireType == ShootableWeapon.FireType.Instant)
    {
      this.Fire(1f);
    }
    else
    {
      if (this.m_WaitForCharge)
        return;
      this.m_StartChargeTime = Time.time;
      this.m_Charged = false;
      this.m_WaitForCharge = true;
      this.m_ChargeAudioClipSet.PlayAudioClip(this.m_Item.GetVisibleObject(), 0);
      this.m_ChargeEvent = SchedulerBase.ScheduleFixed(this.m_FullChargeLength, new Action(this.OnCharged));
      this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    }
  }

  public override bool IsItemUsePending()
  {
    return this.m_FireType != ShootableWeapon.FireType.Instant && this.m_WaitForCharge;
  }

  private void OnCharged()
  {
    this.m_Charged = true;
    this.m_ChargeEvent = (ScheduledEventBase) null;
    if (this.m_FireType != ShootableWeapon.FireType.ChargeAndFire)
      return;
    this.m_WaitForCharge = false;
    this.m_ChargeAudioClipSet.Stop(this.m_Item.GetVisibleObject(), 0);
    this.Fire(1f);
  }

  public virtual void Fire(float strength)
  {
    base.UseItem();
    this.m_Firing = true;
    ++this.m_UseCount;
    if (this.m_FireMode == ShootableWeapon.FireMode.Burst)
    {
      this.m_FireModeCanUse = this.m_UseCount < this.m_BurstCount;
      if (!this.m_FireModeCanUse)
        this.m_BurstEvent = SchedulerBase.ScheduleFixed(this.m_BurstDelay, new Action(this.BurstReset));
    }
    else
      this.m_FireModeCanUse = this.m_FireMode == ShootableWeapon.FireMode.FullAuto;
    this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
    if (this.m_ConsumableItemIdentifier != null)
      --this.ClipRemaining;
    for (int index = 0; index < this.m_FireCount; ++index)
    {
      if ((bool) (UnityEngine.Object) this.m_Projectile)
        this.ProjectileFire(strength);
      else
        SchedulerBase.Schedule<float>(this.m_HitscanFireDelay, new Action<float>(this.HitscanFire), strength);
    }
    this.ApplyFireEffects();
  }

  private void ProjectileFire(float strength)
  {
    Vector3 position = this.m_ShootableWeaponPerspectiveProperties.FirePointLocation.position;
    Quaternion quaternion = Quaternion.LookRotation(this.FireDirection(position));
    if ((UnityEngine.Object) this.m_SpawnedProjectile == (UnityEngine.Object) null)
    {
      this.m_SpawnedProjectile = ObjectPoolBase.Instantiate(this.m_Projectile, position, quaternion * this.m_Projectile.transform.rotation);
    }
    else
    {
      if (this.m_FireInLookSourceDirection && !this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(false) && Physics.Linecast(this.m_LookSource.LookPosition(), this.m_SpawnedProjectile.transform.position, out this.m_RaycastHit, (int) this.m_ImpactLayers, QueryTriggerInteraction.Ignore))
      {
        bool flag = true;
        UltimateCharacterLocomotion cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(this.m_RaycastHit.transform.gameObject);
        if ((UnityEngine.Object) cachedParentComponent != (UnityEngine.Object) null && (UnityEngine.Object) cachedParentComponent == (UnityEngine.Object) this.m_CharacterLocomotion)
          flag = false;
        if (flag)
          this.m_SpawnedProjectile.transform.position = this.m_RaycastHit.point;
        Opsive.Shared.Events.EventHandler.ExecuteEvent<GameObject, bool>((object) this.m_Character, "OnShootableWeaponShowProjectile", this.m_SpawnedProjectile, false);
      }
      this.m_SpawnedProjectile.transform.parent = (Transform) null;
    }
    if (this.m_ProjectileStartLayer != this.m_ProjectileFiredLayer)
      SchedulerBase.ScheduleFixed<GameObject>(this.m_LayerChangeDelay, new Action<GameObject>(this.ChangeFiredLayer), this.m_SpawnedProjectile);
    Opsive.UltimateCharacterController.Objects.Projectile cachedComponent = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Objects.Projectile>(this.m_SpawnedProjectile);
    float num = GameObjectExtensions.GetCachedComponent<CharacterObject>(this.m_Character).beUnit.GetAttrValue(AttributeType.Attack, AttributeStateType.Final, false) * this.DamageMultiplier;
    Vector3 velocity = quaternion * Vector3.forward * this.m_ProjectileFireVelocityMagnitude * strength;
    Vector3 zero = Vector3.zero;
    double damageAmount = (double) num;
    double impactForce = (double) this.m_ImpactForce;
    int impactForceFrames = this.m_ImpactForceFrames;
    LayerMask impactLayers = this.m_ImpactLayers;
    string impactStateName = this.m_ImpactStateName;
    double stateDisableTimer = (double) this.m_ImpactStateDisableTimer;
    SurfaceImpact surfaceImpact = this.m_SurfaceImpact;
    GameObject character = this.m_Character;
    cachedComponent.Initialize(velocity, zero, (float) damageAmount, (float) impactForce, impactForceFrames, impactLayers, impactStateName, (float) stateDisableTimer, surfaceImpact, character, true);
    this.m_SpawnedProjectile = (GameObject) null;
  }

  private void ChangeFiredLayer(GameObject projectileObject)
  {
    projectileObject.transform.SetLayerRecursively(this.m_ProjectileFiredLayer);
  }

  private void DetermineVisibleProjectile(bool forceDisable)
  {
    if ((UnityEngine.Object) this.m_Projectile == (UnityEngine.Object) null || this.m_ProjectileVisibility == ShootableWeapon.ProjectileVisiblityType.OnFire)
      return;
    bool flag = !forceDisable && this.m_Item.IsActive() && (this.m_ProjectileVisibility == ShootableWeapon.ProjectileVisiblityType.Always || this.m_Aiming && this.m_ProjectileVisibility == ShootableWeapon.ProjectileVisiblityType.OnAim || this.m_ShowReloadProjectile != ShootableWeapon.ShowProjectileStatus.NotShown && this.m_ProjectileVisibility == ShootableWeapon.ProjectileVisiblityType.OnReload);
    if (flag && this.m_ClipRemaining == 0 && this.m_ShowReloadProjectile == ShootableWeapon.ShowProjectileStatus.NotShown)
      return;
    if (flag)
    {
      if ((UnityEngine.Object) this.m_SpawnedProjectile == (UnityEngine.Object) null)
      {
        this.m_SpawnedProjectile = ObjectPoolBase.Instantiate(this.m_Projectile);
        this.m_SpawnedProjectile.transform.SetLayerRecursively(this.m_ProjectileStartLayer);
        if (this.m_ShowReloadProjectile == ShootableWeapon.ShowProjectileStatus.AttachmentLocation)
        {
          this.m_SpawnedProjectile.transform.SetParentOrigin(this.m_ShootableWeaponPerspectiveProperties.ReloadProjectileAttachment);
          this.m_SpawnedProjectile.layer = this.m_ShootableWeaponPerspectiveProperties.ReloadProjectileAttachment.gameObject.layer;
        }
        else
          this.m_SpawnedProjectile.transform.SetParentOrigin(this.m_ShootableWeaponPerspectiveProperties.FirePointLocation);
      }
      else if (this.m_ShowReloadProjectile == ShootableWeapon.ShowProjectileStatus.FirePointLocation)
        this.m_SpawnedProjectile.transform.parent = this.m_ShootableWeaponPerspectiveProperties.FirePointLocation;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameObject, bool>((object) this.m_Character, "OnShootableWeaponShowProjectile", this.m_SpawnedProjectile, true);
    }
    else
    {
      if (!((UnityEngine.Object) this.m_SpawnedProjectile != (UnityEngine.Object) null))
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<GameObject, bool>((object) this.m_Character, "OnShootableWeaponShowProjectile", this.m_SpawnedProjectile, false);
      ObjectPoolBase.Destroy(this.m_SpawnedProjectile);
      this.m_SpawnedProjectile = (GameObject) null;
    }
  }

  private void DetermineVisibleScopeCamera()
  {
    if (this.m_ShootableWeaponPerspectiveProperties == null || !((UnityEngine.Object) this.m_ShootableWeaponPerspectiveProperties.ScopeCamera != (UnityEngine.Object) null))
      return;
    this.m_ShootableWeaponPerspectiveProperties.ScopeCamera.SetActive(!this.m_DisableScopeCameraOnNoAim || this.m_Aiming);
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
    this.DetermineVisibleProjectile(false);
    this.DetermineVisibleScopeCamera();
  }

  private void ZoneScanFire(float strength)
  {
    Vector3 vector3 = (!this.m_FireInLookSourceDirection ? 0 : (!this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(false) ? 1 : 0)) != 0 ? this.m_LookSource.LookPosition() : this.m_ShootableWeaponPerspectiveProperties.FirePointLocation.position;
    GameObject gameObject = (GameObject) null;
    Vector3 normalized = (gameObject.transform.position - vector3).normalized;
    float amount = GameObjectExtensions.GetCachedComponent<CharacterObject>(this.m_Character).beUnit.GetAttrValue(AttributeType.Attack, AttributeStateType.Final, false) * this.m_DamageMult;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float, Vector3, Vector3, GameObject, object, Collider>((object) gameObject, "OnObjectImpact", amount, gameObject.transform.position, normalized * this.m_ImpactForce * strength, this.m_Character, (object) this, (Collider) null);
    if (this.m_OnHitscanImpactEvent != null)
      this.m_OnHitscanImpactEvent.Invoke(amount, gameObject.transform.position, normalized * this.m_ImpactForce * strength, this.m_Character);
    if ((double) amount > 0.0)
    {
      Health cachedParentComponent;
      if ((UnityEngine.Object) (cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Health>(gameObject)) != (UnityEngine.Object) null)
        cachedParentComponent.Damage(amount, gameObject.transform.position, normalized, this.m_ImpactForce * strength, this.m_ImpactForceFrames, 0.0f, this.m_Character, (object) this, (Collider) null);
      else if ((double) this.m_ImpactForce > 0.0 && (UnityEngine.Object) gameObject.GetComponent<Rigidbody>() != (UnityEngine.Object) null && !gameObject.GetComponent<Rigidbody>().isKinematic)
        gameObject.GetComponent<Rigidbody>().AddForceAtPosition(normalized * this.m_ImpactForce * strength * 50f, gameObject.transform.position);
    }
    if ((UnityEngine.Object) this.m_Tracer != (UnityEngine.Object) null)
      SchedulerBase.ScheduleFixed<Vector3>(this.m_TracerSpawnDelay, new Action<Vector3>(this.AddHitscanTracer), gameObject.transform.position);
    if (string.IsNullOrEmpty(this.m_ImpactStateName))
      return;
    StateManager.SetState(gameObject, this.m_ImpactStateName, true);
    if ((double) this.m_ImpactStateDisableTimer == -1.0)
      return;
    StateManager.DeactivateStateTimer(gameObject, this.m_ImpactStateName, this.m_ImpactStateDisableTimer);
  }

  private void HitscanFire(float strength)
  {
    int num = !this.m_FireInLookSourceDirection ? 0 : (!this.m_CharacterLocomotion.ActiveMovementType.UseIndependentLook(false) ? 1 : 0);
    Vector3 vector3_1 = num != 0 ? this.m_LookSource.LookPosition() : this.m_ShootableWeaponPerspectiveProperties.FirePointLocation.position;
    Vector3 vector3_2 = this.FireDirection(vector3_1);
    Ray ray = new Ray(vector3_1, vector3_2);
    if (num != 0 && !this.m_CharacterLocomotion.FirstPersonPerspective)
    {
      Vector3 vector3_3 = this.m_CharacterTransform.InverseTransformPoint(vector3_1) with
      {
        y = 0.0f
      };
      ray.origin = ray.GetPoint(vector3_3.magnitude);
    }
    int arrayCount = Physics.RaycastNonAlloc(ray, this.m_HitscanRaycastHits, this.m_HitscanFireRange * strength, this.m_ImpactLayers.value, this.m_HitscanTriggerInteraction);
    bool flag = false;
    for (int k = 0; k < arrayCount; ++k)
    {
      RaycastHit hit = QuickSelect.SmallestK<RaycastHit>(this.m_HitscanRaycastHits, arrayCount, k, (IComparer<RaycastHit>) this.m_RaycastHitComparer);
      GameObject gameObject = hit.transform.gameObject;
      if (!gameObject.transform.IsChildOf(this.m_CharacterTransform))
      {
        float amount = GameObjectExtensions.GetCachedComponent<CharacterObject>(this.m_Character).beUnit.GetAttrValue(AttributeType.Attack, AttributeStateType.Final, false);
        ShieldCollider cachedComponent;
        if ((UnityEngine.Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<ShieldCollider>(gameObject)) != (UnityEngine.Object) null)
          amount = cachedComponent.Shield.Damage((object) this, amount);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<float, Vector3, Vector3, GameObject, object, Collider>((object) hit.transform.gameObject, "OnObjectImpact", amount, hit.point, vector3_2 * this.m_ImpactForce * strength, this.m_Character, (object) this, hit.collider);
        if (this.m_OnHitscanImpactEvent != null)
          this.m_OnHitscanImpactEvent.Invoke(amount, hit.point, vector3_2 * this.m_ImpactForce * strength, this.m_Character);
        if ((double) amount > 0.0)
        {
          Health cachedParentComponent;
          if ((UnityEngine.Object) (cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<Health>(gameObject)) != (UnityEngine.Object) null)
            cachedParentComponent.Damage(amount, hit.point, vector3_2, this.m_ImpactForce * strength, this.m_ImpactForceFrames, 0.0f, this.m_Character, (object) this, hit.collider);
          else if ((double) this.m_ImpactForce > 0.0 && (UnityEngine.Object) hit.rigidbody != (UnityEngine.Object) null && !hit.rigidbody.isKinematic)
            hit.rigidbody.AddForceAtPosition(vector3_2 * this.m_ImpactForce * strength * 50f, hit.point);
        }
        if ((UnityEngine.Object) this.m_Tracer != (UnityEngine.Object) null)
          SchedulerBase.ScheduleFixed<Vector3>(this.m_TracerSpawnDelay, new Action<Vector3>(this.AddHitscanTracer), hit.point);
        if (!string.IsNullOrEmpty(this.m_ImpactStateName))
        {
          StateManager.SetState(gameObject, this.m_ImpactStateName, true);
          if ((double) this.m_ImpactStateDisableTimer != -1.0)
            StateManager.DeactivateStateTimer(gameObject, this.m_ImpactStateName, this.m_ImpactStateDisableTimer);
        }
        Opsive.UltimateCharacterController.SurfaceSystem.SurfaceManager.SpawnEffect(hit, this.m_SurfaceImpact, this.m_CharacterLocomotion.GravityDirection, this.m_CharacterLocomotion.TimeScale, this.m_Item.GetVisibleObject());
        flag = true;
        break;
      }
    }
    if (flag || !((UnityEngine.Object) this.m_Tracer != (UnityEngine.Object) null))
      return;
    SchedulerBase.ScheduleFixed<Vector3>(this.m_TracerSpawnDelay, new Action<Vector3>(this.AddHitscanTracer), MathUtility.TransformPoint(vector3_1, Quaternion.LookRotation(vector3_2), new Vector3(0.0f, 0.0f, this.m_TracerDefaultLength)));
  }

  protected virtual void AddHitscanTracer(Vector3 position)
  {
    Transform tracerLocation = this.m_ShootableWeaponPerspectiveProperties.TracerLocation;
    Opsive.UltimateCharacterController.Objects.ItemAssist.Tracer cachedComponent = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Objects.ItemAssist.Tracer>(ObjectPoolBase.Instantiate(this.m_Tracer, tracerLocation.position, tracerLocation.rotation));
    if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
      return;
    cachedComponent.Initialize(position);
  }

  private Vector3 FireDirection(Vector3 firePoint)
  {
    Vector3 axis = this.m_FireInLookSourceDirection ? this.m_LookSource.LookDirection(firePoint, false, (int) this.m_ImpactLayers, true) : this.m_ShootableWeaponPerspectiveProperties.FirePointLocation.forward;
    if ((double) this.m_Spread > 0.0)
      axis += Quaternion.AngleAxis((float) UnityEngine.Random.Range(0, 360), axis) * this.m_CharacterLocomotion.Up * UnityEngine.Random.Range(0.0f, this.m_Spread / 360f);
    return axis;
  }

  protected virtual void ApplyFireEffects()
  {
    if ((UnityEngine.Object) this.m_MuzzleFlash != (UnityEngine.Object) null)
      this.SpawnMuzzleFlash();
    if ((UnityEngine.Object) this.m_Shell != (UnityEngine.Object) null)
      SchedulerBase.Schedule(this.m_ShellEjectDelay, new Action(this.EjectShell));
    if ((UnityEngine.Object) this.m_Smoke != (UnityEngine.Object) null)
      SchedulerBase.Schedule(this.m_SmokeSpawnDelay, new Action(this.SpawnSmoke));
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, Vector3, Vector3, bool>((object) this.m_Character, "OnAddSecondaryForce", this.m_Item.SlotID, this.m_PositionRecoil.RandomValue, this.m_RotationRecoil.RandomValue, !this.m_LocalizeRecoilForce);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Vector3, Vector3, float>((object) this.m_Character, "OnAddSecondaryCameraForce", this.m_PositionCameraRecoil.RandomValue, this.m_RotationCameraRecoil.RandomValue, this.m_CameraRecoilAccumulation);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_Character, "OnAddCrosshairsSpread", true, true);
  }

  private void SpawnMuzzleFlash()
  {
    if (this.m_PoolMuzzleFlash || (UnityEngine.Object) this.m_SpawnedMuzzleFlash == (UnityEngine.Object) null)
      this.m_SpawnedMuzzleFlash = ObjectPoolBase.Instantiate(this.m_MuzzleFlash, Vector3.zero, Quaternion.identity);
    Transform muzzleFlashLocation = this.m_ShootableWeaponPerspectiveProperties.MuzzleFlashLocation;
    this.m_SpawnedMuzzleFlash.transform.parent = muzzleFlashLocation;
    this.m_SpawnedMuzzleFlash.transform.localScale = this.m_MuzzleFlash.transform.localScale;
    this.m_SpawnedMuzzleFlash.transform.position = muzzleFlashLocation.position + this.m_MuzzleFlash.transform.position;
    this.m_SpawnedMuzzleFlash.transform.localRotation = Quaternion.Euler(this.m_MuzzleFlash.transform.eulerAngles with
    {
      z = (float) UnityEngine.Random.Range(0, 360)
    });
    Opsive.UltimateCharacterController.Objects.MuzzleFlash cachedComponent = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Objects.MuzzleFlash>(this.m_SpawnedMuzzleFlash);
    if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
      return;
    cachedComponent.Show(this.m_Item, this.m_ID, this.m_PoolMuzzleFlash, this.m_CharacterLocomotion);
  }

  private void EjectShell()
  {
    Transform shellLocation = this.m_ShootableWeaponPerspectiveProperties.ShellLocation;
    Opsive.UltimateCharacterController.Objects.ItemAssist.Shell cachedComponent = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Objects.ItemAssist.Shell>(ObjectPoolBase.Instantiate(this.m_Shell, shellLocation.position, shellLocation.rotation));
    if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
      return;
    GameObject visibleObject = this.m_Item.ActivePerspectiveItem.GetVisibleObject();
    cachedComponent.Initialize(visibleObject.transform.TransformDirection(this.m_ShellVelocity.RandomValue), this.m_ShellTorque.RandomValue, this.m_Character);
  }

  private void SpawnSmoke()
  {
    Transform smokeLocation = this.m_ShootableWeaponPerspectiveProperties.SmokeLocation;
    Opsive.UltimateCharacterController.Objects.ItemAssist.Smoke cachedComponent = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Objects.ItemAssist.Smoke>(ObjectPoolBase.Instantiate(this.m_Smoke, smokeLocation.position, smokeLocation.rotation));
    if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
      return;
    cachedComponent.Show(this.m_Item, this.m_ID, this.m_CharacterLocomotion);
  }

  private void BurstReset()
  {
    this.m_BurstEvent = (ScheduledEventBase) null;
    if (this.m_TryStopUse)
      return;
    this.m_UseCount = 0;
    this.m_FireModeCanUse = true;
  }

  public override void ItemUseComplete()
  {
    base.ItemUseComplete();
    this.m_Firing = false;
    if (this.ClipRemaining != 0 || (this.m_AutoReload & Reload.AutoReloadType.Empty) == (Reload.AutoReloadType) 0)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int, IItemIdentifier, bool, bool>((object) this.m_Character, "OnItemTryReload", this.m_Item.SlotID, this.m_ConsumableItemIdentifier, false, false);
  }

  public override void TryStopItemUse()
  {
    base.TryStopItemUse();
    this.m_TryStopUse = true;
    if (this.m_FireType == ShootableWeapon.FireType.Instant || !this.m_FireModeCanUse)
      return;
    this.m_ChargeAudioClipSet.Stop(this.m_Item.GetVisibleObject(), 0);
    this.m_WaitForCharge = false;
    if (!this.m_Charged)
    {
      if ((double) this.m_StartChargeTime != -1.0 && (double) Time.time > (double) this.m_StartChargeTime + (double) this.m_MinChargeLength)
      {
        this.Fire(this.m_MinChargeStrength + (1f - this.m_MinChargeStrength) * Mathf.Clamp01((float) (((double) Time.time - (double) this.m_StartChargeTime) / ((double) this.m_FullChargeLength - (double) this.m_MinChargeLength))));
      }
      else
      {
        this.m_StartChargeTime = -1f;
        this.m_CharacterLocomotion.UpdateItemAbilityAnimatorParameters();
      }
      SchedulerBase.Cancel(this.m_ChargeEvent);
      this.m_ChargeEvent = (ScheduledEventBase) null;
    }
    else
    {
      if (this.m_FireType != ShootableWeapon.FireType.ChargeAndHold)
        return;
      this.Fire(1f);
    }
  }

  public override bool CanStopItemUse()
  {
    return (this.m_FireType != ShootableWeapon.FireType.Instant || !this.m_Firing && this.m_FacingTarget) && (this.m_FireMode != ShootableWeapon.FireMode.Burst || this.m_UseCount >= this.m_BurstCount) && base.CanStopItemUse();
  }

  public override void StopItemUse()
  {
    base.StopItemUse();
    this.m_FireModeCanUse = true;
    this.m_Firing = false;
    if (this.m_BurstEvent == null)
      return;
    SchedulerBase.Cancel(this.m_BurstEvent);
    this.m_BurstEvent = (ScheduledEventBase) null;
  }

  public IItemIdentifier GetReloadableItemIdentifier() => this.m_ConsumableItemIdentifier;

  public bool CanReloadItem(bool sharedCheck)
  {
    return this.m_ClipSize != int.MaxValue && this.ClipRemaining != this.m_ClipSize && this.m_Inventory.GetItemIdentifierAmount(this.m_ConsumableItemIdentifier) != 0 && (!sharedCheck || !this.m_SharedConsumableItemIdentifier || !((UnityEngine.Object) this.m_Inventory.GetActiveItem(this.m_Item.SlotID) != (UnityEngine.Object) this.m_Item) && this.m_Inventory.GetItemIdentifierAmount(this.m_ConsumableItemIdentifier) >= this.m_ClipSize) && this.m_Inventory.GetItemIdentifierAmount(this.m_Item.ItemIdentifier) != 0;
  }

  public void StartItemReload()
  {
    this.m_Reloading = true;
    if (this.m_ActiveSharedConsumableItemIdentifierAmount > 0)
      this.DetermineTotalReloadAmount();
    bool flag = false;
    if (!flag && this.m_ThirdPersonPerspectiveProperties is IShootableWeaponPerspectiveProperties perspectiveProperties)
      flag = (UnityEngine.Object) perspectiveProperties.ReloadableClip != (UnityEngine.Object) null;
    if (flag && !this.m_ReloadDetachClipEvent.WaitForAnimationEvent)
      this.m_ReloadDetachAttachClipEvent = SchedulerBase.ScheduleFixed(this.m_ReloadDetachClipEvent.Duration, new Action(this.DetachClip));
    this.m_ReloadAnimatorAudioStateSet.StartStopStateSelection(true);
    this.m_ReloadAnimatorAudioStateSet.NextState();
    if (this.m_ReloadType == ShootableWeapon.ReloadClipType.Full)
      this.m_ReloadAnimatorAudioStateSet.PlayAudioClip(this.m_Item.GetVisibleObject());
    if (this.m_ReloadCrosshairsSpread)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_Character, "OnAddCrosshairsSpread", true, false);
    if (this.m_ProjectileVisibility != ShootableWeapon.ProjectileVisiblityType.OnReload || this.m_ReloadShowProjectileEvent.WaitForAnimationEvent)
      return;
    this.m_ReloadProjectileEvent = SchedulerBase.ScheduleFixed(this.m_ReloadShowProjectileEvent.Duration, new Action(this.ShowReloadProjectile));
  }

  private void DetermineTotalReloadAmount()
  {
    this.m_TotalReloadAmount = this.m_ClipSize - this.ClipRemaining;
    this.m_TotalClipAmount = this.ClipRemaining;
    if (this.m_ActiveSharedConsumableItemIdentifierAmount <= 0)
      return;
    for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
    {
      Item activeItem = this.m_Inventory.GetActiveItem(slotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
      {
        ShootableWeapon[] cachedComponents = GameObjectExtensions.GetCachedComponents<ShootableWeapon>(activeItem.gameObject);
        for (int index = 0; index < cachedComponents.Length; ++index)
        {
          if (!((UnityEngine.Object) cachedComponents[index] == (UnityEngine.Object) this))
          {
            this.m_TotalReloadAmount += cachedComponents[index].ClipSize - cachedComponents[index].ClipRemaining;
            this.m_TotalClipAmount += cachedComponents[index].ClipRemaining;
          }
        }
      }
    }
  }

  private void DetachClip()
  {
    if (!this.m_Reloading)
      return;
    this.DetachAttachClip(true, this.m_ThirdPersonPerspectiveProperties as IShootableWeaponPerspectiveProperties, false);
    if (this.m_ReloadDetachAttachClipEvent != null)
    {
      SchedulerBase.Cancel(this.m_ReloadDetachAttachClipEvent);
      this.m_ReloadDetachAttachClipEvent = (ScheduledEventBase) null;
    }
    if ((UnityEngine.Object) this.m_ReloadDropClip != (UnityEngine.Object) null && !this.m_ReloadDropClipEvent.WaitForAnimationEvent)
      this.m_ReloadClipEvent = SchedulerBase.ScheduleFixed(this.m_ReloadDropClipEvent.Duration, new Action(this.DropClip));
    if (this.m_ReloadAttachClipEvent.WaitForAnimationEvent)
      return;
    this.m_ReloadDetachAttachClipEvent = SchedulerBase.ScheduleFixed(this.m_ReloadAttachClipEvent.Duration, new Action(this.AttachClip));
  }

  private void DetachAttachClip(
    bool detach,
    IShootableWeaponPerspectiveProperties shootableWeaponPerspectiveProperties,
    bool firstPerson)
  {
    if (shootableWeaponPerspectiveProperties == null)
      return;
    Transform reloadableClip = shootableWeaponPerspectiveProperties.ReloadableClip;
    if ((UnityEngine.Object) reloadableClip == (UnityEngine.Object) null || !this.m_ReloadDetachAttachClip)
      return;
    if (detach)
    {
      if (firstPerson)
      {
        if ((UnityEngine.Object) this.m_FirstPersonReloadableClipParent == (UnityEngine.Object) null)
        {
          this.m_FirstPersonReloadableClipParent = reloadableClip.parent;
          this.m_FirstPersonReloadableClipLocalPosition = reloadableClip.localPosition;
          this.m_FirstPersonReloadableClipLocalRotation = reloadableClip.localRotation;
        }
      }
      else if ((UnityEngine.Object) this.m_ThirdPersonReloadableClipParent == (UnityEngine.Object) null)
      {
        this.m_ThirdPersonReloadableClipParent = reloadableClip.parent;
        this.m_ThirdPersonReloadableClipLocalPosition = reloadableClip.localPosition;
        this.m_ThirdPersonReloadableClipLocalRotation = reloadableClip.localRotation;
      }
      reloadableClip.parent = shootableWeaponPerspectiveProperties.ReloadableClipAttachment;
    }
    else if (firstPerson)
    {
      if (!((UnityEngine.Object) this.m_FirstPersonReloadableClipParent != (UnityEngine.Object) null))
        return;
      reloadableClip.parent = this.m_FirstPersonReloadableClipParent;
      reloadableClip.localPosition = this.m_FirstPersonReloadableClipLocalPosition;
      reloadableClip.localRotation = this.m_FirstPersonReloadableClipLocalRotation;
      this.m_FirstPersonReloadableClipParent = (Transform) null;
    }
    else
    {
      if (!((UnityEngine.Object) this.m_ThirdPersonReloadableClipParent != (UnityEngine.Object) null))
        return;
      reloadableClip.parent = this.m_ThirdPersonReloadableClipParent;
      reloadableClip.localPosition = this.m_ThirdPersonReloadableClipLocalPosition;
      reloadableClip.localRotation = this.m_ThirdPersonReloadableClipLocalRotation;
      this.m_ThirdPersonReloadableClipParent = (Transform) null;
    }
  }

  private void DropClip()
  {
    if (!this.m_Reloading || (UnityEngine.Object) this.m_ReloadDropClip == (UnityEngine.Object) null)
      return;
    Transform reloadableClip = (this.m_ActivePerspectiveProperties as IShootableWeaponPerspectiveProperties).ReloadableClip;
    if ((UnityEngine.Object) reloadableClip == (UnityEngine.Object) null)
      return;
    if (this.m_ReloadDetachAttachClip)
      reloadableClip.gameObject.SetActive(false);
    GameObject gameObject = ObjectPoolBase.Instantiate(this.m_ReloadDropClip, reloadableClip.position, reloadableClip.rotation);
    gameObject.transform.SetLayerRecursively(this.m_CharacterLocomotion.FirstPersonPerspective ? LayerManager.Overlay : reloadableClip.gameObject.layer);
    SchedulerBase.Schedule<GameObject>(this.m_ReloadClipLayerChangeDelay, new Action<GameObject>(this.UpdateDropClipLayer), gameObject);
    TrajectoryObject cachedComponent = GameObjectExtensions.GetCachedComponent<TrajectoryObject>(gameObject);
    if ((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null)
      cachedComponent.Initialize(Vector3.zero, Vector3.zero, this.m_Character);
    if (this.m_ReloadClipEvent == null)
      return;
    SchedulerBase.Cancel(this.m_ReloadClipEvent);
    this.m_ReloadClipEvent = (ScheduledEventBase) null;
  }

  private void UpdateDropClipLayer(GameObject dropClip)
  {
    dropClip.transform.SetLayerRecursively(this.m_ReloadClipTargetLayer);
  }

  private void AttachClip()
  {
    if (!this.m_Reloading)
      return;
    this.DetachAttachClip(false, this.m_ThirdPersonPerspectiveProperties as IShootableWeaponPerspectiveProperties, false);
    this.AddRemoveReloadableClip(false, this.m_ThirdPersonPerspectiveProperties as IShootableWeaponPerspectiveProperties, false);
    if (this.m_ReloadDetachAttachClipEvent == null)
      return;
    SchedulerBase.Cancel(this.m_ReloadDetachAttachClipEvent);
    this.m_ReloadDetachAttachClipEvent = (ScheduledEventBase) null;
  }

  private void ShowReloadProjectile()
  {
    this.m_ShowReloadProjectile = ShootableWeapon.ShowProjectileStatus.AttachmentLocation;
    this.DetermineVisibleProjectile(false);
    if (this.ReloadAttachProjectileEvent.WaitForAnimationEvent)
      return;
    this.m_ReloadProjectileEvent = SchedulerBase.ScheduleFixed(this.ReloadAttachProjectileEvent.Duration, new Action(this.AttachReloadProjectile));
  }

  private void AttachReloadProjectile()
  {
    this.m_ShowReloadProjectile = ShootableWeapon.ShowProjectileStatus.FirePointLocation;
    this.DetermineVisibleProjectile(false);
  }

  public void ReloadItem(bool fullClip)
  {
    if (!fullClip)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool, bool>((object) this.m_Character, "OnAddCrosshairsSpread", false, false);
    int identifierAmount = this.m_Inventory.GetItemIdentifierAmount(this.m_ConsumableItemIdentifier);
    if (identifierAmount == 0)
      return;
    int num1;
    if (this.m_ActiveSharedConsumableItemIdentifierAmount > 0)
    {
      if (!this.m_Reloading)
        this.DetermineTotalReloadAmount();
      if (this.m_TotalReloadAmount > identifierAmount)
      {
        int num2 = identifierAmount + this.m_TotalClipAmount;
        int num3 = Mathf.Min(identifierAmount, fullClip || this.m_ReloadType == ShootableWeapon.ReloadClipType.Full ? num2 / (this.m_ActiveSharedConsumableItemIdentifierAmount + 1) : 1);
        int b = num3 - this.ClipRemaining;
        if (b < num3)
          b = Mathf.FloorToInt((float) (b / (this.m_ActiveSharedConsumableItemIdentifierAmount + 1)));
        num1 = Mathf.Min(this.m_ClipSize - this.ClipRemaining, b);
      }
      else
        num1 = Mathf.Min(identifierAmount, fullClip || this.m_ReloadType == ShootableWeapon.ReloadClipType.Full ? this.m_ClipSize - this.ClipRemaining : 1);
    }
    else
      num1 = Mathf.Min(identifierAmount, fullClip || this.m_ReloadType == ShootableWeapon.ReloadClipType.Full ? this.m_ClipSize - this.ClipRemaining : 1);
    this.ClipRemaining += num1;
    this.m_UseCount = 0;
    this.m_Inventory.AdjustItemIdentifierAmount(this.m_ConsumableItemIdentifier, -num1);
    if (!fullClip && this.m_ReloadType == ShootableWeapon.ReloadClipType.Single)
    {
      this.m_ReloadAnimatorAudioStateSet.PlayAudioClip(this.m_Item.GetVisibleObject());
      if (this.CanReloadItem(false))
        this.m_ReloadAnimatorAudioStateSet.NextState();
    }
    if (!fullClip && (UnityEngine.Object) this.m_ReloadDropClip != (UnityEngine.Object) null)
      this.AddRemoveReloadableClip(true, this.m_ThirdPersonPerspectiveProperties as IShootableWeaponPerspectiveProperties, false);
    if (this.m_ShowReloadProjectile == ShootableWeapon.ShowProjectileStatus.NotShown)
      return;
    this.m_ShowReloadProjectile = ShootableWeapon.ShowProjectileStatus.NotShown;
    this.DetermineVisibleProjectile(false);
  }

  private void AddRemoveReloadableClip(
    bool add,
    IShootableWeaponPerspectiveProperties shootableWeaponPerspectiveProperties,
    bool firstPerson)
  {
    if (shootableWeaponPerspectiveProperties == null || !this.m_ReloadDetachAttachClip)
      return;
    if (add)
    {
      GameObject gameObject = ObjectPoolBase.Instantiate(this.m_ReloadDropClip, shootableWeaponPerspectiveProperties.ReloadableClip.position, shootableWeaponPerspectiveProperties.ReloadableClip.rotation);
      Remover cachedComponent = GameObjectExtensions.GetCachedComponent<Remover>(gameObject);
      if ((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null)
        cachedComponent.CancelRemoveEvent();
      gameObject.transform.SetLayerRecursively(firstPerson ? LayerManager.Overlay : gameObject.gameObject.layer);
      gameObject.transform.SetParentOrigin(shootableWeaponPerspectiveProperties.ReloadableClipAttachment);
      gameObject.transform.SetPositionAndRotation(shootableWeaponPerspectiveProperties.ReloadableClip.position, shootableWeaponPerspectiveProperties.ReloadableClip.rotation);
      if (firstPerson)
      {
        this.m_FirstPersonReloadAddClip = gameObject;
        this.m_FirstPersonReloadAddClip.SetActive(this.m_CharacterLocomotion.FirstPersonPerspective);
      }
      else
      {
        this.m_ThirdPersonReloadAddClip = gameObject;
        this.m_ThirdPersonReloadAddClip.SetActive(!this.m_CharacterLocomotion.FirstPersonPerspective);
      }
    }
    else
    {
      GameObject gameObject = firstPerson ? this.m_FirstPersonReloadAddClip : this.m_ThirdPersonReloadAddClip;
      if ((UnityEngine.Object) gameObject != (UnityEngine.Object) null)
      {
        ObjectPoolBase.Destroy(gameObject);
        if (firstPerson)
          this.m_FirstPersonReloadAddClip = (GameObject) null;
        else
          this.m_ThirdPersonReloadAddClip = (GameObject) null;
      }
      shootableWeaponPerspectiveProperties.ReloadableClip.gameObject.SetActive(true);
    }
  }

  public void ItemReloadComplete(bool success, bool immediateReload)
  {
    if (!success)
    {
      this.AttachClip();
      if (this.m_ReloadClipEvent != null)
      {
        SchedulerBase.Cancel(this.m_ReloadClipEvent);
        this.m_ReloadClipEvent = (ScheduledEventBase) null;
      }
      if (this.m_ReloadProjectileEvent != null)
      {
        SchedulerBase.Cancel(this.m_ReloadProjectileEvent);
        this.m_ReloadProjectileEvent = (ScheduledEventBase) null;
      }
      this.m_ShowReloadProjectile = ShootableWeapon.ShowProjectileStatus.NotShown;
    }
    else if (!immediateReload)
      this.m_ReloadCompleteAudioClipSet.PlayAudioClip(this.m_Item.GetVisibleObject());
    this.DetermineVisibleProjectile(false);
    this.m_Reloading = false;
    this.m_ReloadAnimatorAudioStateSet.StartStopStateSelection(false);
    this.m_CanPlayDryFireAudio = true;
  }

  private void ItemStartUse(IUsableItem usableItem, bool start)
  {
    if ((UnityEngine.Object) (usableItem as ItemAction) == (UnityEngine.Object) this)
      return;
    if (!start)
      SchedulerBase.ScheduleFixed<bool>(this.m_ProjectileEnableDelayAfterOtherUse, new Action<bool>(this.DetermineVisibleProjectile), start);
    else
      this.DetermineVisibleProjectile(start);
  }

  protected override void OnChangePerspectives(bool firstPersonPerspective)
  {
    base.OnChangePerspectives(firstPersonPerspective);
    if ((UnityEngine.Object) this.m_ActivePerspectiveProperties != (UnityEngine.Object) null)
    {
      this.m_ShootableWeaponPerspectiveProperties = this.m_ActivePerspectiveProperties as IShootableWeaponPerspectiveProperties;
      if ((UnityEngine.Object) this.m_ShootableWeaponPerspectiveProperties.FirePointLocation == (UnityEngine.Object) null)
        Debug.LogError((object) $"Error: The FirePointLocation is null on the ShootableWeaponPerspectiveProperties of the {this.name}.");
      this.DetermineVisibleScopeCamera();
    }
    if ((UnityEngine.Object) this.m_SpawnedProjectile != (UnityEngine.Object) null)
    {
      if (this.m_ShowReloadProjectile != ShootableWeapon.ShowProjectileStatus.NotShown)
      {
        if (this.m_ShowReloadProjectile == ShootableWeapon.ShowProjectileStatus.AttachmentLocation)
        {
          this.m_SpawnedProjectile.transform.SetParentOrigin(this.m_ShootableWeaponPerspectiveProperties.ReloadProjectileAttachment);
          this.m_SpawnedProjectile.layer = this.m_ShootableWeaponPerspectiveProperties.ReloadProjectileAttachment.gameObject.layer;
        }
        else
        {
          Vector3 localPosition = this.m_SpawnedProjectile.transform.localPosition;
          Quaternion localRotation = this.m_SpawnedProjectile.transform.localRotation;
          this.m_SpawnedProjectile.transform.parent = this.m_ShootableWeaponPerspectiveProperties.FirePointLocation;
          this.m_SpawnedProjectile.transform.localPosition = localPosition;
          this.m_SpawnedProjectile.transform.localRotation = localRotation;
        }
      }
      else
        this.m_SpawnedProjectile.transform.SetParentOrigin(this.m_ShootableWeaponPerspectiveProperties.FirePointLocation);
    }
    if ((UnityEngine.Object) this.m_FirstPersonReloadAddClip != (UnityEngine.Object) null && (UnityEngine.Object) this.m_ThirdPersonReloadAddClip != (UnityEngine.Object) null)
    {
      this.m_FirstPersonReloadAddClip.SetActive(firstPersonPerspective);
      this.m_ThirdPersonReloadAddClip.SetActive(!firstPersonPerspective);
    }
    if (firstPersonPerspective || !((UnityEngine.Object) this.m_FirstPersonPerspectiveProperties != (UnityEngine.Object) null))
      return;
    IShootableWeaponPerspectiveProperties perspectiveProperties = this.m_FirstPersonPerspectiveProperties as IShootableWeaponPerspectiveProperties;
    if (!((UnityEngine.Object) perspectiveProperties.ScopeCamera != (UnityEngine.Object) null))
      return;
    perspectiveProperties.ScopeCamera.SetActive(false);
  }

  public override void StartUnequip()
  {
    base.StartUnequip();
    if (this.m_Aiming)
      return;
    this.DetermineVisibleProjectile(true);
  }

  public override void Unequip()
  {
    base.Unequip();
    this.DetermineVisibleProjectile(true);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<IUsableItem, bool>((object) this.m_Character, "OnItemStartUse", new Action<IUsableItem, bool>(this.ItemStartUse));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorItemReloadDetachClip", new Action(this.DetachClip));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorItemReloadAttachClip", new Action(this.AttachClip));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorItemReloadDropClip", new Action(this.DropClip));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorItemReloadShowProjectile", new Action(this.ShowReloadProjectile));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnAnimatorItemReloadAttachProjectile", new Action(this.AttachReloadProjectile));
  }

  private void OnAddItem(Item item)
  {
    this.CheckForSharedConsumableItemIdentifiers(item.GetComponents<ShootableWeapon>());
  }

  private void CheckForSharedConsumableItemIdentifiers(ShootableWeapon[] shootableWeapons)
  {
    if (this.m_ConsumableItemIdentifier == null)
      return;
    for (int index = 0; index < shootableWeapons.Length; ++index)
    {
      if (!((UnityEngine.Object) shootableWeapons[index] == (UnityEngine.Object) this) && shootableWeapons[index].GetConsumableItemIdentifier() == this.m_ConsumableItemIdentifier)
      {
        if (!this.m_SharedConsumableItemIdentifier)
        {
          this.m_SharedConsumableItemIdentifier = true;
          this.m_SharedConsumableItemIdentifierAmountMap = new Dictionary<Item, int>();
        }
        int num1 = 0;
        this.m_SharedConsumableItemIdentifierAmountMap.TryGetValue(shootableWeapons[index].Item, out num1);
        int num2 = num1 + 1;
        this.m_SharedConsumableItemIdentifierAmountMap[shootableWeapons[index].Item] = num2;
      }
    }
  }

  private void OnEquipItem(Item item, int slotID)
  {
    if (!this.m_SharedConsumableItemIdentifier)
      return;
    int num;
    this.m_SharedConsumableItemIdentifierAmountMap.TryGetValue(item, out num);
    this.m_ActiveSharedConsumableItemIdentifierAmount += num;
  }

  private void OnUnequipItem(Item item, int slotID)
  {
    if (!this.m_SharedConsumableItemIdentifier)
      return;
    int num;
    this.m_SharedConsumableItemIdentifierAmountMap.TryGetValue(item, out num);
    this.m_ActiveSharedConsumableItemIdentifierAmount -= num;
  }

  public override void Remove() => this.m_ReloadInitialized = false;

  public override void StateChange()
  {
    base.StateChange();
    if (!((UnityEngine.Object) this.m_ActivePerspectiveProperties != (UnityEngine.Object) null))
      return;
    this.DetermineVisibleProjectile(false);
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this.m_ReloadAnimatorAudioStateSet.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item>((object) this.m_Character, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnInventoryEquipItem", new Action<Item, int>(this.OnEquipItem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnInventoryUnequipItem", new Action<Item, int>(this.OnUnequipItem));
  }

  public enum FireMode
  {
    SemiAuto,
    FullAuto,
    Burst,
  }

  public enum FireType
  {
    Instant,
    ChargeAndFire,
    ChargeAndHold,
  }

  public enum ProjectileVisiblityType
  {
    OnFire,
    OnAim,
    OnReload,
    Always,
  }

  private enum ShowProjectileStatus
  {
    NotShown,
    AttachmentLocation,
    FirePointLocation,
  }

  public enum ReloadClipType
  {
    Full,
    Single,
  }
}
