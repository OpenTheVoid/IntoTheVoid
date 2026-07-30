// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties.IMeleeWeaponPerspectiveProperties
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.PerspectiveProperties;

public interface IMeleeWeaponPerspectiveProperties
{
  MeleeWeapon.MeleeHitbox[] Hitboxes { get; set; }

  Transform TrailLocation { get; set; }
}
