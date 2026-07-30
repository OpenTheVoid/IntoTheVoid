// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Networking.Character.INetworkCharacter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Items.Actions;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Networking.Character;

public interface INetworkCharacter
{
  void LoadDefaultLoadout();

  void EquipUnequipItem(uint itemIdentifierID, int slotID, bool equip);

  void ItemIdentifierPickup(
    uint itemIdentifierID,
    int amount,
    int slotID,
    bool immediatePickup,
    bool forceEquip);

  void RemoveAllItems();

  void Fire(ItemAction itemAction, float strength);

  void StartItemReload(ItemAction itemAction);

  void ReloadItem(ItemAction itemAction, bool fullClip);

  void ItemReloadComplete(ItemAction itemAction, bool success, bool immediateReload);

  void MeleeHitCollider(
    ItemAction itemAction,
    int hitboxIndex,
    RaycastHit raycastHit,
    GameObject hitGameObject,
    UltimateCharacterLocomotion hitCharacterLocomotion);

  void ThrowItem(ItemAction itemAction);

  void EnableThrowableObjectMeshRenderers(ItemAction itemAction);

  void StartStopBeginEndMagicActions(ItemAction itemAction, bool beginActions, bool start);

  void MagicCast(
    ItemAction itemAction,
    int index,
    uint castID,
    Vector3 direction,
    Vector3 targetPosition);

  void MagicImpact(
    ItemAction itemAction,
    uint castID,
    GameObject source,
    GameObject target,
    Vector3 position,
    Vector3 normal);

  void StopMagicCast(ItemAction itemAction, int index, uint castID);

  void ToggleFlashlight(ItemAction itemAction, bool active);

  void PushRigidbody(Rigidbody targetRigidbody, Vector3 force, Vector3 point);

  void SetRotation(Quaternion rotation, bool snapAnimator);

  void SetPosition(Vector3 position, bool snapAnimator);

  void ResetRotationPosition();

  void SetPositionAndRotation(Vector3 position, Quaternion rotation, bool snapAnimator);

  void SetActive(bool active, bool uiEvent);
}
