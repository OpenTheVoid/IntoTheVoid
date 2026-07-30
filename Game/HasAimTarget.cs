// Decompiled with JetBrains decompiler
// Type: HasAimTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Character.Abilities.Starters;
using Opsive.UltimateCharacterController.Input;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class HasAimTarget : AbilityStarter
{
  private AimAssist _aimAssit;

  public override void Initialize(Ability ability)
  {
    base.Initialize(ability);
    this._aimAssit = Singleton<CameraManager>.instance.AimAssist;
  }

  public override bool CanInputStartAbility(PlayerInput playerInput)
  {
    return (Object) this._aimAssit.Target != (Object) null;
  }
}
