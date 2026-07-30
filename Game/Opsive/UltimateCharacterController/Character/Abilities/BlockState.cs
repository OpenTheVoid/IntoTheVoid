// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.BlockState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Input;
using TPS.RunTime;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("BlockState")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultAbilityIndex(1000)]
public class BlockState : Ability
{
  private UltimateCharacterLocomotionHandler m_Handler;
  private ActiveInputEvent m_HoldInput;

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
  }

  public override void OnDestroy() => base.OnDestroy();

  public override bool CanStartAbility() => base.CanStartAbility();

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    switch (activeAbility)
    {
      case SpeedChange _:
        return false;
      case FallRespawn _:
        return false;
      default:
        return true;
    }
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.ComicBlock();
  }

  private void ComicBlock()
  {
    InputRig.globalInput = false;
    CursorManager.SetCursor(true, CursorFlag.Dialogue);
    Singleton<AudioManager>.instance.InteractableAudioPause();
    Singleton<CameraManager>.instance.ResetCameraPos();
    Singleton<CharacterManager>.GetInstance().Character.AddState(StateFlag.UnArm | StateFlag.BlockInputMove | StateFlag.InMoving | StateFlag.BlockInputRotate);
    this.m_characterObject.CharacterLocomotion.LockX = true;
    this.m_characterObject.CharacterLocomotion.LockZ = true;
    this.m_characterObject.CharacterLocomotion.LockXAxis = true;
    this.m_characterObject.CharacterLocomotion.LockYAxis = true;
    this.m_characterObject.CharacterLocomotion.LockZAxis = true;
    this.m_characterObject.AnimatorMonitor.SetForwardLock(true);
    this.m_characterObject.AnimatorMonitor.SetHorizontalLock(true);
    this.m_characterObject.AnimatorMonitor.SetForwardMovementParameter(0.0f, 1f, 0.0f);
    this.m_characterObject.AnimatorMonitor.SetHorizontalMovementParameter(0.0f, 1f, 0.0f);
    this.m_characterObject.CharacterLocomotion.Moving = false;
    this.m_characterObject.SetAnimatorIdle();
    this.m_characterObject.ForceUpdate();
  }

  private static async UniTask StartResetCameraPos()
  {
    int num1 = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
    int num2 = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
    Singleton<CameraManager>.instance.ResetCameraPos();
  }

  public static void ComicResume()
  {
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayDialogue);
    SelfObject characterObj = Singleton<CharacterManager>.GetInstance().CharacterObj;
    characterObj.CharacterLocomotion.LockX = false;
    characterObj.CharacterLocomotion.LockZ = false;
    characterObj.CharacterLocomotion.LockXAxis = false;
    characterObj.CharacterLocomotion.LockYAxis = false;
    characterObj.CharacterLocomotion.LockZAxis = false;
    characterObj.AnimatorMonitor.SetForwardLock(false);
    characterObj.AnimatorMonitor.SetHorizontalLock(false);
    if ((bool) (Object) characterObj)
    {
      Singleton<CharacterManager>.GetInstance().Character.RemoveState(StateFlag.UnArm | StateFlag.BlockInputMove | StateFlag.InMoving | StateFlag.BlockInputRotate);
      characterObj.AnimatorMonitor.IKTarget = AnimatorMonitor.IKTargetType.None;
    }
    InputRig.globalInput = true;
    IInputProxyBase.IsActive = true;
    CursorManager.SetCursor(false, CursorFlag.Dialogue);
    Singleton<AudioManager>.instance.InteractableAudioResume();
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    BlockState.ComicResume();
  }

  public override void Update() => base.Update();

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return base.ShouldBlockAbilityStart(startingAbility);
  }
}
