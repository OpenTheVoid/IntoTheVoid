// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.BothFireChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[AllowDuplicateTypes]
[DefaultInputName("BothFire Change")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
public class BothFireChange : Ability
{
  public override bool IsConcurrent => true;

  protected override bool ShouldCheckInput() => false;

  protected override void AbilityStarted() => base.AbilityStarted();

  public override void Update() => base.Update();

  protected override void AbilityStopped(bool force) => base.AbilityStopped(force);
}
