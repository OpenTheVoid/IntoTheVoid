// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.DialogState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Input;
using TPS.RunTime;

#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("DialogState")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultAbilityIndex(1000)]
public class DialogState : Ability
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
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.PlayDialogue);
    this.m_CharacterLocomotion.AddForce(-this.m_CharacterLocomotion.ExternalForce, 0, false, false);
    this.m_characterObject.ReSetExternalForceAirDamping();
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "BeginDialog");
  }

  public void ComicResume()
  {
    InputRig.globalInput = true;
    IInputProxyBase.IsActive = true;
    CursorManager.SetCursor(false, CursorFlag.Dialogue);
    Singleton<AudioManager>.instance.InteractableAudioResume();
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayDialogue);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "EndDialog");
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.ComicResume();
  }

  public override void Update() => base.Update();

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return base.ShouldBlockAbilityStart(startingAbility);
  }
}
