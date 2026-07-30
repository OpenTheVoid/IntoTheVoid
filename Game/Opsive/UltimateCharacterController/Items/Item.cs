// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Item
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Audio;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Items.AnimatorAudioStates;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Objects.CharacterAssist;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;



#nullable disable
namespace Opsive.UltimateCharacterController.Items;

public class Item : StateBehavior
{
  [Tooltip("A reference to the object used to identify the item.")]
  [FormerlySerializedAs("m_ItemType")]
  [SerializeField]
  protected ItemDefinitionBase m_ItemDefinition;
  [Tooltip("Specifies the inventory slot/spawn location of the item.")]
  [SerializeField]
  protected int m_SlotID;
  [Tooltip("Unique ID used for item identification within the animator.")]
  [SerializeField]
  protected int m_AnimatorItemID;
  [Tooltip("The movement set ID used for within the animator.")]
  [SerializeField]
  protected int m_AnimatorMovementSetID;
  [Tooltip("Does the item control the movement and the UI shown?")]
  [SerializeField]
  protected bool m_DominantItem = true;
  [Tooltip("Does the item belong to a unique ItemSet?")]
  [SerializeField]
  protected bool m_UniqueItemSet = true;
  [Tooltip("Can the camera zoom when the item is equipped?")]
  [SerializeField]
  protected bool m_AllowCameraZoom = true;
  [Tooltip("The GameObject that is dropped when the item is removed from the character.")]
  [SerializeField]
  protected GameObject m_DropPrefab;
  [Tooltip("When the item is dropped should the entire item be dropped? Throwable Items will want this option enabled.")]
  [SerializeField]
  protected bool m_FullInventoryDrop;
  [Tooltip("Should the consumable items be dropped along with the current item?")]
  [SerializeField]
  protected bool m_DropConsumableItems = true;
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemEquip animation event or wait for the specified duration before equipping.")]
  [SerializeField]
  protected AnimationEventTrigger m_EquipEvent = new AnimationEventTrigger(true, 0.3f);
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemEquipComplete animation event or wait for the specified duration before stopping the equip ability.")]
  [SerializeField]
  protected AnimationEventTrigger m_EquipCompleteEvent = new AnimationEventTrigger(false, 0.0f);
  [Tooltip("Specifies the animator and audio state from an equip.")]
  [SerializeField]
  protected AnimatorAudioStateSet m_EquipAnimatorAudioStateSet = new AnimatorAudioStateSet();
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemUnequip animation event or wait for the specified duration before unequipping.")]
  [SerializeField]
  protected AnimationEventTrigger m_UnequipEvent = new AnimationEventTrigger(true, 0.3f);
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemUnequipComplete animation event or wait for the specified duration before stopping the unequip ability.")]
  [SerializeField]
  protected AnimationEventTrigger m_UnequipCompleteEvent = new AnimationEventTrigger(false, 0.0f);
  [Tooltip("Specifies the animator and audio state from an unequip.")]
  [SerializeField]
  protected AnimatorAudioStateSet m_UnequipAnimatorAudioStateSet = new AnimatorAudioStateSet();
  [Tooltip("The ID of the UI Monitor that the item should use.")]
  [SerializeField]
  protected int m_UIMonitorID;
  [Tooltip("The sprite representing the icon.")]
  [SerializeField]
  protected Sprite m_Icon;
  [Tooltip("Should the crosshairs be shown when the item aims?")]
  [SerializeField]
  protected bool m_ShowCrosshairsOnAim = true;
  [Tooltip("The sprite used for the center crosshairs image.")]
  [SerializeField]
  protected Sprite m_CenterCrosshairs;
  [Tooltip("The offset of the quadrant crosshairs sprites.")]
  [SerializeField]
  protected float m_QuadrantOffset = 5f;
  [Tooltip("The max spread of the quadrant crosshairs sprites caused by a recoil or reload.")]
  [SerializeField]
  protected float m_MaxQuadrantSpread = 10f;
  [Tooltip("The amount of damping to apply to the spread offset.")]
  [SerializeField]
  protected float m_QuadrantSpreadDamping = 0.05f;
  [Tooltip("The sprite used for the left crosshairs image.")]
  [SerializeField]
  protected Sprite m_LeftCrosshairs;
  [Tooltip("The sprite used for the top crosshairs image.")]
  [SerializeField]
  protected Sprite m_TopCrosshairs;
  [Tooltip("The sprite used for the right crosshairs image.")]
  [SerializeField]
  protected Sprite m_RightCrosshairs;
  [Tooltip("The sprite used for the bottom crosshairs image.")]
  [SerializeField]
  protected Sprite m_BottomCrosshairs;
  [Tooltip("Should the item's full screen UI be shown?")]
  [SerializeField]
  protected bool m_ShowFullScreenUI;
  [Tooltip("The ID of the full screen UI. This must match the ID within the FullScreenItemUIMonitor.")]
  [SerializeField]
  protected int m_FullScreenUIID = -1;
  [Tooltip("Unity event that is invoked when the item is picked up.")]
  [SerializeField]
  protected UnityEvent m_PickupItemEvent;
  [Tooltip("Unity event that is invoked when the item is equipped.")]
  [SerializeField]
  protected UnityEvent m_EquipItemEvent;
  [Tooltip("Unity event that is invoked when the item is unequipped.")]
  [SerializeField]
  protected UnityEvent m_UnequipItemEvent;
  [Tooltip("Unity event that is invoked when the item is dropped.")]
  [SerializeField]
  protected UnityEvent m_DropItemEvent;
  private GameObject m_GameObject;
  protected GameObject m_Character;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  private IItemIdentifier m_ItemIdentifier;
  protected InventoryBase m_Inventory;
  protected PerspectiveItem m_ActivePerspectiveItem;
  private PerspectiveItem m_ThirdPersonPerspectiveItem;
  private ChildAnimatorMonitor m_ThirdPersonItemAnimatorMonitor;
  private ItemAction[] m_ItemActions;
  private Dictionary<int, ItemAction> m_IDItemActionMap;
  private bool m_Started;
  private bool m_VisibleObjectActive;
  private bool m_ShouldDropAfterUnequip;
  private Vector3 m_UnequpDropPosition;
  private Quaternion m_UnequipDropRotation;

