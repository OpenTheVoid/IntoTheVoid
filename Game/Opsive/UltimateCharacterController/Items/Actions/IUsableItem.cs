// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.IUsableItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Items.AnimatorAudioStates;
using Opsive.UltimateCharacterController.Utility;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public interface IUsableItem
{
  Item Item { get; }

  bool CanEquipEmptyItem { get; }

  bool FaceTarget { get; }

  bool ForceRootMotionPosition { get; }

  bool ForceRootMotionRotation { get; }

  AnimationEventTrigger UseEvent { get; }

  AnimationEventTrigger UseCompleteEvent { get; }

  AnimatorAudioStateSet UseAnimatorAudioStateSet { get; }

  float StopUseAbilityDelay { get; }

  IItemIdentifier GetConsumableItemIdentifier();

  int GetConsumableItemIdentifierAmount();

  void SetConsumableItemIdentifierAmount(int amount);

  void RemoveConsumableItemIdentifierAmount();

  bool CanUseItem(ItemAbility itemAbility, UsableItem.UseAbilityState abilityState);

  bool CanStartAbility(Ability ability);

  void StartItemUse(ItemAbility itemAbility);

  void UseItem();

  int GetItemSubstateIndex();

  bool IsItemInUse();

  bool IsItemUsePending();

  void UseItemUpdate();

  void ItemUseComplete();

  void TryStopItemUse();

  bool CanStopItemUse();

  void StopItemUse();
}
