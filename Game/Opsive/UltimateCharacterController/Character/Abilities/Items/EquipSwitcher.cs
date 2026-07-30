// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.EquipSwitcher
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

public abstract class EquipSwitcher : ItemSetAbilityBase
{
  public override void Awake()
  {
    base.Awake();
    if (this.m_EquipUnequipItemAbility == null)
    {
      Debug.LogError((object) $"Error: The EquipUnequip ItemAbility with the category ID {this.m_ItemSetCategoryID} must be added to the character.");
      this.Enabled = false;
    }
    else
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.m_EquipUnequipItemAbility, "OnEquipUnequipItemSetIndexChange", new Action<int>(this.OnItemSetIndexChange));
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_GameObject, "OnItemSetIndexChange", new Action<int, int>(this.OnItemSetIndexChange));
      Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    }
  }

  protected void OnItemSetIndexChange(int categoryIndex, int itemSetIndex)
  {
    if (this.m_ItemSetCategoryIndex != categoryIndex)
      return;
    this.OnItemSetIndexChange(itemSetIndex);
  }

  protected virtual void OnItemSetIndexChange(int itemSetIndex)
  {
  }

  protected virtual void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    if (this.m_EquipUnequipItemAbility == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.m_EquipUnequipItemAbility, "OnEquipUnequipItemSetIndexChange", new Action<int>(this.OnItemSetIndexChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_GameObject, "OnItemSetIndexChange", new Action<int, int>(this.OnItemSetIndexChange));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_GameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
  }
}