  [@NonSerialized]
  public ItemDefinitionBase ItemDefinition
  {
    get => this.m_ItemDefinition;
    set => this.m_ItemDefinition = value;
  }

  [@NonSerialized]
  public int SlotID
  {
    get => this.m_SlotID;
    set => this.m_SlotID = value;
  }

  [@NonSerialized]
  public int AnimatorItemID
  {
    get => this.m_AnimatorItemID;
    set => this.m_AnimatorItemID = value;
  }

  [@NonSerialized]
  public int AnimatorMovementSetID
  {
    get => this.m_AnimatorMovementSetID;
    set => this.m_AnimatorMovementSetID = value;
  }

  public bool DominantItem
  {
    get => this.m_DominantItem;
    set
    {
      this.m_DominantItem = value;
      if (!Application.isPlaying)
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Item, bool>((object) this.m_Character, "OnItemUpdateDominantItem", this, this.m_DominantItem);
    }
  }

  public bool UniqueItemSet
  {
    get => this.m_UniqueItemSet;
    set => this.m_UniqueItemSet = value;
  }

  public bool AllowCameraZoom
  {
    get => this.m_AllowCameraZoom;
    set => this.m_AllowCameraZoom = value;
  }

  public GameObject DropPrefab => this.m_DropPrefab;

  public bool FullInventoryDrop
  {
    get => this.m_FullInventoryDrop;
    set => this.m_FullInventoryDrop = value;
  }

  public bool DropConsumableItems
  {
    get => this.m_DropConsumableItems;
    set => this.m_DropConsumableItems = value;
  }

  public AnimationEventTrigger EquipEvent
  {
    get => this.m_EquipEvent;
    set => this.m_EquipEvent = value;
  }

  public AnimationEventTrigger EquipCompleteEvent
  {
    get => this.m_EquipCompleteEvent;
    set => this.m_EquipCompleteEvent = value;
  }

  public AnimatorAudioStateSet EquipAnimatorAudioStateSet
  {
    get => this.m_EquipAnimatorAudioStateSet;
    set => this.m_EquipAnimatorAudioStateSet = value;
  }

