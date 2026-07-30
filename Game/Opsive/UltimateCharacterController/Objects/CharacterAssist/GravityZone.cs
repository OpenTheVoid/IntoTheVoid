// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.CharacterAssist.GravityZone
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Objects.CharacterAssist;

public abstract class GravityZone : MonoBehaviour
{
  public abstract Vector3 DetermineGravityDirection(Vector3 position);

  private void OnTriggerEnter(Collider other)
  {
    if (!MathUtility.InLayerMask(other.gameObject.layer, 1 << LayerManager.Character))
      return;
    UltimateCharacterLocomotion componentInParent = other.GetComponentInParent<UltimateCharacterLocomotion>();
    if ((Object) componentInParent == (Object) null)
      return;
    componentInParent.GetAbility<AlignToGravityZone>()?.RegisterGravityZone(this);
  }

  private void OnTriggerExit(Collider other)
  {
    if (!MathUtility.InLayerMask(other.gameObject.layer, 1 << LayerManager.Character))
      return;
    UltimateCharacterLocomotion componentInParent = other.GetComponentInParent<UltimateCharacterLocomotion>();
    if ((Object) componentInParent == (Object) null)
      return;
    componentInParent.GetAbility<AlignToGravityZone>()?.UnregisterGravityZone(this);
  }
}
