// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Items.ThirdPersonPerspectiveItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Objects;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Items;

public class ThirdPersonPerspectiveItem : PerspectiveItem
{
  [Tooltip("Should the Object object be spawned based on the character's humanoid bone?")]
  [SerializeField]
  protected bool m_UseParentHumanoidBone = true;
  [Tooltip("If using the humanoid bone, specifies which bone to use.")]
  [SerializeField]
  protected HumanBodyBones m_ParentHumanoidBone = HumanBodyBones.RightHand;
  [Tooltip("The location of the non-dominant hand which should be placed by the IK implementation.")]
  [SerializeField]
  protected Transform m_NonDominantHandIKTarget;
  [Tooltip("The location of the non-dominant hand hint which should be placed by the IK implementation.")]
  [SerializeField]
  protected Transform m_NonDominantHandIKTargetHint;
  [Tooltip("The transform that the item should be holstered to when unequipped.")]
  [SerializeField]
  protected Transform m_HolsterTarget;
  [Tooltip("The ID of the ObjectIdentifier component that the item should be holstered to when unequipped. This id will be used when holster target is null and the the ID is -1.")]
  [SerializeField]
  protected int m_HolsterID = -1;
  private CharacterIKBase m_CharacterIK;
  private Transform m_ParentBone;
  private Transform m_ObjectTransform;
  private Transform m_StartParentTransform;
  private Vector3 m_StartLocalPosition;
  private Quaternion m_StartLocalRotation;
  private bool m_PickedUp;

  [@NonSerialized]
  public Transform NonDominantHanddTarget
  {
    get => this.m_NonDominantHandIKTarget;
    set => this.m_NonDominantHandIKTarget = value;
  }

  [@NonSerialized]
  public Transform NonDominantHandIKTargetHint
  {
    get => this.m_NonDominantHandIKTargetHint;
    set => this.m_NonDominantHandIKTargetHint = value;
  }

  [@NonSerialized]
  public Transform HolsterTarget
  {
    get => this.m_HolsterTarget;
    set => this.m_HolsterTarget = value;
  }

  public override bool FirstPersonItem => false;

  public override bool Initialize(GameObject character)
  {
    if (!base.Initialize(character))
      return false;
    this.m_CharacterIK = GameObjectExtensions.GetCachedComponent<CharacterIKBase>(this.m_Character);
    if ((UnityEngine.Object) this.m_Object != (UnityEngine.Object) null)
    {
      this.m_ObjectTransform = this.m_Object.transform;
      this.m_StartParentTransform = this.m_ObjectTransform.parent;
      this.m_StartLocalPosition = this.m_ObjectTransform.localPosition;
      this.m_StartLocalRotation = this.m_ObjectTransform.localRotation;
      this.m_ParentBone = this.m_StartParentTransform.parent;
    }
    if ((UnityEngine.Object) this.m_HolsterTarget == (UnityEngine.Object) null && this.m_HolsterID != -1)
    {
      ObjectIdentifier[] componentsInChildren = this.m_Character.GetComponentsInChildren<ObjectIdentifier>();
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        if ((long) this.m_HolsterID == (long) componentsInChildren[index].ID)
        {
          this.m_HolsterTarget = componentsInChildren[index].transform;
          break;
        }
      }
    }
    if ((UnityEngine.Object) this.m_HolsterTarget != (UnityEngine.Object) null)
      this.m_HolsterTarget.gameObject.SetActive(false);
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_Character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
    return true;
  }

  protected override Transform GetSpawnParent(
    GameObject character,
    int slotID,
    bool parentToItemSlotID)
  {
    Transform spawnParent = (Transform) null;
    if (this.m_UseParentHumanoidBone)
    {
      Animator cachedComponent = GameObjectExtensions.GetCachedComponent<Animator>(character);
      if ((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null)
      {
        spawnParent = cachedComponent.GetBoneTransform(this.m_ParentHumanoidBone);
        if ((UnityEngine.Object) spawnParent != (UnityEngine.Object) null)
        {
          ItemSlot componentInChildren = spawnParent.GetComponentInChildren<ItemSlot>(true);
          if ((UnityEngine.Object) componentInChildren != (UnityEngine.Object) null)
            spawnParent = componentInChildren.transform;
        }
      }
    }
    if ((UnityEngine.Object) spawnParent == (UnityEngine.Object) null)
    {
      ItemSlot[] componentsInChildren = character.GetComponentsInChildren<ItemSlot>(true);
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        if (componentsInChildren[index].ID == slotID)
        {
          spawnParent = componentsInChildren[index].transform;
          break;
        }
      }
    }
    return spawnParent;
  }

  public override bool IsActive()
  {
    if ((UnityEngine.Object) this.m_HolsterTarget != (UnityEngine.Object) null)
      return (UnityEngine.Object) this.m_ObjectTransform.parent == (UnityEngine.Object) this.m_StartParentTransform;
    return (UnityEngine.Object) this.m_Object == (UnityEngine.Object) null ? this.m_Item.VisibleObjectActive : base.IsActive();
  }

  public override void SetActive(bool active)
  {
    if ((UnityEngine.Object) this.m_HolsterTarget != (UnityEngine.Object) null)
    {
      if (active)
      {
        this.m_ObjectTransform.parent = this.m_StartParentTransform;
        this.m_ObjectTransform.localPosition = this.m_StartLocalPosition;
        this.m_ObjectTransform.localRotation = this.m_StartLocalRotation;
      }
      else
      {
        this.m_ObjectTransform.parent = this.m_HolsterTarget;
        this.m_ObjectTransform.localPosition = Vector3.zero;
        this.m_ObjectTransform.localRotation = Quaternion.identity;
      }
    }
    else if ((UnityEngine.Object) this.m_Object != (UnityEngine.Object) null)
      base.SetActive(active);
    if (!((UnityEngine.Object) this.m_CharacterIK != (UnityEngine.Object) null))
      return;
    this.m_CharacterIK.SetItemIKTargets(active ? this.m_ObjectTransform : (Transform) null, this.m_ParentBone, active ? this.m_NonDominantHandIKTarget : (Transform) null, active ? this.m_NonDominantHandIKTargetHint : (Transform) null);
  }

  public override void Pickup()
  {
    base.Pickup();
    this.m_PickedUp = true;
    if (!((UnityEngine.Object) this.m_HolsterTarget != (UnityEngine.Object) null))
      return;
    this.m_Object.SetActive(true);
    this.m_HolsterTarget.gameObject.SetActive(true);
  }

  public override void Remove()
  {
    base.Remove();
    this.m_PickedUp = false;
    if (!((UnityEngine.Object) this.m_HolsterTarget != (UnityEngine.Object) null))
      return;
    this.m_HolsterTarget.gameObject.SetActive(false);
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!((UnityEngine.Object) this.m_HolsterTarget != (UnityEngine.Object) null) || !this.m_PickedUp)
      return;
    this.m_HolsterTarget.gameObject.SetActive(false);
  }

  private void OnRespawn()
  {
    if (!((UnityEngine.Object) this.m_HolsterTarget != (UnityEngine.Object) null) || !this.m_PickedUp)
      return;
    this.m_HolsterTarget.gameObject.SetActive(true);
  }

  private void OnDestroy()
  {
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_Character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
  }
}
