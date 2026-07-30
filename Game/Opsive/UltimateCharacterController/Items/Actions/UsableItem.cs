// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.UsableItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Items.AnimatorAudioStates;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public abstract class UsableItem : ItemAction, IUsableItem
{
  [Tooltip("The amount of time that must elapse before the item can be used again.")]
  [SerializeField]
  protected float m_UseRate = 0.1f;
  [Tooltip("Specifies if the inventory can equip an item that doesn't have any consumable items left.")]
  [SerializeField]
  protected bool m_CanEquipEmptyItem = true;
  [Tooltip("Should the character rotate to face the target during use?")]
  [SerializeField]
  protected bool m_FaceTarget = true;
  [Tooltip("The amount of extra time it takes for the ability to stop after use.")]
  [SerializeField]
  protected float m_StopUseAbilityDelay = 1f;
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemUse animation event or wait for the specified duration before being used.")]
  [SerializeField]
  protected AnimationEventTrigger m_UseEvent = new AnimationEventTrigger(true, 0.2f);
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemUseComplete animation event or wait for the specified duration before completing the use.")]
  [SerializeField]
  protected AnimationEventTrigger m_UseCompleteEvent = new AnimationEventTrigger(false, 0.05f);
  [Tooltip("Does the item require root motion position during use?")]
  [SerializeField]
  protected bool m_ForceRootMotionPosition;
  [Tooltip("Does the item require root motion rotation during use?")]
  [SerializeField]
  protected bool m_ForceRootMotionRotation;
  [Tooltip("The name of the attribute that should be adjusted when the item is used.")]
  [SerializeField]
  protected string m_UseAttributeName;
  [Tooltip("The amount to adjust the Use Attribute by when the item is used.")]
  [SerializeField]
  protected float m_UseAttributeAmount;
  [Tooltip("Should the item be dropped when the use attribute is depleted?")]
  [SerializeField]
  protected bool m_DropWhenUseDepleted;
  [Tooltip("The name of the character attribute that should be adjusted when the item is used.")]
  [SerializeField]
  protected string m_CharacterUseAttributeName;
  [Tooltip("The amount to adjust the Character Use Attribute by when the item is used.")]
  [SerializeField]
  protected float m_CharacterUseAttributeAmount;
  [Tooltip("Should the audio play when the item starts to be used? If false it will be played when the item is used.")]
  [SerializeField]
  protected bool m_PlayAudioOnStartUse;
  [Tooltip("Specifies the animator and audio state that should be triggered when the item is used.")]
  [SerializeField]
  protected AnimatorAudioStateSet m_UseAnimatorAudioStateSet = new AnimatorAudioStateSet(2);
  protected ILookSource m_LookSource;
  private AttributeManager m_AttributeManager;
  private AttributeManager m_CharacterUseAttributeManager;
  protected Opsive.UltimateCharacterController.Traits.Attribute m_UseAttribute;
  protected Opsive.UltimateCharacterController.Traits.Attribute m_CharacterUseAttribute;
  protected float m_NextAllowedUseTime;
  private bool m_InUse;

  public float UseRate
  {
    get => this.m_UseRate;
    set => this.m_UseRate = value;
  }

  public bool CanEquipEmptyItem
  {
    get => this.m_CanEquipEmptyItem;
    set => this.m_CanEquipEmptyItem = value;
  }

  public bool FaceTarget
  {
    get => this.m_FaceTarget;
    set => this.m_FaceTarget = value;
  }

  public float StopUseAbilityDelay
  {
    get => this.m_StopUseAbilityDelay;
    set => this.m_StopUseAbilityDelay = value;
  }

  public AnimationEventTrigger UseEvent
  {
    get => this.m_UseEvent;
    set => this.m_UseEvent = value;
  }

  public AnimationEventTrigger UseCompleteEvent
  {
    get => this.m_UseCompleteEvent;
    set => this.m_UseCompleteEvent = value;
  }

  public bool ForceRootMotionPosition
  {
    get => this.m_ForceRootMotionPosition;
    set => this.m_ForceRootMotionPosition = value;
  }

  public bool ForceRootMotionRotation
  {
    get => this.m_ForceRootMotionRotation;
    set => this.m_ForceRootMotionRotation = value;
  }

  public string UseAttributeName
  {
    get => this.m_UseAttributeName;
    set
    {
      this.m_UseAttributeName = value;
      if (!Application.isPlaying)
        return;
      if (!string.IsNullOrEmpty(this.m_UseAttributeName) && (UnityEngine.Object) this.m_AttributeManager != (UnityEngine.Object) null)
        this.m_UseAttribute = this.m_AttributeManager.GetAttribute(this.m_UseAttributeName);
      else
        this.m_UseAttribute = (Opsive.UltimateCharacterController.Traits.Attribute) null;
    }
  }

  public float UseAttributeAmount
  {
    get => this.m_UseAttributeAmount;
    set => this.m_UseAttributeAmount = value;
  }

  public bool DropWhenUseDepleted
  {
    get => this.m_DropWhenUseDepleted;
    set => this.m_DropWhenUseDepleted = value;
  }

  public string CharacterUseAttributeName
  {
    get => this.m_CharacterUseAttributeName;
    set
    {
      this.m_CharacterUseAttributeName = value;
      if (!Application.isPlaying)
        return;
      if (!string.IsNullOrEmpty(this.m_CharacterUseAttributeName) && (UnityEngine.Object) this.m_CharacterUseAttributeManager != (UnityEngine.Object) null)
        this.m_CharacterUseAttribute = this.m_CharacterUseAttributeManager.GetAttribute(this.m_CharacterUseAttributeName);
      else
        this.m_CharacterUseAttribute = (Opsive.UltimateCharacterController.Traits.Attribute) null;
    }
  }

  public float CharacterUseAttributeAmount
  {
    get => this.m_CharacterUseAttributeAmount;
    set => this.m_CharacterUseAttributeAmount = value;
  }

  public bool PlayAudioOnStartUse
  {
    get => this.m_PlayAudioOnStartUse;
    set => this.m_PlayAudioOnStartUse = value;
  }

  public AnimatorAudioStateSet UseAnimatorAudioStateSet
  {
    get => this.m_UseAnimatorAudioStateSet;
    set => this.m_UseAnimatorAudioStateSet = value;
  }

  protected override void Awake()
  {
    base.Awake();
    UltimateCharacterLocomotion cachedComponent = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    this.m_LookSource = cachedComponent.LookSource;
    this.m_UseAnimatorAudioStateSet.DeserializeAnimatorAudioStateSelector(this.m_Item, cachedComponent);
    this.m_UseAnimatorAudioStateSet.Awake(this.m_Item.gameObject);
    this.m_AttributeManager = this.GetComponent<AttributeManager>();
    if ((UnityEngine.Object) this.m_AttributeManager != (UnityEngine.Object) null)
    {
      this.m_UseAttribute = this.m_AttributeManager.GetAttribute(this.m_UseAttributeName);
      if (this.m_UseAttribute != null)
        Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_UseAttribute, "OnAttributeReachedDestinationValue", new Action(this.UseDepleted));
    }
    this.m_CharacterUseAttributeManager = GameObjectExtensions.GetCachedComponent<AttributeManager>(this.m_Character);
    if ((UnityEngine.Object) this.m_CharacterUseAttributeManager != (UnityEngine.Object) null)
      this.m_CharacterUseAttribute = this.m_CharacterUseAttributeManager.GetAttribute(this.m_CharacterUseAttributeName);
    this.m_NextAllowedUseTime = Time.time;
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_Character, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;

  public virtual IItemIdentifier GetConsumableItemIdentifier() => (IItemIdentifier) null;

  public virtual int GetConsumableItemIdentifierAmount() => 0;

  public virtual void SetConsumableItemIdentifierAmount(int amount)
  {
  }

  public virtual void RemoveConsumableItemIdentifierAmount()
  {
  }

  public virtual bool CanUseItem(ItemAbility itemAbility, UsableItem.UseAbilityState abilityState)
  {
    if ((double) Time.time < (double) this.m_NextAllowedUseTime)
      return false;
    if ((this.m_UseAttribute == null || this.m_UseAttribute.IsValid(abilityState == UsableItem.UseAbilityState.Start ? 0.0f : -this.m_UseAttributeAmount)) && (this.m_CharacterUseAttribute == null || this.m_CharacterUseAttribute.IsValid(abilityState == UsableItem.UseAbilityState.Start ? 0.0f : -this.m_CharacterUseAttributeAmount)))
      return true;
    if (abilityState != UsableItem.UseAbilityState.Start)
      itemAbility.StopAbility();
    return false;
  }

  public virtual bool CanStartAbility(Ability ability) => true;

  public virtual void StartItemUse(ItemAbility useAbility)
  {
    this.m_UseAnimatorAudioStateSet.StartStopStateSelection(true);
    this.m_InUse = this.m_UseAnimatorAudioStateSet.NextState();
    if (!this.m_InUse || !this.m_PlayAudioOnStartUse)
      return;
    this.m_UseAnimatorAudioStateSet.PlayAudioClip((UnityEngine.Object) this.m_Item.GetVisibleObject() != (UnityEngine.Object) null ? this.m_Item.GetVisibleObject() : this.m_Character);
  }

  public virtual void UseItem()
  {
    this.m_NextAllowedUseTime = Time.time + this.m_UseRate;
    if (this.m_UseAttribute != null)
      this.m_UseAttribute.Value -= this.m_UseAttributeAmount;
    if (this.m_CharacterUseAttribute != null)
      this.m_CharacterUseAttribute.Value -= this.m_CharacterUseAttributeAmount;
    if (this.m_PlayAudioOnStartUse)
      return;
    this.m_UseAnimatorAudioStateSet.PlayAudioClip((UnityEngine.Object) this.m_Item.GetVisibleObject() != (UnityEngine.Object) null ? this.m_Item.GetVisibleObject() : this.m_Character);
  }

  public virtual bool IsItemInUse() => this.m_InUse;

  public virtual bool IsItemUsePending() => false;

  public virtual int GetItemSubstateIndex()
  {
    return this.m_UseAnimatorAudioStateSet.GetItemSubstateIndex();
  }

  public virtual void UseItemUpdate()
  {
  }

  public virtual void ItemUseComplete()
  {
  }

  public virtual void TryStopItemUse()
  {
  }

  public virtual bool CanStopItemUse() => true;

  public virtual void StopItemUse()
  {
    this.m_InUse = false;
    this.m_UseAnimatorAudioStateSet.StartStopStateSelection(false);
  }

  private void UseDepleted()
  {
    if (!this.m_DropWhenUseDepleted)
      return;
    this.m_Inventory.RemoveItem(this.m_Item.ItemIdentifier, this.m_Item.SlotID, false);
    this.m_Item.Drop(true);
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this.m_UseAnimatorAudioStateSet.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ILookSource>((object) this.m_Character, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
    if (this.m_UseAttribute == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_UseAttribute, "OnAttributeReachedDestinationValue", new Action(this.UseDepleted));
  }

  public enum UseAbilityState
  {
    Start,
    Update,
    None,
  }
}