  public AnimationEventTrigger UnequipEvent
  {
    get => this.m_UnequipEvent;
    set => this.m_UnequipEvent = value;
  }

  public AnimationEventTrigger UnequipCompleteEvent
  {
    get => this.m_UnequipCompleteEvent;
    set => this.m_UnequipCompleteEvent = value;
  }

  public AnimatorAudioStateSet UnequipAnimatorAudioStateSet
  {
    get => this.m_UnequipAnimatorAudioStateSet;
    set => this.m_UnequipAnimatorAudioStateSet = value;
  }

  public int UIMonitorID
  {
    get => this.m_UIMonitorID;
    set => this.m_UIMonitorID = value;
  }

  public Sprite Icon => this.m_Icon;

  public bool ShowCrosshairsOnAim
  {
    get => this.m_ShowCrosshairsOnAim;
    set => this.m_ShowCrosshairsOnAim = value;
  }

  public Sprite CenterCrosshairs => this.m_CenterCrosshairs;

  public float QuadrantOffset
  {
    get => this.m_QuadrantOffset;
    set => this.m_QuadrantOffset = value;
  }

  public float MaxQuadrantSpread
  {
    get => this.m_MaxQuadrantSpread;
    set => this.m_MaxQuadrantSpread = value;
  }

  public float QuadrantSpreadDamping
  {
    get => this.m_QuadrantSpreadDamping;
    set => this.m_QuadrantSpreadDamping = value;
  }

  public Sprite LeftCrosshairs => this.m_LeftCrosshairs;

  public Sprite TopCrosshairs => this.m_TopCrosshairs;

  public Sprite RightCrosshairs => this.m_RightCrosshairs;

  public Sprite BottomCrosshairs => this.m_BottomCrosshairs;

  public bool ShowFullScreenUI
  {
    get => this.m_ShowFullScreenUI;
    set
    {
      this.m_ShowFullScreenUI = value;
      if (!Application.isPlaying || !this.DominantItem || !this.IsActive())
        return;
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, bool>((object) this.m_Character, "OnItemShowFullScreenUI", this.m_FullScreenUIID, this.m_ShowFullScreenUI);
    }
  }

  [@NonSerialized]
  public int FullScreenUIID
  {
    get => this.m_FullScreenUIID;
    set => this.m_FullScreenUIID = value;
  }

  public UnityEvent PickupItemEvent
  {
    get => this.m_PickupItemEvent;
    set => this.m_PickupItemEvent = value;
  }

  public UnityEvent EquipItemEvent
  {
    get => this.m_EquipItemEvent;
    set => this.m_EquipItemEvent = value;
  }

  public UnityEvent UnequipItemEvent
  {
    get => this.m_UnequipItemEvent;
    set => this.m_UnequipItemEvent = value;
  }

  public UnityEvent DropItemEvent
  {
    get => this.m_DropItemEvent;
    set => this.m_DropItemEvent = value;
  }

  public PerspectiveItem ActivePerspectiveItem => this.m_ActivePerspectiveItem;

  public PerspectiveItem FirstPersonPerspectiveItem => (PerspectiveItem) null;

  public IItemIdentifier ItemIdentifier
  {
    get => this.m_ItemIdentifier;
    set => this.m_ItemIdentifier = value;
  }

  public PerspectiveItem ThirdPersonPerspectiveItem => this.m_ThirdPersonPerspectiveItem;

  public ItemAction[] ItemActions => this.m_ItemActions;

  public bool VisibleObjectActive => this.m_VisibleObjectActive;

