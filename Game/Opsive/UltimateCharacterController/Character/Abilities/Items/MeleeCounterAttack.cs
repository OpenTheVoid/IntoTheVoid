// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.MeleeCounterAttack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Items.Actions;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultInputName("Fire1")]
[DefaultItemStateIndex(2)]
[DefaultState("Use")]
[AllowDuplicateTypes]
public class MeleeCounterAttack : Use
{
  [Tooltip("The maximum distance away from the opponent that the counter attack can start.")]
  [SerializeField]
  protected float m_AttackDistance = 0.6f;
  [Tooltip("The counter attack can start if the character blocked an attack within the specified amount of time.")]
  [SerializeField]
  protected float m_CounterAttackTimeFrame = 1f;
  private RaycastHit m_RaycastHit;
  private float m_ImpactTime = -1f;
  private MeleeWeapon m_OpponentMeleeWeapon;
  private UltimateCharacterLocomotion m_OpponentLocomotion;
  private Use m_OpponentUseAbility;

  public override bool CanReceiveMultipleStarts => false;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
  }

  public override bool CanStartAbility()
  {
    if (!base.CanStartAbility() || (double) this.m_ImpactTime == -1.0 || (double) this.m_ImpactTime + (double) this.m_CounterAttackTimeFrame < (double) Time.time)
      return false;
    bool flag = false;
    if (this.m_SlotID == -1)
    {
      for (int index = 0; index < this.m_UsableItems.Length; ++index)
      {
        if (this.m_UsableItems[index] is MeleeWeapon)
          flag = true;
        else
          this.m_UsableItems[index] = (IUsableItem) null;
      }
    }
    else if (this.m_UsableItems[0] is MeleeWeapon)
      flag = true;
    else
      this.m_UsableItems[0] = (IUsableItem) null;
    return flag && this.m_CharacterLocomotion.SingleCast(this.m_Transform.forward * this.m_AttackDistance, Vector3.zero, (int) this.m_CharacterLayerManager.EnemyLayers, ref this.m_RaycastHit) && !((UnityEngine.Object) GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(this.m_RaycastHit.collider.gameObject) != (UnityEngine.Object) this.m_OpponentLocomotion);
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    if (base.ShouldStopActiveAbility(activeAbility))
      return true;
    return activeAbility != this && activeAbility is Use;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    if (base.ShouldBlockAbilityStart(startingAbility))
      return true;
    return startingAbility != this && startingAbility is Use;
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    MeleeCounterAttackResponse ability = this.m_OpponentLocomotion.GetAbility<MeleeCounterAttackResponse>();
    if (ability == null)
      return;
    int id = -1;
    for (int slotID = 0; slotID < this.m_Inventory.SlotCount; ++slotID)
    {
      id = this.GetItemSubstateIndex(slotID);
      if (id != -1)
        break;
    }
    if (id == -1)
      return;
    ability.StartResponse(id);
  }

  public override int GetItemSubstateIndex(int slotID)
  {
    int itemSubstateIndex = base.GetItemSubstateIndex(slotID);
    return itemSubstateIndex == -1 ? -1 : MathUtility.Concatenate(this.m_OpponentMeleeWeapon.Item.AnimatorItemID, this.m_OpponentMeleeWeapon.UsedSubstateIndex, itemSubstateIndex);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_OpponentMeleeWeapon = (MeleeWeapon) null;
    this.m_ImpactTime = -1f;
  }

  private void OnItemAbilityActive(ItemAbility itemAbility, bool active)
  {
    if (!active || this.IsActive)
      return;
    if (!(itemAbility is Block) || this.m_CharacterLocomotion.IsAbilityTypeActive<Use>())
    {
      this.m_ImpactTime = -1f;
    }
    else
    {
      Block block = itemAbility as Block;
      this.m_OpponentMeleeWeapon = (MeleeWeapon) null;
      for (int index = 0; index < block.ImpactSources.Length; ++index)
      {
        if (block.ImpactSources[index] != null && block.ImpactSources[index] is MeleeWeapon)
        {
          this.m_OpponentMeleeWeapon = block.ImpactSources[index] as MeleeWeapon;
          break;
        }
      }
      if ((UnityEngine.Object) this.m_OpponentMeleeWeapon == (UnityEngine.Object) null)
        return;
      this.m_OpponentLocomotion = this.m_OpponentMeleeWeapon.CharacterLocomotion;
      this.m_OpponentUseAbility = (Use) null;
      Use[] abilities = this.m_OpponentLocomotion.GetAbilities<Use>();
      if (abilities == null || abilities.Length == 0)
      {
        this.m_ImpactTime = -1f;
      }
      else
      {
        for (int index1 = 0; index1 < abilities.Length; ++index1)
        {
          if (abilities[index1].IsActive)
          {
            for (int index2 = 0; index2 < abilities[index1].UsableItems.Length; ++index2)
            {
              if (!((UnityEngine.Object) (abilities[index1].UsableItems[index2] as MeleeWeapon) != (UnityEngine.Object) this.m_OpponentMeleeWeapon))
              {
                this.m_OpponentUseAbility = abilities[index1];
                break;
              }
            }
            if (this.m_OpponentUseAbility != null)
              break;
          }
        }
        if (this.m_OpponentUseAbility == null)
          this.m_ImpactTime = -1f;
        else
          this.m_ImpactTime = Time.time;
      }
    }
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<ItemAbility, bool>((object) this.m_GameObject, "OnCharacterItemAbilityActive", new Action<ItemAbility, bool>(this.OnItemAbilityActive));
  }
}
