// Decompiled with JetBrains decompiler
// Type: GameSettingResetFields
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class GameSettingResetFields
{
  public int VerRESET_JoystickType;
  public int VerRESET_GlobalSensitivity;
  public int VerRESET_VerticalSensitiveScale;
  public int VerRESET_CameraSensitive;
  public int VerRESET_CameraSensitiveFocus;
  public int VerRESET_CameraSensitiveSniperFocus2half;
  public int VerRESET_CameraSensitiveSniperFocus3;
  public int VerRESET_CameraSensitiveSniperFocus4;
  public int VerRESET_CameraSensitiveSniperFocus6;
  public int VerRESET_FireSensitive;
  public int VerRESET_FireSensitiveFocus;
  public int VerRESET_SniperFireSensitiveFocus2half;
  public int VerRESET_SniperFireSensitiveFocus3;
  public int VerRESET_SniperFireSensitiveFocus4;
  public int VerRESET_SniperFireSensitiveFocus6;
  public int VerRESET_AccelerateType;
  public int VerRESET_HorizontalAccAmplitude;
  public int VerRESET_GyroOpen;
  public int VerRESET_GyroHorizontalReverse;
  public int VerRESET_GyroVerticalReverse;
  public int VerRESET_GyroSensitive;
  public int VerRESET_GyroSensitiveFocus;
  public int VerRESET_GyroSensitiveSniperFocus2half;
  public int VerRESET_GyroSensitiveSniperFocus3;
  public int VerRESET_GyroSensitiveSniperFocus4;
  public int VerRESET_GyroSensitiveSniperFocus6;
  public int VerRESET_GyroFireSensitive;
  public int VerRESET_GyroFireSensitiveFocus;
  public int VerRESET_GyroFireSensitiveSniperFocus2half;
  public int VerRESET_GyroFireSensitiveSniperFocus3;
  public int VerRESET_GyroFireSensitiveSniperFocus4;
  public int VerRESET_GyroFireSensitiveSniperFocus6;
  public int VerRESET_GyroVerticalSensitiveScale;
  public int VerRESET_ClickFocus;
  public int VerRESET_AutoExitFocusBySkill;
  public int VerRESET_AutoExitFocusBySniper;
  public int VerRESET_ChargeType;
  public int VerRESET_ClickFocusMobileType;
  public int VerRESET_ClickFocusMobileMode;
  public int VerRESET_AutoFire;
  public int VerRESET_InteractionAutoFire;
  public int VerRESET_FocusStateAutoFire;
  public int VerRESET_SniperFocusStateAutoFire;
  public int VerRESET_ChargeShootAutoFire;
  public int VerRESET_AimAssistType;
  public int VerRESET_AimAssistDampType;
  public int VerRESET_AimAssistFireAdsorbType;
  public int VerRESET_MainVolume;
  public int VerRESET_BGMVolume;
  public int VerRESET_SoundEffectVolume;
  public int VerRESET_DialogueVolume;
  public int VerRESET_CutsceneVolume;
  public int VerRESET_UIVolume;
  public int VerRESET_AmbVolume;
  public int VerRESET_MicVolume;
  public int VerRESET_JoystickLanguage;
  public int VerRESET_UIRootOffset;
  public int VerRESET_IsShowTimeline;
  public int VerRESET_DamageTextSize;
  public int VerRESET_DamageTextMerge;
  public int VerRESET_IsShowEnemyHp;
  public int VerRESET_HideSelfEffect;
  public int VerRESET_HideOtherPlayerEffect;
  public int VerRESET_HideBeHitEffect;
  public int VerRESET_HideMapIconUnderA;
  public int VerRESET_HideSelfTitle;
  public int VerRESET_TeamInviteNotification;
  public int VerRESET_TeamJoinNotification;
  public int VerRESET_FriendRequestNotification;

  public void TryReset()
  {
    GameSettingAsset settingAsset = Singleton<GameSettingManager>.GetInstance().settingAsset;
    GameSettingData settingDataDefault = Singleton<GameSettingManager>.GetInstance().defaultSettingAsset.GameSettingDataDefault;
    if (settingAsset.GameSettingResetFields == null)
    {
      settingAsset.GameSettingResetFields = new GameSettingResetFields();
    }
    else
    {
      if (settingAsset.GameSettingResetFields.VerRESET_JoystickType < this.VerRESET_JoystickType)
      {
        settingAsset.GameSettingResetFields.VerRESET_JoystickType = this.VerRESET_JoystickType;
        settingAsset.GameSettingDataUser.GameSettingControl.JoystickType = settingDataDefault.GameSettingControl.JoystickType;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GlobalSensitivity < this.VerRESET_GlobalSensitivity)
      {
        settingAsset.GameSettingResetFields.VerRESET_GlobalSensitivity = this.VerRESET_GlobalSensitivity;
        settingAsset.GameSettingDataUser.GameSettingControl.GlobalSensitivity = settingDataDefault.GameSettingControl.GlobalSensitivity;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_VerticalSensitiveScale < this.VerRESET_VerticalSensitiveScale)
      {
        settingAsset.GameSettingResetFields.VerRESET_VerticalSensitiveScale = this.VerRESET_VerticalSensitiveScale;
        settingAsset.GameSettingDataUser.GameSettingControl.VerticalSensitiveScale = settingDataDefault.GameSettingControl.VerticalSensitiveScale;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_CameraSensitive < this.VerRESET_CameraSensitive)
      {
        settingAsset.GameSettingResetFields.VerRESET_CameraSensitive = this.VerRESET_CameraSensitive;
        settingAsset.GameSettingDataUser.GameSettingControl.CameraSensitive = settingDataDefault.GameSettingControl.CameraSensitive;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveFocus < this.VerRESET_CameraSensitiveFocus)
      {
        settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveFocus = this.VerRESET_CameraSensitiveFocus;
        settingAsset.GameSettingDataUser.GameSettingControl.CameraSensitiveFocus = settingDataDefault.GameSettingControl.CameraSensitiveFocus;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus2half < this.VerRESET_CameraSensitiveSniperFocus2half)
      {
        settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus2half = this.VerRESET_CameraSensitiveSniperFocus2half;
        settingAsset.GameSettingDataUser.GameSettingControl.CameraSensitiveSniperFocus2half = settingDataDefault.GameSettingControl.CameraSensitiveSniperFocus2half;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus3 < this.VerRESET_CameraSensitiveSniperFocus3)
      {
        settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus3 = this.VerRESET_CameraSensitiveSniperFocus3;
        settingAsset.GameSettingDataUser.GameSettingControl.CameraSensitiveSniperFocus3 = settingDataDefault.GameSettingControl.CameraSensitiveSniperFocus3;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus4 < this.VerRESET_CameraSensitiveSniperFocus4)
      {
        settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus4 = this.VerRESET_CameraSensitiveSniperFocus4;
        settingAsset.GameSettingDataUser.GameSettingControl.CameraSensitiveSniperFocus4 = settingDataDefault.GameSettingControl.CameraSensitiveSniperFocus4;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus6 < this.VerRESET_CameraSensitiveSniperFocus6)
      {
        settingAsset.GameSettingResetFields.VerRESET_CameraSensitiveSniperFocus6 = this.VerRESET_CameraSensitiveSniperFocus6;
        settingAsset.GameSettingDataUser.GameSettingControl.CameraSensitiveSniperFocus6 = settingDataDefault.GameSettingControl.CameraSensitiveSniperFocus6;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_FireSensitive < this.VerRESET_FireSensitive)
      {
        settingAsset.GameSettingResetFields.VerRESET_FireSensitive = this.VerRESET_FireSensitive;
        settingAsset.GameSettingDataUser.GameSettingControl.FireSensitive = settingDataDefault.GameSettingControl.FireSensitive;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_FireSensitiveFocus < this.VerRESET_FireSensitiveFocus)
      {
        settingAsset.GameSettingResetFields.VerRESET_FireSensitiveFocus = this.VerRESET_FireSensitiveFocus;
        settingAsset.GameSettingDataUser.GameSettingControl.FireSensitiveFocus = settingDataDefault.GameSettingControl.FireSensitiveFocus;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus2half < this.VerRESET_SniperFireSensitiveFocus2half)
      {
        settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus2half = this.VerRESET_SniperFireSensitiveFocus2half;
        settingAsset.GameSettingDataUser.GameSettingControl.SniperFireSensitiveFocus2half = settingDataDefault.GameSettingControl.SniperFireSensitiveFocus2half;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus3 < this.VerRESET_SniperFireSensitiveFocus3)
      {
        settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus3 = this.VerRESET_SniperFireSensitiveFocus3;
        settingAsset.GameSettingDataUser.GameSettingControl.SniperFireSensitiveFocus3 = settingDataDefault.GameSettingControl.SniperFireSensitiveFocus3;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus4 < this.VerRESET_SniperFireSensitiveFocus4)
      {
        settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus4 = this.VerRESET_SniperFireSensitiveFocus4;
        settingAsset.GameSettingDataUser.GameSettingControl.SniperFireSensitiveFocus4 = settingDataDefault.GameSettingControl.SniperFireSensitiveFocus4;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus6 < this.VerRESET_SniperFireSensitiveFocus6)
      {
        settingAsset.GameSettingResetFields.VerRESET_SniperFireSensitiveFocus6 = this.VerRESET_SniperFireSensitiveFocus6;
        settingAsset.GameSettingDataUser.GameSettingControl.SniperFireSensitiveFocus6 = settingDataDefault.GameSettingControl.SniperFireSensitiveFocus6;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AccelerateType < this.VerRESET_AccelerateType)
      {
        settingAsset.GameSettingResetFields.VerRESET_AccelerateType = this.VerRESET_AccelerateType;
        settingAsset.GameSettingDataUser.GameSettingControl.AccelerateType = settingDataDefault.GameSettingControl.AccelerateType;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_HorizontalAccAmplitude < this.VerRESET_HorizontalAccAmplitude)
      {
        settingAsset.GameSettingResetFields.VerRESET_HorizontalAccAmplitude = this.VerRESET_HorizontalAccAmplitude;
        settingAsset.GameSettingDataUser.GameSettingControl.HorizontalAccAmplitude = settingDataDefault.GameSettingControl.HorizontalAccAmplitude;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroOpen < this.VerRESET_GyroOpen)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroOpen = this.VerRESET_GyroOpen;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroOpen = settingDataDefault.GameSettingControl.GyroOpen;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroHorizontalReverse < this.VerRESET_GyroHorizontalReverse)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroHorizontalReverse = this.VerRESET_GyroHorizontalReverse;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroHorizontalReverse = settingDataDefault.GameSettingControl.GyroHorizontalReverse;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroVerticalReverse < this.VerRESET_GyroVerticalReverse)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroVerticalReverse = this.VerRESET_GyroVerticalReverse;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroVerticalReverse = settingDataDefault.GameSettingControl.GyroVerticalReverse;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroSensitive < this.VerRESET_GyroSensitive)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroSensitive = this.VerRESET_GyroSensitive;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroSensitive = settingDataDefault.GameSettingControl.GyroSensitive;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveFocus < this.VerRESET_GyroSensitiveFocus)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveFocus = this.VerRESET_GyroSensitiveFocus;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroSensitiveFocus = settingDataDefault.GameSettingControl.GyroSensitiveFocus;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus2half < this.VerRESET_GyroSensitiveSniperFocus2half)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus2half = this.VerRESET_GyroSensitiveSniperFocus2half;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroSensitiveSniperFocus2half = settingDataDefault.GameSettingControl.GyroSensitiveSniperFocus2half;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus3 < this.VerRESET_GyroSensitiveSniperFocus3)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus3 = this.VerRESET_GyroSensitiveSniperFocus3;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroSensitiveSniperFocus3 = settingDataDefault.GameSettingControl.GyroSensitiveSniperFocus3;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus4 < this.VerRESET_GyroSensitiveSniperFocus4)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus4 = this.VerRESET_GyroSensitiveSniperFocus4;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroSensitiveSniperFocus4 = settingDataDefault.GameSettingControl.GyroSensitiveSniperFocus4;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus6 < this.VerRESET_GyroSensitiveSniperFocus6)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroSensitiveSniperFocus6 = this.VerRESET_GyroSensitiveSniperFocus6;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroSensitiveSniperFocus6 = settingDataDefault.GameSettingControl.GyroSensitiveSniperFocus6;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitive < this.VerRESET_GyroFireSensitive)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitive = this.VerRESET_GyroFireSensitive;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroFireSensitive = settingDataDefault.GameSettingControl.GyroFireSensitive;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveFocus < this.VerRESET_GyroFireSensitiveFocus)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveFocus = this.VerRESET_GyroFireSensitiveFocus;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroFireSensitiveFocus = settingDataDefault.GameSettingControl.GyroFireSensitiveFocus;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus2half < this.VerRESET_GyroFireSensitiveSniperFocus2half)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus2half = this.VerRESET_GyroFireSensitiveSniperFocus2half;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus2half = settingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus2half;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus3 < this.VerRESET_GyroFireSensitiveSniperFocus3)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus3 = this.VerRESET_GyroFireSensitiveSniperFocus3;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus3 = settingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus3;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus4 < this.VerRESET_GyroFireSensitiveSniperFocus4)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus4 = this.VerRESET_GyroFireSensitiveSniperFocus4;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus4 = settingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus4;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus6 < this.VerRESET_GyroFireSensitiveSniperFocus6)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroFireSensitiveSniperFocus6 = this.VerRESET_GyroFireSensitiveSniperFocus6;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroFireSensitiveSniperFocus6 = settingDataDefault.GameSettingControl.GyroFireSensitiveSniperFocus6;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_GyroVerticalSensitiveScale < this.VerRESET_GyroVerticalSensitiveScale)
      {
        settingAsset.GameSettingResetFields.VerRESET_GyroVerticalSensitiveScale = this.VerRESET_GyroVerticalSensitiveScale;
        settingAsset.GameSettingDataUser.GameSettingControl.GyroVerticalSensitiveScale = settingDataDefault.GameSettingControl.GyroVerticalSensitiveScale;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_ClickFocus < this.VerRESET_ClickFocus)
      {
        settingAsset.GameSettingResetFields.VerRESET_ClickFocus = this.VerRESET_ClickFocus;
        settingAsset.GameSettingDataUser.GameSettingControl.ClickFocus = settingDataDefault.GameSettingControl.ClickFocus;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AutoExitFocusBySkill < this.VerRESET_AutoExitFocusBySkill)
      {
        settingAsset.GameSettingResetFields.VerRESET_AutoExitFocusBySkill = this.VerRESET_AutoExitFocusBySkill;
        settingAsset.GameSettingDataUser.GameSettingControl.AutoExitFocusBySkill = settingDataDefault.GameSettingControl.AutoExitFocusBySkill;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AutoExitFocusBySniper < this.VerRESET_AutoExitFocusBySniper)
      {
        settingAsset.GameSettingResetFields.VerRESET_AutoExitFocusBySniper = this.VerRESET_AutoExitFocusBySniper;
        settingAsset.GameSettingDataUser.GameSettingControl.AutoExitFocusBySniper = settingDataDefault.GameSettingControl.AutoExitFocusBySniper;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_ChargeType < this.VerRESET_ChargeType)
      {
        settingAsset.GameSettingResetFields.VerRESET_ChargeType = this.VerRESET_ChargeType;
        settingAsset.GameSettingDataUser.GameSettingControl.ChargeType = settingDataDefault.GameSettingControl.ChargeType;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_ClickFocusMobileType < this.VerRESET_ClickFocusMobileType)
      {
        settingAsset.GameSettingResetFields.VerRESET_ClickFocusMobileType = this.VerRESET_ClickFocusMobileType;
        settingAsset.GameSettingDataUser.GameSettingControl.ClickFocusMobileType = settingDataDefault.GameSettingControl.ClickFocusMobileType;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_ClickFocusMobileMode < this.VerRESET_ClickFocusMobileMode)
      {
        settingAsset.GameSettingResetFields.VerRESET_ClickFocusMobileMode = this.VerRESET_ClickFocusMobileMode;
        settingAsset.GameSettingDataUser.GameSettingControl.ClickFocusMobileMode = settingDataDefault.GameSettingControl.ClickFocusMobileMode;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AutoFire < this.VerRESET_AutoFire)
      {
        settingAsset.GameSettingResetFields.VerRESET_AutoFire = this.VerRESET_AutoFire;
        settingAsset.GameSettingDataUser.GameSettingControl.AutoFire = settingDataDefault.GameSettingControl.AutoFire;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_InteractionAutoFire < this.VerRESET_InteractionAutoFire)
      {
        settingAsset.GameSettingResetFields.VerRESET_InteractionAutoFire = this.VerRESET_InteractionAutoFire;
        settingAsset.GameSettingDataUser.GameSettingControl.InteractionAutoFire = settingDataDefault.GameSettingControl.InteractionAutoFire;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_FocusStateAutoFire < this.VerRESET_FocusStateAutoFire)
      {
        settingAsset.GameSettingResetFields.VerRESET_FocusStateAutoFire = this.VerRESET_FocusStateAutoFire;
        settingAsset.GameSettingDataUser.GameSettingControl.FocusStateAutoFire = settingDataDefault.GameSettingControl.FocusStateAutoFire;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_SniperFocusStateAutoFire < this.VerRESET_SniperFocusStateAutoFire)
      {
        settingAsset.GameSettingResetFields.VerRESET_SniperFocusStateAutoFire = this.VerRESET_SniperFocusStateAutoFire;
        settingAsset.GameSettingDataUser.GameSettingControl.SniperFocusStateAutoFire = settingDataDefault.GameSettingControl.SniperFocusStateAutoFire;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_ChargeShootAutoFire < this.VerRESET_ChargeShootAutoFire)
      {
        settingAsset.GameSettingResetFields.VerRESET_ChargeShootAutoFire = this.VerRESET_ChargeShootAutoFire;
        settingAsset.GameSettingDataUser.GameSettingControl.ChargeShootAutoFire = settingDataDefault.GameSettingControl.ChargeShootAutoFire;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AimAssistType < this.VerRESET_AimAssistType)
      {
        settingAsset.GameSettingResetFields.VerRESET_AimAssistType = this.VerRESET_AimAssistType;
        settingAsset.GameSettingDataUser.GameSettingControl.AimAssistType = settingDataDefault.GameSettingControl.AimAssistType;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AimAssistDampType < this.VerRESET_AimAssistDampType)
      {
        settingAsset.GameSettingResetFields.VerRESET_AimAssistDampType = this.VerRESET_AimAssistDampType;
        settingAsset.GameSettingDataUser.GameSettingControl.AimAssistDampType = settingDataDefault.GameSettingControl.AimAssistDampType;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AimAssistFireAdsorbType < this.VerRESET_AimAssistFireAdsorbType)
      {
        settingAsset.GameSettingResetFields.VerRESET_AimAssistFireAdsorbType = this.VerRESET_AimAssistFireAdsorbType;
        settingAsset.GameSettingDataUser.GameSettingControl.AimAssistFireAdsorbType = settingDataDefault.GameSettingControl.AimAssistFireAdsorbType;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_MainVolume < this.VerRESET_MainVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_MainVolume = this.VerRESET_MainVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.MainVolume = settingDataDefault.GameSettingSound.MainVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_BGMVolume < this.VerRESET_BGMVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_BGMVolume = this.VerRESET_BGMVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.BGMVolume = settingDataDefault.GameSettingSound.BGMVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_SoundEffectVolume < this.VerRESET_SoundEffectVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_SoundEffectVolume = this.VerRESET_SoundEffectVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.SoundEffectVolume = settingDataDefault.GameSettingSound.SoundEffectVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_DialogueVolume < this.VerRESET_DialogueVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_DialogueVolume = this.VerRESET_DialogueVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.DialogueVolume = settingDataDefault.GameSettingSound.DialogueVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_CutsceneVolume < this.VerRESET_CutsceneVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_CutsceneVolume = this.VerRESET_CutsceneVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.CutsceneVolume = settingDataDefault.GameSettingSound.CutsceneVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_UIVolume < this.VerRESET_UIVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_UIVolume = this.VerRESET_UIVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.UIVolume = settingDataDefault.GameSettingSound.UIVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_AmbVolume < this.VerRESET_AmbVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_AmbVolume = this.VerRESET_AmbVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.AmbVolume = settingDataDefault.GameSettingSound.AmbVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_MicVolume < this.VerRESET_MicVolume)
      {
        settingAsset.GameSettingResetFields.VerRESET_MicVolume = this.VerRESET_MicVolume;
        settingAsset.GameSettingDataUser.GameSettingSound.MicVolume = settingDataDefault.GameSettingSound.MicVolume;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_JoystickLanguage < this.VerRESET_JoystickLanguage)
      {
        settingAsset.GameSettingResetFields.VerRESET_JoystickLanguage = this.VerRESET_JoystickLanguage;
        settingAsset.GameSettingDataUser.GameSettingSound.JoystickLanguage = settingDataDefault.GameSettingSound.JoystickLanguage;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_UIRootOffset < this.VerRESET_UIRootOffset)
      {
        settingAsset.GameSettingResetFields.VerRESET_UIRootOffset = this.VerRESET_UIRootOffset;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.UIRootOffset = settingDataDefault.GameSettingGamePlay.UIRootOffset;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_IsShowTimeline < this.VerRESET_IsShowTimeline)
      {
        settingAsset.GameSettingResetFields.VerRESET_IsShowTimeline = this.VerRESET_IsShowTimeline;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.IsShowTimeline = settingDataDefault.GameSettingGamePlay.IsShowTimeline;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_DamageTextSize < this.VerRESET_DamageTextSize)
      {
        settingAsset.GameSettingResetFields.VerRESET_DamageTextSize = this.VerRESET_DamageTextSize;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.DamageTextSize = settingDataDefault.GameSettingGamePlay.DamageTextSize;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_DamageTextMerge < this.VerRESET_DamageTextMerge)
      {
        settingAsset.GameSettingResetFields.VerRESET_DamageTextMerge = this.VerRESET_DamageTextMerge;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.DamageTextMerge = settingDataDefault.GameSettingGamePlay.DamageTextMerge;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_IsShowEnemyHp < this.VerRESET_IsShowEnemyHp)
      {
        settingAsset.GameSettingResetFields.VerRESET_IsShowEnemyHp = this.VerRESET_IsShowEnemyHp;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.IsShowEnemyHp = settingDataDefault.GameSettingGamePlay.IsShowEnemyHp;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_HideSelfEffect < this.VerRESET_HideSelfEffect)
      {
        settingAsset.GameSettingResetFields.VerRESET_HideSelfEffect = this.VerRESET_HideSelfEffect;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.HideSelfEffect = settingDataDefault.GameSettingGamePlay.HideSelfEffect;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_HideOtherPlayerEffect < this.VerRESET_HideOtherPlayerEffect)
      {
        settingAsset.GameSettingResetFields.VerRESET_HideOtherPlayerEffect = this.VerRESET_HideOtherPlayerEffect;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.HideOtherPlayerEffect = settingDataDefault.GameSettingGamePlay.HideOtherPlayerEffect;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_HideBeHitEffect < this.VerRESET_HideBeHitEffect)
      {
        settingAsset.GameSettingResetFields.VerRESET_HideBeHitEffect = this.VerRESET_HideBeHitEffect;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.HideBeHitEffect = settingDataDefault.GameSettingGamePlay.HideBeHitEffect;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_HideMapIconUnderA < this.VerRESET_HideMapIconUnderA)
      {
        settingAsset.GameSettingResetFields.VerRESET_HideMapIconUnderA = this.VerRESET_HideMapIconUnderA;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.HideMapIconUnderA = settingDataDefault.GameSettingGamePlay.HideMapIconUnderA;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_HideSelfTitle < this.VerRESET_HideSelfTitle)
      {
        settingAsset.GameSettingResetFields.VerRESET_HideSelfTitle = this.VerRESET_HideSelfTitle;
        settingAsset.GameSettingDataUser.GameSettingGamePlay.HideSelfTitle = settingDataDefault.GameSettingGamePlay.HideSelfTitle;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_TeamInviteNotification < this.VerRESET_TeamInviteNotification)
      {
        settingAsset.GameSettingResetFields.VerRESET_TeamInviteNotification = this.VerRESET_TeamInviteNotification;
        settingAsset.GameSettingDataUser.GameSettingNotification.TeamInviteNotification = settingDataDefault.GameSettingNotification.TeamInviteNotification;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_TeamJoinNotification < this.VerRESET_TeamJoinNotification)
      {
        settingAsset.GameSettingResetFields.VerRESET_TeamJoinNotification = this.VerRESET_TeamJoinNotification;
        settingAsset.GameSettingDataUser.GameSettingNotification.TeamJoinNotification = settingDataDefault.GameSettingNotification.TeamJoinNotification;
      }
      if (settingAsset.GameSettingResetFields.VerRESET_FriendRequestNotification >= this.VerRESET_FriendRequestNotification)
        return;
      settingAsset.GameSettingResetFields.VerRESET_FriendRequestNotification = this.VerRESET_FriendRequestNotification;
      settingAsset.GameSettingDataUser.GameSettingNotification.FriendRequestNotification = settingDataDefault.GameSettingNotification.FriendRequestNotification;
    }
  }
}
