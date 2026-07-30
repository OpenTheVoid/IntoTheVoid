// Decompiled with JetBrains decompiler
// Type: LevelUp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;

#nullable disable
public class LevelUp : Ability
{
  public override bool IsConcurrent => true;

  public override bool CanStartAbility() => base.CanStartAbility() && this.CanLevelUp();

  private bool CanLevelUp() => true;

  public override void Start() => base.Start();

  protected override void AbilityStarted() => base.AbilityStarted();
}
