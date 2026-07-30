// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.MoveWithObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultStopType(Ability.AbilityStopType.Automatic)]
public class MoveWithObject : Ability
{
  [Tooltip("The object that the character should move with.")]
  [SerializeField]
  protected Transform m_Target;

  public Transform Target
  {
    get => this.m_Target;
    set
    {
      this.m_Target = value;
      if (!((Object) this.m_Target != (Object) null) || !((Object) this.m_Target.GetComponent<KinematicObject>() == (Object) null))
        return;
      Debug.Log((object) $"Error: The target {this.Target.name} does not have the Kinematic Object component. See the Move With Object documentation for more information.");
      this.m_Target = (Transform) null;
    }
  }

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    if (!((Object) this.m_Target != (Object) null))
      return;
    this.Target = this.m_Target;
  }

  public override bool CanStartAbility()
  {
    return !((Object) this.m_Target == (Object) null) && base.CanStartAbility();
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_CharacterLocomotion.SetPlatform(this.m_Target);
  }

  public override bool CanStopAbility()
  {
    return !((Object) this.m_Target != (Object) null) && base.CanStopAbility();
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_CharacterLocomotion.SetPlatform((Transform) null);
  }
}
