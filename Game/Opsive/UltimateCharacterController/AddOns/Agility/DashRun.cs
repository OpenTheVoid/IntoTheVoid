// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.DashRun
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.Input;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

public class DashRun : Ability
{
  private ActiveInputEvent m_HoldInput;
  private UltimateCharacterLocomotionHandler m_Handler;

  public override bool IsConcurrent => true;

  public override void Initialize(GameObject gameObject)
  {
  }

  public void RegisterInputEvent()
  {
    this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
    this.m_HoldInput = GenericObjectPool.Get<ActiveInputEvent>();
    this.m_HoldInput.Initialize(ActiveInputEvent.Type.LongPress, this.InputNames[0], nameof (DashRun));
    this.m_Handler.RegisterInputEvent(this.m_HoldInput);
  }

  public override bool CanStartAbility()
  {
    return base.CanStartAbility() && this.m_CharacterLocomotion.Grounded;
  }

  public override bool ShouldStopActiveAbility(Ability activeAbility)
  {
    return activeAbility is DashEx || base.ShouldStopActiveAbility(activeAbility);
  }

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<FreeRunInputComponent.InputState>("RunInputStateChange", FreeRunInputComponent.InputState.LockRun);
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<FreeRunInputComponent.InputState>("RunInputStateChange", FreeRunInputComponent.InputState.Normal);
  }
}
