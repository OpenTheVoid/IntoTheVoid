// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.Teleport
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class Teleport : CastAction
{
  [Tooltip("Should the character's animator be snapped?")]
  [SerializeField]
  protected bool m_SnapAnimator;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private CharacterLayerManager m_CharacterLayerManager;

  public bool SnapAnimator
  {
    get => this.m_SnapAnimator;
    set => this.m_SnapAnimator = value;
  }

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(character);
  }

  public override bool IsValidTargetPosition(Vector3 position, Vector3 normal)
  {
    return (double) Vector3.Angle(this.m_CharacterLocomotion.Up, normal) <= (double) this.m_CharacterLocomotion.SlopeLimit + (double) this.m_CharacterLocomotion.SlopeLimitSpacing && !Physics.SphereCast(new Ray(position - this.m_CharacterLocomotion.Up * this.m_CharacterLocomotion.Radius, this.m_CharacterLocomotion.Up), this.m_CharacterLocomotion.Radius, this.m_CharacterLocomotion.Height, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore);
  }

  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    direction = Vector3.ProjectOnPlane(targetPosition - this.m_GameObject.transform.position, this.m_CharacterLocomotion.Up);
    this.m_CharacterLocomotion.SetPositionAndRotation(targetPosition, Quaternion.LookRotation(direction), this.m_SnapAnimator, false);
  }
}
