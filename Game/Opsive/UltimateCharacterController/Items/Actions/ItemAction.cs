// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.ItemAction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public abstract class ItemAction : StateBehavior
{
  [Tooltip("The ID of the action. Used with the perspective properties and item abilities to allow multiple actions to exist on the same item.")]
  [SerializeField]
  protected int m_ID;
  protected GameObject m_GameObject;
  protected Item m_Item;
  protected InventoryBase m_Inventory;
  protected GameObject m_Character;
  protected ItemPerspectiveProperties m_FirstPersonPerspectiveProperties;
  protected ItemPerspectiveProperties m_ThirdPersonPerspectiveProperties;
  protected ItemPerspectiveProperties m_ActivePerspectiveProperties;

  [@NonSerialized]
  public int ID
  {
    get => this.m_ID;
    set => this.m_ID = value;
  }

  public Item Item => this.m_Item;

  public ItemPerspectiveProperties FirstPersonPerspectiveProperties
  {
    get => this.m_FirstPersonPerspectiveProperties;
  }

  public ItemPerspectiveProperties ThirdPersonPerspectiveProperties
  {
    get => this.m_ThirdPersonPerspectiveProperties;
  }

  public ItemPerspectiveProperties ActivePerspectiveProperties
  {
    get => this.m_ActivePerspectiveProperties;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    this.m_Item = GameObjectExtensions.GetCachedComponent<Item>(this.m_GameObject);
    UltimateCharacterLocomotion cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<UltimateCharacterLocomotion>(this.m_GameObject);
    this.m_Character = cachedParentComponent.gameObject;
    this.m_Inventory = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_Character);
    ItemPerspectiveProperties[] components = this.GetComponents<ItemPerspectiveProperties>();
    for (int index = 0; index < components.Length; ++index)
    {
      if (this.m_ID == components[index].ActionID || components[index].ActionID == -1)
      {
        if (components[index].FirstPersonItem)
          this.m_FirstPersonPerspectiveProperties = components[index];
        else
          this.m_ThirdPersonPerspectiveProperties = components[index];
      }
    }
    this.m_ActivePerspectiveProperties = cachedParentComponent.FirstPersonPerspective ? this.m_FirstPersonPerspectiveProperties : this.m_ThirdPersonPerspectiveProperties;
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }

  protected virtual void Start()
  {
    if (!((UnityEngine.Object) this.m_ActivePerspectiveProperties == (UnityEngine.Object) null))
      return;
    this.m_ActivePerspectiveProperties = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character).FirstPersonPerspective ? this.m_FirstPersonPerspectiveProperties : this.m_ThirdPersonPerspectiveProperties;
  }

  public virtual void Pickup()
  {
  }

  public virtual bool CanActivateVisibleObject() => true;

  public virtual void WillEquip()
  {
  }

  public virtual void Equip()
  {
  }

  protected virtual void OnChangePerspectives(bool firstPersonPerspective)
  {
    this.m_ActivePerspectiveProperties = firstPersonPerspective ? this.m_FirstPersonPerspectiveProperties : this.m_ThirdPersonPerspectiveProperties;
  }

  public virtual void StartUnequip()
  {
  }

  public virtual void Unequip()
  {
  }

  public virtual void Remove()
  {
  }

  protected virtual void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCharacterChangePerspectives", new Action<bool>(this.OnChangePerspectives));
  }
}
