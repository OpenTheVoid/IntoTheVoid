// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.AutoFireChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AllowDuplicateTypes]
[DefaultInputName("AutoFire Change")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
public class AutoFireChange : Ability
{
  private SpeedChange speedChange;

  public override void Awake() => base.Awake();

  public override bool IsConcurrent => true;

  protected override bool ShouldCheckInput() => false;

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.m_CharacterLocomotion.TryStartAbility((Ability) this.speedChange);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_CharacterLocomotion.TryStopAbility((Ability) this.speedChange);
  }
}
