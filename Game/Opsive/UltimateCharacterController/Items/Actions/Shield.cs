// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Shield
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Items.AnimatorAudioStates;
using Opsive.UltimateCharacterController.Objects;
using Opsive.UltimateCharacterController.Traits;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public class Shield : ItemAction
{
  [Tooltip("Does the shield only protect the player when the character is aiming?")]
  [SerializeField]
  protected bool m_RequireAim;
  [Tooltip("Determines how much damage the shield absorbs. A value of 1 will absorb all of the damage, a value of 0 will not absorb any of the damage.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_AbsorptionFactor = 1f;
  [Tooltip("Should the shield absorb damage caused by explosions?")]
  [SerializeField]
  protected bool m_AbsorbExplosions;
  [Tooltip("Should an impact be applied when the weapon is hit by another object?")]
  [SerializeField]
  protected bool m_ApplyImpact = true;
  [Tooltip("Specifies the animator and audio state for when the shield is impacted by another object.")]
  [SerializeField]
  protected AnimatorAudioStateSet m_ImpactAnimatorAudioStateSet = new AnimatorAudioStateSet();
  [Tooltip("Specifies if the item should wait for the OnAnimatorItemImpactComplete animation event or wait for the specified duration before completing the impact.")]
  [SerializeField]
  protected AnimationEventTrigger m_ImpactCompleteEvent = new AnimationEventTrigger(false, 0.2f);
  [Tooltip("The name of the shield's durability attribute. When the durability reaches 0 the shield will not absorb any damage.")]
  [SerializeField]
  protected string m_DurabilityAttributeName = "Durability";
  [Tooltip("Should the item be dropped from the character when the durability is depleted?")]
  [SerializeField]
  protected bool m_DropWhenDurabilityDepleted;
  private AttributeManager m_AttributeManager;
  private Opsive.UltimateCharacterController.Traits.Attribute m_DurabilityAttribute;
  private bool m_Aiming;
  private bool m_HasImpact;

  public bool RequireAim
  {
    get => this.m_RequireAim;
    set => this.m_RequireAim = value;
  }

  public float AbsorptionFactor
  {
    get => this.m_AbsorptionFactor;
    set => this.m_AbsorptionFactor = value;
  }

  public bool AbsorbExplosions
  {
    get => this.m_AbsorbExplosions;
    set => this.m_AbsorbExplosions = value;
  }

  public bool ApplyImpact
  {
    get => this.m_ApplyImpact;
    set => this.m_ApplyImpact = value;
  }

  public AnimatorAudioStateSet ImpactAnimatorAudioStateSet
  {
    get => this.m_ImpactAnimatorAudioStateSet;
    set => this.m_ImpactAnimatorAudioStateSet = value;
  }

  public AnimationEventTrigger ImpactCompleteEvent
  {
    get => this.m_ImpactCompleteEvent;
    set => this.m_ImpactCompleteEvent = value;
  }

  public string DurabilityAttributeName
  {
    get => this.m_DurabilityAttributeName;
    set
    {
      this.m_DurabilityAttributeName = value;
      if (!Application.isPlaying)
        return;
      if (!string.IsNullOrEmpty(this.m_DurabilityAttributeName) && (UnityEngine.Object) this.m_AttributeManager != (UnityEngine.Object) null)
        this.m_DurabilityAttribute = this.m_AttributeManager.GetAttribute(this.m_DurabilityAttributeName);
      else
        this.m_DurabilityAttribute = (Opsive.UltimateCharacterController.Traits.Attribute) null;
    }
  }

  public bool DropWhenDurabilityDepleted
  {
    get => this.m_DropWhenDurabilityDepleted;
    set => this.m_DropWhenDurabilityDepleted = value;
  }

  public float DurabilityValue
  {
    get => this.m_DurabilityAttribute == null ? 0.0f : this.m_DurabilityAttribute.Value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_AttributeManager = this.GetComponent<AttributeManager>();
    if (!string.IsNullOrEmpty(this.m_DurabilityAttributeName))
    {
      if ((UnityEngine.Object) this.m_AttributeManager == (UnityEngine.Object) null)
      {
        Debug.LogError((object) $"Error: The shield {this.m_GameObject.name} has a durability attribute specified but no Attribute Manager component.");
      }
      else
      {
        this.m_DurabilityAttribute = this.m_AttributeManager.GetAttribute(this.m_DurabilityAttributeName);
        if (this.m_DurabilityAttribute != null)
          Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_DurabilityAttribute, "OnAttributeReachedDestinationValue", new Action(this.DurabilityDepleted));
      }
    }
    this.m_ImpactAnimatorAudioStateSet.DeserializeAnimatorAudioStateSelector(this.m_Item, GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character));
    this.m_ImpactAnimatorAudioStateSet.Awake(this.m_Item.gameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
  }

  public int GetItemSubstateIndex()
  {
    return this.m_HasImpact ? this.m_ImpactAnimatorAudioStateSet.GetItemSubstateIndex() : -1;
  }

  public float Damage(object source, float amount)
  {
    if (!this.m_Aiming && this.m_RequireAim || source is Explosion && !this.m_AbsorbExplosions)
      return amount;
    if (this.m_ApplyImpact)
    {
      this.m_HasImpact = true;
      this.m_ImpactAnimatorAudioStateSet.StartStopStateSelection(true);
      this.m_ImpactAnimatorAudioStateSet.NextState();
      Opsive.Shared.Events.EventHandler.ExecuteEvent<Shield, object>((object) this.m_Character, "OnShieldImpact", this, source);
    }
    if (this.m_DurabilityAttribute == null)
      return 0.0f;
    if ((double) this.m_DurabilityAttribute.Value == 0.0)
      return amount;
    float num = Mathf.Min(amount * this.m_AbsorptionFactor, this.m_DurabilityAttribute.Value);
    this.m_DurabilityAttribute.Value -= num;
    return amount - num;
  }

  public void StopBlockImpact()
  {
    this.m_HasImpact = false;
    this.m_ImpactAnimatorAudioStateSet.StartStopStateSelection(false);
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
  }

  private void DurabilityDepleted()
  {
    if (!this.m_DropWhenDurabilityDepleted)
      return;
    this.m_Inventory.RemoveItem(this.m_Item.ItemIdentifier, this.m_Item.SlotID, false);
    this.m_Item.Drop(true);
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    this.m_ImpactAnimatorAudioStateSet.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnBlockAbilityStart", new Action<bool, bool>(this.OnAim));
    if (this.m_DurabilityAttribute != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_DurabilityAttribute, "OnAttributeReachedDestinationValue", new Action(this.DurabilityDepleted));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
  }
}
