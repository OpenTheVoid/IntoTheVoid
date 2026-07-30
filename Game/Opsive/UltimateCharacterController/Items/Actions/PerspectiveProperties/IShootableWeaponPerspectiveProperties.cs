// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties.IShootableWeaponPerspectiveProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;

public interface IShootableWeaponPerspectiveProperties
{
  Transform FirePointLocation { get; set; }

  Transform MuzzleFlashLocation { get; set; }

  Transform ShellLocation { get; set; }

  Transform SmokeLocation { get; set; }

  Transform TracerLocation { get; set; }

  Transform ReloadableClip { get; set; }

  Transform ReloadableClipAttachment { get; set; }

  Transform ReloadProjectileAttachment { get; set; }

  GameObject ScopeCamera { get; set; }

  bool CanFire(bool abilityActive, bool fireInLookSourceDirection);
}
