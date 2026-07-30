// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaLuaCSharpBridgeUtilWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.SDKManager.Payment;
using EasyExcel;
using Frame.Render;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Protos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Quest;
using TPS.UI;
using TPSData;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using UnityEngine.Video;
using UnityGameFramework.Runtime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaLuaCSharpBridgeUtilWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (LuaCSharpBridgeUtil);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap.__CreateInstance), 647, 9, 9);
    Utils.RegisterFunc(L, -4, "EnterNextRoom", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterNextRoom_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchInitBattleModelEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchInitBattleModelEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "ResetBattleUtilData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ResetBattleUtilData_xlua_st_));
    Utils.RegisterFunc(L, -4, "ResetBuffData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ResetBuffData_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchCurrentCharacter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchCurrentCharacter_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddUtil", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AddUtil_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveUtil", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RemoveUtil_xlua_st_));
    Utils.RegisterFunc(L, -4, "UpdateUtil", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UpdateUtil_xlua_st_));
    Utils.RegisterFunc(L, -4, "ExitBattle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ExitBattle_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeTagValue", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeTagValue_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClearAndReset", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ClearAndReset_xlua_st_));
    Utils.RegisterFunc(L, -4, "HideUILevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_HideUILevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "ShowUILevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ShowUILevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "StepTimerEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StepTimerEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "StepDistanceEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StepDistanceEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "GamePause", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GamePause_xlua_st_));
    Utils.RegisterFunc(L, -4, "GameResume", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GameResume_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCharacterPause", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCharacterPause_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCharacterResume", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCharacterResume_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaChatPause", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaChatPause_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaChatResume", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaChatResume_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetCursor", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetCursor_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetPlayerCanvasActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetPlayerCanvasActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetAccountData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetAccountData_xlua_st_));
    Utils.RegisterFunc(L, -4, "UserNewModel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UserNewModel_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMouseScale", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMouseScale_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCurFireType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCurFireType_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCamPostIsOpen", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCamPostIsOpen_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCamShakeIsOpen", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCamShakeIsOpen_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeFireType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeFireType_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetOpenCamerShake", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetOpenCamerShake_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPlayerNameRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetPlayerNameRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTokenRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTokenRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPasswordRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetPasswordRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "CleanRecordAccountToken", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CleanRecordAccountToken_xlua_st_));
    Utils.RegisterFunc(L, -4, "TestLuaCleanRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TestLuaCleanRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetEliteEmyCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetEliteEmyCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCreepEmyCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCreepEmyCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDamageDone", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetDamageDone_xlua_st_));
    Utils.RegisterFunc(L, -4, "RecordAddPuzzleCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RecordAddPuzzleCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "RecordAddPuzzleTime", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RecordAddPuzzleTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "CleanRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CleanRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaExitGame", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaExitGame_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoginOut", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LoginOut_xlua_st_));
    Utils.RegisterFunc(L, -4, "SDKSwitchAccount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SDKSwitchAccount_xlua_st_));
    Utils.RegisterFunc(L, -4, "HasSDKQuit", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_HasSDKQuit_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaExitToDesktop", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaExitToDesktop_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCreateRole", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCreateRole_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlatform", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlatform_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetKeyboardSetting", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetKeyboardSetting_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetKeyBoardSetting", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetKeyBoardSetting_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaResetKeyboardSetting", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaResetKeyboardSetting_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetAllFrameID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetAllFrameID_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetUserSystemKeyboardDic", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetUserSystemKeyboardDic_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetUserCommonKeyboardDic", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetUserCommonKeyboardDic_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetUserRouletteKeyboardDic", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetUserRouletteKeyboardDic_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetKeyCodeBySkillType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetKeyCodeBySkillType_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetTextByKeyCode", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetTextByKeyCode_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetAimOptionActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetAimOptionActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetPresetType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetPresetType_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddGold", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AddGold_xlua_st_));
    Utils.RegisterFunc(L, -4, "CurrencyChange", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CurrencyChange_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsPreChara", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsPreChara_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetEmyCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetEmyCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKillsEmyNum", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetKillsEmyNum_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCharaExpDict", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCharaExpDict_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAccompanyBoostExpDict", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAccompanyBoostExpDict_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCharacterHp", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCharacterHp_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDroppedItemDict", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetDroppedItemDict_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetEndlessDroppedItemDict", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetEndlessDroppedItemDict_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetBattleModelData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetBattleModelData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSettleGainExp", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSettleGainExp_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSettleRewardInfos", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSettleRewardInfos_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSettleTaskInfos", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSettleTaskInfos_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTowerPurchaseInteractive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTowerPurchaseInteractive_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAccompanyExp", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAccompanyExp_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRareSubIconID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRareSubIconID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAllBuffs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAllBuffs_xlua_st_));
    Utils.RegisterFunc(L, -4, "RemoveCharaBuff", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RemoveCharaBuff_xlua_st_));
    Utils.RegisterFunc(L, -4, "SelectBuff", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SelectBuff_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCharacterBuffUnit", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCharacterBuffUnit_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetShopRelics", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetShopRelics_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRoomShopRelics", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRoomShopRelics_xlua_st_));
    Utils.RegisterFunc(L, -4, "CharaRandomGetRelic", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CharaRandomGetRelic_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeCharaCard", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeCharaCard_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRemainDurationTime", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRemainDurationTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAllPointNum", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAllPointNum_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMapCurLayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMapCurLayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "InteractionEnd", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_InteractionEnd_xlua_st_));
    Utils.RegisterFunc(L, -4, "UseInterEnd", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UseInterEnd_xlua_st_));
    Utils.RegisterFunc(L, -4, "CalculateRogueItemPrice", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CalculateRogueItemPrice_xlua_st_));
    Utils.RegisterFunc(L, -4, "PutRogueItemsToPools", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_PutRogueItemsToPools_xlua_st_));
    Utils.RegisterFunc(L, -4, "RecordLockRogueItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RecordLockRogueItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "SelectRoguePoolItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SelectRoguePoolItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRoguePoolItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRoguePoolItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLevelModItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetLevelModItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOwnerLevelModItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetOwnerLevelModItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "SelectLevelModItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SelectLevelModItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "SelectRandomUpgradeModItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SelectRandomUpgradeModItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOwnerRandomUpgradeItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetOwnerRandomUpgradeItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLockRogueItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetLockRogueItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHadSelectRogueItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetHadSelectRogueItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRogueGoldNum", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRogueGoldNum_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeRogueGold", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeRogueGold_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRogueBuildCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRogueBuildCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchRogueBuildItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchRogueBuildItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOwnerBuildItemNum", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetOwnerBuildItemNum_xlua_st_));
    Utils.RegisterFunc(L, -4, "BlockAim", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BlockAim_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReleaseAim", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ReleaseAim_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetInteractiveUICanvasActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetInteractiveUICanvasActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "StartProcedure", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StartProcedure_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetMainSceneIncipientUIName", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetMainSceneIncipientUIName_xlua_st_));
    Utils.RegisterFunc(L, -4, "OpenLoading", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_OpenLoading_xlua_st_));
    Utils.RegisterFunc(L, -4, "UpdateLoading", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UpdateLoading_xlua_st_));
    Utils.RegisterFunc(L, -4, "CloseLoading", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CloseLoading_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsProcedureBattle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsProcedureBattle_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsProcedureBattleTest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsProcedureBattleTest_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsProcedureMain", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsProcedureMain_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsInMainCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsInMainCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsInProcedureLaunch", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsInProcedureLaunch_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsNormalLoading", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsNormalLoading_xlua_st_));
    Utils.RegisterFunc(L, -4, "StartFungus", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StartFungus_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetDialogueState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetDialogueState_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLevelID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetLevelID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCityID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCityID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLevelSht", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetLevelSht_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsInCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsInCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMainPosition", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMainPosition_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSupport1Position", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSupport1Position_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSupport2Position", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSupport2Position_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetChapterData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetChapterData_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetChestlingData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetChestlingData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetChestlingData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetChestlingData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKillChestlingData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetKillChestlingData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetShootScore", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetShootScore_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRangeShotCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRangeShotCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRangeShotScore", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRangeShotScore_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRangeCriticalShotCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRangeCriticalShotCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRangeCriticalShotScore", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRangeCriticalShotScore_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetQuestTimerValue", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetQuestTimerValue_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAlertBuffs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAlertBuffs_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAlertMods", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAlertMods_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterFight", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterFight_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterPlotLevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterPlotLevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangePositionCharacter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangePositionCharacter_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetExitLevelID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetExitLevelID_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetLastLevelID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetLastLevelID_xlua_st_));
    Utils.RegisterFunc(L, -4, "BattleIsWon", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BattleIsWon_xlua_st_));
    Utils.RegisterFunc(L, -4, "BattleIsEnd", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BattleIsEnd_xlua_st_));
    Utils.RegisterFunc(L, -4, "BattleIsCalculated", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BattleIsCalculated_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAllFightCharacterID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAllFightCharacterID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsMainCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsMainCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsSceneCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsSceneCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsSceneGuild", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsSceneGuild_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetActiveRoomID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetActiveRoomID_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetActiveRoomSht", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetActiveRoomSht_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetIsFightingRoom", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetIsFightingRoom_xlua_st_));
    Utils.RegisterFunc(L, -4, "StartNextLevelFight", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StartNextLevelFight_xlua_st_));
    Utils.RegisterFunc(L, -4, "RepeatCurLevelFight", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RepeatCurLevelFight_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSettleDataResponse", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSettleDataResponse_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSceneGameSettleDataPush", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSceneGameSettleDataPush_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTempSettleDataResponse", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTempSettleDataResponse_xlua_st_));
    Utils.RegisterFunc(L, -4, "ExitFightToMain", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ExitFightToMain_xlua_st_));
    Utils.RegisterFunc(L, -4, "LeaveCityToMainCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LeaveCityToMainCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetNextDetailStatus", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetNextDetailStatus_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetNextDetailStatus", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetNextDetailStatus_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetEnterFightPort", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetEnterFightPort_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetEnterFightPort", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetEnterFightPort_xlua_st_));
    Utils.RegisterFunc(L, -4, "CanEndFightQuickly", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CanEndFightQuickly_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetLeaveFightPort", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetLeaveFightPort_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLeaveFightPort", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetLeaveFightPort_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetAntiAddictionState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetAntiAddictionState_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAntiAddictionState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAntiAddictionState_xlua_st_));
    Utils.RegisterFunc(L, -4, "BattleCalculateEnd", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BattleCalculateEnd_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetGamePass", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetGamePass_xlua_st_));
    Utils.RegisterFunc(L, -4, "EndStoryGame", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EndStoryGame_xlua_st_));
    Utils.RegisterFunc(L, -4, "EndBattle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EndBattle_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetFightCalculateOperateType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetFightCalculateOperateType_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetFightAgain", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetFightAgain_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetBattleTimer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetBattleTimer_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUnitWeaponItemID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUnitWeaponItemID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUnitFinalOutAttr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUnitFinalOutAttr_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetWeaponSystemAttrs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetWeaponSystemAttrs_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetListWeaponSystemAttrs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetListWeaponSystemAttrs_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSkillAttrForLinkWeapon", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSkillAttrForLinkWeapon_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetWeaponSystemAttribute", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetWeaponSystemAttribute_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUnitFinalOutAttrs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUnitFinalOutAttrs_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetListUnitFinalOutAttrs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetListUnitFinalOutAttrs_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPetListUnitFinalOutAttrs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetPetListUnitFinalOutAttrs_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCharacterFinalOut", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCharacterFinalOut_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetCharaTotalDamage", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetCharaTotalDamage_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetServantTotalDamage", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetServantTotalDamage_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetTotalHarm", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetTotalHarm_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetNormalKillCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetNormalKillCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetSkillKillCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetSkillKillCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetServantKillCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetServantKillCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "CleanRecordByName", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CleanRecordByName_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetWeaponShtByItemID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetWeaponShtByItemID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCharacterBattleAttr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCharacterBattleAttr_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMechaBattleAttr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMechaBattleAttr_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetModAllAttrDes", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetModAllAttrDes_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetMechaData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetMechaData_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetServantData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetServantData_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetHasServantData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetHasServantData_xlua_st_));
    Utils.RegisterFunc(L, -4, "TeamPosDelayRespawn", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TeamPosDelayRespawn_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeCharacter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeCharacter_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMainCharacterSeqID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMainCharacterSeqID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDroneBattleAttr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetDroneBattleAttr_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetServantBattleAttr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetServantBattleAttr_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsExistDrone", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsExistDrone_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetInteractiveHpInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetInteractiveHpInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterWinCalculate", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterWinCalculate_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterLoseCalculate", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterLoseCalculate_xlua_st_));
    Utils.RegisterFunc(L, -4, "NormalCalculateLose", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_NormalCalculateLose_xlua_st_));
    Utils.RegisterFunc(L, -4, "StartCraft", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StartCraft_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCraft", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCraft_xlua_st_));
    Utils.RegisterFunc(L, -4, "FinishCraft", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_FinishCraft_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetContractExp", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetContractExp_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaNamingSuccess", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaNamingSuccess_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetAnyItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetAnyItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaOpenRewardBox", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaOpenRewardBox_xlua_st_));
    Utils.RegisterFunc(L, -4, "InstallMod", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_InstallMod_xlua_st_));
    Utils.RegisterFunc(L, -4, "WeaponInstallMod", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WeaponInstallMod_xlua_st_));
    Utils.RegisterFunc(L, -4, "FrameInstallMod", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_FrameInstallMod_xlua_st_));
    Utils.RegisterFunc(L, -4, "SellAnyItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SellAnyItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "UpgradeWeapon", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UpgradeWeapon_xlua_st_));
    Utils.RegisterFunc(L, -4, "UpgradeMod", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UpgradeMod_xlua_st_));
    Utils.RegisterFunc(L, -4, "UpgradeFrame", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UpgradeFrame_xlua_st_));
    Utils.RegisterFunc(L, -4, "MasteryRankUp", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_MasteryRankUp_xlua_st_));
    Utils.RegisterFunc(L, -4, "CurrentMR", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CurrentMR_xlua_st_));
    Utils.RegisterFunc(L, -4, "CurrentRR", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CurrentRR_xlua_st_));
    Utils.RegisterFunc(L, -4, "DailySign", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DailySign_xlua_st_));
    Utils.RegisterFunc(L, -4, "UIPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UIPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "UILevelPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UILevelPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "RoleEquipPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RoleEquipPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "CraftDoubleCheckPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CraftDoubleCheckPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "RoleMRLimitPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RoleMRLimitPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "MapStageInfoPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_MapStageInfoPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "NavigationBarActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_NavigationBarActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaEquipItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaEquipItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "TeamChooseCharacterDetailPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TeamChooseCharacterDetailPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "TeamChooseWindowCharPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TeamChooseWindowCharPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "RoleModPanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RoleModPanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "RoleExchangePanelActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RoleExchangePanelActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCalculateWindowWinActive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCalculateWindowWinActive_xlua_st_));
    Utils.RegisterFunc(L, -4, "ItemFinish_RoleChara", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ItemFinish_RoleChara_xlua_st_));
    Utils.RegisterFunc(L, -4, "ItemFinish_CraftBluePrint", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ItemFinish_CraftBluePrint_xlua_st_));
    Utils.RegisterFunc(L, -4, "ItemFinish_Frame", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ItemFinish_Frame_xlua_st_));
    Utils.RegisterFunc(L, -4, "ItemFinish_TeamChooseChara", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ItemFinish_TeamChooseChara_xlua_st_));
    Utils.RegisterFunc(L, -4, "GameEndDataExist", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GameEndDataExist_xlua_st_));
    Utils.RegisterFunc(L, -4, "WindowOnStackTop", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WindowOnStackTop_xlua_st_));
    Utils.RegisterFunc(L, -4, "WindowClose", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WindowClose_xlua_st_));
    Utils.RegisterFunc(L, -4, "WindowRecycle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WindowRecycle_xlua_st_));
    Utils.RegisterFunc(L, -4, "UnloadUnusedAssets", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UnloadUnusedAssets_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoginFinish", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LoginFinish_xlua_st_));
    Utils.RegisterFunc(L, -4, "BackendSquadFinish", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BackendSquadFinish_xlua_st_));
    Utils.RegisterFunc(L, -4, "OnRefreshLoopViewItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_OnRefreshLoopViewItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaExamAvailable", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaExamAvailable_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaInstallModIntoAnItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaInstallModIntoAnItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaFinishNode", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaFinishNode_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaOwnFrameLevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaOwnFrameLevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaOwnWeaponLevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaOwnWeaponLevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaReachModLevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaReachModLevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaOwnDifferentMod", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaOwnDifferentMod_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaDestructibleMod", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaDestructibleMod_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaOwnDifferentMaterial", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaOwnDifferentMaterial_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCurrentCityLevelFinish", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCurrentCityLevelFinish_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaItemLevelCheck", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaItemLevelCheck_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaFakeSlotNumber", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaFakeSlotNumber_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaStayOnCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaStayOnCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "GuildLevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GuildLevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "CreatMapEntity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CreatMapEntity_xlua_st_));
    Utils.RegisterFunc(L, -4, "CreatMapDroneEntity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CreatMapDroneEntity_xlua_st_));
    Utils.RegisterFunc(L, -4, "DestroyMapEntity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DestroyMapEntity_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMapCamera", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMapCamera_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMapCityItems", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMapCityItems_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetMapLoadFinishAction", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetMapLoadFinishAction_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTrackList", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTrackList_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTrackUnit", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTrackUnit_xlua_st_));
    Utils.RegisterFunc(L, -4, "TrackMapInteractiveUnit", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TrackMapInteractiveUnit_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetTrackNavgation", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetTrackNavgation_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaOpenGlobalQuest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaOpenGlobalQuest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaFinishGlobalQuest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaFinishGlobalQuest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaRemoveGlobalQuest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaRemoveGlobalQuest_xlua_st_));
    Utils.RegisterFunc(L, -4, "CacheSetQuestStep", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CacheSetQuestStep_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaClearQuest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaClearQuest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaConnectNode", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaConnectNode_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaUnlockCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaUnlockCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetOpenedStep", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetOpenedStep_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetLevelStepList", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetLevelStepList_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetExtraStepList", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetExtraStepList_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetStepDataShow", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetStepDataShow_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaTryGetInteractionInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaTryGetInteractionInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetGoingStepExcels", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetGoingStepExcels_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetInGameQuestStageType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetInGameQuestStageType_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetPathByExcelID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetPathByExcelID_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendGameQuestRewardInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SendGameQuestRewardInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReplayAnimation", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ReplayAnimation_xlua_st_));
    Utils.RegisterFunc(L, -4, "ParseItemPool", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ParseItemPool_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaInitRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaInitRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaEnterRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaEnterRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaOpenRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaOpenRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSkipOpeningRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSkipOpeningRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSwitchRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSwitchRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaExitRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaExitRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaHideRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaHideRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaShowRewardChest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaShowRewardChest_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSkipCameramove", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSkipCameramove_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetPlayableTime", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetPlayableTime_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetPlayableSpeed", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetPlayableSpeed_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetQTE", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetQTE_xlua_st_));
    Utils.RegisterFunc(L, -4, "TimelineMaskFadeInFinished", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TimelineMaskFadeInFinished_xlua_st_));
    Utils.RegisterFunc(L, -4, "TimelineMaskFadeOutFinished", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TimelineMaskFadeOutFinished_xlua_st_));
    Utils.RegisterFunc(L, -4, "CloseTimelineMask", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CloseTimelineMask_xlua_st_));
    Utils.RegisterFunc(L, -4, "BuffTagContains", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BuffTagContains_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsLocalPlayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsLocalPlayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsNetworkedPlayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsNetworkedPlayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetBattleUtilInitialData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetBattleUtilInitialData_xlua_st_));
    Utils.RegisterFunc(L, -4, "WaitingComeRoom", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WaitingComeRoom_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsInRoom", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsInRoom_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetRoomID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetRoomID_xlua_st_));
    Utils.RegisterFunc(L, -4, "ExitRoom", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ExitRoom_xlua_st_));
    Utils.RegisterFunc(L, -4, "CheckIsInMultiplayerBattle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CheckIsInMultiplayerBattle_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsInTown", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsInTown_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReadyToExitLevelBattle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ReadyToExitLevelBattle_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadProgressMaxCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LoadProgressMaxCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPlayerIconID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetPlayerIconID_xlua_st_));
    Utils.RegisterFunc(L, -4, "RequestOnlineRevive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RequestOnlineRevive_xlua_st_));
    Utils.RegisterFunc(L, -4, "PlayerIsDead", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_PlayerIsDead_xlua_st_));
    Utils.RegisterFunc(L, -4, "PlayerIsStopAbility", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_PlayerIsStopAbility_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSettleStatus", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSettleStatus_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsCreateInteractive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsCreateInteractive_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetCharaCampMapField", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetCharaCampMapField_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetEvacuationSettlement", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetEvacuationSettlement_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendEnterGuildScene", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SendEnterGuildScene_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetGuildRepairInfos", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetGuildRepairInfos_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetInteractionState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetInteractionState_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddGuildRepairInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AddGuildRepairInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSdkAvatar", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSdkAvatar_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetIconTexture", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetIconTexture_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetGuildRoomID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetGuildRoomID_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeGuildSelfType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeGuildSelfType_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsShowDecorateButton", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsShowDecorateButton_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetPlacementMode", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetPlacementMode_xlua_st_));
    Utils.RegisterFunc(L, -4, "DecorationPreview", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DecorationPreview_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeDecorationMode", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeDecorationMode_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetTopValue", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetTopValue_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsShowMouse", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsShowMouse_xlua_st_));
    Utils.RegisterFunc(L, -4, "StartMouseLeft", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StartMouseLeft_xlua_st_));
    Utils.RegisterFunc(L, -4, "StartMouseRight", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StartMouseRight_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsShowFurBuildBtn", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsShowFurBuildBtn_xlua_st_));
    Utils.RegisterFunc(L, -4, "ShowPlacementType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ShowPlacementType_xlua_st_));
    Utils.RegisterFunc(L, -4, "OpenFurBuildWindow", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_OpenFurBuildWindow_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetFirstRotation", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetFirstRotation_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsAlreadyDecorated", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsAlreadyDecorated_xlua_st_));
    Utils.RegisterFunc(L, -4, "ResetDecoratePos", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ResetDecoratePos_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetFurnitureCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetFurnitureCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSelRoomId", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSelRoomId_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetGuildFurnitureItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetGuildFurnitureItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetGuildFurnitureItem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetGuildFurnitureItem_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterSwitch", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterSwitch_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeSelectScene", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeSelectScene_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeSelectFurniture", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeSelectFurniture_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCurrentSwitchID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCurrentSwitchID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSwitchIDs", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSwitchIDs_xlua_st_));
    Utils.RegisterFunc(L, -4, "ExitSwitch", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ExitSwitch_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCurrentProduction", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCurrentProduction_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCurrentFactoryLv", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCurrentFactoryLv_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsPutDeviceMax", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsPutDeviceMax_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAssignDeviceList", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAssignDeviceList_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetWorkAndMaxCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetWorkAndMaxCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAllDeviceList", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAllDeviceList_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterNewCity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterNewCity_xlua_st_));
    Utils.RegisterFunc(L, -4, "TransferInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TransferInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPutCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetPutCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTreeEnumToInt", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTreeEnumToInt_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetLayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetLayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetLayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetLayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "ShowTips", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ShowTips_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchShowExpRateEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchShowExpRateEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "CSharpLog", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CSharpLog_xlua_st_));
    Utils.RegisterFunc(L, -4, "CSharpLogError", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CSharpLogError_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetWindowNameByID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetWindowNameByID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSht", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSht_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetShtList", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetShtList_xlua_st_));
    Utils.RegisterFunc(L, -4, "CompareCommonAccShtTypeIsSame", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CompareCommonAccShtTypeIsSame_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMediaPlayerPath", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMediaPlayerPath_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetResPathByID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetResPathByID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetFrameworkComponent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetFrameworkComponent_xlua_st_));
    Utils.RegisterFunc(L, -4, "CanLuaDebug", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CanLuaDebug_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetLuaDebug", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetLuaDebug_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddCameraToCtrlCameraStack", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AddCameraToCtrlCameraStack_xlua_st_));
    Utils.RegisterFunc(L, -4, "RmvCameraToCtrlCameraStack", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RmvCameraToCtrlCameraStack_xlua_st_));
    Utils.RegisterFunc(L, -4, "StringToBytes", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StringToBytes_xlua_st_));
    Utils.RegisterFunc(L, -4, "BytesToString", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BytesToString_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeCharacterWeapon", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeCharacterWeapon_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeCharacterAccessory", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeCharacterAccessory_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeSceneCharacterAccessory", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeSceneCharacterAccessory_xlua_st_));
    Utils.RegisterFunc(L, -4, "DissolveCharacter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DissolveCharacter_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddWeaponEffect", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AddWeaponEffect_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchFramePreviewColor", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchFramePreviewColor_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchFramePreviewAdvanceColor", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchFramePreviewAdvanceColor_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchRmvAdvanceColor", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchRmvAdvanceColor_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReplaceCharacterFrame", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ReplaceCharacterFrame_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchWindowRootAdjust", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchWindowRootAdjust_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOnShowCharacterID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetOnShowCharacterID_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUserUid", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUserUid_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUserSecret", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUserSecret_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUserName", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUserName_xlua_st_));
    Utils.RegisterFunc(L, -4, "CameraTestMove", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CameraTestMove_xlua_st_));
    Utils.RegisterFunc(L, -4, "CameraTestMoveResume", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CameraTestMoveResume_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetLoginSquadInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetLoginSquadInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "HasState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_HasState_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetUpLvCostExp", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetUpLvCostExp_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetModCostGold", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetModCostGold_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetModSellGold", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetModSellGold_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetModDestructed", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetModDestructed_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetFrameRCost", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetFrameRCost_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetBuildVipSpeed", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetBuildVipSpeed_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetRecoil", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetRecoil_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetCrosshairRangeShow", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetCrosshairRangeShow_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetElementWeaponDmgShow", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetElementWeaponDmgShow_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetModPoint", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetModPoint_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetActivityRewardsFormula", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetActivityRewardsFormula_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetWeaponBaseAttr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetWeaponBaseAttr_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetFrameBaseAttr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetFrameBaseAttr_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlayDialogue", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlayDialogue_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsMaskKeywordOperate", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsMaskKeywordOperate_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKeywordSetData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetKeywordSetData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKeywordOriginalSetData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetKeywordOriginalSetData_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetKeywordData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetKeywordData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKeywordNames", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetKeywordNames_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKeywordUIRootSize", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetKeywordUIRootSize_xlua_st_));
    Utils.RegisterFunc(L, -4, "KeywordIsShowByShowMode", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_KeywordIsShowByShowMode_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetKeywordSelectIndex", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetKeywordSelectIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetKeywordSelectIndex", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetKeywordSelectIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "CanShowKeywordUI", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CanShowKeywordUI_xlua_st_));
    Utils.RegisterFunc(L, -4, "ScreenPointToUICanvasLocalPos", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ScreenPointToUICanvasLocalPos_xlua_st_));
    Utils.RegisterFunc(L, -4, "KeywordPosFromSettingToUI", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_KeywordPosFromSettingToUI_xlua_st_));
    Utils.RegisterFunc(L, -4, "KeywordPosFromUIToSetting", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_KeywordPosFromUIToSetting_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCompositeElementSource", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCompositeElementSource_xlua_st_));
    Utils.RegisterFunc(L, -4, "AttrIsCompositeElement", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AttrIsCompositeElement_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetbatteryLevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetbatteryLevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaEnterGame", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaEnterGame_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaStartUpSDK", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaStartUpSDK_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetPlatformIsEditor", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetPlatformIsEditor_xlua_st_));
    Utils.RegisterFunc(L, -4, "EncodeQrImage", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EncodeQrImage_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetImageMaterial", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetImageMaterial_xlua_st_));
    Utils.RegisterFunc(L, -4, "UpdateWebView", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UpdateWebView_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeInputSign", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeInputSign_xlua_st_));
    Utils.RegisterFunc(L, -4, "ClearWebView", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ClearWebView_xlua_st_));
    Utils.RegisterFunc(L, -4, "RefreshWebView", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RefreshWebView_xlua_st_));
    Utils.RegisterFunc(L, -4, "GoForwardWebView", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GoForwardWebView_xlua_st_));
    Utils.RegisterFunc(L, -4, "GoBackWebView", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GoBackWebView_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallAndroidPay", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CallAndroidPay_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsWeChatInstalled", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsWeChatInstalled_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsAlipayInstalled", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsAlipayInstalled_xlua_st_));
    Utils.RegisterFunc(L, -4, "FinishIOSPay", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_FinishIOSPay_xlua_st_));
    Utils.RegisterFunc(L, -4, "CalIOSPay", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CalIOSPay_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetPlatformIsIOS", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetPlatformIsIOS_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetPlatformIsPC", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetPlatformIsPC_xlua_st_));
    Utils.RegisterFunc(L, -4, "UsePcWindowAsset", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UsePcWindowAsset_xlua_st_));
    Utils.RegisterFunc(L, -4, "UsePcAsset", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UsePcAsset_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetPlatform", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetPlatform_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCallSdkLogin", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCallSdkLogin_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetSDKToken", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetSDKToken_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPlayerName", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetPlayerName_xlua_st_));
    Utils.RegisterFunc(L, -4, "SdkHasPay", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SdkHasPay_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallSdkPay", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CallSdkPay_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallSdkPayUrl", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CallSdkPayUrl_xlua_st_));
    Utils.RegisterFunc(L, -4, "CallObtainOwnedPurchases", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CallObtainOwnedPurchases_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReportOrderComplete", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ReportOrderComplete_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetTapAgeRange", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetTapAgeRange_xlua_st_));
    Utils.RegisterFunc(L, -4, "CheckPaymentLimit", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CheckPaymentLimit_xlua_st_));
    Utils.RegisterFunc(L, -4, "SubmitPayment", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SubmitPayment_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReportUserGameInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ReportUserGameInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetTapCacheRangeIndex", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetTapCacheRangeIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetClientPlatformInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetClientPlatformInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetDeviceInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetDeviceInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetInstallChannelInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetInstallChannelInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "LBTest", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LBTest_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetClientDeviceInfo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetClientDeviceInfo_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetClientIdentifier", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetClientIdentifier_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSDKOaid", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSDKOaid_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetSDKTrack", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetSDKTrack_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetSDKLog", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetSDKLog_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetUserData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetUserData_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetUserData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetUserData_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSaveRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSaveRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaScreenPointToWorld", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaScreenPointToWorld_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaWorldPosToScreen", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaWorldPosToScreen_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetMainCameraState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetMainCameraState_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetMainCameraState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetMainCameraState_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetBuglyUid", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetBuglyUid_xlua_st_));
    Utils.RegisterFunc(L, -4, "SaveSetting", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SaveSetting_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCallIllegalWordFilter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCallIllegalWordFilter_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCallIllegalWordsExist", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCallIllegalWordsExist_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlayVoice", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlayVoice_xlua_st_));
    Utils.RegisterFunc(L, -4, "StopVoiceByEventName", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StopVoiceByEventName_xlua_st_));
    Utils.RegisterFunc(L, -4, "PlayIndexVoice", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_PlayIndexVoice_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlayBeUnitVoice", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlayBeUnitVoice_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlayFrameVoice", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlayFrameVoice_xlua_st_));
    Utils.RegisterFunc(L, -4, "PlayUICharacterVoice", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_PlayUICharacterVoice_xlua_st_));
    Utils.RegisterFunc(L, -4, "StopUICharacterVoice", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StopUICharacterVoice_xlua_st_));
    Utils.RegisterFunc(L, -4, "StopUICharacterVoice2", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_StopUICharacterVoice2_xlua_st_));
    Utils.RegisterFunc(L, -4, "PlayBGM", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_PlayBGM_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlayLPF", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlayLPF_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaStopLPF", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaStopLPF_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetLowPassFilter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetLowPassFilter_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaResetLowPassFilter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaResetLowPassFilter_xlua_st_));
    Utils.RegisterFunc(L, -4, "LoadModelBank", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LoadModelBank_xlua_st_));
    Utils.RegisterFunc(L, -4, "UnLoadModelBank", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_UnLoadModelBank_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlayAMB", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlayAMB_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaResetAMB", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaResetAMB_xlua_st_));
    Utils.RegisterFunc(L, -4, "DispatchShowWindowEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DispatchShowWindowEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "InitLayerManager", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_InitLayerManager_xlua_st_));
    Utils.RegisterFunc(L, -4, "TriggerWindowAnimEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TriggerWindowAnimEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetChatAsset", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetChatAsset_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaRegexIllegalCharacter", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaRegexIllegalCharacter_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsValidPhoneNumber", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsValidPhoneNumber_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsValidPassword", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsValidPassword_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsValidIDNumber", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsValidIDNumber_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsValidHexColor", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsValidHexColor_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCopyText", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCopyText_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetExamUIState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetExamUIState_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetExamUIState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetExamUIState_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetIPType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetIPType_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetChannelType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetChannelType_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsTapTapPC", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsTapTapPC_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetLoginChannel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetLoginChannel_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetLoginChannelType", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetLoginChannelType_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLoginTypes", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetLoginTypes_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetChannelStr", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetChannelStr_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetAgeRange", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetAgeRange_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsShieldOfficialTo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsShieldOfficialTo_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaCallOpenURL", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaCallOpenURL_xlua_st_));
    Utils.RegisterFunc(L, -4, "CheckCanSetting", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CheckCanSetting_xlua_st_));
    Utils.RegisterFunc(L, -4, "CloseOverlayUI", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CloseOverlayUI_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsGameOver", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsGameOver_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetSelectCharacterList", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetSelectCharacterList_xlua_st_));
    Utils.RegisterFunc(L, -4, "TryParseHtmlString", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TryParseHtmlString_xlua_st_));
    Utils.RegisterFunc(L, -4, "ToHtmlStringRGB", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ToHtmlStringRGB_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetAtanAngle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetAtanAngle_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterUISystem", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterUISystem_xlua_st_));
    Utils.RegisterFunc(L, -4, "MoveToBeUnit", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_MoveToBeUnit_xlua_st_));
    Utils.RegisterFunc(L, -4, "RefreshInteractionState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RefreshInteractionState_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetInteractionListByLevel", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetInteractionListByLevel_xlua_st_));
    Utils.RegisterFunc(L, -4, "TryGetNearestTpUnit", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_TryGetNearestTpUnit_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetInteractionLockState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetInteractionLockState_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetObjectLayerToUIObject3D", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetObjectLayerToUIObject3D_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetRewardChestEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetRewardChestEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "OpenRewardChestEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_OpenRewardChestEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeRewardChestEvent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeRewardChestEvent_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUIIgnoreLayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUIIgnoreLayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetUIShowLayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetUIShowLayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "Get3DUIShowLayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_Get3DUIShowLayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetShowDropWorldPoolSht", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetShowDropWorldPoolSht_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetLevelSelectRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetLevelSelectRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetCityDifficultyIndexToLocal", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetCityDifficultyIndexToLocal_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCityDifficultyIndex", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCityDifficultyIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "PlayMedia", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_PlayMedia_xlua_st_));
    Utils.RegisterFunc(L, -4, "GettWifiSignalStrength", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GettWifiSignalStrength_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetSlotMachineMaxPlayTimes", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetSlotMachineMaxPlayTimes_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaLoadAnimatorController", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaLoadAnimatorController_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaUnloadAnimatorController", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaUnloadAnimatorController_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaResetScrollRectZoom", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaResetScrollRectZoom_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaAddLineConnector", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaAddLineConnector_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSendGameRecord", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSendGameRecord_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetCityGlobalVolumeState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetCityGlobalVolumeState_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetRenderMachine", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetRenderMachine_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetRenderMachineToLast", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetRenderMachineToLast_xlua_st_));
    Utils.RegisterFunc(L, -4, "Set3DCameraStack", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_Set3DCameraStack_xlua_st_));
    Utils.RegisterFunc(L, -4, "CreateTower", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CreateTower_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTempBuildCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTempBuildCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTowerBuildData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTowerBuildData_xlua_st_));
    Utils.RegisterFunc(L, -4, "WheelCreateTower", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WheelCreateTower_xlua_st_));
    Utils.RegisterFunc(L, -4, "WheelCreateServant", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WheelCreateServant_xlua_st_));
    Utils.RegisterFunc(L, -4, "CreateServant", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CreateServant_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetWheelTowerBuildCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetWheelTowerBuildCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetIsBuildArea", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetIsBuildArea_xlua_st_));
    Utils.RegisterFunc(L, -4, "WheelCreateInteractive", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WheelCreateInteractive_xlua_st_));
    Utils.RegisterFunc(L, -4, "WheelAddCharacterBuff", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_WheelAddCharacterBuff_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetWheelUIEnable", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetWheelUIEnable_xlua_st_));
    Utils.RegisterFunc(L, -4, "OutputLog", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_OutputLog_xlua_st_));
    Utils.RegisterFunc(L, -4, "OutputErrorLog", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_OutputErrorLog_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaPlayVideo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaPlayVideo_xlua_st_));
    Utils.RegisterFunc(L, -4, "NewLuaPlayVideo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_NewLuaPlayVideo_xlua_st_));
    Utils.RegisterFunc(L, -4, "NewLuaPlayVideo2", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_NewLuaPlayVideo2_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaUnloadAllVideoClip", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaUnloadAllVideoClip_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaUnloadVideoClip", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaUnloadVideoClip_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaReleaseVideo", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaReleaseVideo_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaAddEventToVideoPlayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaAddEventToVideoPlayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetVideoPlayerRT", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetVideoPlayerRT_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaResetVideoPlayer", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaResetVideoPlayer_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetModelPartAnimator", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetModelPartAnimator_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetCanInputShortcutKey", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetCanInputShortcutKey_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetModelBodyAnimator", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetModelBodyAnimator_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetModelMouthAnimator", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetModelMouthAnimator_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetWheelPlayable", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetWheelPlayable_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetPlayerExpression", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetPlayerExpression_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetPlayerTitle", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetPlayerTitle_xlua_st_));
    Utils.RegisterFunc(L, -4, "CreateRenderTexture", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_CreateRenderTexture_xlua_st_));
    Utils.RegisterFunc(L, -4, "ReleaseRenderTexture", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ReleaseRenderTexture_xlua_st_));
    Utils.RegisterFunc(L, -4, "BeginLuaSample", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_BeginLuaSample_xlua_st_));
    Utils.RegisterFunc(L, -4, "EndLuaSample", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EndLuaSample_xlua_st_));
    Utils.RegisterFunc(L, -4, "ProcedureIsSupportShortcuts", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ProcedureIsSupportShortcuts_xlua_st_));
    Utils.RegisterFunc(L, -4, "ShowTeamShuttleMachine", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ShowTeamShuttleMachine_xlua_st_));
    Utils.RegisterFunc(L, -4, "HideTeamShuttleMachine", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_HideTeamShuttleMachine_xlua_st_));
    Utils.RegisterFunc(L, -4, "EnterTeamCameraState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_EnterTeamCameraState_xlua_st_));
    Utils.RegisterFunc(L, -4, "ChangeTeamCameraActiveState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ChangeTeamCameraActiveState_xlua_st_));
    Utils.RegisterFunc(L, -4, "RefreshTeamCharacterModelByMap", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RefreshTeamCharacterModelByMap_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetTeamBattlefieldAidSlotDefaultCount", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetTeamBattlefieldAidSlotDefaultCount_xlua_st_));
    Utils.RegisterFunc(L, -4, "ShowShopShuttleMachine", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ShowShopShuttleMachine_xlua_st_));
    Utils.RegisterFunc(L, -4, "RecycleShopShuttleMachine", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RecycleShopShuttleMachine_xlua_st_));
    Utils.RegisterFunc(L, -4, "DisposeShopShuttleMachine", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DisposeShopShuttleMachine_xlua_st_));
    Utils.RegisterFunc(L, -4, "ShowShopDisplayEntity", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ShowShopDisplayEntity_xlua_st_));
    Utils.RegisterFunc(L, -4, "ResetShopDisplayLightmap", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_ResetShopDisplayLightmap_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddPlayableStopAction", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AddPlayableStopAction_xlua_st_));
    Utils.RegisterFunc(L, -4, "DisposeUIDisplayRTComponent", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DisposeUIDisplayRTComponent_xlua_st_));
    Utils.RegisterFunc(L, -4, "GenerateStuffShareText", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GenerateStuffShareText_xlua_st_));
    Utils.RegisterFunc(L, -4, "GenerateModBuildShareText", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GenerateModBuildShareText_xlua_st_));
    Utils.RegisterFunc(L, -4, "GenerateFrameExteriorShareText", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GenerateFrameExteriorShareText_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetShareText", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetShareText_xlua_st_));
    Utils.RegisterFunc(L, -4, "DecompressLink", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_DecompressLink_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetModBuildData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetModBuildData_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetFrameExteriorData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetFrameExteriorData_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetUseOutNet", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetUseOutNet_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetHttpIP", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetHttpIP_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetLoginIp", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetLoginIp_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetExtraWebAddress", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetExtraWebAddress_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetOfficialIP", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetOfficialIP_xlua_st_));
    Utils.RegisterFunc(L, -4, "GetPort", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_GetPort_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetClusterServerIP", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetClusterServerIP_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaSetClusterIps", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaSetClusterIps_xlua_st_));
    Utils.RegisterFunc(L, -4, "LuaGetClusterIpsExist", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_LuaGetClusterIpsExist_xlua_st_));
    Utils.RegisterFunc(L, -4, "InitialTcpNet", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_InitialTcpNet_xlua_st_));
    Utils.RegisterFunc(L, -4, "SetIpWithPort", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SetIpWithPort_xlua_st_));
    Utils.RegisterFunc(L, -4, "NetConnect", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_NetConnect_xlua_st_));
    Utils.RegisterFunc(L, -4, "IsConnect", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_IsConnect_xlua_st_));
    Utils.RegisterFunc(L, -4, "NetDisConnect", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_NetDisConnect_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendProtoMessage", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SendProtoMessage_xlua_st_));
    Utils.RegisterFunc(L, -4, "SendEmptyProtoMessage", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_SendEmptyProtoMessage_xlua_st_));
    Utils.RegisterFunc(L, -4, "AddNetworkStateEventListener", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_AddNetworkStateEventListener_xlua_st_));
    Utils.RegisterFunc(L, -4, "RmvNetworkStateEventListener", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._m_RmvNetworkStateEventListener_xlua_st_));
    Utils.RegisterFunc(L, -2, "battleUtilData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get_battleUtilData));
    Utils.RegisterFunc(L, -2, "buffUtilQue", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get_buffUtilQue));
    Utils.RegisterFunc(L, -2, "UseInterEntityID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get_UseInterEntityID));
    Utils.RegisterFunc(L, -2, "tapCacheAgeRange", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get_tapCacheAgeRange));
    Utils.RegisterFunc(L, -2, "deviceName", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get_deviceName));
    Utils.RegisterFunc(L, -2, "_mainCamera", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get__mainCamera));
    Utils.RegisterFunc(L, -2, "_MainCameraState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get__MainCameraState));
    Utils.RegisterFunc(L, -2, "showExamUI", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get_showExamUI));
    Utils.RegisterFunc(L, -2, "TableVersion", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._g_get_TableVersion));
    Utils.RegisterFunc(L, -1, "battleUtilData", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set_battleUtilData));
    Utils.RegisterFunc(L, -1, "buffUtilQue", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set_buffUtilQue));
    Utils.RegisterFunc(L, -1, "UseInterEntityID", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set_UseInterEntityID));
    Utils.RegisterFunc(L, -1, "tapCacheAgeRange", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set_tapCacheAgeRange));
    Utils.RegisterFunc(L, -1, "deviceName", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set_deviceName));
    Utils.RegisterFunc(L, -1, "_mainCamera", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set__mainCamera));
    Utils.RegisterFunc(L, -1, "_MainCameraState", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set__MainCameraState));
    Utils.RegisterFunc(L, -1, "showExamUI", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set_showExamUI));
    Utils.RegisterFunc(L, -1, "TableVersion", new lua_CSFunction(TPSLuaLuaCSharpBridgeUtilWrap._s_set_TableVersion));
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPS.Lua.LuaCSharpBridgeUtil does not have a constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterNextRoom_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EnterNextRoom();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchInitBattleModelEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LevelType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      LuaCSharpBridgeUtil.DispatchInitBattleModelEvent(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetBattleUtilData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<BeUnit>(L, 1) && objectTranslator.Assignable<List<BuffDataUtil>>(L, 2))
      {
        BattleUtilInitialData o = LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit)), (List<BuffDataUtil>) objectTranslator.GetObject(L, 2, typeof (List<BuffDataUtil>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<BeUnit>(L, 1))
      {
        BattleUtilInitialData o = LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<BeUnit>(L, 1))
        {
          if (objectTranslator.Assignable<BuffDataUtil>(L, 2))
          {
            BattleUtilInitialData o = LuaCSharpBridgeUtil.ResetBattleUtilData((BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit)), (BuffDataUtil) objectTranslator.GetObject(L, 2, typeof (BuffDataUtil)));
            objectTranslator.Push(L, (object) o);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.ResetBattleUtilData!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetBuffData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffFlagEnum val;
      objectTranslator.Get(L, 1, out val);
      BuffUnit buffUtil = (BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit));
      BuffDataUtil o = LuaCSharpBridgeUtil.ResetBuffData(val, buffUtil);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchCurrentCharacter_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DispatchCurrentCharacter();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddUtil_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaBattleTargetEnum val;
      objectTranslator.Get(L, 1, out val);
      BattleUtilInitialData utilData = (BattleUtilInitialData) objectTranslator.GetObject(L, 2, typeof (BattleUtilInitialData));
      LuaCSharpBridgeUtil.AddUtil(val, utilData);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveUtil_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<LuaBattleTargetEnum>(L, 1) && objectTranslator.Assignable<BattleUtilInitialData>(L, 2))
      {
        LuaBattleTargetEnum val;
        objectTranslator.Get(L, 1, out val);
        BattleUtilInitialData data = (BattleUtilInitialData) objectTranslator.GetObject(L, 2, typeof (BattleUtilInitialData));
        LuaCSharpBridgeUtil.RemoveUtil(val, data);
        return 0;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<LuaBattleTargetEnum>(L, 1))
        {
          LuaBattleTargetEnum val;
          objectTranslator.Get(L, 1, out val);
          LuaCSharpBridgeUtil.RemoveUtil(val);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.RemoveUtil!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateUtil_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaBattleTargetEnum val1;
      objectTranslator.Get(L, 1, out val1);
      LuaDirty val2;
      objectTranslator.Get(L, 2, out val2);
      BattleUtilInitialData battleUtil = (BattleUtilInitialData) objectTranslator.GetObject(L, 3, typeof (BattleUtilInitialData));
      LuaCSharpBridgeUtil.UpdateUtil(val1, val2, battleUtil);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitBattle_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ExitBattle();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeTagValue_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeTagValue((Dictionary<string, TagData>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Dictionary<string, TagData>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearAndReset_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ClearAndReset(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HideUILevel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.HideUILevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowUILevel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ShowUILevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StepTimerEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StepTimerEvent(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StepDistanceEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StepDistanceEvent(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GamePause_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        LuaCSharpBridgeUtil.GamePause(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        return 0;
      }
      if (num == 0)
      {
        LuaCSharpBridgeUtil.GamePause();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.GamePause!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GameResume_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GameResume();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCharacterPause_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCharacterPause();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCharacterResume_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCharacterResume();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaChatPause_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaChatPause();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaChatResume_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaChatResume();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCursor_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<CursorFlag>(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.lua_toboolean(L, 1) ? 1 : 0;
        CursorFlag val;
        objectTranslator.Get(L, 2, out val);
        int flag = (int) val;
        LuaCSharpBridgeUtil.SetCursor(num2 != 0, (CursorFlag) flag);
        return 0;
      }
      if (num1 == 1)
      {
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          LuaCSharpBridgeUtil.SetCursor(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.SetCursor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPlayerCanvasActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetPlayerCanvasActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAccountData_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        LuaCSharpBridgeUtil.SetAccountData(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
        return 0;
      }
      if (num == 5)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 4))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 4) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 5))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 5) != LuaTypes.LUA_TSTRING)
            goto label_15;
        }
        string uid = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        string str3 = XLua.LuaDLL.Lua.lua_tostring(L, 4);
        string str4 = XLua.LuaDLL.Lua.lua_tostring(L, 5);
        string token = str1;
        string name = str2;
        string secret = str3;
        string sign = str4;
        bool stackPos = LuaCSharpBridgeUtil.SetAccountData(uid, token, name, secret, sign);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_15:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.SetAccountData!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UserNewModel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UserNewModel(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMouseScale_xlua_st_(IntPtr L)
  {
    try
    {
      float mouseScale = LuaCSharpBridgeUtil.GetMouseScale(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) mouseScale);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurFireType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FireType curFireType = LuaCSharpBridgeUtil.GetCurFireType();
      IntPtr L1 = L;
      int val = (int) curFireType;
      objectTranslator.PushTPSRunTimeFireType(L1, (FireType) val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCamPostIsOpen_xlua_st_(IntPtr L)
  {
    try
    {
      bool camPostIsOpen = LuaCSharpBridgeUtil.GetCamPostIsOpen();
      XLua.LuaDLL.Lua.lua_pushboolean(L, camPostIsOpen);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCamShakeIsOpen_xlua_st_(IntPtr L)
  {
    try
    {
      bool camShakeIsOpen = LuaCSharpBridgeUtil.GetCamShakeIsOpen();
      XLua.LuaDLL.Lua.lua_pushboolean(L, camShakeIsOpen);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeFireType_xlua_st_(IntPtr L)
  {
    try
    {
      FireType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      LuaCSharpBridgeUtil.ChangeFireType(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetOpenCamerShake_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetOpenCamerShake(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPlayerNameRecord_xlua_st_(IntPtr L)
  {
    try
    {
      string playerNameRecord = LuaCSharpBridgeUtil.GetPlayerNameRecord();
      XLua.LuaDLL.Lua.lua_pushstring(L, playerNameRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTokenRecord_xlua_st_(IntPtr L)
  {
    try
    {
      string tokenRecord = LuaCSharpBridgeUtil.GetTokenRecord();
      XLua.LuaDLL.Lua.lua_pushstring(L, tokenRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPasswordRecord_xlua_st_(IntPtr L)
  {
    try
    {
      string passwordRecord = LuaCSharpBridgeUtil.GetPasswordRecord();
      XLua.LuaDLL.Lua.lua_pushstring(L, passwordRecord);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CleanRecordAccountToken_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CleanRecordAccountToken();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TestLuaCleanRecord_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TestLuaCleanRecord(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEliteEmyCount_xlua_st_(IntPtr L)
  {
    try
    {
      int eliteEmyCount = LuaCSharpBridgeUtil.GetEliteEmyCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, eliteEmyCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCreepEmyCount_xlua_st_(IntPtr L)
  {
    try
    {
      int creepEmyCount = LuaCSharpBridgeUtil.GetCreepEmyCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, creepEmyCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDamageDone_xlua_st_(IntPtr L)
  {
    try
    {
      int dmg;
      bool damageDone = LuaCSharpBridgeUtil.GetDamageDone(out dmg);
      XLua.LuaDLL.Lua.lua_pushboolean(L, damageDone);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, dmg);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RecordAddPuzzleCount_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RecordAddPuzzleCount();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RecordAddPuzzleTime_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RecordAddPuzzleTime(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CleanRecord_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CleanRecord();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaExitGame_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaExitGame();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoginOut_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LoginOut();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SDKSwitchAccount_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SDKSwitchAccount();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasSDKQuit_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.HasSDKQuit();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaExitToDesktop_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaExitToDesktop();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCreateRole_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCreateRole(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlatform_xlua_st_(IntPtr L)
  {
    try
    {
      int num = LuaCSharpBridgeUtil.LuaPlatform();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetKeyboardSetting_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int frameID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      SkillConfig.CustomKeyboardType v1;
      objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 2, out v1);
      int startType = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      KeyCode v2;
      objectTranslator.Get<KeyCode>(L, 4, out v2);
      KeyCode v3;
      objectTranslator.Get<KeyCode>(L, 5, out v3);
      LuaCSharpBridgeUtil.LuaSetKeyboardSetting(frameID, v1, startType, v2, v3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetKeyBoardSetting_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkillConfig.CustomKeyboardType v;
      objectTranslator.Get<SkillConfig.CustomKeyboardType>(L, 1, out v);
      GameSettingKeyboard.KeyboardSetData data;
      bool keyBoardSetting = LuaCSharpBridgeUtil.LuaGetKeyBoardSetting(v, out data);
      XLua.LuaDLL.Lua.lua_pushboolean(L, keyBoardSetting);
      objectTranslator.Push(L, (object) data);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaResetKeyboardSetting_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaResetKeyboardSetting(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetAllFrameID_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> allFrameId = LuaCSharpBridgeUtil.LuaGetAllFrameID();
      IntPtr L1 = L;
      List<int> o = allFrameId;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetUserSystemKeyboardDic_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> systemKeyboardDic = LuaCSharpBridgeUtil.LuaGetUserSystemKeyboardDic();
      IntPtr L1 = L;
      Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> o = systemKeyboardDic;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetUserCommonKeyboardDic_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> commonKeyboardDic = LuaCSharpBridgeUtil.LuaGetUserCommonKeyboardDic();
      IntPtr L1 = L;
      Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> o = commonKeyboardDic;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetUserRouletteKeyboardDic_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> rouletteKeyboardDic = LuaCSharpBridgeUtil.LuaGetUserRouletteKeyboardDic();
      IntPtr L1 = L;
      Dictionary<SkillConfig.CustomKeyboardType, GameSettingKeyboard.KeyboardSetData> o = rouletteKeyboardDic;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetKeyCodeBySkillType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkillType val;
      objectTranslator.Get(L, 1, out val);
      GameSettingKeyboard.KeyboardSetData data;
      bool keyCodeBySkillType = LuaCSharpBridgeUtil.LuaGetKeyCodeBySkillType(val, out data);
      XLua.LuaDLL.Lua.lua_pushboolean(L, keyCodeBySkillType);
      objectTranslator.Push(L, (object) data);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetTextByKeyCode_xlua_st_(IntPtr L)
  {
    try
    {
      KeyCode v;
      ObjectTranslatorPool.Instance.Find(L).Get<KeyCode>(L, 1, out v);
      string textByKeyCode = LuaCSharpBridgeUtil.LuaGetTextByKeyCode(v);
      XLua.LuaDLL.Lua.lua_pushstring(L, textByKeyCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAimOptionActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetAimOptionActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPresetType_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetPresetType(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddGold_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.AddGold(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CurrencyChange_xlua_st_(IntPtr L)
  {
    try
    {
      int currencyType = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int lastNum = num1;
      int nowNum = num2;
      LuaCSharpBridgeUtil.CurrencyChange(currencyType, lastNum, nowNum);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsPreChara_xlua_st_(IntPtr L)
  {
    try
    {
      bool isPreChara = LuaCSharpBridgeUtil.GetIsPreChara(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, isPreChara);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEmyCount_xlua_st_(IntPtr L)
  {
    try
    {
      EnmType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      int emyCount = LuaCSharpBridgeUtil.GetEmyCount(val);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, emyCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKillsEmyNum_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, int> killsEmyNum = LuaCSharpBridgeUtil.GetKillsEmyNum();
      IntPtr L1 = L;
      Dictionary<int, int> o = killsEmyNum;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCharaExpDict_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, FrameExpData> charaExpDict = LuaCSharpBridgeUtil.GetCharaExpDict();
      IntPtr L1 = L;
      Dictionary<int, FrameExpData> o = charaExpDict;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAccompanyBoostExpDict_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemType val;
      objectTranslator.Get(L, 1, out val);
      Dictionary<int, int> accompanyBoostExpDict = LuaCSharpBridgeUtil.GetAccompanyBoostExpDict(val);
      objectTranslator.Push(L, (object) accompanyBoostExpDict);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCharacterHp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<Tuple<int, float>> characterHp = LuaCSharpBridgeUtil.GetCharacterHp();
      IntPtr L1 = L;
      List<Tuple<int, float>> o = characterHp;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDroppedItemDict_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, int> droppedItemDict = LuaCSharpBridgeUtil.GetDroppedItemDict();
      IntPtr L1 = L;
      Dictionary<int, int> o = droppedItemDict;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEndlessDroppedItemDict_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, int> endlessDroppedItemDict = LuaCSharpBridgeUtil.GetEndlessDroppedItemDict();
      IntPtr L1 = L;
      Dictionary<int, int> o = endlessDroppedItemDict;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBattleModelData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleModelLuaData battleModelData = LuaCSharpBridgeUtil.GetBattleModelData();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) battleModelData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSettleGainExp_xlua_st_(IntPtr L)
  {
    try
    {
      long settleGainExp = LuaCSharpBridgeUtil.GetSettleGainExp();
      XLua.LuaDLL.Lua.lua_pushint64(L, settleGainExp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSettleRewardInfos_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      IList<BackPackItem> settleRewardInfos = LuaCSharpBridgeUtil.GetSettleRewardInfos();
      IntPtr L1 = L;
      IList<BackPackItem> o = settleRewardInfos;
      objectTranslator.PushAny(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSettleTaskInfos_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> settleTaskInfos = LuaCSharpBridgeUtil.GetSettleTaskInfos();
      IntPtr L1 = L;
      List<int> o = settleTaskInfos;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTowerPurchaseInteractive_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      InteractiveUnit purchaseInteractive = LuaCSharpBridgeUtil.GetTowerPurchaseInteractive();
      IntPtr L1 = L;
      InteractiveUnit o = purchaseInteractive;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAccompanyExp_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemType val;
      objectTranslator.Get(L, 1, out val);
      Dictionary<int, AccompanyExpInfo> accompanyExp = LuaCSharpBridgeUtil.GetAccompanyExp(val);
      objectTranslator.Push(L, (object) accompanyExp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRareSubIconID_xlua_st_(IntPtr L)
  {
    try
    {
      int rareSubIconId = LuaCSharpBridgeUtil.GetRareSubIconID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, rareSubIconId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAllBuffs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<BuffManager.KeepBuffData> allBuffs = LuaCSharpBridgeUtil.GetAllBuffs();
      IntPtr L1 = L;
      List<BuffManager.KeepBuffData> o = allBuffs;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveCharaBuff_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        LuaCSharpBridgeUtil.RemoveCharaBuff(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          LuaCSharpBridgeUtil.RemoveCharaBuff(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.RemoveCharaBuff!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SelectBuff_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SelectBuff((List<int>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<int>)), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCharacterBuffUnit_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit data;
      bool characterBuffUnit = LuaCSharpBridgeUtil.GetCharacterBuffUnit(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), out data);
      XLua.LuaDLL.Lua.lua_pushboolean(L, characterBuffUnit);
      IntPtr L1 = L;
      BuffUnit o = data;
      objectTranslator.Push(L1, (object) o);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShopRelics_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> shopRelics = LuaCSharpBridgeUtil.GetShopRelics();
      IntPtr L1 = L;
      List<int> o = shopRelics;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRoomShopRelics_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> roomShopRelics = LuaCSharpBridgeUtil.GetRoomShopRelics();
      IntPtr L1 = L;
      List<int> o = roomShopRelics;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CharaRandomGetRelic_xlua_st_(IntPtr L)
  {
    try
    {
      int oldBuffID;
      int newBuffID;
      bool relic = LuaCSharpBridgeUtil.CharaRandomGetRelic(out oldBuffID, out newBuffID);
      XLua.LuaDLL.Lua.lua_pushboolean(L, relic);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, oldBuffID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, newBuffID);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeCharaCard_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeCharaCard(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRemainDurationTime_xlua_st_(IntPtr L)
  {
    try
    {
      float remainDurationTime = LuaCSharpBridgeUtil.GetRemainDurationTime((BuffUnit) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (BuffUnit)));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) remainDurationTime);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAllPointNum_xlua_st_(IntPtr L)
  {
    try
    {
      int allPointNum = LuaCSharpBridgeUtil.GetAllPointNum();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, allPointNum);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMapCurLayer_xlua_st_(IntPtr L)
  {
    try
    {
      int mapCurLayer = LuaCSharpBridgeUtil.GetMapCurLayer();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, mapCurLayer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InteractionEnd_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.InteractionEnd(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UseInterEnd_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UseInterEnd(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateRogueItemPrice_xlua_st_(IntPtr L)
  {
    try
    {
      float rogueItemPrice = LuaCSharpBridgeUtil.CalculateRogueItemPrice((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) rogueItemPrice);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PutRogueItemsToPools_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.PutRogueItemsToPools((List<BuildItemData>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<BuildItemData>)), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RecordLockRogueItems_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RecordLockRogueItems((List<BuildItemData>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<BuildItemData>)), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SelectRoguePoolItems_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SelectRoguePoolItems((List<BuildItemData>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<BuildItemData>)), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRoguePoolItems_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<BuildItemData> roguePoolItems = LuaCSharpBridgeUtil.GetRoguePoolItems(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      IntPtr L1 = L;
      List<BuildItemData> o = roguePoolItems;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLevelModItems_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<(int, int)> levelModItems = LuaCSharpBridgeUtil.GetLevelModItems();
      IntPtr L1 = L;
      List<(int, int)> o = levelModItems;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOwnerLevelModItems_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<(int, int)> ownerLevelModItems = LuaCSharpBridgeUtil.GetOwnerLevelModItems();
      IntPtr L1 = L;
      List<(int, int)> o = ownerLevelModItems;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SelectLevelModItem_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        LuaCSharpBridgeUtil.SelectLevelModItem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          LuaCSharpBridgeUtil.SelectLevelModItem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.SelectLevelModItem!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SelectRandomUpgradeModItem_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        LuaCSharpBridgeUtil.SelectRandomUpgradeModItem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          LuaCSharpBridgeUtil.SelectRandomUpgradeModItem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.SelectRandomUpgradeModItem!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOwnerRandomUpgradeItems_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, int> randomUpgradeItems = LuaCSharpBridgeUtil.GetOwnerRandomUpgradeItems();
      IntPtr L1 = L;
      Dictionary<int, int> o = randomUpgradeItems;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLockRogueItems_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<BuildItemData> lockRogueItems = LuaCSharpBridgeUtil.GetLockRogueItems(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      List<BuildItemData> o = lockRogueItems;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHadSelectRogueItems_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> selectRogueItems = LuaCSharpBridgeUtil.GetHadSelectRogueItems(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      List<int> o = selectRogueItems;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRogueGoldNum_xlua_st_(IntPtr L)
  {
    try
    {
      int rogueGoldNum = LuaCSharpBridgeUtil.GetRogueGoldNum();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, rogueGoldNum);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeRogueGold_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeRogueGold(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRogueBuildCount_xlua_st_(IntPtr L)
  {
    try
    {
      int rogueBuildCount = LuaCSharpBridgeUtil.GetRogueBuildCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, rogueBuildCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchRogueBuildItem_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DispatchRogueBuildItem();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOwnerBuildItemNum_xlua_st_(IntPtr L)
  {
    try
    {
      int ownerBuildItemNum = LuaCSharpBridgeUtil.GetOwnerBuildItemNum(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, ownerBuildItemNum);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BlockAim_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.BlockAim();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseAim_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ReleaseAim();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInteractiveUICanvasActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetInteractiveUICanvasActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartProcedure_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StartProcedure(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMainSceneIncipientUIName_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetMainSceneIncipientUIName(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OpenLoading_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.OpenLoading();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateLoading_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UpdateLoading(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CloseLoading_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CloseLoading();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsProcedureBattle_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsProcedureBattle();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsProcedureBattleTest_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsProcedureBattleTest();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsProcedureMain_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsProcedureMain();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInMainCity_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsInMainCity();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInProcedureLaunch_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsInProcedureLaunch();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsNormalLoading_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsNormalLoading();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartFungus_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StartFungus(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetDialogueState_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 0:
          bool dialogueState1 = LuaCSharpBridgeUtil.LuaGetDialogueState();
          XLua.LuaDLL.Lua.lua_pushboolean(L, dialogueState1);
          return 1;
        case 1:
          if (objectTranslator.Assignable<DialogueType>(L, 1))
          {
            DialogueType val;
            objectTranslator.Get(L, 1, out val);
            bool dialogueState2 = LuaCSharpBridgeUtil.LuaGetDialogueState(val);
            XLua.LuaDLL.Lua.lua_pushboolean(L, dialogueState2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaGetDialogueState!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLevelID_xlua_st_(IntPtr L)
  {
    try
    {
      int levelId = LuaCSharpBridgeUtil.GetLevelID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, levelId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCityID_xlua_st_(IntPtr L)
  {
    try
    {
      int cityId = LuaCSharpBridgeUtil.GetCityID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, cityId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLevelSht_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht levelSht = LuaCSharpBridgeUtil.GetLevelSht();
      IntPtr L1 = L;
      LevelSht o = levelSht;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsInCity_xlua_st_(IntPtr L)
  {
    try
    {
      bool isInCity = LuaCSharpBridgeUtil.GetIsInCity();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isInCity);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMainPosition_xlua_st_(IntPtr L)
  {
    try
    {
      int mainPosition = LuaCSharpBridgeUtil.GetMainPosition();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, mainPosition);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSupport1Position_xlua_st_(IntPtr L)
  {
    try
    {
      int support1Position = LuaCSharpBridgeUtil.GetSupport1Position();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, support1Position);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSupport2Position_xlua_st_(IntPtr L)
  {
    try
    {
      int support2Position = LuaCSharpBridgeUtil.GetSupport2Position();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, support2Position);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetChapterData_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetChapterData(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetChestlingData_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetChestlingData(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetChestlingData_xlua_st_(IntPtr L)
  {
    try
    {
      int chestlingData = LuaCSharpBridgeUtil.GetChestlingData();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, chestlingData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKillChestlingData_xlua_st_(IntPtr L)
  {
    try
    {
      int killChestlingData = LuaCSharpBridgeUtil.GetKillChestlingData();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, killChestlingData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShootScore_xlua_st_(IntPtr L)
  {
    try
    {
      int shootScore = LuaCSharpBridgeUtil.GetShootScore();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, shootScore);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRangeShotCount_xlua_st_(IntPtr L)
  {
    try
    {
      int rangeShotCount = LuaCSharpBridgeUtil.GetRangeShotCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, rangeShotCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRangeShotScore_xlua_st_(IntPtr L)
  {
    try
    {
      int rangeShotScore = LuaCSharpBridgeUtil.GetRangeShotScore();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, rangeShotScore);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRangeCriticalShotCount_xlua_st_(IntPtr L)
  {
    try
    {
      int criticalShotCount = LuaCSharpBridgeUtil.GetRangeCriticalShotCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, criticalShotCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRangeCriticalShotScore_xlua_st_(IntPtr L)
  {
    try
    {
      int criticalShotScore = LuaCSharpBridgeUtil.GetRangeCriticalShotScore();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, criticalShotScore);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetQuestTimerValue_xlua_st_(IntPtr L)
  {
    try
    {
      int questTimerValue = LuaCSharpBridgeUtil.GetQuestTimerValue();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, questTimerValue);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAlertBuffs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<string> alertBuffs = LuaCSharpBridgeUtil.GetAlertBuffs();
      IntPtr L1 = L;
      List<string> o = alertBuffs;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAlertMods_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<string> alertMods = LuaCSharpBridgeUtil.GetAlertMods();
      IntPtr L1 = L;
      List<string> o = alertMods;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterFight_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 2) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 3) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 4) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 5) && objectTranslator.Assignable<PetItemData>(L, 6) && objectTranslator.Assignable<List<ItemData>>(L, 7))
      {
        int levelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        Dictionary<int, ItemData> dictionary1 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary2 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary3 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary4 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 5, typeof (Dictionary<int, ItemData>));
        PetItemData petItemData1 = (PetItemData) objectTranslator.GetObject(L, 6, typeof (PetItemData));
        List<ItemData> itemDataList = (List<ItemData>) objectTranslator.GetObject(L, 7, typeof (List<ItemData>));
        Dictionary<int, ItemData> characterIDs = dictionary1;
        Dictionary<int, ItemData> mechaDataList = dictionary2;
        Dictionary<int, ItemData> servantDataList = dictionary3;
        Dictionary<int, ItemData> towerDataList = dictionary4;
        PetItemData petItemData2 = petItemData1;
        List<ItemData> wheels = itemDataList;
        LuaCSharpBridgeUtil.EnterFight(levelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData2, wheels);
        return 0;
      }
      if (num == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 2) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 3) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 4) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 5) && objectTranslator.Assignable<PetItemData>(L, 6))
      {
        int levelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        Dictionary<int, ItemData> dictionary5 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary6 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary7 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary8 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 5, typeof (Dictionary<int, ItemData>));
        PetItemData petItemData3 = (PetItemData) objectTranslator.GetObject(L, 6, typeof (PetItemData));
        Dictionary<int, ItemData> characterIDs = dictionary5;
        Dictionary<int, ItemData> mechaDataList = dictionary6;
        Dictionary<int, ItemData> servantDataList = dictionary7;
        Dictionary<int, ItemData> towerDataList = dictionary8;
        PetItemData petItemData4 = petItemData3;
        LuaCSharpBridgeUtil.EnterFight(levelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData4);
        return 0;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 2))
          {
            if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 3))
            {
              if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 4))
              {
                if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 5))
                {
                  int levelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
                  Dictionary<int, ItemData> dictionary9 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ItemData>));
                  Dictionary<int, ItemData> dictionary10 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ItemData>));
                  Dictionary<int, ItemData> dictionary11 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, ItemData>));
                  Dictionary<int, ItemData> dictionary12 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 5, typeof (Dictionary<int, ItemData>));
                  Dictionary<int, ItemData> characterIDs = dictionary9;
                  Dictionary<int, ItemData> mechaDataList = dictionary10;
                  Dictionary<int, ItemData> servantDataList = dictionary11;
                  Dictionary<int, ItemData> towerDataList = dictionary12;
                  LuaCSharpBridgeUtil.EnterFight(levelID, characterIDs, mechaDataList, servantDataList, towerDataList);
                  return 0;
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.EnterFight!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterPlotLevel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EnterPlotLevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangePositionCharacter_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.ChangePositionCharacter((Dictionary<int, ItemData>) objectTranslator.GetObject(L, 1, typeof (Dictionary<int, ItemData>)), (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, ItemData>)), (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ItemData>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetExitLevelID_xlua_st_(IntPtr L)
  {
    try
    {
      int chapterID;
      int levelID;
      bool exitLevelId = LuaCSharpBridgeUtil.GetExitLevelID(out chapterID, out levelID);
      XLua.LuaDLL.Lua.lua_pushboolean(L, exitLevelId);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, chapterID);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, levelID);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetLastLevelID_xlua_st_(IntPtr L)
  {
    try
    {
      int lastLevelId = LuaCSharpBridgeUtil.LuaGetLastLevelID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, lastLevelId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BattleIsWon_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.BattleIsWon();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BattleIsEnd_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.BattleIsEnd();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BattleIsCalculated_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.BattleIsCalculated();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAllFightCharacterID_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> fightCharacterId = LuaCSharpBridgeUtil.GetAllFightCharacterID();
      IntPtr L1 = L;
      List<int> o = fightCharacterId;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsMainCity_xlua_st_(IntPtr L)
  {
    try
    {
      bool isMainCity = LuaCSharpBridgeUtil.GetIsMainCity();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isMainCity);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsSceneCity_xlua_st_(IntPtr L)
  {
    try
    {
      bool isSceneCity = LuaCSharpBridgeUtil.GetIsSceneCity();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isSceneCity);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsSceneGuild_xlua_st_(IntPtr L)
  {
    try
    {
      bool isSceneGuild = LuaCSharpBridgeUtil.GetIsSceneGuild();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isSceneGuild);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetActiveRoomID_xlua_st_(IntPtr L)
  {
    try
    {
      int activeRoomId = LuaCSharpBridgeUtil.LuaGetActiveRoomID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, activeRoomId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetActiveRoomSht_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RoomSht activeRoomSht = LuaCSharpBridgeUtil.LuaGetActiveRoomSht();
      IntPtr L1 = L;
      RoomSht o = activeRoomSht;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetIsFightingRoom_xlua_st_(IntPtr L)
  {
    try
    {
      bool isFightingRoom = LuaCSharpBridgeUtil.LuaGetIsFightingRoom();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isFightingRoom);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartNextLevelFight_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 3) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 4) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 5) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 6) && objectTranslator.Assignable<PetItemData>(L, 7) && objectTranslator.Assignable<List<ItemData>>(L, 8))
      {
        int nextLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Dictionary<int, ItemData> dictionary1 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary2 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary3 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 5, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary4 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 6, typeof (Dictionary<int, ItemData>));
        PetItemData petItemData1 = (PetItemData) objectTranslator.GetObject(L, 7, typeof (PetItemData));
        List<ItemData> itemDataList = (List<ItemData>) objectTranslator.GetObject(L, 8, typeof (List<ItemData>));
        int levelID = num2;
        Dictionary<int, ItemData> characterIDs = dictionary1;
        Dictionary<int, ItemData> mechaDataList = dictionary2;
        Dictionary<int, ItemData> servantDataList = dictionary3;
        Dictionary<int, ItemData> towerDataList = dictionary4;
        PetItemData petItemData2 = petItemData1;
        List<ItemData> wheels = itemDataList;
        LuaCSharpBridgeUtil.StartNextLevelFight(nextLevelID, levelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData2, wheels);
        return 0;
      }
      if (num1 == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 3) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 4) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 5) && objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 6) && objectTranslator.Assignable<PetItemData>(L, 7))
      {
        int nextLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Dictionary<int, ItemData> dictionary5 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary6 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary7 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 5, typeof (Dictionary<int, ItemData>));
        Dictionary<int, ItemData> dictionary8 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 6, typeof (Dictionary<int, ItemData>));
        PetItemData petItemData3 = (PetItemData) objectTranslator.GetObject(L, 7, typeof (PetItemData));
        int levelID = num3;
        Dictionary<int, ItemData> characterIDs = dictionary5;
        Dictionary<int, ItemData> mechaDataList = dictionary6;
        Dictionary<int, ItemData> servantDataList = dictionary7;
        Dictionary<int, ItemData> towerDataList = dictionary8;
        PetItemData petItemData4 = petItemData3;
        LuaCSharpBridgeUtil.StartNextLevelFight(nextLevelID, levelID, characterIDs, mechaDataList, servantDataList, towerDataList, petItemData4);
        return 0;
      }
      if (num1 == 6)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 3))
            {
              if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 4))
              {
                if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 5))
                {
                  if (objectTranslator.Assignable<Dictionary<int, ItemData>>(L, 6))
                  {
                    int nextLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
                    int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                    Dictionary<int, ItemData> dictionary9 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ItemData>));
                    Dictionary<int, ItemData> dictionary10 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, ItemData>));
                    Dictionary<int, ItemData> dictionary11 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 5, typeof (Dictionary<int, ItemData>));
                    Dictionary<int, ItemData> dictionary12 = (Dictionary<int, ItemData>) objectTranslator.GetObject(L, 6, typeof (Dictionary<int, ItemData>));
                    int levelID = num4;
                    Dictionary<int, ItemData> characterIDs = dictionary9;
                    Dictionary<int, ItemData> mechaDataList = dictionary10;
                    Dictionary<int, ItemData> servantDataList = dictionary11;
                    Dictionary<int, ItemData> towerDataList = dictionary12;
                    LuaCSharpBridgeUtil.StartNextLevelFight(nextLevelID, levelID, characterIDs, mechaDataList, servantDataList, towerDataList);
                    return 0;
                  }
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.StartNextLevelFight!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RepeatCurLevelFight_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RepeatCurLevelFight(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSettleDataResponse_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<SettleDataResponse> settleDataResponse = LuaCSharpBridgeUtil.GetSettleDataResponse();
      IntPtr L1 = L;
      List<SettleDataResponse> o = settleDataResponse;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSceneGameSettleDataPush_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<SceneGameSettleDataPush> gameSettleDataPush = LuaCSharpBridgeUtil.GetSceneGameSettleDataPush();
      IntPtr L1 = L;
      List<SceneGameSettleDataPush> o = gameSettleDataPush;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTempSettleDataResponse_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SettleDataResponse settleDataResponse = LuaCSharpBridgeUtil.GetTempSettleDataResponse();
      IntPtr L1 = L;
      SettleDataResponse o = settleDataResponse;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitFightToMain_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ExitFightToMain();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LeaveCityToMainCity_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LeaveCityToMainCity();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetNextDetailStatus_xlua_st_(IntPtr L)
  {
    try
    {
      bool nextDetailStatus = LuaCSharpBridgeUtil.GetNextDetailStatus();
      XLua.LuaDLL.Lua.lua_pushboolean(L, nextDetailStatus);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetNextDetailStatus_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetNextDetailStatus(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEnterFightPort_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetEnterFightPort(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEnterFightPort_xlua_st_(IntPtr L)
  {
    try
    {
      string enterFightPort = LuaCSharpBridgeUtil.GetEnterFightPort();
      XLua.LuaDLL.Lua.lua_pushstring(L, enterFightPort);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CanEndFightQuickly_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.CanEndFightQuickly();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLeaveFightPort_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetLeaveFightPort(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLeaveFightPort_xlua_st_(IntPtr L)
  {
    try
    {
      string leaveFightPort = LuaCSharpBridgeUtil.GetLeaveFightPort();
      XLua.LuaDLL.Lua.lua_pushstring(L, leaveFightPort);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAntiAddictionState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetAntiAddictionState(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAntiAddictionState_xlua_st_(IntPtr L)
  {
    try
    {
      bool antiAddictionState = LuaCSharpBridgeUtil.GetAntiAddictionState();
      XLua.LuaDLL.Lua.lua_pushboolean(L, antiAddictionState);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BattleCalculateEnd_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.BattleCalculateEnd();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGamePass_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetGamePass();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EndStoryGame_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EndStoryGame();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EndBattle_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EndBattle();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFightCalculateOperateType_xlua_st_(IntPtr L)
  {
    try
    {
      CalculateOperateType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      LuaCSharpBridgeUtil.SetFightCalculateOperateType(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFightAgain_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetFightAgain();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetBattleTimer_xlua_st_(IntPtr L)
  {
    try
    {
      int battleTimer = LuaCSharpBridgeUtil.LuaGetBattleTimer();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, battleTimer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitWeaponItemID_xlua_st_(IntPtr L)
  {
    try
    {
      int unitWeaponItemId = LuaCSharpBridgeUtil.GetUnitWeaponItemID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, unitWeaponItemId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitFinalOutAttr_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<AttributeType>(L, 2))
      {
        int characterID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        AttributeType val;
        objectTranslator.Get(L, 2, out val);
        int attrType = (int) val;
        float unitFinalOutAttr = LuaCSharpBridgeUtil.GetUnitFinalOutAttr(characterID, (AttributeType) attrType);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) unitFinalOutAttr);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<ItemData>(L, 1))
        {
          if (objectTranslator.Assignable<ItemData>(L, 2))
          {
            if (objectTranslator.Assignable<AttributeType>(L, 3))
            {
              if (objectTranslator.Assignable<FriendCampUnitType>(L, 4))
              {
                ItemData frameData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
                ItemData itemData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
                AttributeType val1;
                objectTranslator.Get(L, 3, out val1);
                FriendCampUnitType val2;
                objectTranslator.Get(L, 4, out val2);
                ItemData weaponData = itemData;
                int attrType = (int) val1;
                int characterType = (int) val2;
                float unitFinalOutAttr = LuaCSharpBridgeUtil.GetUnitFinalOutAttr(frameData, weaponData, (AttributeType) attrType, (FriendCampUnitType) characterType);
                XLua.LuaDLL.Lua.lua_pushnumber(L, (double) unitFinalOutAttr);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.GetUnitFinalOutAttr!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWeaponSystemAttrs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && objectTranslator.Assignable<ItemData>(L, 1) && objectTranslator.Assignable<ItemData>(L, 2) && objectTranslator.Assignable<List<SystemAttributeType>>(L, 3) && objectTranslator.Assignable<FriendCampUnitType>(L, 4) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        ItemData frameData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
        ItemData itemData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
        List<SystemAttributeType> systemAttributeTypeList = (List<SystemAttributeType>) objectTranslator.GetObject(L, 3, typeof (List<SystemAttributeType>));
        FriendCampUnitType val;
        objectTranslator.Get(L, 4, out val);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        ItemData weaponData = itemData;
        List<SystemAttributeType> systemAttrs = systemAttributeTypeList;
        int characterType = (int) val;
        int num2 = flag ? 1 : 0;
        Dictionary<int, float> weaponSystemAttrs = LuaCSharpBridgeUtil.GetWeaponSystemAttrs(frameData, weaponData, systemAttrs, (FriendCampUnitType) characterType, num2 != 0);
        objectTranslator.Push(L, (object) weaponSystemAttrs);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<ItemData>(L, 1))
        {
          if (objectTranslator.Assignable<ItemData>(L, 2))
          {
            if (objectTranslator.Assignable<List<SystemAttributeType>>(L, 3))
            {
              if (objectTranslator.Assignable<FriendCampUnitType>(L, 4))
              {
                ItemData frameData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
                ItemData itemData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
                List<SystemAttributeType> systemAttributeTypeList = (List<SystemAttributeType>) objectTranslator.GetObject(L, 3, typeof (List<SystemAttributeType>));
                FriendCampUnitType val;
                objectTranslator.Get(L, 4, out val);
                ItemData weaponData = itemData;
                List<SystemAttributeType> systemAttrs = systemAttributeTypeList;
                int characterType = (int) val;
                Dictionary<int, float> weaponSystemAttrs = LuaCSharpBridgeUtil.GetWeaponSystemAttrs(frameData, weaponData, systemAttrs, (FriendCampUnitType) characterType);
                objectTranslator.Push(L, (object) weaponSystemAttrs);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.GetWeaponSystemAttrs!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetListWeaponSystemAttrs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      List<SystemAttributeType> systemAttrs = (List<SystemAttributeType>) objectTranslator.GetObject(L, 3, typeof (List<SystemAttributeType>));
      FriendCampUnitType val;
      objectTranslator.Get(L, 4, out val);
      List<UnitFinalOutAttrResult> weaponSystemAttrs = LuaCSharpBridgeUtil.GetListWeaponSystemAttrs(frameData, weaponData, systemAttrs, val);
      objectTranslator.Push(L, (object) weaponSystemAttrs);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSkillAttrForLinkWeapon_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AllSkillSht skillSht = (AllSkillSht) objectTranslator.GetObject(L, 1, typeof (AllSkillSht));
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      FriendCampUnitType val;
      objectTranslator.Get(L, 3, out val);
      float critResult;
      float multResult;
      float triggerRateResult;
      LuaCSharpBridgeUtil.GetSkillAttrForLinkWeapon(skillSht, weaponData, val, out critResult, out multResult, out triggerRateResult);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) critResult);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) multResult);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) triggerRateResult);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWeaponSystemAttribute_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      SystemAttributeType val1;
      objectTranslator.Get(L, 3, out val1);
      FriendCampUnitType val2;
      objectTranslator.Get(L, 4, out val2);
      float num;
      bool weaponSystemAttribute = LuaCSharpBridgeUtil.GetWeaponSystemAttribute(frameData, weaponData, val1, val2, out num);
      XLua.LuaDLL.Lua.lua_pushboolean(L, weaponSystemAttribute);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) num);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUnitFinalOutAttrs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      List<AttributeType> attrs = (List<AttributeType>) objectTranslator.GetObject(L, 3, typeof (List<AttributeType>));
      FriendCampUnitType val;
      objectTranslator.Get(L, 4, out val);
      Dictionary<int, UnitFinalOutAttrResult> unitFinalOutAttrs = LuaCSharpBridgeUtil.GetUnitFinalOutAttrs(frameData, weaponData, attrs, val);
      objectTranslator.Push(L, (object) unitFinalOutAttrs);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetListUnitFinalOutAttrs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData frameData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
      ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
      List<AttributeType> attrs = (List<AttributeType>) objectTranslator.GetObject(L, 3, typeof (List<AttributeType>));
      FriendCampUnitType val;
      objectTranslator.Get(L, 4, out val);
      List<UnitFinalOutAttrResult> unitFinalOutAttrs = LuaCSharpBridgeUtil.GetListUnitFinalOutAttrs(frameData, weaponData, attrs, val);
      objectTranslator.Push(L, (object) unitFinalOutAttrs);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPetListUnitFinalOutAttrs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<UnitFinalOutAttrResult> unitFinalOutAttrs = LuaCSharpBridgeUtil.GetPetListUnitFinalOutAttrs((PetItemData) objectTranslator.GetObject(L, 1, typeof (PetItemData)), (List<AttributeType>) objectTranslator.GetObject(L, 2, typeof (List<AttributeType>)));
      objectTranslator.Push(L, (object) unitFinalOutAttrs);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCharacterFinalOut_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 4 && objectTranslator.Assignable<ItemData>(L, 1) && objectTranslator.Assignable<ItemData>(L, 2) && objectTranslator.Assignable<AttributeType>(L, 3) && objectTranslator.Assignable<FriendCampUnitType>(L, 4))
      {
        ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
        ItemData itemData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
        AttributeType val1;
        objectTranslator.Get(L, 3, out val1);
        FriendCampUnitType val2;
        objectTranslator.Get(L, 4, out val2);
        ItemData frameData = itemData;
        int attrType = (int) val1;
        int characterType = (int) val2;
        float characterFinalOut = LuaCSharpBridgeUtil.GetCharacterFinalOut(weaponData, frameData, (AttributeType) attrType, (FriendCampUnitType) characterType);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) characterFinalOut);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<ItemData>(L, 1))
        {
          if (objectTranslator.Assignable<ItemData>(L, 2))
          {
            if (objectTranslator.Assignable<AttributeType>(L, 3))
            {
              ItemData weaponData = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
              ItemData itemData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
              AttributeType val;
              objectTranslator.Get(L, 3, out val);
              ItemData frameData = itemData;
              int attrType = (int) val;
              float characterFinalOut = LuaCSharpBridgeUtil.GetCharacterFinalOut(weaponData, frameData, (AttributeType) attrType);
              XLua.LuaDLL.Lua.lua_pushnumber(L, (double) characterFinalOut);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.GetCharacterFinalOut!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetCharaTotalDamage_xlua_st_(IntPtr L)
  {
    try
    {
      string charaTotalDamage = LuaCSharpBridgeUtil.LuaGetCharaTotalDamage();
      XLua.LuaDLL.Lua.lua_pushstring(L, charaTotalDamage);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetServantTotalDamage_xlua_st_(IntPtr L)
  {
    try
    {
      string servantTotalDamage = LuaCSharpBridgeUtil.LuaGetServantTotalDamage();
      XLua.LuaDLL.Lua.lua_pushstring(L, servantTotalDamage);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetTotalHarm_xlua_st_(IntPtr L)
  {
    try
    {
      string totalHarm = LuaCSharpBridgeUtil.LuaGetTotalHarm();
      XLua.LuaDLL.Lua.lua_pushstring(L, totalHarm);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetNormalKillCount_xlua_st_(IntPtr L)
  {
    try
    {
      int normalKillCount = LuaCSharpBridgeUtil.LuaGetNormalKillCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, normalKillCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetSkillKillCount_xlua_st_(IntPtr L)
  {
    try
    {
      int skillKillCount = LuaCSharpBridgeUtil.LuaGetSkillKillCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, skillKillCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetServantKillCount_xlua_st_(IntPtr L)
  {
    try
    {
      int servantKillCount = LuaCSharpBridgeUtil.LuaGetServantKillCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, servantKillCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CleanRecordByName_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CleanRecordByName(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWeaponShtByItemID_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      WeaponSht weaponShtByItemId = LuaCSharpBridgeUtil.GetWeaponShtByItemID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      WeaponSht o = weaponShtByItemId;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCharacterBattleAttr_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<AttributeType>(L, 1) && objectTranslator.Assignable<AttributeStateType>(L, 2))
      {
        AttributeType val1;
        objectTranslator.Get(L, 1, out val1);
        AttributeStateType val2;
        objectTranslator.Get(L, 2, out val2);
        float characterBattleAttr = LuaCSharpBridgeUtil.GetCharacterBattleAttr(val1, val2);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) characterBattleAttr);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<AttributeType>(L, 2))
          {
            if (objectTranslator.Assignable<AttributeStateType>(L, 3))
            {
              int characterID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
              AttributeType val3;
              objectTranslator.Get(L, 2, out val3);
              AttributeStateType val4;
              objectTranslator.Get(L, 3, out val4);
              int attrType = (int) val3;
              int stateType = (int) val4;
              float characterBattleAttr = LuaCSharpBridgeUtil.GetCharacterBattleAttr(characterID, (AttributeType) attrType, (AttributeStateType) stateType);
              XLua.LuaDLL.Lua.lua_pushnumber(L, (double) characterBattleAttr);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.GetCharacterBattleAttr!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMechaBattleAttr_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttributeType val1;
      objectTranslator.Get(L, 1, out val1);
      AttributeStateType val2;
      objectTranslator.Get(L, 2, out val2);
      float mechaBattleAttr = LuaCSharpBridgeUtil.GetMechaBattleAttr(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) mechaBattleAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModAllAttrDes_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, (float, string)> modAllAttrDes = LuaCSharpBridgeUtil.GetModAllAttrDes(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      IntPtr L1 = L;
      Dictionary<int, (float, string)> o = modAllAttrDes;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetMechaData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData mechaData = LuaCSharpBridgeUtil.LuaGetMechaData();
      IntPtr L1 = L;
      ItemData o = mechaData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetServantData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ItemData[] servantData = LuaCSharpBridgeUtil.LuaGetServantData();
      IntPtr L1 = L;
      ItemData[] o = servantData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetHasServantData_xlua_st_(IntPtr L)
  {
    try
    {
      bool hasServantData = LuaCSharpBridgeUtil.LuaGetHasServantData();
      XLua.LuaDLL.Lua.lua_pushboolean(L, hasServantData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TeamPosDelayRespawn_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool stackPos = LuaCSharpBridgeUtil.TeamPosDelayRespawn((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          bool stackPos = LuaCSharpBridgeUtil.TeamPosDelayRespawn((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.TeamPosDelayRespawn!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeCharacter_xlua_st_(IntPtr L)
  {
    try
    {
      int seqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int seqID2 = num1;
      int mechaCha = num2;
      int petSeqID = num3;
      LuaCSharpBridgeUtil.ChangeCharacter(seqID, seqID2, mechaCha, petSeqID);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMainCharacterSeqID_xlua_st_(IntPtr L)
  {
    try
    {
      int mainCharacterSeqId = LuaCSharpBridgeUtil.GetMainCharacterSeqID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, mainCharacterSeqId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDroneBattleAttr_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttributeType val1;
      objectTranslator.Get(L, 1, out val1);
      AttributeStateType val2;
      objectTranslator.Get(L, 2, out val2);
      float droneBattleAttr = LuaCSharpBridgeUtil.GetDroneBattleAttr(val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) droneBattleAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetServantBattleAttr_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      AttributeType val1;
      objectTranslator.Get(L, 2, out val1);
      AttributeStateType val2;
      objectTranslator.Get(L, 3, out val2);
      float servantBattleAttr = LuaCSharpBridgeUtil.GetServantBattleAttr(alliedLevelID, val1, val2);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) servantBattleAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsExistDrone_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsExistDrone();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInteractiveHpInfo_xlua_st_(IntPtr L)
  {
    try
    {
      int hp;
      int maxHp;
      int shd;
      int maxShd;
      bool interactiveHpInfo = LuaCSharpBridgeUtil.GetInteractiveHpInfo(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), out hp, out maxHp, out shd, out maxShd);
      XLua.LuaDLL.Lua.lua_pushboolean(L, interactiveHpInfo);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hp);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, maxHp);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, shd);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, maxShd);
      return 5;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterWinCalculate_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EnterWinCalculate();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterLoseCalculate_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EnterLoseCalculate();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NormalCalculateLose_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.NormalCalculateLose();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartCraft_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StartCraft(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCraft_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GetCraft(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FinishCraft_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.FinishCraft(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetItem_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GetItem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetContractExp_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GetContractExp(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaNamingSuccess_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaNamingSuccess();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetAnyItem_xlua_st_(IntPtr L)
  {
    try
    {
      int typeIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int categoryIndex = num1;
      int rareLv = num2;
      int amount = num3;
      LuaCSharpBridgeUtil.LuaGetAnyItem(typeIndex, categoryIndex, rareLv, amount);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaOpenRewardBox_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaOpenRewardBox(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InstallMod_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.InstallMod(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WeaponInstallMod_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.WeaponInstallMod(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FrameInstallMod_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.FrameInstallMod();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SellAnyItem_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SellAnyItem();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpgradeWeapon_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UpgradeWeapon();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpgradeMod_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UpgradeMod();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpgradeFrame_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UpgradeFrame();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MasteryRankUp_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.MasteryRankUp();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CurrentMR_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CurrentMR(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CurrentRR_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CurrentRR(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DailySign_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DailySign();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UIPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UIPanelActive(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UILevelPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UILevelPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RoleEquipPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RoleEquipPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CraftDoubleCheckPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CraftDoubleCheckPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RoleMRLimitPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RoleMRLimitPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MapStageInfoPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.MapStageInfoPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NavigationBarActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.NavigationBarActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaEquipItem_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaEquipItem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TeamChooseCharacterDetailPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TeamChooseCharacterDetailPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TeamChooseWindowCharPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TeamChooseWindowCharPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RoleModPanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RoleModPanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RoleExchangePanelActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RoleExchangePanelActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCalculateWindowWinActive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCalculateWindowWinActive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ItemFinish_RoleChara_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ItemFinish_RoleChara(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ItemFinish_CraftBluePrint_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ItemFinish_CraftBluePrint(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ItemFinish_Frame_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ItemFinish_Frame(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ItemFinish_TeamChooseChara_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ItemFinish_TeamChooseChara(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GameEndDataExist_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GameEndDataExist();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WindowOnStackTop_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.WindowOnStackTop(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WindowClose_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.WindowClose(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WindowRecycle_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.WindowRecycle(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnloadUnusedAssets_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UnloadUnusedAssets();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoginFinish_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LoginFinish();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BackendSquadFinish_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.BackendSquadFinish();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnRefreshLoopViewItem_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int itemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (GameObject);
      GameObject gameObject = (GameObject) objectTranslator.GetObject(L1, 2, type);
      LuaCSharpBridgeUtil.OnRefreshLoopViewItem(itemID, gameObject);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaExamAvailable_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaExamAvailable();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaInstallModIntoAnItem_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaInstallModIntoAnItem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaFinishNode_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaFinishNode();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaOwnFrameLevel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaOwnFrameLevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaOwnWeaponLevel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaOwnWeaponLevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaReachModLevel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaReachModLevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaOwnDifferentMod_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaOwnDifferentMod();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaDestructibleMod_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaDestructibleMod(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaOwnDifferentMaterial_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaOwnDifferentMaterial();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCurrentCityLevelFinish_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCurrentCityLevelFinish(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaItemLevelCheck_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaItemLevelCheck(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaFakeSlotNumber_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaFakeSlotNumber(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaStayOnCity_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaStayOnCity(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GuildLevel_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GuildLevel(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreatMapEntity_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<CitySht>(L, 1) && objectTranslator.Assignable<Action<GameObject>>(L, 2))
      {
        LuaCSharpBridgeUtil.CreatMapEntity((CitySht) objectTranslator.GetObject(L, 1, typeof (CitySht)), objectTranslator.GetDelegate<Action<GameObject>>(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<CitySht>(L, 1))
        {
          LuaCSharpBridgeUtil.CreatMapEntity((CitySht) objectTranslator.GetObject(L, 1, typeof (CitySht)));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.CreatMapEntity!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreatMapDroneEntity_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<Action<GameObject>>(L, 2))
      {
        LuaCSharpBridgeUtil.CreatMapDroneEntity(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<Action<GameObject>>(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          LuaCSharpBridgeUtil.CreatMapDroneEntity(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.CreatMapDroneEntity!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DestroyMapEntity_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DestroyMapEntity();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMapCamera_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Camera mapCamera = LuaCSharpBridgeUtil.GetMapCamera();
      IntPtr L1 = L;
      Camera o = mapCamera;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMapCityItems_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<MapCityItem> mapCityItems = LuaCSharpBridgeUtil.GetMapCityItems();
      IntPtr L1 = L;
      List<MapCityItem> o = mapCityItems;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetMapLoadFinishAction_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetMapLoadFinishAction(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTrackList_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<int, List<int>> trackList = LuaCSharpBridgeUtil.GetTrackList();
      IntPtr L1 = L;
      Dictionary<int, List<int>> o = trackList;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTrackUnit_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit trackUnit = LuaCSharpBridgeUtil.GetTrackUnit();
      IntPtr L1 = L;
      BeUnit o = trackUnit;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TrackMapInteractiveUnit_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TrackMapInteractiveUnit((InteractiveUnit) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (InteractiveUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTrackNavgation_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetTrackNavgation(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaOpenGlobalQuest_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int questID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int poolID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      IntPtr L1 = L;
      System.Type type = typeof (Dictionary<int, Protos.StepData>);
      Dictionary<int, Protos.StepData> reconnectSteps = (Dictionary<int, Protos.StepData>) objectTranslator.GetObject(L1, 3, type);
      LuaCSharpBridgeUtil.LuaOpenGlobalQuest(questID, poolID, reconnectSteps);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaFinishGlobalQuest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaFinishGlobalQuest(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaRemoveGlobalQuest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaRemoveGlobalQuest(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CacheSetQuestStep_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CacheSetQuestStep((RepeatedField<Protos.StepData>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (RepeatedField<Protos.StepData>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaClearQuest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaClearQuest();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaConnectNode_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaConnectNode(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaUnlockCity_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaUnlockCity(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetOpenedStep_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<TPS.RunTime.Quest.StepData> stepList;
      bool openedStep = LuaCSharpBridgeUtil.LuaGetOpenedStep(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), out stepList);
      XLua.LuaDLL.Lua.lua_pushboolean(L, openedStep);
      IntPtr L1 = L;
      List<TPS.RunTime.Quest.StepData> o = stepList;
      objectTranslator.Push(L1, (object) o);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetLevelStepList_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<TPS.RunTime.Quest.StepData> levelStepList = LuaCSharpBridgeUtil.LuaGetLevelStepList();
      IntPtr L1 = L;
      List<TPS.RunTime.Quest.StepData> o = levelStepList;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetExtraStepList_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<TPS.RunTime.Quest.StepData> extraStepList = LuaCSharpBridgeUtil.LuaGetExtraStepList();
      IntPtr L1 = L;
      List<TPS.RunTime.Quest.StepData> o = extraStepList;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetStepDataShow_xlua_st_(IntPtr L)
  {
    try
    {
      bool stepDataShow = LuaCSharpBridgeUtil.LuaGetStepDataShow((TPS.RunTime.Quest.StepData) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (TPS.RunTime.Quest.StepData)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stepDataShow);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaTryGetInteractionInfo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameEventInteractionInfoUI.SpecialStatusInfo info;
      bool interactionInfo = LuaCSharpBridgeUtil.LuaTryGetInteractionInfo((InteractiveUnit) objectTranslator.GetObject(L, 1, typeof (InteractiveUnit)), out info);
      XLua.LuaDLL.Lua.lua_pushboolean(L, interactionInfo);
      objectTranslator.Push(L, (object) info);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetGoingStepExcels_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> goingStepExcels = LuaCSharpBridgeUtil.LuaGetGoingStepExcels(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      List<int> o = goingStepExcels;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInGameQuestStageType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      StageType gameQuestStageType = LuaCSharpBridgeUtil.GetInGameQuestStageType(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      int val = (int) gameQuestStageType;
      objectTranslator.PushTPSRunTimeQuestStageType(L1, (StageType) val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetPathByExcelID_xlua_st_(IntPtr L)
  {
    try
    {
      string pathByExcelId = LuaCSharpBridgeUtil.LuaGetPathByExcelID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, pathByExcelId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendGameQuestRewardInfo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int questPoolID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int questID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      IntPtr L1 = L;
      System.Type type = typeof (Dictionary<string, int>);
      Dictionary<string, int> statData = (Dictionary<string, int>) objectTranslator.GetObject(L1, 3, type);
      LuaCSharpBridgeUtil.SendGameQuestRewardInfo(questPoolID, questID, statData);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReplayAnimation_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ReplayAnimation((Animation) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Animation)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ParseItemPool_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> itemPool = LuaCSharpBridgeUtil.ParseItemPool((ItemPoolSht) objectTranslator.GetObject(L, 1, typeof (ItemPoolSht)));
      objectTranslator.Push(L, (object) itemPool);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaInitRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<GameObject>(L, 1) && objectTranslator.Assignable<PlayableDirector>(L, 2) && objectTranslator.Assignable<Action<PlayableDirector>>(L, 3))
      {
        GameObject rewardInterface = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
        PlayableDirector playableDirector = (PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector));
        Action<PlayableDirector> action = objectTranslator.GetDelegate<Action<PlayableDirector>>(L, 3);
        PlayableDirector director = playableDirector;
        Action<PlayableDirector> endCb = action;
        LuaCSharpBridgeUtil.LuaInitRewardChest(rewardInterface, director, endCb);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<GameObject>(L, 1))
        {
          if (objectTranslator.Assignable<PlayableDirector>(L, 2))
          {
            LuaCSharpBridgeUtil.LuaInitRewardChest((GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject)), (PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector)));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaInitRewardChest!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaEnterRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaEnterRewardChest(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaOpenRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaOpenRewardChest();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSkipOpeningRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSkipOpeningRewardChest();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSwitchRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSwitchRewardChest(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaExitRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaExitRewardChest((UIDisplayRTComponent) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIDisplayRTComponent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaHideRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaHideRewardChest();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaShowRewardChest_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaShowRewardChest();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSkipCameramove_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSkipCameramove(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetPlayableTime_xlua_st_(IntPtr L)
  {
    try
    {
      Playable v;
      ObjectTranslatorPool.Instance.Find(L).Get<Playable>(L, 1, out v);
      float playableTime = LuaCSharpBridgeUtil.LuaGetPlayableTime(v);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) playableTime);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetPlayableSpeed_xlua_st_(IntPtr L)
  {
    try
    {
      Playable v;
      ObjectTranslatorPool.Instance.Find(L).Get<Playable>(L, 1, out v);
      double num = XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      LuaCSharpBridgeUtil.LuaSetPlayableSpeed(v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetQTE_xlua_st_(IntPtr L)
  {
    try
    {
      Playable v;
      ObjectTranslatorPool.Instance.Find(L).Get<Playable>(L, 1, out v);
      LuaCSharpBridgeUtil.LuaSetQTE(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TimelineMaskFadeInFinished_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TimelineMaskFadeInFinished();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TimelineMaskFadeOutFinished_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TimelineMaskFadeOutFinished();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CloseTimelineMask_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CloseTimelineMask();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BuffTagContains_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffTag[] buffTag = (BuffTag[]) objectTranslator.GetObject(L, 1, typeof (BuffTag[]));
      BuffTag val;
      objectTranslator.Get(L, 2, out val);
      bool stackPos = LuaCSharpBridgeUtil.BuffTagContains(buffTag, val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsLocalPlayer_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsLocalPlayer((BeUnit) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (BeUnit)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsNetworkedPlayer_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsNetworkedPlayer((BeUnit) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (BeUnit)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetBattleUtilInitialData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BattleUtilInitialData battleUtilInitialData = LuaCSharpBridgeUtil.GetBattleUtilInitialData((BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit)));
      objectTranslator.Push(L, (object) battleUtilInitialData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitingComeRoom_xlua_st_(IntPtr L)
  {
    try
    {
      SceneRoomType v;
      ObjectTranslatorPool.Instance.Find(L).Get<SceneRoomType>(L, 1, out v);
      string awaitRoomID = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      LuaCSharpBridgeUtil.WaitingComeRoom(v, awaitRoomID);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInRoom_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsInRoom();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRoomID_xlua_st_(IntPtr L)
  {
    try
    {
      string roomId = LuaCSharpBridgeUtil.GetRoomID();
      XLua.LuaDLL.Lua.lua_pushstring(L, roomId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitRoom_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ExitRoom(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckIsInMultiplayerBattle_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.CheckIsInMultiplayerBattle();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInTown_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsInTown();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReadyToExitLevelBattle_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ReadyToExitLevelBattle();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadProgressMaxCount_xlua_st_(IntPtr L)
  {
    try
    {
      int num = LuaCSharpBridgeUtil.LoadProgressMaxCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPlayerIconID_xlua_st_(IntPtr L)
  {
    try
    {
      int playerIconId = LuaCSharpBridgeUtil.GetPlayerIconID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, playerIconId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RequestOnlineRevive_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RequestOnlineRevive(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayerIsDead_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.PlayerIsDead((CharacterUnit) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (CharacterUnit)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayerIsStopAbility_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.PlayerIsStopAbility((CharacterUnit) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (CharacterUnit)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSettleStatus_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_SettleStatus settleStatus = LuaCSharpBridgeUtil.GetSettleStatus();
      IntPtr L1 = L;
      S_SettleStatus o = settleStatus;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsCreateInteractive_xlua_st_(IntPtr L)
  {
    try
    {
      bool interactive = LuaCSharpBridgeUtil.IsCreateInteractive();
      XLua.LuaDLL.Lua.lua_pushboolean(L, interactive);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCharaCampMapField_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetCharaCampMapField((Dictionary<int, int>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Dictionary<int, int>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEvacuationSettlement_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetEvacuationSettlement();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendEnterGuildScene_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SendEnterGuildScene(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGuildRepairInfos_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetGuildRepairInfos((GuildRepairInfo[]) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GuildRepairInfo[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetInteractionState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetInteractionState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddGuildRepairInfo_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.AddGuildRepairInfo((GuildRepairInfo) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GuildRepairInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSdkAvatar_xlua_st_(IntPtr L)
  {
    try
    {
      string sdkAvatar = LuaCSharpBridgeUtil.GetSdkAvatar();
      XLua.LuaDLL.Lua.lua_pushstring(L, sdkAvatar);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIconTexture_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetIconTexture((RawImage) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (RawImage)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGuildRoomID_xlua_st_(IntPtr L)
  {
    try
    {
      int guildRoomId = LuaCSharpBridgeUtil.GetGuildRoomID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, guildRoomId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeGuildSelfType_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeGuildSelfType(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsShowDecorateButton_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsShowDecorateButton();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPlacementMode_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetPlacementMode(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DecorationPreview_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DecorationPreview(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeDecorationMode_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) || XLua.LuaDLL.Lua.lua_isint64(L, 4)) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int num2 = XLua.LuaDLL.Lua.lua_toboolean(L, 1) ? 1 : 0;
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        long num4 = XLua.LuaDLL.Lua.lua_toint64(L, 4);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 5);
        int num5 = flag1 ? 1 : 0;
        int furnitureID = num3;
        long deviceUId = num4;
        int num6 = flag2 ? 1 : 0;
        LuaCSharpBridgeUtil.ChangeDecorationMode(num2 != 0, num5 != 0, furnitureID, deviceUId, num6 != 0);
        return 0;
      }
      if (num1 == 4 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) || XLua.LuaDLL.Lua.lua_isint64(L, 4)))
      {
        int num7 = XLua.LuaDLL.Lua.lua_toboolean(L, 1) ? 1 : 0;
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num8 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        long num9 = XLua.LuaDLL.Lua.lua_toint64(L, 4);
        int num10 = flag ? 1 : 0;
        int furnitureID = num8;
        long deviceUId = num9;
        LuaCSharpBridgeUtil.ChangeDecorationMode(num7 != 0, num10 != 0, furnitureID, deviceUId);
        return 0;
      }
      if (num1 == 3 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int num11 = XLua.LuaDLL.Lua.lua_toboolean(L, 1) ? 1 : 0;
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        int num12 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num13 = flag ? 1 : 0;
        int furnitureID = num12;
        LuaCSharpBridgeUtil.ChangeDecorationMode(num11 != 0, num13 != 0, furnitureID);
        return 0;
      }
      if (num1 == 2)
      {
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            LuaCSharpBridgeUtil.ChangeDecorationMode(XLua.LuaDLL.Lua.lua_toboolean(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.ChangeDecorationMode!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTopValue_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetTopValue((RectTransform) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (RectTransform)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsShowMouse_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsShowMouse();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartMouseLeft_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StartMouseLeft();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StartMouseRight_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StartMouseRight();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsShowFurBuildBtn_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsShowFurBuildBtn();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowPlacementType_xlua_st_(IntPtr L)
  {
    try
    {
      int num = LuaCSharpBridgeUtil.ShowPlacementType();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OpenFurBuildWindow_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.OpenFurBuildWindow();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetFirstRotation_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetFirstRotation();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsAlreadyDecorated_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsAlreadyDecorated();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetDecoratePos_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ResetDecoratePos();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFurnitureCount_xlua_st_(IntPtr L)
  {
    try
    {
      int furnitureCount = LuaCSharpBridgeUtil.GetFurnitureCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, furnitureCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSelRoomId_xlua_st_(IntPtr L)
  {
    try
    {
      int selRoomId = LuaCSharpBridgeUtil.GetSelRoomId();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, selRoomId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetGuildFurnitureItem_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FurnitureItem guildFurnitureItem = LuaCSharpBridgeUtil.GetGuildFurnitureItem();
      IntPtr L1 = L;
      FurnitureItem o = guildFurnitureItem;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetGuildFurnitureItem_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetGuildFurnitureItem((FurnitureItem) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (FurnitureItem)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterSwitch_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EnterSwitch();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeSelectScene_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeSelectScene(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeSelectFurniture_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeSelectFurniture(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurrentSwitchID_xlua_st_(IntPtr L)
  {
    try
    {
      int currentSwitchId = LuaCSharpBridgeUtil.GetCurrentSwitchID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, currentSwitchId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSwitchIDs_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int[] switchIds = LuaCSharpBridgeUtil.GetSwitchIDs();
      IntPtr L1 = L;
      int[] o = switchIds;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ExitSwitch_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ExitSwitch();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurrentProduction_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ProductionDevice currentProduction = LuaCSharpBridgeUtil.GetCurrentProduction();
      IntPtr L1 = L;
      ProductionDevice o = currentProduction;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCurrentFactoryLv_xlua_st_(IntPtr L)
  {
    try
    {
      int currentFactoryLv = LuaCSharpBridgeUtil.GetCurrentFactoryLv();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, currentFactoryLv);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsPutDeviceMax_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsPutDeviceMax();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAssignDeviceList_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<ProductionDevice> assignDeviceList = LuaCSharpBridgeUtil.GetAssignDeviceList(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      List<ProductionDevice> o = assignDeviceList;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWorkAndMaxCount_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int[] workAndMaxCount = LuaCSharpBridgeUtil.GetWorkAndMaxCount(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      int[] o = workAndMaxCount;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAllDeviceList_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<ProductionDevice> allDeviceList = LuaCSharpBridgeUtil.GetAllDeviceList();
      IntPtr L1 = L;
      List<ProductionDevice> o = allDeviceList;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterNewCity_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EnterNewCity();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TransferInfo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.TransferInfo((float[]) objectTranslator.GetObject(L, 1, typeof (float[])), (float[]) objectTranslator.GetObject(L, 2, typeof (float[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPutCount_xlua_st_(IntPtr L)
  {
    try
    {
      int putCount = LuaCSharpBridgeUtil.GetPutCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, putCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTreeEnumToInt_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TechTreeBuffType treeEnumToInt = LuaCSharpBridgeUtil.GetTreeEnumToInt(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      int val = (int) treeEnumToInt;
      objectTranslator.PushTPSDataTechTreeBuffType(L1, (TechTreeBuffType) val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetLayer_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetLayer((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetLayer_xlua_st_(IntPtr L)
  {
    try
    {
      int layer = LuaCSharpBridgeUtil.LuaGetLayer(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, layer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowTips_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        LuaCSharpBridgeUtil.ShowTips(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        return 0;
      }
      if (num1 == 1 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
      {
        LuaCSharpBridgeUtil.ShowTips(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
      if (num1 == 2 && objectTranslator.Assignable<TipType>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        TipType val;
        objectTranslator.Get(L, 1, out val);
        int languageID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        LuaCSharpBridgeUtil.ShowTips(val, languageID);
        return 0;
      }
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<LuaCSharpBridgeUtil.BattleToastTypeEnums>(L, 2))
      {
        int languageID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        LuaCSharpBridgeUtil.BattleToastTypeEnums v;
        objectTranslator.Get<LuaCSharpBridgeUtil.BattleToastTypeEnums>(L, 2, out v);
        int toastType = (int) v;
        LuaCSharpBridgeUtil.ShowTips(languageID, (LuaCSharpBridgeUtil.BattleToastTypeEnums) toastType);
        return 0;
      }
      if (num1 == 2 && objectTranslator.Assignable<TipType>(L, 1) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
      {
        TipType val;
        objectTranslator.Get(L, 1, out val);
        string message = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        LuaCSharpBridgeUtil.ShowTips(val, message);
        return 0;
      }
      if (num1 == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<LuaCSharpBridgeUtil.BattleToastTypeEnums>(L, 2))
      {
        string message = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        LuaCSharpBridgeUtil.BattleToastTypeEnums v;
        objectTranslator.Get<LuaCSharpBridgeUtil.BattleToastTypeEnums>(L, 2, out v);
        int toastType = (int) v;
        LuaCSharpBridgeUtil.ShowTips(message, (LuaCSharpBridgeUtil.BattleToastTypeEnums) toastType);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<TipType>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action>(L, 5))
      {
        int languageID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TipType val;
        objectTranslator.Get(L, 3, out val);
        Action action1 = objectTranslator.GetDelegate<Action>(L, 4);
        Action action2 = objectTranslator.GetDelegate<Action>(L, 5);
        int num2 = flag ? 1 : 0;
        int num3 = (int) val;
        Action confirmCallBack = action1;
        Action cancelCallBack = action2;
        LuaCSharpBridgeUtil.ShowTips(languageID, num2 != 0, (TipType) num3, confirmCallBack, cancelCallBack);
        return 0;
      }
      if (num1 == 5)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_23;
        }
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<TipType>(L, 3))
          {
            if (objectTranslator.Assignable<Action>(L, 4))
            {
              if (objectTranslator.Assignable<Action>(L, 5))
              {
                string message = XLua.LuaDLL.Lua.lua_tostring(L, 1);
                bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
                TipType val;
                objectTranslator.Get(L, 3, out val);
                Action action3 = objectTranslator.GetDelegate<Action>(L, 4);
                Action action4 = objectTranslator.GetDelegate<Action>(L, 5);
                int num4 = flag ? 1 : 0;
                int num5 = (int) val;
                Action confirmCallBack = action3;
                Action cancelCallBack = action4;
                LuaCSharpBridgeUtil.ShowTips(message, num4 != 0, (TipType) num5, confirmCallBack, cancelCallBack);
                return 0;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_23:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.ShowTips!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchShowExpRateEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DispatchShowExpRateEvent(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CSharpLog_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CSharpLog(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CSharpLogError_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CSharpLogError(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWindowNameByID_xlua_st_(IntPtr L)
  {
    try
    {
      string winName;
      bool windowNameById = LuaCSharpBridgeUtil.GetWindowNameByID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), out winName);
      XLua.LuaDLL.Lua.lua_pushboolean(L, windowNameById);
      XLua.LuaDLL.Lua.lua_pushstring(L, winName);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSht_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EERowData sht = LuaCSharpBridgeUtil.GetSht(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (System.Type) objectTranslator.GetObject(L, 2, typeof (System.Type)));
      objectTranslator.Push(L, (object) sht);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShtList_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<EERowData> shtList = LuaCSharpBridgeUtil.GetShtList((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)));
      objectTranslator.Push(L, (object) shtList);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CompareCommonAccShtTypeIsSame_xlua_st_(IntPtr L)
  {
    try
    {
      CommonAccessoryType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      int commonAccShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      bool stackPos = LuaCSharpBridgeUtil.CompareCommonAccShtTypeIsSame(val, commonAccShtID);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMediaPlayerPath_xlua_st_(IntPtr L)
  {
    try
    {
      string mediaPlayerPath = LuaCSharpBridgeUtil.GetMediaPlayerPath(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, mediaPlayerPath);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetResPathByID_xlua_st_(IntPtr L)
  {
    try
    {
      string resPathById = LuaCSharpBridgeUtil.GetResPathByID(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, resPathById);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFrameworkComponent_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameFrameworkComponent frameworkComponent = LuaCSharpBridgeUtil.GetFrameworkComponent(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      GameFrameworkComponent o = frameworkComponent;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CanLuaDebug_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.CanLuaDebug();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLuaDebug_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetLuaDebug(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddCameraToCtrlCameraStack_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        LuaCSharpBridgeUtil.AddCameraToCtrlCameraStack(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_7;
        }
        LuaCSharpBridgeUtil.AddCameraToCtrlCameraStack(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_7:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.AddCameraToCtrlCameraStack!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RmvCameraToCtrlCameraStack_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RmvCameraToCtrlCameraStack(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StringToBytes_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ByteString bytes = LuaCSharpBridgeUtil.StringToBytes(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      ByteString o = bytes;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BytesToString_xlua_st_(IntPtr L)
  {
    try
    {
      string str = LuaCSharpBridgeUtil.BytesToString((ByteString) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (ByteString)));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeCharacterWeapon_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = LuaCSharpBridgeUtil.ChangeCharacterWeapon((Transform) objectTranslator.GetObject(L, 1, typeof (Transform)), XLua.LuaDLL.Lua.xlua_tointeger(L, 2), objectTranslator.GetDelegate<Action<Transform>>(L, 3));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeCharacterAccessory_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = LuaCSharpBridgeUtil.ChangeCharacterAccessory((Transform) objectTranslator.GetObject(L, 1, typeof (Transform)), XLua.LuaDLL.Lua.xlua_tointeger(L, 2), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), XLua.LuaDLL.Lua.xlua_tointeger(L, 4), objectTranslator.GetDelegate<Action<Transform>>(L, 5));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeSceneCharacterAccessory_xlua_st_(IntPtr L)
  {
    try
    {
      int seqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int skinID = num1;
      int areaID = num2;
      int accessoryShtID = num3;
      LuaCSharpBridgeUtil.ChangeSceneCharacterAccessory(seqID, skinID, areaID, accessoryShtID);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DissolveCharacter_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DissolveCharacter((Transform) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Transform)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddWeaponEffect_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<Transform>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        Transform weaponTrans = (Transform) objectTranslator.GetObject(L, 1, typeof (Transform));
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        int weaponShtID = num2;
        Action sucessCbFun = action;
        LuaCSharpBridgeUtil.AddWeaponEffect(weaponTrans, weaponShtID, sucessCbFun);
        return 0;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<Transform>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            LuaCSharpBridgeUtil.AddWeaponEffect((Transform) objectTranslator.GetObject(L, 1, typeof (Transform)), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.AddWeaponEffect!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchFramePreviewColor_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject roleObj = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
      AccessoryType val;
      objectTranslator.Get(L, 2, out val);
      int suitID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int seqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      FrameColorData[] colorDataList = (FrameColorData[]) objectTranslator.GetObject(L, 5, typeof (FrameColorData[]));
      LuaCSharpBridgeUtil.DispatchFramePreviewColor(roleObj, val, suitID, seqID, colorDataList);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchFramePreviewAdvanceColor_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject roleObj = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
      AccessoryType val;
      objectTranslator.Get(L, 2, out val);
      int suitID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int seqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int areaID = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
      int itemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
      LuaCSharpBridgeUtil.DispatchFramePreviewAdvanceColor(roleObj, val, suitID, seqID, areaID, itemID);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchRmvAdvanceColor_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      GameObject roleObj = (GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject));
      AccessoryType val;
      objectTranslator.Get(L, 2, out val);
      int suitID = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int seqID = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int areaID = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
      LuaCSharpBridgeUtil.DispatchRmvAdvanceColor(roleObj, val, suitID, seqID, areaID);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReplaceCharacterFrame_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ReplaceCharacterFrame(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchWindowRootAdjust_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DispatchWindowRootAdjust(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOnShowCharacterID_xlua_st_(IntPtr L)
  {
    try
    {
      int onShowCharacterId = LuaCSharpBridgeUtil.GetOnShowCharacterID();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, onShowCharacterId);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUserUid_xlua_st_(IntPtr L)
  {
    try
    {
      string userUid = LuaCSharpBridgeUtil.GetUserUid();
      XLua.LuaDLL.Lua.lua_pushstring(L, userUid);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUserSecret_xlua_st_(IntPtr L)
  {
    try
    {
      string userSecret = LuaCSharpBridgeUtil.GetUserSecret();
      XLua.LuaDLL.Lua.lua_pushstring(L, userSecret);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUserName_xlua_st_(IntPtr L)
  {
    try
    {
      string userName = LuaCSharpBridgeUtil.GetUserName();
      XLua.LuaDLL.Lua.lua_pushstring(L, userName);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CameraTestMove_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CameraTestMove();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CameraTestMoveResume_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CameraTestMoveResume();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLoginSquadInfo_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetLoginSquadInfo((CharacterSquadInfoResponse) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (CharacterSquadInfoResponse)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasState_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BeUnit beUnit = (BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit));
      StateFlag v;
      objectTranslator.Get<StateFlag>(L, 2, out v);
      bool stackPos = LuaCSharpBridgeUtil.HasState(beUnit, v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetUpLvCostExp_xlua_st_(IntPtr L)
  {
    try
    {
      float upLvCostExp = LuaCSharpBridgeUtil.LuaGetUpLvCostExp(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) upLvCostExp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetModCostGold_xlua_st_(IntPtr L)
  {
    try
    {
      float modCostGold = LuaCSharpBridgeUtil.LuaGetModCostGold(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) modCostGold);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetModSellGold_xlua_st_(IntPtr L)
  {
    try
    {
      float modSellGold = LuaCSharpBridgeUtil.LuaGetModSellGold(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) modSellGold);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetModDestructed_xlua_st_(IntPtr L)
  {
    try
    {
      float modDestructed = LuaCSharpBridgeUtil.LuaGetModDestructed(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) modDestructed);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetFrameRCost_xlua_st_(IntPtr L)
  {
    try
    {
      float frameRcost = LuaCSharpBridgeUtil.LuaGetFrameRCost((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) frameRcost);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetBuildVipSpeed_xlua_st_(IntPtr L)
  {
    try
    {
      int buildVipSpeed = LuaCSharpBridgeUtil.LuaGetBuildVipSpeed((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, buildVipSpeed);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetRecoil_xlua_st_(IntPtr L)
  {
    try
    {
      double vertRecoil = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      double vertRecoilFix = (double) num1;
      double horiRecoil = (double) num2;
      double horiRecoilFix = (double) num3;
      float recoil = LuaCSharpBridgeUtil.LuaGetRecoil((float) vertRecoil, (float) vertRecoilFix, (float) horiRecoil, (float) horiRecoilFix);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) recoil);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetCrosshairRangeShow_xlua_st_(IntPtr L)
  {
    try
    {
      float crosshairRangeShow = LuaCSharpBridgeUtil.LuaGetCrosshairRangeShow((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) crosshairRangeShow);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetElementWeaponDmgShow_xlua_st_(IntPtr L)
  {
    try
    {
      double val0 = XLua.LuaDLL.Lua.lua_tonumber(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 5);
      float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
      float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 7);
      float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 8);
      float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 9);
      float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 10);
      float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 11);
      double val1 = (double) num1;
      double val2 = (double) num2;
      double val3 = (double) num3;
      double val4 = (double) num4;
      double val5 = (double) num5;
      double val6 = (double) num6;
      double val7 = (double) num7;
      double val8 = (double) num8;
      double val9 = (double) num9;
      double val10 = (double) num10;
      float elementWeaponDmgShow = LuaCSharpBridgeUtil.LuaGetElementWeaponDmgShow((float) val0, (float) val1, (float) val2, (float) val3, (float) val4, (float) val5, (float) val6, (float) val7, (float) val8, (float) val9, (float) val10);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) elementWeaponDmgShow);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetModPoint_xlua_st_(IntPtr L)
  {
    try
    {
      float modPoint = LuaCSharpBridgeUtil.LuaGetModPoint(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) modPoint);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetActivityRewardsFormula_xlua_st_(IntPtr L)
  {
    try
    {
      int baseVal = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
      int growthVal = num1;
      int playerLevel = num2;
      int stageIndex = num3;
      int activityRewardsFormula = LuaCSharpBridgeUtil.LuaGetActivityRewardsFormula(baseVal, growthVal, playerLevel, stageIndex);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, activityRewardsFormula);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetWeaponBaseAttr_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int weaponShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      int attrType = (int) val;
      float weaponBaseAttr = LuaCSharpBridgeUtil.LuaGetWeaponBaseAttr(weaponShtID, (AttributeType) attrType);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) weaponBaseAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetFrameBaseAttr_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int frameShtID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      int attrType = (int) val;
      float frameBaseAttr = LuaCSharpBridgeUtil.LuaGetFrameBaseAttr(frameShtID, (AttributeType) attrType);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) frameBaseAttr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlayDialogue_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.LuaPlayDialogue(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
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
      bool stackPos = LuaCSharpBridgeUtil.IsMaskKeywordOperate(val1, val2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordSetData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> keywordSetData = LuaCSharpBridgeUtil.GetKeywordSetData(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> o = keywordSetData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordOriginalSetData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> keywordOriginalSetData = LuaCSharpBridgeUtil.GetKeywordOriginalSetData(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      IntPtr L1 = L;
      Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> o = keywordOriginalSetData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetKeywordData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int selectIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData>);
      Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData> setData = (Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData>) objectTranslator.GetObject(L1, 2, type);
      float w = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float h = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      LuaCSharpBridgeUtil.SetKeywordData(selectIndex, setData, w, h);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordNames_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<KeywordBtnType, string> keywordNames = LuaCSharpBridgeUtil.GetKeywordNames();
      IntPtr L1 = L;
      Dictionary<KeywordBtnType, string> o = keywordNames;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordUIRootSize_xlua_st_(IntPtr L)
  {
    try
    {
      int w;
      int h;
      bool keywordUiRootSize = LuaCSharpBridgeUtil.GetKeywordUIRootSize(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), out w, out h);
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
  private static int _m_KeywordIsShowByShowMode_xlua_st_(IntPtr L)
  {
    try
    {
      KeywordBtnType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      bool isOnline = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
      bool stackPos = LuaCSharpBridgeUtil.KeywordIsShowByShowMode(val, isOnline);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetKeywordSelectIndex_xlua_st_(IntPtr L)
  {
    try
    {
      int keywordSelectIndex = LuaCSharpBridgeUtil.GetKeywordSelectIndex();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, keywordSelectIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetKeywordSelectIndex_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetKeywordSelectIndex(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CanShowKeywordUI_xlua_st_(IntPtr L)
  {
    try
    {
      KeywordBtnType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      bool stackPos = LuaCSharpBridgeUtil.CanShowKeywordUI(val);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ScreenPointToUICanvasLocalPos_xlua_st_(IntPtr L)
  {
    try
    {
      float finalX;
      float finalY;
      bool uiCanvasLocalPos = LuaCSharpBridgeUtil.ScreenPointToUICanvasLocalPos((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), out finalX, out finalY);
      XLua.LuaDLL.Lua.lua_pushboolean(L, uiCanvasLocalPos);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) finalX);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) finalY);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_KeywordPosFromSettingToUI_xlua_st_(IntPtr L)
  {
    try
    {
      float finalX;
      float finalY;
      LuaCSharpBridgeUtil.KeywordPosFromSettingToUI((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), out finalX, out finalY);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) finalX);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) finalY);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_KeywordPosFromUIToSetting_xlua_st_(IntPtr L)
  {
    try
    {
      float finalX;
      float finalY;
      LuaCSharpBridgeUtil.KeywordPosFromUIToSetting((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2), out finalX, out finalY);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) finalX);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) finalY);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCompositeElementSource_xlua_st_(IntPtr L)
  {
    try
    {
      int weaponID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      int compositeEl = num1;
      double attrNum = (double) num2;
      int num3;
      ref int local1 = ref num3;
      int num4;
      ref int local2 = ref num4;
      bool compositeElementSource = LuaCSharpBridgeUtil.GetCompositeElementSource(weaponID, compositeEl, (float) attrNum, out local1, out local2);
      XLua.LuaDLL.Lua.lua_pushboolean(L, compositeElementSource);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
      return 3;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AttrIsCompositeElement_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.AttrIsCompositeElement(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetbatteryLevel_xlua_st_(IntPtr L)
  {
    try
    {
      float stackPos = LuaCSharpBridgeUtil.GetbatteryLevel();
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaEnterGame_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaEnterGame();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaStartUpSDK_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaStartUpSDK(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetPlatformIsEditor_xlua_st_(IntPtr L)
  {
    try
    {
      bool platformIsEditor = LuaCSharpBridgeUtil.LuaGetPlatformIsEditor();
      XLua.LuaDLL.Lua.lua_pushboolean(L, platformIsEditor);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EncodeQrImage_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string content = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int width = num1;
      int height = num2;
      Texture2D texture2D = LuaCSharpBridgeUtil.EncodeQrImage(content, width, height);
      IntPtr L1 = L;
      Texture2D o = texture2D;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetImageMaterial_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Image img = (Image) objectTranslator.GetObject(L, 1, typeof (Image));
      Texture2D texture2D = (Texture2D) objectTranslator.GetObject(L, 2, typeof (Texture2D));
      bool stackPos = LuaCSharpBridgeUtil.SetImageMaterial(ref img, texture2D);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      objectTranslator.Push(L, (object) img);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdateWebView_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Task o = LuaCSharpBridgeUtil.UpdateWebView((GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject)), XLua.LuaDLL.Lua.lua_tostring(L, 2), objectTranslator.GetDelegate<Action>(L, 3));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeInputSign_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeInputSign(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearWebView_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ClearWebView((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshWebView_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RefreshWebView((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GoForwardWebView_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GoForwardWebView((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GoBackWebView_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GoBackWebView((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallAndroidPay_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string data = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      PaymentChannelType v;
      objectTranslator.Get<PaymentChannelType>(L, 2, out v);
      int type = (int) v;
      LuaCSharpBridgeUtil.CallAndroidPay(data, (PaymentChannelType) type);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsWeChatInstalled_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsWeChatInstalled();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsAlipayInstalled_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsAlipayInstalled();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FinishIOSPay_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.FinishIOSPay(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalIOSPay_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.CalIOSPay(XLua.LuaDLL.Lua.lua_tostring(L, 1), objectTranslator.GetDelegate<Action<string>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetPlatformIsIOS_xlua_st_(IntPtr L)
  {
    try
    {
      bool platformIsIos = LuaCSharpBridgeUtil.LuaGetPlatformIsIOS();
      XLua.LuaDLL.Lua.lua_pushboolean(L, platformIsIos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetPlatformIsPC_xlua_st_(IntPtr L)
  {
    try
    {
      bool platformIsPc = LuaCSharpBridgeUtil.LuaGetPlatformIsPC();
      XLua.LuaDLL.Lua.lua_pushboolean(L, platformIsPc);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UsePcWindowAsset_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.UsePcWindowAsset(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UsePcAsset_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.UsePcAsset();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetPlatform_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      RuntimePlatform platform = LuaCSharpBridgeUtil.LuaGetPlatform();
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (Enum) platform;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCallSdkLogin_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCallSdkLogin();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetSDKToken_xlua_st_(IntPtr L)
  {
    try
    {
      string sdkToken = LuaCSharpBridgeUtil.LuaGetSDKToken();
      XLua.LuaDLL.Lua.lua_pushstring(L, sdkToken);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPlayerName_xlua_st_(IntPtr L)
  {
    try
    {
      string playerName = LuaCSharpBridgeUtil.GetPlayerName();
      XLua.LuaDLL.Lua.lua_pushstring(L, playerName);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SdkHasPay_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.SdkHasPay();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallSdkPay_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string shopId = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      Action<bool, int> action = objectTranslator.GetDelegate<Action<bool, int>>(L, 3);
      string outOrderNo = str;
      Action<bool, int> callBack = action;
      LuaCSharpBridgeUtil.CallSdkPay(shopId, outOrderNo, callBack);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallSdkPayUrl_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string shopId = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      string str3 = XLua.LuaDLL.Lua.lua_tostring(L, 4);
      Action<bool, int> action = objectTranslator.GetDelegate<Action<bool, int>>(L, 5);
      string outOrderNo = str1;
      string url = str2;
      string signature = str3;
      Action<bool, int> callBack = action;
      LuaCSharpBridgeUtil.CallSdkPayUrl(shopId, outOrderNo, url, signature, callBack);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CallObtainOwnedPurchases_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.CallObtainOwnedPurchases();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReportOrderComplete_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ReportOrderComplete(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetTapAgeRange_xlua_st_(IntPtr L)
  {
    try
    {
      int tapAgeRange = LuaCSharpBridgeUtil.LuaGetTapAgeRange();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, tapAgeRange);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckPaymentLimit_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.CheckPaymentLimit(XLua.LuaDLL.Lua.lua_toint64(L, 1), objectTranslator.GetDelegate<Action<bool>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SubmitPayment_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SubmitPayment(XLua.LuaDLL.Lua.lua_toint64(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReportUserGameInfo_xlua_st_(IntPtr L)
  {
    try
    {
      string id = XLua.LuaDLL.Lua.lua_tostring(L, 1);
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      int num = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 4);
      string name = str1;
      int level = num;
      string jsonData = str2;
      LuaCSharpBridgeUtil.ReportUserGameInfo(id, name, level, jsonData);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTapCacheRangeIndex_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetTapCacheRangeIndex();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClientPlatformInfo_xlua_st_(IntPtr L)
  {
    try
    {
      int clientPlatformInfo = LuaCSharpBridgeUtil.GetClientPlatformInfo();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, clientPlatformInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDeviceInfo_xlua_st_(IntPtr L)
  {
    try
    {
      string deviceInfo = LuaCSharpBridgeUtil.GetDeviceInfo();
      XLua.LuaDLL.Lua.lua_pushstring(L, deviceInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInstallChannelInfo_xlua_st_(IntPtr L)
  {
    try
    {
      string installChannelInfo = LuaCSharpBridgeUtil.GetInstallChannelInfo();
      XLua.LuaDLL.Lua.lua_pushstring(L, installChannelInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LBTest_xlua_st_(IntPtr L)
  {
    try
    {
      string str = LuaCSharpBridgeUtil.LBTest();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClientDeviceInfo_xlua_st_(IntPtr L)
  {
    try
    {
      string clientDeviceInfo = LuaCSharpBridgeUtil.GetClientDeviceInfo();
      XLua.LuaDLL.Lua.lua_pushstring(L, clientDeviceInfo);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetClientIdentifier_xlua_st_(IntPtr L)
  {
    try
    {
      string clientIdentifier = LuaCSharpBridgeUtil.GetClientIdentifier();
      XLua.LuaDLL.Lua.lua_pushstring(L, clientIdentifier);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSDKOaid_xlua_st_(IntPtr L)
  {
    try
    {
      string sdkOaid = LuaCSharpBridgeUtil.GetSDKOaid();
      XLua.LuaDLL.Lua.lua_pushstring(L, sdkOaid);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSDKTrack_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetSDKTrack(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSDKLog_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetSDKLog(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetUserData_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetUserData(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetUserData_xlua_st_(IntPtr L)
  {
    try
    {
      string userData = LuaCSharpBridgeUtil.LuaGetUserData(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, userData);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSaveRecord_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string recordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        string key = str;
        int num3 = num2;
        LuaCSharpBridgeUtil.LuaSaveRecord(recordName, key, num3);
        return 0;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        string recordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        string key = str1;
        string str3 = str2;
        LuaCSharpBridgeUtil.LuaSaveRecord(recordName, key, str3);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaSaveRecord!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetRecord_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && (XLua.LuaDLL.Lua.lua_isnil(L, 1) || XLua.LuaDLL.Lua.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (XLua.LuaDLL.Lua.lua_isnil(L, 2) || XLua.LuaDLL.Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        string recordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        string key = str;
        int num3 = num2;
        int record = LuaCSharpBridgeUtil.LuaGetRecord(recordName, key, num3);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, record);
        return 1;
      }
      if (num1 == 3)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 3))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 3) != LuaTypes.LUA_TSTRING)
            goto label_11;
        }
        string recordName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
        string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        string key = str1;
        string str3 = str2;
        string record = LuaCSharpBridgeUtil.LuaGetRecord(recordName, key, str3);
        XLua.LuaDLL.Lua.lua_pushstring(L, record);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_11:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaGetRecord!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaScreenPointToWorld_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Camera camera = (Camera) objectTranslator.GetObject(L, 1, typeof (Camera));
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      Vector3 world = LuaCSharpBridgeUtil.LuaScreenPointToWorld(camera, val);
      objectTranslator.PushUnityEngineVector3(L, world);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaWorldPosToScreen_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 val;
      objectTranslator.Get(L, 1, out val);
      Vector2 screen = LuaCSharpBridgeUtil.LuaWorldPosToScreen(val);
      objectTranslator.PushUnityEngineVector2(L, screen);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetMainCameraState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetMainCameraState(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetMainCameraState_xlua_st_(IntPtr L)
  {
    try
    {
      bool mainCameraState = LuaCSharpBridgeUtil.GetMainCameraState();
      XLua.LuaDLL.Lua.lua_pushboolean(L, mainCameraState);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetBuglyUid_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetBuglyUid();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveSetting_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SaveSetting();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCallIllegalWordFilter_xlua_st_(IntPtr L)
  {
    try
    {
      string str = LuaCSharpBridgeUtil.LuaCallIllegalWordFilter(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCallIllegalWordsExist_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.LuaCallIllegalWordsExist(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlayVoice_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        LuaCSharpBridgeUtil.LuaPlayVoice(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        LuaCSharpBridgeUtil.LuaPlayVoice(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 1))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 1) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        LuaCSharpBridgeUtil.LuaPlayVoice(XLua.LuaDLL.Lua.lua_tostring(L, 1));
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaPlayVoice!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopVoiceByEventName_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StopVoiceByEventName(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayIndexVoice_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.PlayIndexVoice(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlayBeUnitVoice_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<GameObject>(L, 4) && objectTranslator.Assignable<AudioCtrl.EventCallback>(L, 5) && objectTranslator.Assignable<Action<string>>(L, 6))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        GameObject gameObject1 = (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject));
        AudioCtrl.EventCallback eventCallback = objectTranslator.GetDelegate<AudioCtrl.EventCallback>(L, 5);
        Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 6);
        int beUnitID = num2;
        int StateValue = num3;
        GameObject gameObject2 = gameObject1;
        AudioCtrl.EventCallback cb = eventCallback;
        Action<string> eventNameCbFun = action;
        LuaCSharpBridgeUtil.LuaPlayBeUnitVoice(resID, beUnitID, StateValue, gameObject2, cb, eventNameCbFun);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<GameObject>(L, 4) && objectTranslator.Assignable<AudioCtrl.EventCallback>(L, 5))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        GameObject gameObject3 = (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject));
        AudioCtrl.EventCallback eventCallback = objectTranslator.GetDelegate<AudioCtrl.EventCallback>(L, 5);
        int beUnitID = num4;
        int StateValue = num5;
        GameObject gameObject4 = gameObject3;
        AudioCtrl.EventCallback cb = eventCallback;
        LuaCSharpBridgeUtil.LuaPlayBeUnitVoice(resID, beUnitID, StateValue, gameObject4, cb);
        return 0;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<GameObject>(L, 4))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num7 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        GameObject gameObject5 = (GameObject) objectTranslator.GetObject(L, 4, typeof (GameObject));
        int beUnitID = num6;
        int StateValue = num7;
        GameObject gameObject6 = gameObject5;
        LuaCSharpBridgeUtil.LuaPlayBeUnitVoice(resID, beUnitID, StateValue, gameObject6);
        return 0;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
              int num8 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int num9 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int beUnitID = num8;
              int StateValue = num9;
              LuaCSharpBridgeUtil.LuaPlayBeUnitVoice(resID, beUnitID, StateValue);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaPlayBeUnitVoice!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlayFrameVoice_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 9 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<VoicePlayType>(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8) && objectTranslator.Assignable<Action<int>>(L, 9))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        VoicePlayType val;
        objectTranslator.Get(L, 7, out val);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 8);
        Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 9);
        int beUnitID = num2;
        int frameShtID = num3;
        int index = num4;
        int suitOrder = num5;
        int num7 = flag ? 1 : 0;
        int num8 = (int) val;
        int itemIndex = num6;
        Action<int> callBack = action;
        LuaCSharpBridgeUtil.LuaPlayFrameVoice(resID, beUnitID, frameShtID, index, suitOrder, num7 != 0, (VoicePlayType) num8, itemIndex, callBack);
        return 0;
      }
      if (num1 == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<VoicePlayType>(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num9 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num10 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num11 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int num12 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        VoicePlayType val;
        objectTranslator.Get(L, 7, out val);
        int num13 = XLua.LuaDLL.Lua.xlua_tointeger(L, 8);
        int beUnitID = num9;
        int frameShtID = num10;
        int index = num11;
        int suitOrder = num12;
        int num14 = flag ? 1 : 0;
        int num15 = (int) val;
        int itemIndex = num13;
        LuaCSharpBridgeUtil.LuaPlayFrameVoice(resID, beUnitID, frameShtID, index, suitOrder, num14 != 0, (VoicePlayType) num15, itemIndex);
        return 0;
      }
      if (num1 == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6) && objectTranslator.Assignable<VoicePlayType>(L, 7))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num16 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num17 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num18 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int num19 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
        VoicePlayType val;
        objectTranslator.Get(L, 7, out val);
        int beUnitID = num16;
        int frameShtID = num17;
        int index = num18;
        int suitOrder = num19;
        int num20 = flag ? 1 : 0;
        int num21 = (int) val;
        LuaCSharpBridgeUtil.LuaPlayFrameVoice(resID, beUnitID, frameShtID, index, suitOrder, num20 != 0, (VoicePlayType) num21);
        return 0;
      }
      if (num1 == 6)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
                {
                  if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 6))
                  {
                    int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
                    int num22 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                    int num23 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                    int num24 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                    int num25 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                    bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 6);
                    int beUnitID = num22;
                    int frameShtID = num23;
                    int index = num24;
                    int suitOrder = num25;
                    int num26 = flag ? 1 : 0;
                    LuaCSharpBridgeUtil.LuaPlayFrameVoice(resID, beUnitID, frameShtID, index, suitOrder, num26 != 0);
                    return 0;
                  }
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaPlayFrameVoice!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayUICharacterVoice_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<GameObject>(L, 5) && objectTranslator.Assignable<AudioCtrl.EventCallback>(L, 6) && objectTranslator.Assignable<Action<string>>(L, 7))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        GameObject gameObject1 = (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject));
        AudioCtrl.EventCallback eventCallback = objectTranslator.GetDelegate<AudioCtrl.EventCallback>(L, 6);
        Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 7);
        int beUnitID = num2;
        int frameID = num3;
        int suitOrder = num4;
        GameObject gameObject2 = gameObject1;
        AudioCtrl.EventCallback cb = eventCallback;
        Action<string> eventNameCbFun = action;
        LuaCSharpBridgeUtil.PlayUICharacterVoice(resID, beUnitID, frameID, suitOrder, gameObject2, cb, eventNameCbFun);
        return 0;
      }
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<GameObject>(L, 5) && objectTranslator.Assignable<AudioCtrl.EventCallback>(L, 6))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num7 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        GameObject gameObject3 = (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject));
        AudioCtrl.EventCallback eventCallback = objectTranslator.GetDelegate<AudioCtrl.EventCallback>(L, 6);
        int beUnitID = num5;
        int frameID = num6;
        int suitOrder = num7;
        GameObject gameObject4 = gameObject3;
        AudioCtrl.EventCallback cb = eventCallback;
        LuaCSharpBridgeUtil.PlayUICharacterVoice(resID, beUnitID, frameID, suitOrder, gameObject4, cb);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<GameObject>(L, 5))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num8 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num9 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num10 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        GameObject gameObject5 = (GameObject) objectTranslator.GetObject(L, 5, typeof (GameObject));
        int beUnitID = num8;
        int frameID = num9;
        int suitOrder = num10;
        GameObject gameObject6 = gameObject5;
        LuaCSharpBridgeUtil.PlayUICharacterVoice(resID, beUnitID, frameID, suitOrder, gameObject6);
        return 0;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num11 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num12 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num13 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
        int beUnitID = num11;
        int frameID = num12;
        int suitOrder = num13;
        LuaCSharpBridgeUtil.PlayUICharacterVoice(resID, beUnitID, frameID, suitOrder);
        return 0;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        int num14 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num15 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int beUnitID = num14;
        int frameID = num15;
        LuaCSharpBridgeUtil.PlayUICharacterVoice(resID, beUnitID, frameID);
        return 0;
      }
      if (num1 == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            LuaCSharpBridgeUtil.PlayUICharacterVoice(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.PlayUICharacterVoice!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopUICharacterVoice_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StopUICharacterVoice();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_StopUICharacterVoice2_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.StopUICharacterVoice2();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayBGM_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.PlayBGM(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlayLPF_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaPlayLPF();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaStopLPF_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaStopLPF();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetLowPassFilter_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetLowPassFilter();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaResetLowPassFilter_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaResetLowPassFilter();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LoadModelBank_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LoadModelBank(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnLoadModelBank_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UnLoadModelBank((List<string>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<string>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlayAMB_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaPlayAMB(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaResetAMB_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaResetAMB();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DispatchShowWindowEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DispatchShowWindowEvent(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitLayerManager_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.InitLayerManager((Transform) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Transform)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TriggerWindowAnimEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TriggerWindowAnimEvent(XLua.LuaDLL.Lua.lua_toboolean(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetChatAsset_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.GetChatAsset(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<ChatShortcutAsset>>(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaRegexIllegalCharacter_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.LuaRegexIllegalCharacter(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsValidPhoneNumber_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsValidPhoneNumber(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsValidPassword_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsValidPassword(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsValidIDNumber_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsValidIDNumber(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsValidHexColor_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsValidHexColor(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCopyText_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCopyText(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetExamUIState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetExamUIState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetExamUIState_xlua_st_(IntPtr L)
  {
    try
    {
      bool examUiState = LuaCSharpBridgeUtil.LuaGetExamUIState();
      XLua.LuaDLL.Lua.lua_pushboolean(L, examUiState);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetIPType_xlua_st_(IntPtr L)
  {
    try
    {
      int ipType = LuaCSharpBridgeUtil.LuaGetIPType();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, ipType);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetChannelType_xlua_st_(IntPtr L)
  {
    try
    {
      int channelType = LuaCSharpBridgeUtil.LuaGetChannelType();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, channelType);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsTapTapPC_xlua_st_(IntPtr L)
  {
    try
    {
      bool isTapTapPc = LuaCSharpBridgeUtil.GetIsTapTapPC();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isTapTapPc);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetLoginChannel_xlua_st_(IntPtr L)
  {
    try
    {
      int loginChannel = LuaCSharpBridgeUtil.LuaGetLoginChannel();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, loginChannel);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetLoginChannelType_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetLoginChannelType(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLoginTypes_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> loginTypes = LuaCSharpBridgeUtil.GetLoginTypes();
      IntPtr L1 = L;
      List<int> o = loginTypes;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetChannelStr_xlua_st_(IntPtr L)
  {
    try
    {
      string channelStr = LuaCSharpBridgeUtil.GetChannelStr();
      XLua.LuaDLL.Lua.lua_pushstring(L, channelStr);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetAgeRange_xlua_st_(IntPtr L)
  {
    try
    {
      string ageRange = LuaCSharpBridgeUtil.GetAgeRange();
      XLua.LuaDLL.Lua.lua_pushstring(L, ageRange);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsShieldOfficialTo_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsShieldOfficialTo();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaCallOpenURL_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaCallOpenURL(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CheckCanSetting_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.CheckCanSetting();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CloseOverlayUI_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.CloseOverlayUI();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsGameOver_xlua_st_(IntPtr L)
  {
    try
    {
      bool isGameOver = LuaCSharpBridgeUtil.GetIsGameOver();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isGameOver);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSelectCharacterList_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetSelectCharacterList((int[]) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (int[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryParseHtmlString_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Color htmlString = LuaCSharpBridgeUtil.TryParseHtmlString(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      Color val = htmlString;
      objectTranslator.PushUnityEngineColor(L1, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToHtmlStringRGB_xlua_st_(IntPtr L)
  {
    try
    {
      Color val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      string htmlStringRgb = LuaCSharpBridgeUtil.ToHtmlStringRGB(val);
      XLua.LuaDLL.Lua.lua_pushstring(L, htmlStringRgb);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetAtanAngle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Vector3 val1;
        objectTranslator.Get(L, 1, out val1);
        Vector3 val2;
        objectTranslator.Get(L, 2, out val2);
        float offsetAngle = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Quaternion atanAngle = LuaCSharpBridgeUtil.LuaGetAtanAngle(val1, val2, offsetAngle);
        objectTranslator.PushUnityEngineQuaternion(L, atanAngle);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<Vector3>(L, 1))
        {
          if (objectTranslator.Assignable<Vector3>(L, 2))
          {
            Vector3 val3;
            objectTranslator.Get(L, 1, out val3);
            Vector3 val4;
            objectTranslator.Get(L, 2, out val4);
            Quaternion atanAngle = LuaCSharpBridgeUtil.LuaGetAtanAngle(val3, val4);
            objectTranslator.PushUnityEngineQuaternion(L, atanAngle);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaGetAtanAngle!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterUISystem_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.EnterUISystem(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MoveToBeUnit_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<BeUnit>(L, 1) && objectTranslator.Assignable<Action>(L, 2))
      {
        LuaCSharpBridgeUtil.MoveToBeUnit((BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit)), objectTranslator.GetDelegate<Action>(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<BeUnit>(L, 1))
        {
          LuaCSharpBridgeUtil.MoveToBeUnit((BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit)));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.MoveToBeUnit!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshInteractionState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RefreshInteractionState((RepeatedField<Protos.InteractionState>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (RepeatedField<Protos.InteractionState>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInteractionListByLevel_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<LevelSht>(L, 1))
      {
        List<int> interactionListByLevel = LuaCSharpBridgeUtil.GetInteractionListByLevel((LevelSht) objectTranslator.GetObject(L, 1, typeof (LevelSht)));
        objectTranslator.Push(L, (object) interactionListByLevel);
        return 1;
      }
      if (num == 0)
      {
        List<int> interactionListByLevel = LuaCSharpBridgeUtil.GetInteractionListByLevel();
        objectTranslator.Push(L, (object) interactionListByLevel);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.GetInteractionListByLevel!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TryGetNearestTpUnit_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      EntityUnit entityUnit;
      bool nearestTpUnit = LuaCSharpBridgeUtil.TryGetNearestTpUnit((BeUnit) objectTranslator.GetObject(L, 1, typeof (BeUnit)), out entityUnit);
      XLua.LuaDLL.Lua.lua_pushboolean(L, nearestTpUnit);
      objectTranslator.Push(L, (object) entityUnit);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetInteractionLockState_xlua_st_(IntPtr L)
  {
    try
    {
      bool interactionLockState = LuaCSharpBridgeUtil.GetInteractionLockState(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, interactionLockState);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetObjectLayerToUIObject3D_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetObjectLayerToUIObject3D((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRewardChestEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetRewardChestEvent(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OpenRewardChestEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.OpenRewardChestEvent();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeRewardChestEvent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeRewardChestEvent((ItemSht) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (ItemSht)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUIIgnoreLayer_xlua_st_(IntPtr L)
  {
    try
    {
      int uiIgnoreLayer = LuaCSharpBridgeUtil.GetUIIgnoreLayer();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, uiIgnoreLayer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUIShowLayer_xlua_st_(IntPtr L)
  {
    try
    {
      int uiShowLayer = LuaCSharpBridgeUtil.GetUIShowLayer();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, uiShowLayer);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Get3DUIShowLayer_xlua_st_(IntPtr L)
  {
    try
    {
      int num = LuaCSharpBridgeUtil.Get3DUIShowLayer();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetShowDropWorldPoolSht_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      long refreshTime;
      List<int> dropWorldPoolSht = LuaCSharpBridgeUtil.LuaGetShowDropWorldPoolSht(out refreshTime);
      IntPtr L1 = L;
      List<int> o = dropWorldPoolSht;
      objectTranslator.Push(L1, (object) o);
      XLua.LuaDLL.Lua.lua_pushint64(L, refreshTime);
      return 2;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLevelSelectRecord_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetLevelSelectRecord(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCityDifficultyIndexToLocal_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetCityDifficultyIndexToLocal(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCityDifficultyIndex_xlua_st_(IntPtr L)
  {
    try
    {
      int cityDifficultyIndex = LuaCSharpBridgeUtil.GetCityDifficultyIndex();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, cityDifficultyIndex);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayMedia_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.PlayMedia(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GettWifiSignalStrength_xlua_st_(IntPtr L)
  {
    try
    {
      int num = LuaCSharpBridgeUtil.GettWifiSignalStrength();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSlotMachineMaxPlayTimes_xlua_st_(IntPtr L)
  {
    try
    {
      int machineMaxPlayTimes = LuaCSharpBridgeUtil.GetSlotMachineMaxPlayTimes();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, machineMaxPlayTimes);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaLoadAnimatorController_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (Animator);
      Animator animator = (Animator) objectTranslator.GetObject(L1, 2, type);
      LuaCSharpBridgeUtil.LuaLoadAnimatorController(resID, animator);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaUnloadAnimatorController_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaUnloadAnimatorController();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaResetScrollRectZoom_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaResetScrollRectZoom((UIScrollRectZoom) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIScrollRectZoom)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaAddLineConnector_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.LuaAddLineConnector((UILineConnector) objectTranslator.GetObject(L, 1, typeof (UILineConnector)), (RectTransform[]) objectTranslator.GetObject(L, 2, typeof (RectTransform[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSendGameRecord_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Dictionary<string, int>>(L, 1) && objectTranslator.Assignable<Dictionary<int, int>>(L, 2))
      {
        LuaCSharpBridgeUtil.LuaSendGameRecord((Dictionary<string, int>) objectTranslator.GetObject(L, 1, typeof (Dictionary<string, int>)), (Dictionary<int, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, int>)));
        return 0;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<Dictionary<string, int>>(L, 1))
        {
          LuaCSharpBridgeUtil.LuaSendGameRecord((Dictionary<string, int>) objectTranslator.GetObject(L, 1, typeof (Dictionary<string, int>)));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaSendGameRecord!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetCityGlobalVolumeState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetCityGlobalVolumeState(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRenderMachine_xlua_st_(IntPtr L)
  {
    try
    {
      RenderStateType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      LuaCSharpBridgeUtil.SetRenderMachine(val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRenderMachineToLast_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetRenderMachineToLast();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Set3DCameraStack_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        LuaCSharpBridgeUtil.Set3DCameraStack(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        return 0;
      }
      if (num == 0)
      {
        LuaCSharpBridgeUtil.Set3DCameraStack();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.Set3DCameraStack!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreateTower_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<ItemData>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<CreateBeObjectSuccessCallback>(L, 5))
      {
        int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        ItemData itemData1 = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        Quaternion val2;
        objectTranslator.Get(L, 4, out val2);
        CreateBeObjectSuccessCallback objectSuccessCallback = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 5);
        ItemData itemData2 = itemData1;
        Vector3 bornPos = val1;
        Quaternion rot = val2;
        CreateBeObjectSuccessCallback callBack = objectSuccessCallback;
        LuaCSharpBridgeUtil.CreateTower(alliedLevelID, itemData2, bornPos, rot, callBack);
        return 0;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<ItemData>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              if (objectTranslator.Assignable<Quaternion>(L, 4))
              {
                int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
                ItemData itemData3 = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
                Vector3 val3;
                objectTranslator.Get(L, 3, out val3);
                Quaternion val4;
                objectTranslator.Get(L, 4, out val4);
                ItemData itemData4 = itemData3;
                Vector3 bornPos = val3;
                Quaternion rot = val4;
                LuaCSharpBridgeUtil.CreateTower(alliedLevelID, itemData4, bornPos, rot);
                return 0;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.CreateTower!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTempBuildCount_xlua_st_(IntPtr L)
  {
    try
    {
      int tempBuildCount = LuaCSharpBridgeUtil.GetTempBuildCount((ItemData) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (ItemData)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, tempBuildCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTowerBuildData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Dictionary<ItemData, int> towerBuildData = LuaCSharpBridgeUtil.GetTowerBuildData();
      IntPtr L1 = L;
      Dictionary<ItemData, int> o = towerBuildData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WheelCreateTower_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<ItemData>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<CreateBeObjectSuccessCallback>(L, 5))
      {
        int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        ItemData itemData1 = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        Quaternion val2;
        objectTranslator.Get(L, 4, out val2);
        CreateBeObjectSuccessCallback objectSuccessCallback = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 5);
        ItemData itemData2 = itemData1;
        Vector3 bornPos = val1;
        Quaternion rot = val2;
        CreateBeObjectSuccessCallback callBack = objectSuccessCallback;
        LuaCSharpBridgeUtil.WheelCreateTower(alliedLevelID, itemData2, bornPos, rot, callBack);
        return 0;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<ItemData>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              if (objectTranslator.Assignable<Quaternion>(L, 4))
              {
                int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
                ItemData itemData3 = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
                Vector3 val3;
                objectTranslator.Get(L, 3, out val3);
                Quaternion val4;
                objectTranslator.Get(L, 4, out val4);
                ItemData itemData4 = itemData3;
                Vector3 bornPos = val3;
                Quaternion rot = val4;
                LuaCSharpBridgeUtil.WheelCreateTower(alliedLevelID, itemData4, bornPos, rot);
                return 0;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.WheelCreateTower!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WheelCreateServant_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<ItemData>(L, 2) && objectTranslator.Assignable<CreateBeObjectSuccessCallback>(L, 3))
      {
        int alliedLevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        ItemData itemData = (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData));
        CreateBeObjectSuccessCallback objectSuccessCallback = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 3);
        ItemData itemdata = itemData;
        CreateBeObjectSuccessCallback callBack = objectSuccessCallback;
        LuaCSharpBridgeUtil.WheelCreateServant(alliedLevelID, itemdata, callBack);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<ItemData>(L, 2))
          {
            LuaCSharpBridgeUtil.WheelCreateServant(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.WheelCreateServant!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreateServant_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 6 && objectTranslator.Assignable<ItemData>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<CreateBeObjectSuccessCallback>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        ItemData itemdata = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector3 val1;
        objectTranslator.Get(L, 3, out val1);
        Quaternion val2;
        objectTranslator.Get(L, 4, out val2);
        CreateBeObjectSuccessCallback objectSuccessCallback = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 5);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int alliedLevelID = num2;
        Vector3 bornPos = val1;
        Quaternion rot = val2;
        CreateBeObjectSuccessCallback callBack = objectSuccessCallback;
        int level = num3;
        AlliedUnit servant = LuaCSharpBridgeUtil.CreateServant(itemdata, alliedLevelID, bornPos, rot, callBack, level);
        objectTranslator.Push(L, (object) servant);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<ItemData>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<CreateBeObjectSuccessCallback>(L, 5))
      {
        ItemData itemdata = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector3 val3;
        objectTranslator.Get(L, 3, out val3);
        Quaternion val4;
        objectTranslator.Get(L, 4, out val4);
        CreateBeObjectSuccessCallback objectSuccessCallback = objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 5);
        int alliedLevelID = num4;
        Vector3 bornPos = val3;
        Quaternion rot = val4;
        CreateBeObjectSuccessCallback callBack = objectSuccessCallback;
        AlliedUnit servant = LuaCSharpBridgeUtil.CreateServant(itemdata, alliedLevelID, bornPos, rot, callBack);
        objectTranslator.Push(L, (object) servant);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<ItemData>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              if (objectTranslator.Assignable<Quaternion>(L, 4))
              {
                ItemData itemdata = (ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData));
                int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                Vector3 val5;
                objectTranslator.Get(L, 3, out val5);
                Quaternion val6;
                objectTranslator.Get(L, 4, out val6);
                int alliedLevelID = num5;
                Vector3 bornPos = val5;
                Quaternion rot = val6;
                AlliedUnit servant = LuaCSharpBridgeUtil.CreateServant(itemdata, alliedLevelID, bornPos, rot);
                objectTranslator.Push(L, (object) servant);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.CreateServant!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetWheelTowerBuildCount_xlua_st_(IntPtr L)
  {
    try
    {
      int wheelTowerBuildCount = LuaCSharpBridgeUtil.GetWheelTowerBuildCount((ItemData) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (ItemData)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, wheelTowerBuildCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetIsBuildArea_xlua_st_(IntPtr L)
  {
    try
    {
      bool isBuildArea = LuaCSharpBridgeUtil.GetIsBuildArea();
      XLua.LuaDLL.Lua.lua_pushboolean(L, isBuildArea);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WheelCreateInteractive_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<CreateBeObjectSuccessCallback>(L, 2))
      {
        LuaCSharpBridgeUtil.WheelCreateInteractive(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), objectTranslator.GetDelegate<CreateBeObjectSuccessCallback>(L, 2));
        return 0;
      }
      if (num == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          LuaCSharpBridgeUtil.WheelCreateInteractive(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.WheelCreateInteractive!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WheelAddCharacterBuff_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.WheelAddCharacterBuff(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetWheelUIEnable_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetWheelUIEnable(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutputLog_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.OutputLog(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OutputErrorLog_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.OutputErrorLog(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaPlayVideo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && (XLua.LuaDLL.Lua.lua_isnil(L, 7) || XLua.LuaDLL.Lua.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage1 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action<VideoPlayer> action = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 4);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 7);
        VideoPlayer player = videoPlayer;
        RawImage rawImage2 = rawImage1;
        Action<VideoPlayer> onLoopReachedCB = action;
        int rtWidth = num2;
        int rtHeight = num3;
        string extraPath = str;
        LuaCSharpBridgeUtil.LuaPlayVideo(resID, player, rawImage2, onLoopReachedCB, rtWidth, rtHeight, extraPath);
        return 0;
      }
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage3 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action<VideoPlayer> action = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 4);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        VideoPlayer player = videoPlayer;
        RawImage rawImage4 = rawImage3;
        Action<VideoPlayer> onLoopReachedCB = action;
        int rtWidth = num4;
        int rtHeight = num5;
        LuaCSharpBridgeUtil.LuaPlayVideo(resID, player, rawImage4, onLoopReachedCB, rtWidth, rtHeight);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage5 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action<VideoPlayer> action = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 4);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        VideoPlayer player = videoPlayer;
        RawImage rawImage6 = rawImage5;
        Action<VideoPlayer> onLoopReachedCB = action;
        int rtWidth = num6;
        LuaCSharpBridgeUtil.LuaPlayVideo(resID, player, rawImage6, onLoopReachedCB, rtWidth);
        return 0;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 4))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage7 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action<VideoPlayer> action = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 4);
        VideoPlayer player = videoPlayer;
        RawImage rawImage8 = rawImage7;
        Action<VideoPlayer> onLoopReachedCB = action;
        LuaCSharpBridgeUtil.LuaPlayVideo(resID, player, rawImage8, onLoopReachedCB);
        return 0;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<VideoPlayer>(L, 2))
          {
            if (objectTranslator.Assignable<RawImage>(L, 3))
            {
              int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
              VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
              RawImage rawImage9 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
              VideoPlayer player = videoPlayer;
              RawImage rawImage10 = rawImage9;
              LuaCSharpBridgeUtil.LuaPlayVideo(resID, player, rawImage10);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaPlayVideo!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NewLuaPlayVideo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && (XLua.LuaDLL.Lua.lua_isnil(L, 8) || XLua.LuaDLL.Lua.lua_type(L, 8) == LuaTypes.LUA_TSTRING))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage1 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action1 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action2 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 8);
        VideoPlayer player = videoPlayer;
        RawImage rawImage2 = rawImage1;
        Action onLoadedCB = action1;
        Action<VideoPlayer> onLoopReachedCB = action2;
        int rtWidth = num2;
        int rtHeight = num3;
        string extraPath = str;
        LuaCSharpBridgeUtil.NewLuaPlayVideo(resID, player, rawImage2, onLoadedCB, onLoopReachedCB, rtWidth, rtHeight, extraPath);
        return 0;
      }
      if (num1 == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage3 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action3 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action4 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        VideoPlayer player = videoPlayer;
        RawImage rawImage4 = rawImage3;
        Action onLoadedCB = action3;
        Action<VideoPlayer> onLoopReachedCB = action4;
        int rtWidth = num4;
        int rtHeight = num5;
        LuaCSharpBridgeUtil.NewLuaPlayVideo(resID, player, rawImage4, onLoadedCB, onLoopReachedCB, rtWidth, rtHeight);
        return 0;
      }
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage5 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action5 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action6 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 6);
        VideoPlayer player = videoPlayer;
        RawImage rawImage6 = rawImage5;
        Action onLoadedCB = action5;
        Action<VideoPlayer> onLoopReachedCB = action6;
        int rtWidth = num6;
        LuaCSharpBridgeUtil.NewLuaPlayVideo(resID, player, rawImage6, onLoadedCB, onLoopReachedCB, rtWidth);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage7 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action7 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action8 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        VideoPlayer player = videoPlayer;
        RawImage rawImage8 = rawImage7;
        Action onLoadedCB = action7;
        Action<VideoPlayer> onLoopReachedCB = action8;
        LuaCSharpBridgeUtil.NewLuaPlayVideo(resID, player, rawImage8, onLoadedCB, onLoopReachedCB);
        return 0;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage9 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        VideoPlayer player = videoPlayer;
        RawImage rawImage10 = rawImage9;
        Action onLoadedCB = action;
        LuaCSharpBridgeUtil.NewLuaPlayVideo(resID, player, rawImage10, onLoadedCB);
        return 0;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<VideoPlayer>(L, 2))
          {
            if (objectTranslator.Assignable<RawImage>(L, 3))
            {
              int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
              VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
              RawImage rawImage11 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
              VideoPlayer player = videoPlayer;
              RawImage rawImage12 = rawImage11;
              LuaCSharpBridgeUtil.NewLuaPlayVideo(resID, player, rawImage12);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.NewLuaPlayVideo!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NewLuaPlayVideo2_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 9 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5) && objectTranslator.Assignable<Action>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8) && (XLua.LuaDLL.Lua.lua_isnil(L, 9) || XLua.LuaDLL.Lua.lua_type(L, 9) == LuaTypes.LUA_TSTRING))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage1 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action1 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action2 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        Action action3 = objectTranslator.GetDelegate<Action>(L, 6);
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 8);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 9);
        VideoPlayer player = videoPlayer;
        RawImage rawImage2 = rawImage1;
        Action onLoadedCB = action1;
        Action<VideoPlayer> onLoopReachedCB = action2;
        Action onLoadError = action3;
        int rtWidth = num2;
        int rtHeight = num3;
        string extraPath = str;
        LuaCSharpBridgeUtil.NewLuaPlayVideo2(resID, player, rawImage2, onLoadedCB, onLoopReachedCB, onLoadError, rtWidth, rtHeight, extraPath);
        return 0;
      }
      if (num1 == 8 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5) && objectTranslator.Assignable<Action>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage3 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action4 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action5 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        Action action6 = objectTranslator.GetDelegate<Action>(L, 6);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        int num5 = XLua.LuaDLL.Lua.xlua_tointeger(L, 8);
        VideoPlayer player = videoPlayer;
        RawImage rawImage4 = rawImage3;
        Action onLoadedCB = action4;
        Action<VideoPlayer> onLoopReachedCB = action5;
        Action onLoadError = action6;
        int rtWidth = num4;
        int rtHeight = num5;
        LuaCSharpBridgeUtil.NewLuaPlayVideo2(resID, player, rawImage4, onLoadedCB, onLoopReachedCB, onLoadError, rtWidth, rtHeight);
        return 0;
      }
      if (num1 == 7 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5) && objectTranslator.Assignable<Action>(L, 6) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage5 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action7 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action8 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        Action action9 = objectTranslator.GetDelegate<Action>(L, 6);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 7);
        VideoPlayer player = videoPlayer;
        RawImage rawImage6 = rawImage5;
        Action onLoadedCB = action7;
        Action<VideoPlayer> onLoopReachedCB = action8;
        Action onLoadError = action9;
        int rtWidth = num6;
        LuaCSharpBridgeUtil.NewLuaPlayVideo2(resID, player, rawImage6, onLoadedCB, onLoopReachedCB, onLoadError, rtWidth);
        return 0;
      }
      if (num1 == 6 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5) && objectTranslator.Assignable<Action>(L, 6))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage7 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action10 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action11 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        Action action12 = objectTranslator.GetDelegate<Action>(L, 6);
        VideoPlayer player = videoPlayer;
        RawImage rawImage8 = rawImage7;
        Action onLoadedCB = action10;
        Action<VideoPlayer> onLoopReachedCB = action11;
        Action onLoadError = action12;
        LuaCSharpBridgeUtil.NewLuaPlayVideo2(resID, player, rawImage8, onLoadedCB, onLoopReachedCB, onLoadError);
        return 0;
      }
      if (num1 == 5 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4) && objectTranslator.Assignable<Action<VideoPlayer>>(L, 5))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage9 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action13 = objectTranslator.GetDelegate<Action>(L, 4);
        Action<VideoPlayer> action14 = objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 5);
        VideoPlayer player = videoPlayer;
        RawImage rawImage10 = rawImage9;
        Action onLoadedCB = action13;
        Action<VideoPlayer> onLoopReachedCB = action14;
        LuaCSharpBridgeUtil.NewLuaPlayVideo2(resID, player, rawImage10, onLoadedCB, onLoopReachedCB);
        return 0;
      }
      if (num1 == 4 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<VideoPlayer>(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action>(L, 4))
      {
        int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
        RawImage rawImage11 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action action = objectTranslator.GetDelegate<Action>(L, 4);
        VideoPlayer player = videoPlayer;
        RawImage rawImage12 = rawImage11;
        Action onLoadedCB = action;
        LuaCSharpBridgeUtil.NewLuaPlayVideo2(resID, player, rawImage12, onLoadedCB);
        return 0;
      }
      if (num1 == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (objectTranslator.Assignable<VideoPlayer>(L, 2))
          {
            if (objectTranslator.Assignable<RawImage>(L, 3))
            {
              int resID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
              VideoPlayer videoPlayer = (VideoPlayer) objectTranslator.GetObject(L, 2, typeof (VideoPlayer));
              RawImage rawImage13 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
              VideoPlayer player = videoPlayer;
              RawImage rawImage14 = rawImage13;
              LuaCSharpBridgeUtil.NewLuaPlayVideo2(resID, player, rawImage14);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.NewLuaPlayVideo2!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaUnloadAllVideoClip_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaUnloadAllVideoClip();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaUnloadVideoClip_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaUnloadVideoClip(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaReleaseVideo_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<VideoPlayer>(L, 1) && objectTranslator.Assignable<RawImage>(L, 2))
      {
        LuaCSharpBridgeUtil.LuaReleaseVideo((VideoPlayer) objectTranslator.GetObject(L, 1, typeof (VideoPlayer)), (RawImage) objectTranslator.GetObject(L, 2, typeof (RawImage)));
        return 0;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<VideoPlayer>(L, 1))
        {
          LuaCSharpBridgeUtil.LuaReleaseVideo((VideoPlayer) objectTranslator.GetObject(L, 1, typeof (VideoPlayer)));
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.LuaReleaseVideo!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaAddEventToVideoPlayer_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.LuaAddEventToVideoPlayer((VideoPlayer) objectTranslator.GetObject(L, 1, typeof (VideoPlayer)), objectTranslator.GetDelegate<Action<VideoPlayer>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetVideoPlayerRT_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.LuaSetVideoPlayerRT((VideoPlayer) objectTranslator.GetObject(L, 1, typeof (VideoPlayer)), (RenderTexture) objectTranslator.GetObject(L, 2, typeof (RenderTexture)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaResetVideoPlayer_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaResetVideoPlayer((VideoPlayer) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (VideoPlayer)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetModelPartAnimator_xlua_st_(IntPtr L)
  {
    try
    {
      GameObject player = (GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject));
      string str1 = XLua.LuaDLL.Lua.lua_tostring(L, 2);
      string str2 = XLua.LuaDLL.Lua.lua_tostring(L, 3);
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      string bodyValue = str1;
      string facialValue = str2;
      int num = flag ? 1 : 0;
      LuaCSharpBridgeUtil.SetModelPartAnimator(player, bodyValue, facialValue, num != 0);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCanInputShortcutKey_xlua_st_(IntPtr L)
  {
    try
    {
      bool inputShortcutKey = LuaCSharpBridgeUtil.GetCanInputShortcutKey();
      XLua.LuaDLL.Lua.lua_pushboolean(L, inputShortcutKey);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetModelBodyAnimator_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetModelBodyAnimator((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)), XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetModelMouthAnimator_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetModelMouthAnimator((GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetWheelPlayable_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.SetWheelPlayable((CharacterObject) objectTranslator.GetObject(L, 1, typeof (CharacterObject)), (WheelActionSht) objectTranslator.GetObject(L, 2, typeof (WheelActionSht)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPlayerExpression_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetPlayerExpression((WheelExpressionSht) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (WheelExpressionSht)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetPlayerTitle_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<CharacterUnit>(L, 1))
      {
        LuaCSharpBridgeUtil.SetPlayerTitle((CharacterUnit) objectTranslator.GetObject(L, 1, typeof (CharacterUnit)));
        return 0;
      }
      if (num == 0)
      {
        LuaCSharpBridgeUtil.SetPlayerTitle();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.SetPlayerTitle!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreateRenderTexture_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int rtWidth = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
      bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 4);
      string str = XLua.LuaDLL.Lua.lua_tostring(L, 5);
      int rtHeight = num1;
      int num2 = flag1 ? 1 : 0;
      int num3 = flag2 ? 1 : 0;
      string name = str;
      RenderTexture renderTexture = LuaCSharpBridgeUtil.CreateRenderTexture(rtWidth, rtHeight, num2 != 0, num3 != 0, name);
      IntPtr L1 = L;
      RenderTexture o = renderTexture;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ReleaseRenderTexture_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ReleaseRenderTexture((RenderTexture) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (RenderTexture)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BeginLuaSample_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.BeginLuaSample(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EndLuaSample_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EndLuaSample();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ProcedureIsSupportShortcuts_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.ProcedureIsSupportShortcuts();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowTeamShuttleMachine_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LuaCSharpBridgeUtil.ShowTeamShuttleMachine((GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject)), objectTranslator.GetDelegate<Action>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HideTeamShuttleMachine_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.HideTeamShuttleMachine();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterTeamCameraState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.EnterTeamCameraState();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeTeamCameraActiveState_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ChangeTeamCameraActiveState(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshTeamCharacterModelByMap_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int activeTeamIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
      IntPtr L1 = L;
      System.Type type = typeof (Dictionary<int, TeamUnitData>);
      Dictionary<int, TeamUnitData> teamDataMap = (Dictionary<int, TeamUnitData>) objectTranslator.GetObject(L1, 2, type);
      LuaCSharpBridgeUtil.RefreshTeamCharacterModelByMap(activeTeamIndex, teamDataMap);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTeamBattlefieldAidSlotDefaultCount_xlua_st_(IntPtr L)
  {
    try
    {
      int slotDefaultCount = LuaCSharpBridgeUtil.GetTeamBattlefieldAidSlotDefaultCount();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, slotDefaultCount);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowShopShuttleMachine_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      UIShopDisplayComponent o = LuaCSharpBridgeUtil.ShowShopShuttleMachine((GameObject) objectTranslator.GetObject(L, 1, typeof (GameObject)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RecycleShopShuttleMachine_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RecycleShopShuttleMachine((UIShopDisplayComponent) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIShopDisplayComponent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DisposeShopShuttleMachine_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DisposeShopShuttleMachine((UIShopDisplayComponent) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIShopDisplayComponent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowShopDisplayEntity_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && objectTranslator.Assignable<UIShopDisplayComponent>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<RawImage>(L, 3) && objectTranslator.Assignable<Action<GameObject>>(L, 4))
      {
        UIShopDisplayComponent shopDisplayComponent = (UIShopDisplayComponent) objectTranslator.GetObject(L, 1, typeof (UIShopDisplayComponent));
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        RawImage rawImage1 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
        Action<GameObject> action = objectTranslator.GetDelegate<Action<GameObject>>(L, 4);
        int resID = num2;
        RawImage rawImage2 = rawImage1;
        Action<GameObject> callBack = action;
        LuaCSharpBridgeUtil.ShowShopDisplayEntity(shopDisplayComponent, resID, rawImage2, callBack);
        return 0;
      }
      if (num1 == 3)
      {
        if (objectTranslator.Assignable<UIShopDisplayComponent>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (objectTranslator.Assignable<RawImage>(L, 3))
            {
              UIShopDisplayComponent shopDisplayComponent = (UIShopDisplayComponent) objectTranslator.GetObject(L, 1, typeof (UIShopDisplayComponent));
              int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              RawImage rawImage3 = (RawImage) objectTranslator.GetObject(L, 3, typeof (RawImage));
              int resID = num3;
              RawImage rawImage4 = rawImage3;
              LuaCSharpBridgeUtil.ShowShopDisplayEntity(shopDisplayComponent, resID, rawImage4);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.ShowShopDisplayEntity!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetShopDisplayLightmap_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.ResetShopDisplayLightmap((UIShopDisplayComponent) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIShopDisplayComponent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddPlayableStopAction_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<UIShopDisplayComponent>(L, 1) && objectTranslator.Assignable<PlayableDirector>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        UIShopDisplayComponent shopDisplayComponent = (UIShopDisplayComponent) objectTranslator.GetObject(L, 1, typeof (UIShopDisplayComponent));
        PlayableDirector playableDirector = (PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector));
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        PlayableDirector director = playableDirector;
        Action stoppedCb = action;
        LuaCSharpBridgeUtil.AddPlayableStopAction(shopDisplayComponent, director, stoppedCb);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<UIShopDisplayComponent>(L, 1) && objectTranslator.Assignable<PlayableDirector>(L, 2))
      {
        LuaCSharpBridgeUtil.AddPlayableStopAction((UIShopDisplayComponent) objectTranslator.GetObject(L, 1, typeof (UIShopDisplayComponent)), (PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector)));
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<UIDisplayRTComponent>(L, 1) && objectTranslator.Assignable<PlayableDirector>(L, 2) && objectTranslator.Assignable<Action>(L, 3))
      {
        UIDisplayRTComponent uiDisplayRTComponent = (UIDisplayRTComponent) objectTranslator.GetObject(L, 1, typeof (UIDisplayRTComponent));
        PlayableDirector playableDirector = (PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector));
        Action action = objectTranslator.GetDelegate<Action>(L, 3);
        PlayableDirector director = playableDirector;
        Action stoppedCb = action;
        LuaCSharpBridgeUtil.AddPlayableStopAction(uiDisplayRTComponent, director, stoppedCb);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<UIDisplayRTComponent>(L, 1))
        {
          if (objectTranslator.Assignable<PlayableDirector>(L, 2))
          {
            LuaCSharpBridgeUtil.AddPlayableStopAction((UIDisplayRTComponent) objectTranslator.GetObject(L, 1, typeof (UIDisplayRTComponent)), (PlayableDirector) objectTranslator.GetObject(L, 2, typeof (PlayableDirector)));
            return 0;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.AddPlayableStopAction!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DisposeUIDisplayRTComponent_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.DisposeUIDisplayRTComponent((UIDisplayRTComponent) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (UIDisplayRTComponent)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenerateStuffShareText_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && objectTranslator.Assignable<ShareModInfo>(L, 2))
      {
        int itemID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
        ShareModInfo v;
        objectTranslator.Get<ShareModInfo>(L, 2, out v);
        ShareModInfo modInfo = v;
        string stuffShareText = LuaCSharpBridgeUtil.GenerateStuffShareText(itemID, modInfo);
        XLua.LuaDLL.Lua.lua_pushstring(L, stuffShareText);
        return 1;
      }
      if (num == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          string stuffShareText = LuaCSharpBridgeUtil.GenerateStuffShareText(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
          XLua.LuaDLL.Lua.lua_pushstring(L, stuffShareText);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPS.Lua.LuaCSharpBridgeUtil.GenerateStuffShareText!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenerateModBuildShareText_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string modBuildShareText = LuaCSharpBridgeUtil.GenerateModBuildShareText((ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData)), (ItemData) objectTranslator.GetObject(L, 2, typeof (ItemData)), XLua.LuaDLL.Lua.xlua_tointeger(L, 3), (Dictionary<int, int>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, int>)), (Dictionary<int, ShareModInfo>) objectTranslator.GetObject(L, 5, typeof (Dictionary<int, ShareModInfo>)), (Dictionary<int, ShareModInfo>) objectTranslator.GetObject(L, 6, typeof (Dictionary<int, ShareModInfo>)));
      XLua.LuaDLL.Lua.lua_pushstring(L, modBuildShareText);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GenerateFrameExteriorShareText_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string exteriorShareText = LuaCSharpBridgeUtil.GenerateFrameExteriorShareText((ItemData) objectTranslator.GetObject(L, 1, typeof (ItemData)), (Dictionary<int, int>) objectTranslator.GetObject(L, 2, typeof (Dictionary<int, int>)), (Dictionary<int, ShareAccessoryItem>) objectTranslator.GetObject(L, 3, typeof (Dictionary<int, ShareAccessoryItem>)), (Dictionary<int, Dictionary<int, ShareAccessoryItem>>) objectTranslator.GetObject(L, 4, typeof (Dictionary<int, Dictionary<int, ShareAccessoryItem>>)));
      XLua.LuaDLL.Lua.lua_pushstring(L, exteriorShareText);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShareText_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string[] shareText = LuaCSharpBridgeUtil.GetShareText(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      string[] o = shareText;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DecompressLink_xlua_st_(IntPtr L)
  {
    try
    {
      string str = LuaCSharpBridgeUtil.DecompressLink(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetModBuildData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareModBuildInfo modBuildData = LuaCSharpBridgeUtil.GetModBuildData(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) modBuildData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFrameExteriorData_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ShareFrameExteriorInfo frameExteriorData = LuaCSharpBridgeUtil.GetFrameExteriorData(XLua.LuaDLL.Lua.lua_tostring(L, 1));
      IntPtr L1 = L;
      // ISSUE: variable of a boxed type
      var o = (ValueType) frameExteriorData;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUseOutNet_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetUseOutNet(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHttpIP_xlua_st_(IntPtr L)
  {
    try
    {
      string httpIp = LuaCSharpBridgeUtil.GetHttpIP();
      XLua.LuaDLL.Lua.lua_pushstring(L, httpIp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLoginIp_xlua_st_(IntPtr L)
  {
    try
    {
      string loginIp = LuaCSharpBridgeUtil.GetLoginIp();
      XLua.LuaDLL.Lua.lua_pushstring(L, loginIp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetExtraWebAddress_xlua_st_(IntPtr L)
  {
    try
    {
      string extraWebAddress = LuaCSharpBridgeUtil.GetExtraWebAddress();
      XLua.LuaDLL.Lua.lua_pushstring(L, extraWebAddress);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetOfficialIP_xlua_st_(IntPtr L)
  {
    try
    {
      string officialIp = LuaCSharpBridgeUtil.GetOfficialIP();
      XLua.LuaDLL.Lua.lua_pushstring(L, officialIp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetPort_xlua_st_(IntPtr L)
  {
    try
    {
      int port = LuaCSharpBridgeUtil.GetPort();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, port);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetClusterServerIP_xlua_st_(IntPtr L)
  {
    try
    {
      string clusterServerIp = LuaCSharpBridgeUtil.LuaGetClusterServerIP();
      XLua.LuaDLL.Lua.lua_pushstring(L, clusterServerIp);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaSetClusterIps_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.LuaSetClusterIps((List<string>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (List<string>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LuaGetClusterIpsExist_xlua_st_(IntPtr L)
  {
    try
    {
      bool clusterIpsExist = LuaCSharpBridgeUtil.LuaGetClusterIpsExist();
      XLua.LuaDLL.Lua.lua_pushboolean(L, clusterIpsExist);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InitialTcpNet_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.InitialTcpNet();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetIpWithPort_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SetIpWithPort(XLua.LuaDLL.Lua.lua_tostring(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NetConnect_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.NetConnect();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsConnect_xlua_st_(IntPtr L)
  {
    try
    {
      bool stackPos = LuaCSharpBridgeUtil.IsConnect();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_NetDisConnect_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.NetDisConnect();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendProtoMessage_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SendProtoMessage((IMessage) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (IMessage)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SendEmptyProtoMessage_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.SendEmptyProtoMessage(XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddNetworkStateEventListener_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.AddNetworkStateEventListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<InputEventHandle<InputNetworkConnectStatusEvent>>(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RmvNetworkStateEventListener_xlua_st_(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.RmvNetworkStateEventListener(ObjectTranslatorPool.Instance.Find(L).GetDelegate<InputEventHandle<InputNetworkConnectStatusEvent>>(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_battleUtilData(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) LuaCSharpBridgeUtil.battleUtilData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_buffUtilQue(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) LuaCSharpBridgeUtil.buffUtilQue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseInterEntityID(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.xlua_pushinteger(L, LuaCSharpBridgeUtil.UseInterEntityID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tapCacheAgeRange(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, LuaCSharpBridgeUtil.tapCacheAgeRange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_deviceName(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, LuaCSharpBridgeUtil.deviceName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get__mainCamera(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) LuaCSharpBridgeUtil._mainCamera);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get__MainCameraState(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, LuaCSharpBridgeUtil._MainCameraState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_showExamUI(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, LuaCSharpBridgeUtil.showExamUI);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TableVersion(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushstring(L, LuaCSharpBridgeUtil.TableVersion);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_battleUtilData(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.battleUtilData = (BattleUtilInitialData) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (BattleUtilInitialData));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_buffUtilQue(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.buffUtilQue = (Queue<BuffDataUtil>) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (Queue<BuffDataUtil>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_UseInterEntityID(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.UseInterEntityID = XLua.LuaDLL.Lua.xlua_tointeger(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tapCacheAgeRange(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.tapCacheAgeRange = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_deviceName(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.deviceName = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set__mainCamera(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil._mainCamera = (GameObject) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (GameObject));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set__MainCameraState(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil._MainCameraState = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_showExamUI(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.showExamUI = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TableVersion(IntPtr L)
  {
    try
    {
      LuaCSharpBridgeUtil.TableVersion = XLua.LuaDLL.Lua.lua_tostring(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
