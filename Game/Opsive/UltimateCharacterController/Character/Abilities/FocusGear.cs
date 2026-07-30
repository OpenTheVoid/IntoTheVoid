// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.FocusGear
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Input;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("FocusGear")]
[DefaultStartType(Ability.AbilityStartType.ButtonDown)]
[DefaultStopType(Ability.AbilityStopType.ButtonUp)]
[DefaultAbilityIndex(1000)]
public class FocusGear : Ability
{
  private WeaponAsset weaponAsset;
  private int curGear;
  private int maxGear;

  public override bool Enabled
  {
    get => this.m_Enabled;
    set
    {
      this.m_Enabled = value;
      if (!this.m_Enabled && this.IsActive)
        this.StopAbility(true, false);
      if (!this.m_Enabled || this.maxGear < 0 || !((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null))
        return;
      this.ShiftGear(this.curGear);
    }
  }

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
    this.OnRefreshBindBtn();
  }

  public override void Initialize(GameObject gameObject)
  {
    base.Initialize(gameObject);
    this.Enabled = false;
  }

  public override void OnBeObjectInit()
  {
    base.OnBeObjectInit();
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_characterObject, "OnLoadWeaponAsset", new Action(this.OnLoadWeaponAsset));
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    if ((bool) (UnityEngine.Object) this.m_characterObject)
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_characterObject, "OnLoadWeaponAsset", new Action(this.OnLoadWeaponAsset));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.OnRefreshBindBtn));
  }

  public override void CheckInput(PlayerInput playerInput)
  {
    if ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) null || this.m_ButtonUp == null)
      return;
    bool flag = this.m_StartType == Ability.AbilityStartType.Automatic || this.m_StartType == Ability.AbilityStartType.Axis || this.m_StartType == Ability.AbilityStartType.Manual || !this.ShouldCheckInput();
    for (int index = 0; index < this.m_ButtonUp.Length; ++index)
      this.m_ButtonUp[index] = flag || !playerInput.GetButton(this.m_InputNames[index]);
  }

  public override bool CanStartAbility() => base.CanStartAbility() && this.maxGear > 0;

  protected override void AbilityStarted()
  {
    base.AbilityStarted();
    ++this.curGear;
    this.curGear %= this.maxGear;
    this.ShiftGear(this.curGear);
    if (!this.m_characterObject.beUnit.IsLocalPlayer())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>("ShowHideFocusGearHint", false);
  }

  protected override void AbilityStopped(bool force) => base.AbilityStopped(force);

  public override bool ShouldBlockAbilityStart(Ability startingAbility)
  {
    return base.ShouldBlockAbilityStart(startingAbility);
  }

  private void OnRefreshBindBtn()
  {
    this.RefreshBindBtn(SkillConfig.CustomKeyboardType.Skill_FocusGear);
  }

  private void OnLoadWeaponAsset()
  {
    this.weaponAsset = (WeaponAsset) this.m_characterObject.weaponObjectAsset;
    this.curGear = 0;
    FocusCameraWeaponData[] cameraWeaponData = this.weaponAsset.focusCameraWeaponData;
    this.maxGear = cameraWeaponData != null ? cameraWeaponData.Length : -1;
  }

  private void ShiftGear(int gear)
  {
    this.m_characterObject.beUnit.SetAttrValue(AttributeType.CurGear, (float) (gear + 1));
    if (this.m_characterObject is SelfObject characterObject)
      characterObject.OnCameraChange(CameraOffsetType.Focus);
    this.m_characterObject.beUnit.SetAttrValue(AttributeType.OpticalMagnification, this.weaponAsset.focusCameraWeaponData[gear].OpticalMagnification);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject.beUnit, "OnShiftGear");
  }
}
