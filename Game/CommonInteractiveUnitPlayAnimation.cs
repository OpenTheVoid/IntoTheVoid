// Decompiled with JetBrains decompiler
// Type: CommonInteractiveUnitPlayAnimation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using TPS.RunTime;

#nullable disable
public class CommonInteractiveUnitPlayAnimation : CommonComponentBase
{
  public AnimGraph_StateSelector.CharacterAnimationState State;
  public SharedPBool Stop;
  public SharedPBool ForceUpdate;

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter(this.Self);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    int uid = context.UID;
    BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
    if (casterFromContext == null || (UnityEngine.Object) casterFromContext.beObject == (UnityEngine.Object) null)
      return;
    SharedPBool forceUpdate1 = this.ForceUpdate;
    bool forceUpdate2 = forceUpdate1 != null && forceUpdate1.GetValue(uid);
    if (this.State == AnimGraph_StateSelector.CharacterAnimationState.Idle)
    {
      casterFromContext.beObject.SetAnimatorIdle();
      if (!forceUpdate2)
        return;
      casterFromContext.beObject.ForceUpdate();
    }
    else
    {
      bool state = this.Stop == null || !this.Stop.GetValue(uid);
      int useData;
      AnimatorMonitor.AnimatorState animState = this.GetAnimState(out useData);
      casterFromContext.beObject.SetAnimatorState(animState, state, useData, forceUpdate2);
    }
  }

  public override bool OnExit() => true;

  private AnimatorMonitor.AnimatorState GetAnimState(out int useData)
  {
    useData = 0;
    switch (this.State)
    {
      case AnimGraph_StateSelector.CharacterAnimationState.Idle:
      case AnimGraph_StateSelector.CharacterAnimationState.None:
        LogManager.LogError($"未实现 {this.State}");
        return AnimatorMonitor.AnimatorState.InSpawning;
      case AnimGraph_StateSelector.CharacterAnimationState.Run:
        return AnimatorMonitor.AnimatorState.InMoving;
      case AnimGraph_StateSelector.CharacterAnimationState.Run2:
        return AnimatorMonitor.AnimatorState.InMoving;
      case AnimGraph_StateSelector.CharacterAnimationState.Brake:
        return AnimatorMonitor.AnimatorState.InBrake;
      case AnimGraph_StateSelector.CharacterAnimationState.Jump:
        return AnimatorMonitor.AnimatorState.InJump;
      case AnimGraph_StateSelector.CharacterAnimationState.Fall:
        return AnimatorMonitor.AnimatorState.InFall;
      case AnimGraph_StateSelector.CharacterAnimationState.Dead:
        return AnimatorMonitor.AnimatorState.InDead;
      case AnimGraph_StateSelector.CharacterAnimationState.Combat:
        return AnimatorMonitor.AnimatorState.InCombat;
      case AnimGraph_StateSelector.CharacterAnimationState.HitRecover:
        return AnimatorMonitor.AnimatorState.InHitRecover;
      case AnimGraph_StateSelector.CharacterAnimationState.Spawn:
        return AnimatorMonitor.AnimatorState.InSpawning;
      case AnimGraph_StateSelector.CharacterAnimationState.Stun:
        return AnimatorMonitor.AnimatorState.InStun;
      case AnimGraph_StateSelector.CharacterAnimationState.Falter:
        return AnimatorMonitor.AnimatorState.InFalter;
      case AnimGraph_StateSelector.CharacterAnimationState.LeftTurn:
        return AnimatorMonitor.AnimatorState.InLeftTurn;
      case AnimGraph_StateSelector.CharacterAnimationState.RightTurn:
        return AnimatorMonitor.AnimatorState.InRightTurn;
      case AnimGraph_StateSelector.CharacterAnimationState.Interact1:
        useData = 1;
        return AnimatorMonitor.AnimatorState.Interact;
      case AnimGraph_StateSelector.CharacterAnimationState.Interact2:
        useData = 2;
        return AnimatorMonitor.AnimatorState.Interact;
      case AnimGraph_StateSelector.CharacterAnimationState.Interact3:
        useData = 3;
        return AnimatorMonitor.AnimatorState.Interact;
      case AnimGraph_StateSelector.CharacterAnimationState.Interact4:
        useData = 4;
        return AnimatorMonitor.AnimatorState.Interact;
      case AnimGraph_StateSelector.CharacterAnimationState.Interact5:
        useData = 5;
        return AnimatorMonitor.AnimatorState.Interact;
      case AnimGraph_StateSelector.CharacterAnimationState.Interact6:
        useData = 6;
        return AnimatorMonitor.AnimatorState.Interact;
      case AnimGraph_StateSelector.CharacterAnimationState.Pose1:
        useData = 1;
        return AnimatorMonitor.AnimatorState.Pose1;
      case AnimGraph_StateSelector.CharacterAnimationState.Pose2:
        useData = 2;
        return AnimatorMonitor.AnimatorState.Pose1;
      case AnimGraph_StateSelector.CharacterAnimationState.Pose3:
        useData = 3;
        return AnimatorMonitor.AnimatorState.Pose1;
      case AnimGraph_StateSelector.CharacterAnimationState.Pose4:
        useData = 4;
        return AnimatorMonitor.AnimatorState.Pose1;
      case AnimGraph_StateSelector.CharacterAnimationState.Pose5:
        useData = 5;
        return AnimatorMonitor.AnimatorState.Pose1;
      case AnimGraph_StateSelector.CharacterAnimationState.Pose6:
        useData = 6;
        return AnimatorMonitor.AnimatorState.Pose1;
      case AnimGraph_StateSelector.CharacterAnimationState.WheelPose1:
        useData = 1;
        return AnimatorMonitor.AnimatorState.Wheel;
      case AnimGraph_StateSelector.CharacterAnimationState.WheelPose2:
        useData = 2;
        return AnimatorMonitor.AnimatorState.Wheel;
      case AnimGraph_StateSelector.CharacterAnimationState.WheelPose3:
        useData = 3;
        return AnimatorMonitor.AnimatorState.Wheel;
      case AnimGraph_StateSelector.CharacterAnimationState.WheelPose4:
        useData = 4;
        return AnimatorMonitor.AnimatorState.Wheel;
      case AnimGraph_StateSelector.CharacterAnimationState.WheelPose5:
        useData = 5;
        return AnimatorMonitor.AnimatorState.Wheel;
      case AnimGraph_StateSelector.CharacterAnimationState.WheelPose6:
        useData = 6;
        return AnimatorMonitor.AnimatorState.Wheel;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }
}
