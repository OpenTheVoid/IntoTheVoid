// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Items.ThirdPersonShootableWeaponProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Items;

public class ThirdPersonShootableWeaponProperties : 
  ThirdPersonWeaponProperties,
  IShootableWeaponPerspectiveProperties
{
  [Tooltip("The sensitivity amount for how much the weapon must be looking in the look source direction (-1 is least sensitive and 1 is most).")]
  [Range(-1f, 1f)]
  [SerializeField]
  protected float m_LookSensitivity = 0.97f;
  [Tooltip("The location that the weapon is fired at.")]
  [SerializeField]
  protected Transform m_FirePointLocation;
  [Tooltip("The transform that the fire point should be attached to.")]
  [SerializeField]
  protected Transform m_FirePointAttachmentLocation;
  [Tooltip("The ID of the transform that the fire point should be attached to. This field will be used if the value is not -1 and the attachment is null.")]
  [SerializeField]
  protected int m_FirePointAttachmentLocationID = -1;
  [Tooltip("The location that the muzzle flash is spawned at.")]
  [SerializeField]
  protected Transform m_MuzzleFlashLocation;
  [Tooltip("The location that the shell is ejected at.")]
  [SerializeField]
  protected Transform m_ShellLocation;
  [Tooltip("The location that the smoke is spawned at.")]
  [SerializeField]
  protected Transform m_SmokeLocation;
  [Tooltip("The location that the tracer is spawned at.")]
  [SerializeField]
  protected Transform m_TracerLocation;
  [Tooltip("A reference to the weapon's clip that can be reloaded.")]
  [SerializeField]
  protected Transform m_ReloadableClip;
  [Tooltip("A reference to the reloadable clip attachment transform.")]
  [SerializeField]
  protected Transform m_ReloadableClipAttachment;
  [Tooltip("The ID of the reloadable clip attachment transform. This field will be used if the value is not -1 and the attachment is null.")]
  [SerializeField]
  protected int m_ReloadableClipAttachmentID = -1;
  [Tooltip("A reference to the attachment transform that the projectile should be parented to when reloading.")]
  [SerializeField]
  protected Transform m_ReloadProjectileAttachment;
  [Tooltip("The ID of the attachment transform that hte projectile should be parented to when reloading. This field will be used if the value is not -1 and the attachment is null.")]
  [SerializeField]
  protected int m_ReloadProjectileAttachmentID = -1;
  [Tooltip("Optionally specify if the weapon has a camera for the scope.")]
  [SerializeField]
  protected GameObject m_ScopeCamera;
  private ILookSource m_LookSource;
  private Transform m_ObjectTransform;

  public float LookSensitivity
  {
    get => this.m_LookSensitivity;
    set => this.m_LookSensitivity = value;
  }

  [@NonSerialized]
  public Transform FirePointLocation
  {
    get => this.m_FirePointLocation;
    set => this.m_FirePointLocation = value;
  }

  [@NonSerialized]
  public Transform MuzzleFlashLocation
  {
    get => this.m_MuzzleFlashLocation;
    set => this.m_MuzzleFlashLocation = value;
  }

  [@NonSerialized]
  public Transform ShellLocation
  {
    get => this.m_ShellLocation;
    set => this.m_ShellLocation = value;
  }

  [@NonSerialized]
  public Transform SmokeLocation
  {
    get => this.m_SmokeLocation;
    set => this.m_SmokeLocation = value;
  }

  [@NonSerialized]
  public Transform TracerLocation
  {
    get => this.m_TracerLocation;
    set => this.m_TracerLocation = value;
  }

  [@NonSerialized]
  public Transform ReloadableClip
  {
    get => this.m_ReloadableClip;
    set => this.m_ReloadableClip = value;
  }

  [@NonSerialized]
  public Transform ReloadableClipAttachment
  {
    get => this.m_ReloadableClipAttachment;
    set => this.m_ReloadableClipAttachment = value;
  }

  [@NonSerialized]
  public int ReloadableClipAttachmentID
  {
    get => this.m_ReloadableClipAttachmentID;
    set => this.m_ReloadableClipAttachmentID = value;
  }

  [@NonSerialized]
  public Transform ReloadProjectileAttachment
  {
    get => this.m_ReloadProjectileAttachment;
    set => this.m_ReloadProjectileAttachment = value;
  }

  [@NonSerialized]
  public int ReloadProjectileAttachmentID
  {
    get => this.m_ReloadProjectileAttachmentID;
    set => this.m_ReloadProjectileAttachmentID = value;
  }

  [@NonSerialized]
  public GameObject ScopeCamera
  {
    get => this.m_ScopeCamera;
    set => this.m_ScopeCamera = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_ObjectTransform = this.m_Object.transform;
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    if (this.m_FirePointAttachmentLocationID != -1 || (UnityEngine.Object) this.m_ReloadableClipAttachment == (UnityEngine.Object) null && (UnityEngine.Object) this.m_ReloadableClip != (UnityEngine.Object) null || this.m_ReloadProjectileAttachmentID != -1)
    {
      ObjectIdentifier[] componentsInChildren = this.GetComponentInParent<UltimateCharacterLocomotion>().GetComponentsInChildren<ObjectIdentifier>();
      if (componentsInChildren.Length != 0)
      {
        for (int index = 0; index < componentsInChildren.Length; ++index)
        {
          if ((long) componentsInChildren[index].ID == (long) this.m_FirePointAttachmentLocationID)
            this.m_FirePointAttachmentLocation = componentsInChildren[index].transform;
          else if ((long) componentsInChildren[index].ID == (long) this.m_ReloadableClipAttachmentID)
            this.m_ReloadableClipAttachment = componentsInChildren[index].transform;
          else if ((long) componentsInChildren[index].ID == (long) this.m_ReloadProjectileAttachmentID)
            this.m_ReloadProjectileAttachment = componentsInChildren[index].transform;
          if (((UnityEngine.Object) this.m_ReloadableClip == (UnityEngine.Object) null || this.m_ReloadableClipAttachmentID == -1 || (UnityEngine.Object) this.m_ReloadableClipAttachment != (UnityEngine.Object) null) && (this.m_FirePointAttachmentLocationID == -1 || (UnityEngine.Object) this.m_FirePointAttachmentLocation != (UnityEngine.Object) null) && (this.m_ReloadProjectileAttachmentID == -1 || (UnityEngine.Object) this.m_ReloadProjectileAttachment != (UnityEngine.Object) null))
            break;
        }
        if ((UnityEngine.Object) this.m_FirePointAttachmentLocation == (UnityEngine.Object) null && this.m_FirePointAttachmentLocationID != -1)
          Debug.LogWarning((object) $"Warning: Unable to find the third person fire point attachment ObjectIdentifier with the ID {this.m_FirePointAttachmentLocationID.ToString()} for item {this.name}.");
        if ((UnityEngine.Object) this.m_ReloadableClipAttachment == (UnityEngine.Object) null && (UnityEngine.Object) this.m_ReloadableClip != (UnityEngine.Object) null && this.m_ReloadableClipAttachmentID != -1)
          Debug.LogWarning((object) $"Warning: Unable to find the third person reload attachment ObjectIdentifier with the ID {this.m_ReloadableClipAttachmentID.ToString()} for item {this.name}.");
        if ((UnityEngine.Object) this.m_ReloadProjectileAttachment == (UnityEngine.Object) null && this.m_ReloadProjectileAttachmentID != -1)
          Debug.LogWarning((object) $"Warning: Unable to find the third person reload projectile ObjectIdentifier with the ID {this.m_ReloadProjectileAttachmentID.ToString()} for item {this.name}.");
      }
    }
    if ((UnityEngine.Object) this.m_FirePointAttachmentLocation != (UnityEngine.Object) null)
    {
      if ((UnityEngine.Object) this.m_FirePointLocation == (UnityEngine.Object) null)
        this.m_FirePointLocation = this.m_FirePointAttachmentLocation;
      else
        this.m_FirePointLocation.SetParentOrigin(this.m_FirePointAttachmentLocation);
    }
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_Character, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;

  public bool CanFire(bool abilityActive, bool fireInLookSourceDirection)
  {
    return !(abilityActive & fireInLookSourceDirection) || (double) Vector3.Dot(this.m_ObjectTransform.forward, this.m_LookSource.LookDirection(this.m_ObjectTransform.position, false, 0, true)) > (double) this.m_LookSensitivity;
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_Character, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }
}
