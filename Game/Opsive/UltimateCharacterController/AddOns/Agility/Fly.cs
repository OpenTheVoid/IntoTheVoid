// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.AddOns.Agility.Fly
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Opsive.UltimateCharacterController.ThirdPersonController.Camera.ViewTypes;
using System;
using TPS.RunTime;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.AddOns.Agility;

[DefaultInputName("Fly")]
[DefaultStartType(Ability.AbilityStartType.Manual)]
[DefaultStopType(Ability.AbilityStopType.Manual)]
[DefaultAbilityIndex(202)]
[DefaultAllowPositionalInput(true)]
[DefaultAllowRotationalInput(true)]
public class Fly : Ability
{
  private float m_MinPitchLimit = -90f;
  private float m_MaxPitchLimit = 90f;
  private ThirdPerson m_ThirdPerson;
  private ILookSource m_LookSource;
  private Vector2 saveLimit;

  public override bool IsConcurrent => true;

  public float MinPitchLimit
  {
    get => this.m_MinPitchLimit;
    set => this.m_MinPitchLimit = value;
  }

  public float MaxPitchLimit
  {
    get => this.m_MaxPitchLimit;
    set => this.m_MaxPitchLimit = value;
  }

  public override void Awake()
  {
    base.Awake();
    this.m_ThirdPerson = (ThirdPerson) Singleton<CameraManager>.instance.CameraController.ActiveViewType;
    this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    Opsive.Shared.Events.EventHandler.RegisterEvent<ILookSource>((object) this.m_GameObject, "OnCharacterAttachLookSource", new Action<ILookSource>(this.OnAttachLookSource));
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    this.m_ThirdPerson = (ThirdPerson) null;
  }

  public override bool CanStartAbility() => base.CanStartAbility();

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    this.saveLimit.x = this.m_ThirdPerson.MinPitchLimit;
    this.saveLimit.y = this.m_ThirdPerson.MaxPitchLimit;
    this.m_ThirdPerson.MinPitchLimit = this.m_MinPitchLimit;
    this.m_ThirdPerson.MaxPitchLimit = this.m_MaxPitchLimit;
  }

  protected override void AbilityStopped(bool force)
  {
    base.AbilityStopped(force);
    this.m_ThirdPerson.MinPitchLimit = this.saveLimit.x;
    this.m_ThirdPerson.MaxPitchLimit = this.saveLimit.y;
  }

  public override bool ShouldBlockAbilityStart(Ability startingAbility) => false;

  public override void SetMovementParameter()
  {
    if ((UnityEngine.Object) this.m_characterObject == (UnityEngine.Object) null || (UnityEngine.Object) this.m_characterObject.CharacterLocomotionHandler == (UnityEngine.Object) null)
      return;
    if (this.m_LookSource == null)
    {
      this.m_LookSource = this.m_CharacterLocomotion.LookSource;
    }
    else
    {
      Vector2 lookVector = this.m_characterObject.CharacterLocomotionHandler.getPlayerInput.GetLookVector(true);
      float horizontalMovement = this.m_characterObject.CharacterLocomotionHandler.HorizontalMovement;
      float num = Vector3.Angle(this.m_LookSource.LookDirection(this.m_LookSource.LookPosition(), true, this.m_CharacterLayerManager.IgnoreInvisibleCharacterLayers, false), Vector3.up);
      this.m_AnimatorMonitor.SetHorizontalMovementParameter(horizontalMovement + lookVector.x);
      this.m_AnimatorMonitor.SetForwardMovementParameter((float) ((90.0 - (double) num) / 30.0));
    }
  }

  private void OnAttachLookSource(ILookSource lookSource) => this.m_LookSource = lookSource;
}
