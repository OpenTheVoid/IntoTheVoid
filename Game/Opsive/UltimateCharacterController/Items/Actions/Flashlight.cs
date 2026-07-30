// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Flashlight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;
using Opsive.UltimateCharacterController.Traits;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public class Flashlight : UsableItem
{
  [Tooltip("The battery attribute that should be modified when the flashlight is active.")]
  [HideInInspector]
  [SerializeField]
  protected AttributeModifier m_BatteryModifier = new AttributeModifier("Battery", 0.0f, Opsive.UltimateCharacterController.Traits.Attribute.AutoUpdateValue.Decrease);
  private IFlashlightPerspectiveProperties m_FlashlightPerpectiveProperties;

  public AttributeModifier BatteryModifier
  {
    get => this.m_BatteryModifier;
    set => this.m_BatteryModifier = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_FlashlightPerpectiveProperties = this.m_ActivePerspectiveProperties as IFlashlightPerspectiveProperties;
    if (this.m_BatteryModifier == null || !this.m_BatteryModifier.Initialize(this.m_GameObject))
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_BatteryModifier.Attribute, "OnAttributeReachedDestinationValue", new Action(this.OnBatteryEmpty));
  }

  protected override void Start()
  {
    base.Start();
    if (this.m_FlashlightPerpectiveProperties != null)
      return;
    this.m_FlashlightPerpectiveProperties = this.m_ActivePerspectiveProperties as IFlashlightPerspectiveProperties;
    if (this.m_FlashlightPerpectiveProperties != null)
      return;
    Debug.LogError((object) $"Error: The First/Third Person Flashlight Item Properties component cannot be found for the Item {this.name}.Ensure the component exists and the component's Action ID matches the Action ID of the Item ({this.m_ID.ToString()})");
  }

  public override IItemIdentifier GetConsumableItemIdentifier() => (IItemIdentifier) null;

  public override int GetConsumableItemIdentifierAmount() => -1;

  public override bool CanUseItem(ItemAbility itemAbility, UsableItem.UseAbilityState abilityState)
  {
    return base.CanUseItem(itemAbility, abilityState) && (this.m_BatteryModifier == null || this.m_BatteryModifier.IsValid());
  }

  public override void StartItemUse(ItemAbility itemAbility)
  {
    base.StartItemUse(itemAbility);
    this.ToggleFlashlight(!this.m_FlashlightPerpectiveProperties.Light.activeSelf);
  }

  public void ToggleFlashlight(bool active)
  {
    this.m_FlashlightPerpectiveProperties.Light.SetActive(active);
    if (this.m_BatteryModifier == null)
      return;
    this.m_BatteryModifier.EnableModifier(active);
  }

  private void OnBatteryEmpty() => this.ToggleFlashlight(false);

  public override void StartUnequip()
  {
    base.StartUnequip();
    this.ToggleFlashlight(false);
  }

  protected override void OnChangePerspectives(bool firstPersonPerspective)
  {
    base.OnChangePerspectives(firstPersonPerspective);
    int num = this.m_FlashlightPerpectiveProperties.Light.activeSelf ? 1 : 0;
    this.m_FlashlightPerpectiveProperties.Light.SetActive(false);
    this.m_FlashlightPerpectiveProperties = this.m_ActivePerspectiveProperties as IFlashlightPerspectiveProperties;
    if (num == 0)
      return;
    this.m_FlashlightPerpectiveProperties.Light.SetActive(true);
  }

  protected override void OnDestroy()
  {
    base.OnDestroy();
    if (this.m_BatteryModifier == null || this.m_BatteryModifier.Attribute == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_BatteryModifier.Attribute, "OnAttributeReachedDestinationValue", new Action(this.OnBatteryEmpty));
  }
}
