// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.AI.PathfindingMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities.AI;

public abstract class PathfindingMovement : Ability
{
  public override bool IsConcurrent => true;

  public abstract Vector2 InputVector { get; }

  public abstract Vector3 DeltaRotation { get; }

  public abstract bool SetDestination(Vector3 target);

  public override void Update() => this.m_CharacterLocomotion.InputVector = this.InputVector;

  public override void UpdateRotation()
  {
    this.m_CharacterLocomotion.DeltaRotation = this.DeltaRotation;
  }
}
