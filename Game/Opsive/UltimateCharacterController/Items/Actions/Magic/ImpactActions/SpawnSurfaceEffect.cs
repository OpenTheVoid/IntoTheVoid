// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions.SpawnSurfaceEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.SurfaceSystem;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.ImpactActions;

public class SpawnSurfaceEffect : ImpactAction
{
  private UltimateCharacterLocomotion m_CharacterLocomotion;

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
  }

  protected override void ImpactInternal(
    uint castID,
    GameObject source,
    GameObject target,
    RaycastHit hit)
  {
    SurfaceManager.SpawnEffect(hit, this.m_MagicItem.SurfaceImpact, this.m_CharacterLocomotion.Up, this.m_CharacterLocomotion.TimeScale, this.m_CharacterLocomotion.gameObject);
  }
}
