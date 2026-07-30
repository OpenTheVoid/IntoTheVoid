// Decompiled with JetBrains decompiler
// Type: CommonGetPlayerInputComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonGetPlayerInputComponent : CommonComponentBase
{
  public SharedPFloat R_InputX;
  public SharedPFloat R_InputY;
  public SharedPBool R_HasInput;

  public override void OnAwake(int uid)
  {
    this.R_InputX?.SafeSetReferenceID(uid);
    this.R_InputY?.SafeSetReferenceID(uid);
    this.R_HasInput?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetPlayerInputComponent playerInputComponent = ReferencePool.Acquire<CommonGetPlayerInputComponent>();
    playerInputComponent.R_InputX = this.R_InputX?.Copy();
    playerInputComponent.R_InputY = this.R_InputY?.Copy();
    playerInputComponent.R_HasInput = this.R_HasInput?.Copy();
    return (IComponent) playerInputComponent;
  }

  public override void Clear()
  {
    SharedPFloat rInputX = this.R_InputX;
    if (rInputX != null)
      ((IReference) rInputX).Release();
    SharedPFloat rInputY = this.R_InputY;
    if (rInputY != null)
      ((IReference) rInputY).Release();
    SharedPBool rHasInput = this.R_HasInput;
    if (rHasInput == null)
      return;
    ((IReference) rHasInput).Release();
  }

  public override bool OnEnter()
  {
    this.R_InputX?.SetValue(0.0f);
    this.R_InputY?.SetValue(0.0f);
    this.R_HasInput?.SetValue(false);
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    if ((Object) character?.beObject == (Object) null || (Object) character.beObject.CharacterLocomotionHandler == (Object) null)
      return false;
    float horizontalMovement = character.beObject.CharacterLocomotionHandler.HorizontalMovement;
    float forwardMovement = character.beObject.CharacterLocomotionHandler.ForwardMovement;
    bool flag = (double) Mathf.Abs(horizontalMovement) > 0.01 || (double) Mathf.Abs(forwardMovement) > 0.01;
    this.R_InputX?.SetValue(horizontalMovement);
    this.R_InputY?.SetValue(forwardMovement);
    this.R_HasInput?.SetValue(flag);
    return true;
  }

  public override bool OnExit() => true;
}
