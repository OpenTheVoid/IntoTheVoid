// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.IReloadableItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Inventory;
using Opsive.UltimateCharacterController.Character.Abilities.Items;
using Opsive.UltimateCharacterController.Items.AnimatorAudioStates;
using Opsive.UltimateCharacterController.Utility;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions;

public interface IReloadableItem
{
  Item Item { get; }

  AnimatorAudioStateSet ReloadAnimatorAudioStateSet { get; }

  AnimationEventTrigger ReloadEvent { get; }

  AnimationEventTrigger ReloadCompleteEvent { get; }

  Reload.AutoReloadType AutoReload { get; }

  bool CanCameraZoom { get; }

  IItemIdentifier GetReloadableItemIdentifier();

  void StartItemReload();

  bool CanReloadItem(bool checkEquipStatus);

  void ReloadItem(bool fullClip);

  int GetItemSubstateIndex();

  void ItemReloadComplete(bool success, bool immediateReload);
}
