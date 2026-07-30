// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.Items.ItemAbility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.Items;

public abstract class ItemAbility : Ability
{
  [Tooltip("Specifies the index of the item state within the animator.")]
  [SerializeField]
  protected int m_ItemStateIndex = -1;

  public virtual int ItemStateIndex
  {
    get => this.m_ItemStateIndex;
    set => this.m_ItemStateIndex = value;
  }

  public virtual int GetItemStateIndex(int slotID) => this.m_ItemStateIndex;

  public virtual int GetItemSubstateIndex(int slotID) => -1;

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return startingAbility is StoredInputAbilityBase || base.ShouldBlockAbilityStart(startingAbility);
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is StoredInputAbilityBase || base.ShouldStopActiveAbility(activeAbility);
  }
}
