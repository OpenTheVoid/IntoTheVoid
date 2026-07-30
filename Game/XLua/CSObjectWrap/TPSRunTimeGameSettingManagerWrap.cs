// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSRunTimeGameSettingManagerWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSRunTimeGameSettingManagerWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (GameSettingManager);
    Utils.BeginObjectRegister(type, L, translator, 0, 123, 14, 3);
    Utils.RegisterFunc(L, -3, "IsPad", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_IsPad));
    Utils.RegisterFunc(L, -3, "InitSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_InitSetting));
    Utils.RegisterFunc(L, -3, "ObserveSettingField", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ObserveSettingField));
    Utils.RegisterFunc(L, -3, "ResetGraphicsSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ResetGraphicsSetting));
    Utils.RegisterFunc(L, -3, "ResetGraphicsIdx", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ResetGraphicsIdx));
    Utils.RegisterFunc(L, -3, "ResetKeyboardSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ResetKeyboardSetting));
    Utils.RegisterFunc(L, -3, "TryGetControlSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_TryGetControlSetting));
    Utils.RegisterFunc(L, -3, "GetControlSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetControlSetting));
    Utils.RegisterFunc(L, -3, "GetSoundSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetSoundSetting));
    Utils.RegisterFunc(L, -3, "GetGraphicsSettingData", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetGraphicsSettingData));
    Utils.RegisterFunc(L, -3, "GetGamePlaySetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetGamePlaySetting));
    Utils.RegisterFunc(L, -3, "GetNotificationSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetNotificationSetting));
    Utils.RegisterFunc(L, -3, "GetGamePlaySettingUIRootOffset", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetGamePlaySettingUIRootOffset));
    Utils.RegisterFunc(L, -3, "SetKeyboardSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetKeyboardSetting));
    Utils.RegisterFunc(L, -3, "ChangeFrameID", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ChangeFrameID));
    Utils.RegisterFunc(L, -3, "TryGetKeyboardSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_TryGetKeyboardSetting));
    Utils.RegisterFunc(L, -3, "SetTextureQuality", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetTextureQuality));
    Utils.RegisterFunc(L, -3, "SetResolutionRatio", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetResolutionRatio));
    Utils.RegisterFunc(L, -3, "SetantiAliasing", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetantiAliasing));
    Utils.RegisterFunc(L, -3, "SetShadowQuality", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetShadowQuality));
    Utils.RegisterFunc(L, -3, "SetFps", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetFps));
    Utils.RegisterFunc(L, -3, "SetVSync", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetVSync));
    Utils.RegisterFunc(L, -3, "SetHDR", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetHDR));
    Utils.RegisterFunc(L, -3, "SetPostProcessing", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetPostProcessing));
    Utils.RegisterFunc(L, -3, "SetPostProcessingLevel", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetPostProcessingLevel));
    Utils.RegisterFunc(L, -3, "SetEffectLevel", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetEffectLevel));
    Utils.RegisterFunc(L, -3, "SetScreenJitter", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetScreenJitter));
    Utils.RegisterFunc(L, -3, "SetScreenMode", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetScreenMode));
    Utils.RegisterFunc(L, -3, "SetAspectRatio", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAspectRatio));
    Utils.RegisterFunc(L, -3, "SetSceneLevel", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetSceneLevel));
    Utils.RegisterFunc(L, -3, "SetGraphicsIndexUser", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGraphicsIndexUser));
    Utils.RegisterFunc(L, -3, "SetGraphicsGlobalIndex", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGraphicsGlobalIndex));
    Utils.RegisterFunc(L, -3, "Save", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_Save));
    Utils.RegisterFunc(L, -3, "RunWithSettingLoaded", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_RunWithSettingLoaded));
    Utils.RegisterFunc(L, -3, "SetJoystickType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetJoystickType));
    Utils.RegisterFunc(L, -3, "SetGlobalSensitivity", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGlobalSensitivity));
    Utils.RegisterFunc(L, -3, "SetVerticalSensitiveScale", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetVerticalSensitiveScale));
    Utils.RegisterFunc(L, -3, "SetCameraSensitive", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetCameraSensitive));
    Utils.RegisterFunc(L, -3, "SetCameraSensitiveFocus", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetCameraSensitiveFocus));
    Utils.RegisterFunc(L, -3, "SetCameraSensitiveSniperFocus2half", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetCameraSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -3, "SetCameraSensitiveSniperFocus3", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetCameraSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -3, "SetCameraSensitiveSniperFocus4", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetCameraSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -3, "SetCameraSensitiveSniperFocus6", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetCameraSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -3, "SetFireSensitive", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetFireSensitive));
    Utils.RegisterFunc(L, -3, "SetFireSensitiveFocus", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetFireSensitiveFocus));
    Utils.RegisterFunc(L, -3, "SetSniperFireSensitiveFocus2half", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetSniperFireSensitiveFocus2half));
    Utils.RegisterFunc(L, -3, "SetSniperFireSensitiveFocus3", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetSniperFireSensitiveFocus3));
    Utils.RegisterFunc(L, -3, "SetSniperFireSensitiveFocus4", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetSniperFireSensitiveFocus4));
    Utils.RegisterFunc(L, -3, "SetSniperFireSensitiveFocus6", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetSniperFireSensitiveFocus6));
    Utils.RegisterFunc(L, -3, "SetAccelerateType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAccelerateType));
    Utils.RegisterFunc(L, -3, "SetHorizontalAccAmplitude", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetHorizontalAccAmplitude));
    Utils.RegisterFunc(L, -3, "SetGyroOpen", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroOpen));
    Utils.RegisterFunc(L, -3, "SetGyroHorizontalReverse", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroHorizontalReverse));
    Utils.RegisterFunc(L, -3, "SetGyroVerticalReverse", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroVerticalReverse));
    Utils.RegisterFunc(L, -3, "SetGyroSensitive", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroSensitive));
    Utils.RegisterFunc(L, -3, "SetGyroSensitiveFocus", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroSensitiveFocus));
    Utils.RegisterFunc(L, -3, "SetGyroSensitiveSniperFocus2half", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -3, "SetGyroSensitiveSniperFocus3", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -3, "SetGyroSensitiveSniperFocus4", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -3, "SetGyroSensitiveSniperFocus6", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -3, "SetGyroFireSensitive", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroFireSensitive));
    Utils.RegisterFunc(L, -3, "SetGyroFireSensitiveFocus", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroFireSensitiveFocus));
    Utils.RegisterFunc(L, -3, "SetGyroFireSensitiveSniperFocus2half", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroFireSensitiveSniperFocus2half));
    Utils.RegisterFunc(L, -3, "SetGyroFireSensitiveSniperFocus3", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroFireSensitiveSniperFocus3));
    Utils.RegisterFunc(L, -3, "SetGyroFireSensitiveSniperFocus4", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroFireSensitiveSniperFocus4));
    Utils.RegisterFunc(L, -3, "SetGyroFireSensitiveSniperFocus6", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroFireSensitiveSniperFocus6));
    Utils.RegisterFunc(L, -3, "SetGyroVerticalSensitiveScale", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetGyroVerticalSensitiveScale));
    Utils.RegisterFunc(L, -3, "SetClickFocus", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetClickFocus));
    Utils.RegisterFunc(L, -3, "SetAutoExitFocusBySkill", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAutoExitFocusBySkill));
    Utils.RegisterFunc(L, -3, "SetAutoExitFocusBySniper", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAutoExitFocusBySniper));
    Utils.RegisterFunc(L, -3, "SetChargeType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetChargeType));
    Utils.RegisterFunc(L, -3, "SetClickFocusMobileType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetClickFocusMobileType));
    Utils.RegisterFunc(L, -3, "SetClickFocusMobileMode", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetClickFocusMobileMode));
    Utils.RegisterFunc(L, -3, "SetAutoFire", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAutoFire));
    Utils.RegisterFunc(L, -3, "SetInteractionAutoFire", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetInteractionAutoFire));
    Utils.RegisterFunc(L, -3, "SetFocusStateAutoFire", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetFocusStateAutoFire));
    Utils.RegisterFunc(L, -3, "SetSniperFocusStateAutoFire", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetSniperFocusStateAutoFire));
    Utils.RegisterFunc(L, -3, "SetChargeShootAutoFire", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetChargeShootAutoFire));
    Utils.RegisterFunc(L, -3, "SetAimAssistType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAimAssistType));
    Utils.RegisterFunc(L, -3, "SetAimAssistDampType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAimAssistDampType));
    Utils.RegisterFunc(L, -3, "SetAimAssistFireAdsorbType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAimAssistFireAdsorbType));
    Utils.RegisterFunc(L, -3, "SetMainVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetMainVolume));
    Utils.RegisterFunc(L, -3, "SetBGMVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetBGMVolume));
    Utils.RegisterFunc(L, -3, "SetSoundEffectVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetSoundEffectVolume));
    Utils.RegisterFunc(L, -3, "SetDialogueVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetDialogueVolume));
    Utils.RegisterFunc(L, -3, "SetCutsceneVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetCutsceneVolume));
    Utils.RegisterFunc(L, -3, "SetUIVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetUIVolume));
    Utils.RegisterFunc(L, -3, "SetAmbVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAmbVolume));
    Utils.RegisterFunc(L, -3, "SetMicVolume", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetMicVolume));
    Utils.RegisterFunc(L, -3, "SetJoystickLanguage", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetJoystickLanguage));
    Utils.RegisterFunc(L, -3, "SetUIRootOffset", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetUIRootOffset));
    Utils.RegisterFunc(L, -3, "SetIsShowTimeline", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetIsShowTimeline));
    Utils.RegisterFunc(L, -3, "SetDamageTextSize", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetDamageTextSize));
    Utils.RegisterFunc(L, -3, "SetDamageTextMerge", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetDamageTextMerge));
    Utils.RegisterFunc(L, -3, "SetIsShowEnemyHp", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetIsShowEnemyHp));
    Utils.RegisterFunc(L, -3, "SetHideSelfEffect", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetHideSelfEffect));
    Utils.RegisterFunc(L, -3, "SetHideOtherPlayerEffect", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetHideOtherPlayerEffect));
    Utils.RegisterFunc(L, -3, "SetHideBeHitEffect", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetHideBeHitEffect));
    Utils.RegisterFunc(L, -3, "SetHideMapIconUnderA", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetHideMapIconUnderA));
    Utils.RegisterFunc(L, -3, "SetHideSelfTitle", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetHideSelfTitle));
    Utils.RegisterFunc(L, -3, "SetTeamInviteNotification", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetTeamInviteNotification));
    Utils.RegisterFunc(L, -3, "SetTeamJoinNotification", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetTeamJoinNotification));
    Utils.RegisterFunc(L, -3, "SetFriendRequestNotification", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetFriendRequestNotification));
    Utils.RegisterFunc(L, -3, "ResetControlSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ResetControlSetting));
    Utils.RegisterFunc(L, -3, "ResetSoundSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ResetSoundSetting));
    Utils.RegisterFunc(L, -3, "ResetGamePlaySetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ResetGamePlaySetting));
    Utils.RegisterFunc(L, -3, "ResetNotificationSetting", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_ResetNotificationSetting));
    Utils.RegisterFunc(L, -3, "GetKeywordSetData", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetKeywordSetData));
    Utils.RegisterFunc(L, -3, "GetKeywordAsset", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetKeywordAsset));
    Utils.RegisterFunc(L, -3, "GetKeywordSetOriginalData", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetKeywordSetOriginalData));
    Utils.RegisterFunc(L, -3, "IsShowSkillIndex", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_IsShowSkillIndex));
    Utils.RegisterFunc(L, -3, "GetMainCityOverrideData", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetMainCityOverrideData));
    Utils.RegisterFunc(L, -3, "CanShowKeywordUI", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_CanShowKeywordUI));
    Utils.RegisterFunc(L, -3, "GetKeywordNames", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetKeywordNames));
    Utils.RegisterFunc(L, -3, "IsShowBtnByShowMode", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_IsShowBtnByShowMode));
    Utils.RegisterFunc(L, -3, "SaveDefinedKeyword", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SaveDefinedKeyword));
    Utils.RegisterFunc(L, -3, "SaveKeywordSelectIndex", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SaveKeywordSelectIndex));
    Utils.RegisterFunc(L, -3, "SaveKeywordRootSize", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SaveKeywordRootSize));
    Utils.RegisterFunc(L, -3, "GetKeywordUIRootSize", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_GetKeywordUIRootSize));
    Utils.RegisterFunc(L, -3, "SetAllAimAssistActive", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAllAimAssistActive));
    Utils.RegisterFunc(L, -3, "PresetSetAimAssist", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_PresetSetAimAssist));
    Utils.RegisterFunc(L, -3, "SetPresetType", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetPresetType));
    Utils.RegisterFunc(L, -3, "SetAimAssistLevel", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_SetAimAssistLevel));
    Utils.RegisterFunc(L, -2, "GameSettingName", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_GameSettingName));
    Utils.RegisterFunc(L, -2, "settingAsset", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_settingAsset));
    Utils.RegisterFunc(L, -2, "characterSettingAsset", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_characterSettingAsset));
    Utils.RegisterFunc(L, -2, "defaultSettingAsset", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_defaultSettingAsset));
    Utils.RegisterFunc(L, -2, "settingDataUser", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_settingDataUser));
    Utils.RegisterFunc(L, -2, "keyboardData", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_keyboardData));
    Utils.RegisterFunc(L, -2, "keywordDataAsset", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_keywordDataAsset));
    Utils.RegisterFunc(L, -2, "userDefinedKeyword", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_userDefinedKeyword));
    Utils.RegisterFunc(L, -2, "defaultDefinedKeyword", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_defaultDefinedKeyword));
    Utils.RegisterFunc(L, -2, "threeFingerDefinedKeyword", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_threeFingerDefinedKeyword));
    Utils.RegisterFunc(L, -2, "fourFingerDefinedKeyword", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_fourFingerDefinedKeyword));
    Utils.RegisterFunc(L, -2, "keywordSelectIndex", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_keywordSelectIndex));
    Utils.RegisterFunc(L, -2, "onLoadSettingAssetBefore", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_onLoadSettingAssetBefore));
    Utils.RegisterFunc(L, -2, "onLoadSettingAssetAfter", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._g_get_onLoadSettingAssetAfter));
    Utils.RegisterFunc(L, -1, "settingDataUser", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._s_set_settingDataUser));
    Utils.RegisterFunc(L, -1, "onLoadSettingAssetBefore", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._s_set_onLoadSettingAssetBefore));
    Utils.RegisterFunc(L, -1, "onLoadSettingAssetAfter", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._s_set_onLoadSettingAssetAfter));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSRunTimeGameSettingManagerWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "IsMaskKeywordOperate", new lua_CSFunction(TPSRunTimeGameSettingManagerWrap._m_IsMaskKeywordOperate_xlua_st_));
    Utils.RegisterObject(L, translator, -4, "GameSettingAssetPath", (object) "Assets/ABResources/Data/Scriptables/GameSettingData/GameSetting.asset");
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        GameSettingManager o = new GameSettingManager();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.GameSettingManager constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsPad(IntPtr L)
  {
    try
    {
      bool stackPos = ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPad();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitSetting(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitSetting();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ObserveSettingField(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      GameSettingTag val;
      objectTranslator.Get(L, 2, out val);
      int type = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      Action<object> act = objectTranslator.GetDelegate<Action<object>>(L, 4);
      GameSettingManager.GameSettingFieldObserver o = csObj.ObserveSettingField(val, type, act);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetGraphicsSetting(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetGraphicsSetting();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetGraphicsIdx(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetGraphicsIdx();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetKeyboardSetting(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetKeyboardSetting(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryGetControlSetting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl control;
      bool controlSetting = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).TryGetControlSetting(out control);
      XLua.LuaDLL.Lua.lua_pushboolean(L, controlSetting);
      objectTranslator.Push(L, (object) control);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetControlSetting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingControl controlSetting = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetControlSetting();
      objectTranslator.Push(L, (object) controlSetting);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSoundSetting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingSound soundSetting = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetSoundSetting();
      objectTranslator.Push(L, (object) soundSetting);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGraphicsSettingData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingGraphicsData graphicsSettingData = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetGraphicsSettingData();
      objectTranslator.Push(L, (object) graphicsSettingData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGamePlaySetting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingGamePlay gamePlaySetting = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetGamePlaySetting();
      objectTranslator.Push(L, (object) gamePlaySetting);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNotificationSetting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingNotification notificationSetting = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetNotificationSetting();
      objectTranslator.Push(L, (object) notificationSetting);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGamePlaySettingUIRootOffset(IntPtr L)
  {
    try
    {
      int settingUiRootOffset = ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetGamePlaySettingUIRootOffset();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, settingUiRootOffset);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetKeyboardSetting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      int frameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      SkillConfig.CustomKeyboardType v1;
      objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 3, out v1);
      int startType = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      KeyCode v2;
      objectTranslator.Get<KeyCode>(L, 5, out v2);
      KeyCode v3;
      objectTranslator.Get<KeyCode>(L, 6, out v3);
      csObj.SetKeyboardSetting(frameID, v1, startType, v2, v3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeFrameID(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChangeFrameID(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryGetKeyboardSetting(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      SkillConfig.CustomKeyboardType v;
      objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v);
      GameSettingKeyboard.KeyboardSetData data;
      bool keyboardSetting = csObj.TryGetKeyboardSetting(v, out data);
      XLua.LuaDLL.Lua.lua_pushboolean(L, keyboardSetting);
      objectTranslator.Push(L, (object) data);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTextureQuality(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      GraphicsQualityType v;
      objectTranslator.Get<GraphicsQualityType>(L, 2, out v);
      csObj.SetTextureQuality(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetResolutionRatio(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      ResolutionQualityType v;
      objectTranslator.Get<ResolutionQualityType>(L, 2, out v);
      csObj.SetResolutionRatio(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetantiAliasing(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      AntiAliasingType v;
      objectTranslator.Get<AntiAliasingType>(L, 2, out v);
      csObj.SetantiAliasing(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetShadowQuality(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      ShadowQualityType v;
      objectTranslator.Get<ShadowQualityType>(L, 2, out v);
      csObj.SetShadowQuality(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFps(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      FPSType v;
      objectTranslator.Get<FPSType>(L, 2, out v);
      csObj.SetFps(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetVSync(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetVSync(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHDR(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHDR(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPostProcessing(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetPostProcessing(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPostProcessingLevel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      PostProcessingLevel v;
      objectTranslator.Get<PostProcessingLevel>(L, 2, out v);
      csObj.SetPostProcessingLevel(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEffectLevel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      EffectLevel v;
      objectTranslator.Get<EffectLevel>(L, 2, out v);
      csObj.SetEffectLevel(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetScreenJitter(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetScreenJitter(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetScreenMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      FullScreenMode v;
      objectTranslator.Get<FullScreenMode>(L, 2, out v);
      csObj.SetScreenMode(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAspectRatio(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      AspectRatioType val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetAspectRatio(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSceneLevel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      GraphicsQualityType v;
      objectTranslator.Get<GraphicsQualityType>(L, 2, out v);
      csObj.SetSceneLevel(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGraphicsIndexUser(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      GraphicsQualityType v;
      objectTranslator.Get<GraphicsQualityType>(L, 2, out v);
      csObj.SetGraphicsIndexUser(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGraphicsGlobalIndex(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGraphicsGlobalIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Save(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Save();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RunWithSettingLoaded(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).RunWithSettingLoaded(objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetJoystickType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.SetJoystickType(num2);
        return 0;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<JoystickType>(L, 2))
        {
          JoystickType v;
          objectTranslator.Get<JoystickType>(L, 2, out v);
          csObj.SetJoystickType(v);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.GameSettingManager.SetJoystickType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGlobalSensitivity(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      GlobalSensitiveType val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetGlobalSensitivity(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetVerticalSensitiveScale(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetVerticalSensitiveScale(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCameraSensitive(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCameraSensitiveFocus(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCameraSensitiveSniperFocus2half(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCameraSensitiveSniperFocus3(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCameraSensitiveSniperFocus4(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCameraSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCameraSensitiveSniperFocus6(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFireSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetFireSensitive(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFireSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetFireSensitiveFocus(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSniperFireSensitiveFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSniperFireSensitiveFocus2half(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSniperFireSensitiveFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSniperFireSensitiveFocus3(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSniperFireSensitiveFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSniperFireSensitiveFocus4(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSniperFireSensitiveFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSniperFireSensitiveFocus6(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAccelerateType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      AccelerateType v;
      objectTranslator.Get<AccelerateType>(L, 2, out v);
      csObj.SetAccelerateType(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHorizontalAccAmplitude(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHorizontalAccAmplitude(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroOpen(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroOpen(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroHorizontalReverse(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroHorizontalReverse(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroVerticalReverse(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroVerticalReverse(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroSensitive(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroSensitiveFocus(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroSensitiveSniperFocus2half(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroSensitiveSniperFocus3(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroSensitiveSniperFocus4(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroSensitiveSniperFocus6(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroFireSensitive(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroFireSensitive(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroFireSensitiveFocus(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroFireSensitiveFocus(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroFireSensitiveSniperFocus2half(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroFireSensitiveSniperFocus2half(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroFireSensitiveSniperFocus3(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroFireSensitiveSniperFocus3(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroFireSensitiveSniperFocus4(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroFireSensitiveSniperFocus4(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroFireSensitiveSniperFocus6(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroFireSensitiveSniperFocus6(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGyroVerticalSensitiveScale(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetGyroVerticalSensitiveScale(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetClickFocus(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetClickFocus(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAutoExitFocusBySkill(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAutoExitFocusBySkill(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAutoExitFocusBySniper(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAutoExitFocusBySniper(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetChargeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      ChargeType v;
      objectTranslator.Get<ChargeType>(L, 2, out v);
      csObj.SetChargeType(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetClickFocusMobileType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.SetClickFocusMobileType(num2);
        return 0;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<ClickFocusMobileType>(L, 2))
        {
          ClickFocusMobileType v;
          objectTranslator.Get<ClickFocusMobileType>(L, 2, out v);
          csObj.SetClickFocusMobileType(v);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.GameSettingManager.SetClickFocusMobileType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetClickFocusMobileMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        csObj.SetClickFocusMobileMode(num2);
        return 0;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<ClickFocusMobileMode>(L, 2))
        {
          ClickFocusMobileMode v;
          objectTranslator.Get<ClickFocusMobileMode>(L, 2, out v);
          csObj.SetClickFocusMobileMode(v);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.GameSettingManager.SetClickFocusMobileMode!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAutoFire(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInteractionAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetInteractionAutoFire(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFocusStateAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetFocusStateAutoFire(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSniperFocusStateAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSniperFocusStateAutoFire(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetChargeShootAutoFire(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetChargeShootAutoFire(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAimAssistType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      AimAssistType v;
      objectTranslator.Get<AimAssistType>(L, 2, out v);
      csObj.SetAimAssistType(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAimAssistDampType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      AimAssistDampType v;
      objectTranslator.Get<AimAssistDampType>(L, 2, out v);
      csObj.SetAimAssistDampType(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAimAssistFireAdsorbType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool active = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.SetAimAssistFireAdsorbType(active);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<AimAssistFireAdsorbType>(L, 2))
        {
          AimAssistFireAdsorbType v;
          objectTranslator.Get<AimAssistFireAdsorbType>(L, 2, out v);
          csObj.SetAimAssistFireAdsorbType(v);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.GameSettingManager.SetAimAssistFireAdsorbType!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMainVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetMainVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetBGMVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetBGMVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSoundEffectVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetSoundEffectVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDialogueVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetDialogueVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCutsceneVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCutsceneVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUIVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetUIVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAmbVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAmbVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMicVolume(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetMicVolume(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetJoystickLanguage(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      JoystickLanguageType v;
      objectTranslator.Get<JoystickLanguageType>(L, 2, out v);
      csObj.SetJoystickLanguage(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUIRootOffset(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetUIRootOffset(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIsShowTimeline(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetIsShowTimeline(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDamageTextSize(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      DamageSizeType val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetDamageTextSize(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDamageTextMerge(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      DamageTextMergeType val;
      objectTranslator.Get(L, 2, out val);
      csObj.SetDamageTextMerge(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIsShowEnemyHp(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetIsShowEnemyHp(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHideSelfEffect(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHideSelfEffect(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHideOtherPlayerEffect(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHideOtherPlayerEffect(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHideBeHitEffect(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHideBeHitEffect(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHideMapIconUnderA(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHideMapIconUnderA(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetHideSelfTitle(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetHideSelfTitle(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTeamInviteNotification(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      TeamInvite v;
      objectTranslator.Get<TeamInvite>(L, 2, out v);
      csObj.SetTeamInviteNotification(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTeamJoinNotification(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      TeamJoin v;
      objectTranslator.Get<TeamJoin>(L, 2, out v);
      csObj.SetTeamJoinNotification(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFriendRequestNotification(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetFriendRequestNotification(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetControlSetting(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetControlSetting();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetSoundSetting(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetSoundSetting();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetGamePlaySetting(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetGamePlaySetting();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetNotificationSetting(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetNotificationSetting();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordSetData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SingleKeywordData keywordSetData = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetKeywordSetData(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) keywordSetData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SingleKeywordData keywordAsset = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetKeywordAsset(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) keywordAsset);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordSetOriginalData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SingleKeywordData keywordSetOriginalData = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetKeywordSetOriginalData(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) keywordSetOriginalData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsShowSkillIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      SkillIndex v;
      objectTranslator.Get<SkillIndex>(L, 2, out v);
      bool stackPos = csObj.IsShowSkillIndex(v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMainCityOverrideData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> dict;
      bool cityOverrideData = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetMainCityOverrideData(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), out dict);
      XLua.LuaDLL.Lua.lua_pushboolean(L, cityOverrideData);
      objectTranslator.Push(L, (object) dict);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CanShowKeywordUI(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<KeywordBtnType>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        KeywordBtnType val;
        objectTranslator.Get(L, 2, out val);
        bool checkSimplerBattle = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        bool stackPos = csObj.CanShowKeywordUI(val, checkSimplerBattle);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<KeywordBtnType>(L, 2))
        {
          KeywordBtnType val;
          objectTranslator.Get(L, 2, out val);
          bool stackPos = csObj.CanShowKeywordUI(val);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.RunTime.GameSettingManager.CanShowKeywordUI!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordNames(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<KeywordBtnType, string> keywordNames = ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).GetKeywordNames();
      objectTranslator.Push(L, (object) keywordNames);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsShowBtnByShowMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      KeywordBtnType val;
      objectTranslator.Get(L, 2, out val);
      KeywordShowMode v;
      objectTranslator.Get<KeywordShowMode>(L, 3, out v);
      bool stackPos = csObj.IsShowBtnByShowMode(val, v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveDefinedKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).SaveDefinedKeyword(XLua.LuaDLL.Lua.lua_tostring(L, 2), (SingleKeywordData) objectTranslator.GetObject(L, 3, typeof (SingleKeywordData)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveKeywordSelectIndex(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SaveKeywordSelectIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveKeywordRootSize(IntPtr L)
  {
    try
    {
      GameSettingManager csObj = (GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int selectIndex = num1;
      int weight = num2;
      int height = num3;
      csObj.SaveKeywordRootSize(selectIndex, weight, height);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordUIRootSize(IntPtr L)
  {
    try
    {
      int w;
      int h;
      bool keywordUiRootSize = ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetKeywordUIRootSize(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), out w, out h);
      XLua.LuaDLL.Lua.lua_pushboolean(L, keywordUiRootSize);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, w);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, h);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsMaskKeywordOperate_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      KeywordBtnType val1;
      objectTranslator.Get(L, 1, out val1);
      KeywordOperateType val2;
      objectTranslator.Get(L, 2, out val2);
      bool stackPos = GameSettingManager.IsMaskKeywordOperate(val1, val2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAllAimAssistActive(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAllAimAssistActive(XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PresetSetAimAssist(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PresetSetAimAssist(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPresetType(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetPresetType(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAimAssistLevel(IntPtr L)
  {
    try
    {
      ((GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetAimAssistLevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GameSettingName(IntPtr L)
  {
    try
    {
      GameSettingManager csObj = (GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.GameSettingName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_settingAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.settingAsset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_characterSettingAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.characterSettingAsset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultSettingAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.defaultSettingAsset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_settingDataUser(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.settingDataUser);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_keyboardData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.keyboardData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_keywordDataAsset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.keywordDataAsset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_userDefinedKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.userDefinedKeyword);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultDefinedKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.defaultDefinedKeyword);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_threeFingerDefinedKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.threeFingerDefinedKeyword);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fourFingerDefinedKeyword(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.fourFingerDefinedKeyword);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_keywordSelectIndex(IntPtr L)
  {
    try
    {
      GameSettingManager csObj = (GameSettingManager) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.keywordSelectIndex);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onLoadSettingAssetBefore(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onLoadSettingAssetBefore);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onLoadSettingAssetAfter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameSettingManager csObj = (GameSettingManager) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onLoadSettingAssetAfter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_settingDataUser(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).settingDataUser = (GameSettingData) objectTranslator.GetObject(L, 2, typeof (GameSettingData));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onLoadSettingAssetBefore(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).onLoadSettingAssetBefore = objectTranslator.GetDelegate<GameSettingManager.OnLoadSettingAssetBeforeCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onLoadSettingAssetAfter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((GameSettingManager) objectTranslator.FastGetCSObj(L, 1)).onLoadSettingAssetAfter = objectTranslator.GetDelegate<GameSettingManager.OnLoadSettingAssetAfterCallBack>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