  protected override void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    this.m_Character = this.m_CharacterLocomotion.gameObject;
    this.m_Inventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_Character);
    if ((UnityEngine.Object) this.m_ItemDefinition != (UnityEngine.Object) null && this.m_ItemIdentifier == null)
      this.m_ItemIdentifier = this.m_ItemDefinition.CreateItemIdentifier();
    base.Awake();
    PerspectiveItem[] components = this.GetComponents<PerspectiveItem>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (components[index].Initialize(this.m_Character))
      {
        if (!components[index].FirstPersonItem)
        {
          this.m_ThirdPersonPerspectiveItem = components[index];
          this.m_ThirdPersonItemAnimatorMonitor = (UnityEngine.Object) components[index].Object != (UnityEngine.Object) null ? components[index].Object.GetComponent<ChildAnimatorMonitor>() : (ChildAnimatorMonitor) null;
        }
        if ((UnityEngine.Object) components[index].GetVisibleObject() != (UnityEngine.Object) null)
          AudioManager.Register(components[index].GetVisibleObject());
      }
    }
    AudioManager.Register(this.m_Character);
    AudioManager.SetReserveCount(this.m_Character, 1);
    this.m_ItemActions = this.GetComponents<ItemAction>();
    if (this.m_ItemActions.Length > 1)
    {
      this.m_IDItemActionMap = new Dictionary<int, ItemAction>();
      for (int index = 0; index < this.m_ItemActions.Length; ++index)
        this.m_IDItemActionMap.Add(this.m_ItemActions[index].ID, this.m_ItemActions[index]);
    }
    this.m_EquipAnimatorAudioStateSet.DeserializeAnimatorAudioStateSelector(this, this.m_CharacterLocomotion);
    this.m_UnequipAnimatorAudioStateSet.DeserializeAnimatorAudioStateSelector(this, this.m_CharacterLocomotion);
    this.m_EquipAnimatorAudioStateSet.Awake(this.m_GameObject);
    this.m_UnequipAnimatorAudioStateSet.Awake(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }

  private void Start()
  {
    if (this.m_Started)
      return;
    this.m_Started = true;
    if ((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null)
      this.m_ThirdPersonPerspectiveItem.ItemStarted();
    this.SetVisibleObjectActive(false);
    if (!this.m_CharacterLocomotion.FirstPersonPerspective)
      this.m_ActivePerspectiveItem = this.m_ThirdPersonPerspectiveItem;
    foreach (Collider component in this.GetComponents<Collider>())
      this.m_CharacterLocomotion.AddIgnoredCollider(component);
    if (this.m_Inventory.HasItem(this))
      return;
    this.m_Inventory.AddItem(this, true, false);
  }

  public virtual void Pickup()
  {
    if (!this.m_Started)
      this.Start();
    if ((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null)
      this.m_ThirdPersonPerspectiveItem.Pickup();
    if (this.m_ItemActions != null)
    {
      for (int index = 0; index < this.m_ItemActions.Length; ++index)
        this.m_ItemActions[index].Pickup();
    }
    if (this.m_PickupItemEvent == null)
      return;
    this.m_PickupItemEvent.Invoke();
  }

  public ItemAction GetItemAction(int id)
  {
    if (this.m_ItemActions == null || this.m_ItemActions.Length == 0)
      return (ItemAction) null;
    ItemAction itemAction;
    return this.m_ItemActions.Length == 1 ? (this.m_ItemActions[0].ID == id || id == -1 ? this.m_ItemActions[0] : (ItemAction) null) : (this.m_IDItemActionMap.TryGetValue(id, out itemAction) ? itemAction : (ItemAction) null);
  }

  public void WillEquip()
  {
    if (this.m_ItemActions == null)
      return;
    for (int index = 0; index < this.m_ItemActions.Length; ++index)
      this.m_ItemActions[index].WillEquip();
  }

  public void StartEquip(bool immediateEquip)
  {
    if (immediateEquip)
    {
      this.SetVisibleObjectActive(true);
    }
    else
    {
      this.m_EquipAnimatorAudioStateSet.StartStopStateSelection(true);
      this.m_EquipAnimatorAudioStateSet.NextState();
    }
    if ((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null)
      this.m_ThirdPersonPerspectiveItem.StartEquip(immediateEquip);
    if (!immediateEquip)
      return;
    this.SnapAnimator();
  }

  public void Equip(bool immediateEquip)
  {
    if (!this.m_Started)
      this.Pickup();
    this.SetVisibleObjectActive(true);
    if (!immediateEquip)
    {
      if (this.m_DominantItem)
        this.m_EquipAnimatorAudioStateSet.PlayAudioClip(this.m_Character, 0);
      this.m_EquipAnimatorAudioStateSet.StartStopStateSelection(false);
    }
    if (this.m_ItemActions != null)
    {
      for (int index = 0; index < this.m_ItemActions.Length; ++index)
        this.m_ItemActions[index].Equip();
    }
    if (this.m_EquipItemEvent != null)
      this.m_EquipItemEvent.Invoke();
    this.ShowFullScreenUI = this.m_ShowFullScreenUI;
  }

  public void Move(float horizontalMovement, float verticalMovement)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null))
      return;
    this.m_ThirdPersonPerspectiveItem.Move(horizontalMovement, verticalMovement);
  }

  public void StartUnequip(bool immediateUnequip)
  {
    if (!immediateUnequip)
    {
      this.m_UnequipAnimatorAudioStateSet.StartStopStateSelection(true);
      this.m_UnequipAnimatorAudioStateSet.NextState();
      if (this.m_DominantItem)
        this.m_UnequipAnimatorAudioStateSet.PlayAudioClip(this.m_Character, 0);
    }
    if (this.m_ItemActions != null)
    {
      for (int index = 0; index < this.m_ItemActions.Length; ++index)
        this.m_ItemActions[index].StartUnequip();
    }
    if (!((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null))
      return;
    this.m_ThirdPersonPerspectiveItem.StartUnequip();
  }

  public void Unequip()
  {
    if (this.m_DominantItem)
      this.SetItemIDParameter(this.m_SlotID, 0);
    this.m_UnequipAnimatorAudioStateSet.StartStopStateSelection(false);
    if (this.m_ShowFullScreenUI && this.m_DominantItem)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int, bool>((object) this.m_Character, "OnItemShowFullScreenUI", this.m_FullScreenUIID, false);
    this.SetVisibleObjectActive(false);
    if (this.m_ItemActions != null)
    {
      for (int index = 0; index < this.m_ItemActions.Length; ++index)
        this.m_ItemActions[index].Unequip();
    }
    if ((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null)
      this.m_ThirdPersonPerspectiveItem.Unequip();
    if (this.m_UnequipItemEvent != null)
      this.m_UnequipItemEvent.Invoke();
    if (!this.m_ShouldDropAfterUnequip)
      return;
    this.Drop(false);
  }

  public void SetVisibleObjectActive(bool active)
  {
    if (!this.m_Started)
      return;
    bool flag = this.m_VisibleObjectActive != active;
    this.m_VisibleObjectActive = active;
    if (active)
    {
      for (int index = 0; index < this.m_ItemActions.Length; ++index)
      {
        if (!this.m_ItemActions[index].CanActivateVisibleObject())
        {
          active = false;
          break;
        }
      }
    }
    if ((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null)
      this.m_ThirdPersonPerspectiveItem.SetActive(active);
    for (int index = 0; index < this.m_ItemActions.Length; ++index)
      this.m_ItemActions[index].enabled = active;
    if (!(flag & active) || !this.m_DominantItem)
      return;
    this.SnapAnimator();
  }

  public virtual GameObject GetVisibleObject() => this.m_ActivePerspectiveItem.GetVisibleObject();

  public bool IsActive() => this.m_VisibleObjectActive && this.m_ActivePerspectiveItem.IsActive();

  public virtual bool CanCameraZoom() => this.m_AllowCameraZoom;

  public void SnapAnimator()
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null))
      return;
    this.m_ThirdPersonPerspectiveItem.IsActive();
  }

  public void SetHorizontalMovementParameter(float value, float timeScale, float dampingTime)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetHorizontalMovementParameter(value, timeScale, dampingTime);
  }

  public void SetForwardMovementParameter(float value, float timeScale, float dampingTime)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetForwardMovementParameter(value, timeScale, dampingTime);
  }

  public void SetPitchParameter(float value, float timeScale, float dampingTime)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetPitchParameter(value, timeScale, dampingTime);
  }

  public void SetYawParameter(float value, float timeScale, float dampingTime)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetYawParameter(value, timeScale, dampingTime);
  }

  public void SetMovingParameter(bool value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetMovingParameter(value);
  }

  public void SetAimingParameter(bool value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetAimingParameter(value);
  }

  public void SetMovementSetIDParameter(int value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetMovementSetIDParameter(value);
  }

  public void SetAbilityIndexParameter(int value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetAbilityIndexParameter(value);
  }

  public void SetAbilityIntDataParameter(int value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetAbilityIntDataParameter(value);
  }

  public void SetAbilityFloatDataParameter(float value, float timeScale, float dampingTime)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetAbilityFloatDataParameter(value, timeScale, dampingTime);
  }

  public void SetSpeedParameter(float value, float timeScale, float dampingTime)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetSpeedParameter(value, timeScale, dampingTime);
  }

  public void SetHeightParameter(int value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetHeightParameter(value);
  }

  public void SetItemIDParameter(int slotID, int value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetItemIDParameter(slotID, value);
  }

  public void SetItemStateIndexParameter(int slotID, int value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetItemStateIndexParameter(slotID, value);
  }

  public void SetItemSubstateIndexParameter(int slotID, int value)
  {
    if (!((UnityEngine.Object) this.m_ThirdPersonItemAnimatorMonitor != (UnityEngine.Object) null) || !this.m_ThirdPersonPerspectiveItem.IsActive())
      return;
    this.m_ThirdPersonItemAnimatorMonitor.SetItemSubstateIndexParameter(slotID, value);
  }

  protected virtual void OnChangePerspectives(bool firstPersonPerspective)
  {
    int num = !((UnityEngine.Object) this.m_ActivePerspectiveItem != (UnityEngine.Object) null) ? 0 : (this.m_ActivePerspectiveItem.IsActive() ? 1 : 0);
    if (!firstPersonPerspective)
      this.m_ActivePerspectiveItem = this.m_ThirdPersonPerspectiveItem;
    if (num == 0)
      return;
    this.m_ActivePerspectiveItem.SetActive(true);
  }

  public void Drop() => this.Drop(false);

  public void Drop(bool forceDrop)
  {
    if (this.m_VisibleObjectActive && this.m_CharacterLocomotion.FirstPersonPerspective)
    {
      this.m_ShouldDropAfterUnequip = true;
      Transform transform = this.GetVisibleObject().transform;
      this.m_UnequpDropPosition = transform.position;
      this.m_UnequipDropRotation = transform.rotation;
    }
    else
    {
      if ((UnityEngine.Object) this.m_DropPrefab != (UnityEngine.Object) null)
      {
        int num1 = this.m_Inventory.GetItemIdentifierAmount(this.m_ItemIdentifier);
        if (num1 > 0)
        {
          for (int index = 0; index < this.m_ItemActions.Length; ++index)
          {
            UsableItem itemAction = this.m_ItemActions[index] as UsableItem;
            if ((UnityEngine.Object) itemAction != (UnityEngine.Object) null && itemAction.GetConsumableItemIdentifier() != null && !itemAction.CanEquipEmptyItem && this.m_Inventory.GetItemIdentifierAmount(itemAction.GetConsumableItemIdentifier()) == 0)
            {
              num1 = 0;
              break;
            }
          }
        }
        if (num1 > 0 | forceDrop)
        {
          Vector3 vector3;
          Quaternion quaternion;
          if (this.m_ShouldDropAfterUnequip)
          {
            vector3 = this.m_UnequpDropPosition;
            quaternion = this.m_UnequipDropRotation;
          }
          else
          {
            Transform transform = this.GetVisibleObject().transform;
            vector3 = transform.position;
            quaternion = transform.rotation;
          }
          GameObject gameObject = ObjectPoolBase.Instantiate(this.m_DropPrefab, vector3, quaternion);
          ItemPickupBase cachedComponent1 = GameObjectExtensions.GetCachedComponent<ItemPickupBase>(gameObject);
          if ((UnityEngine.Object) cachedComponent1 != (UnityEngine.Object) null)
          {
            ItemDefinitionAmount[] itemDefinitionAmounts = cachedComponent1.GetItemDefinitionAmounts();
            for (int index = 0; index < itemDefinitionAmounts.Length; ++index)
              GenericObjectPool.Return<ItemDefinitionAmount>(itemDefinitionAmounts[index]);
            ItemDefinitionAmount definitionAmount1 = GenericObjectPool.Get<ItemDefinitionAmount>();
            definitionAmount1.Initialize(this.m_ItemIdentifier.GetItemDefinition(), this.m_FullInventoryDrop ? num1 : 1);
            int num2 = 0;
            if (this.m_DropConsumableItems)
            {
              for (int index = 0; index < this.m_ItemActions.Length; ++index)
              {
                UsableItem itemAction;
                if ((UnityEngine.Object) (itemAction = this.m_ItemActions[index] as UsableItem) != (UnityEngine.Object) null && itemAction.GetConsumableItemIdentifier() != null && itemAction.GetConsumableItemIdentifierAmount() != -1)
                  ++num2;
              }
            }
            int length = num2 + 1;
            if (itemDefinitionAmounts.Length != length)
              itemDefinitionAmounts = new ItemDefinitionAmount[length];
            itemDefinitionAmounts[0] = definitionAmount1;
            if (this.m_DropConsumableItems)
            {
              int index1 = 1;
              for (int index2 = 0; index2 < this.m_ItemActions.Length; ++index2)
              {
                UsableItem itemAction;
                IItemIdentifier consumableItemIdentifier;
                if ((UnityEngine.Object) (itemAction = this.m_ItemActions[index2] as UsableItem) != (UnityEngine.Object) null && (consumableItemIdentifier = itemAction.GetConsumableItemIdentifier()) != null && itemAction.GetConsumableItemIdentifierAmount() != -1)
                {
                  int num3 = 0;
                  if (num1 == 1)
                    num3 = this.m_Inventory.GetItemIdentifierAmount(consumableItemIdentifier);
                  int identifierAmount = itemAction.GetConsumableItemIdentifierAmount();
                  ItemDefinitionAmount definitionAmount2 = GenericObjectPool.Get<ItemDefinitionAmount>();
                  definitionAmount2.Initialize(consumableItemIdentifier.GetItemDefinition(), num3 + (identifierAmount > 0 ? identifierAmount : 0));
                  itemDefinitionAmounts[index1] = definitionAmount2;
                  ++index1;
                }
              }
            }
            cachedComponent1.SetItemDefinitionAmounts(itemDefinitionAmounts);
            cachedComponent1.Initialize(true);
          }
          TrajectoryObject cachedComponent2 = GameObjectExtensions.GetCachedComponent<TrajectoryObject>(gameObject);
          if ((UnityEngine.Object) cachedComponent2 != (UnityEngine.Object) null)
          {
            Vector3 velocity = this.m_CharacterLocomotion.Velocity;
            cachedComponent2.Initialize(velocity, this.m_CharacterLocomotion.Torque.eulerAngles, this.m_Character);
          }
        }
      }
      this.m_ShouldDropAfterUnequip = false;
      this.Remove();
      if (this.m_DropItemEvent == null)
        return;
      this.m_DropItemEvent.Invoke();
    }
  }

  public void Remove()
  {
    this.SetVisibleObjectActive(false);
    if ((UnityEngine.Object) this.m_ThirdPersonPerspectiveItem != (UnityEngine.Object) null)
      this.m_ThirdPersonPerspectiveItem.Remove();
    if (this.m_ItemActions == null)
      return;
    for (int index = 0; index < this.m_ItemActions.Length; ++index)
      this.m_ItemActions[index].Remove();
  }

  protected virtual void OnDestroy()
  {
    this.m_EquipAnimatorAudioStateSet.OnDestroy();
    this.m_UnequipAnimatorAudioStateSet.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }

  public static Item SpawnItem(GameObject character, Item item)
  {
    ItemPlacement componentInChildren = character.GetComponentInChildren<ItemPlacement>(true);
    if ((UnityEngine.Object) componentInChildren == (UnityEngine.Object) null)
    {
      Debug.LogError((object) $"Error: ItemPlacement doesn't exist under the character {character.name}.");
      return (Item) null;
    }
    GameObject gameObject = ObjectPoolBase.Instantiate(item.gameObject, Vector3.zero, Quaternion.identity, componentInChildren.transform);
    gameObject.name = item.name;
    gameObject.transform.localPosition = Vector3.zero;
    gameObject.transform.localRotation = Quaternion.identity;
    return gameObject.GetComponent<Item>();
  }
}
