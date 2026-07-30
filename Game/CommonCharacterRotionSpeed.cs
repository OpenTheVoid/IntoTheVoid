// Decompiled with JetBrains decompiler
// Type: CommonCharacterRotionSpeed
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonCharacterRotionSpeed : CommonComponentBase
{
  public SharedPBeUnit TargetUnit;
  public SharedPFloat RotationSpeed;
  public SharedPBool Revert;
  private BeUnit _beUnit;

  public override void OnAwake(int uid)
  {
    this.TargetUnit?.SafeSetReferenceID(uid);
    this.RotationSpeed?.SafeSetReferenceID(uid);
    this.Revert?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCharacterRotionSpeed characterRotionSpeed = ReferencePool.Acquire<CommonCharacterRotionSpeed>();
    characterRotionSpeed.RotationSpeed = this.RotationSpeed?.Copy();
    characterRotionSpeed.TargetUnit = this.TargetUnit?.Copy();
    characterRotionSpeed.Revert = this.Revert?.Copy();
    return (IComponent) characterRotionSpeed;
  }

  public override void Clear()
  {
    SharedPBeUnit targetUnit = this.TargetUnit;
    if (targetUnit != null)
      ((IReference) targetUnit).Release();
    SharedPFloat rotationSpeed = this.RotationSpeed;
    if (rotationSpeed != null)
      ((IReference) rotationSpeed).Release();
    SharedPBool revert = this.Revert;
    if (revert == null)
      return;
    ((IReference) revert).Release();
  }

  public override bool OnEnter()
  {
    if (this.RotationSpeed == null)
      return false;
    this._beUnit = this.TargetUnit?.Value ?? this.Caster;
    if (this._beUnit is CharacterUnit beUnit && (Object) beUnit.beObject != (Object) null && (Object) beUnit.beObject.CharacterLocomotion != (Object) null)
      beUnit.beObject.SetMotorRotationSpeed(this.RotationSpeed.Value);
    return true;
  }

  public override bool OnExit()
  {
    SharedPBool revert = this.Revert;
    if ((revert != null ? (revert.Value ? 1 : 0) : 0) != 0 && this._beUnit is CharacterUnit beUnit && (Object) beUnit.beObject != (Object) null && (Object) beUnit.beObject.CharacterLocomotion != (Object) null)
      beUnit.beObject.ResetMotorRotationSpeed();
    return true;
  }
}
