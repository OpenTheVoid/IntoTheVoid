// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.LuaComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Collections;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Framework.Security.Cryptography;
using TPS.Framework.XLua.Loaders;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using XLua;

#nullable disable
namespace UnityGameFramework.Runtime;

[DisallowMultipleComponent]
[AddComponentMenu("Game Framework/Lua")]
public sealed class LuaComponent : GameFrameworkComponent
{
  private LuaEnv m_kLuaEnv;
  private LuaTable m_kScriptEnv;
  private Action m_kLuaStart;
  private Action m_kLuaUpdate;
  private Action m_kLuaOnDestroy;
  private Action<int> m_kLuaOpenWindow;
  private Action<int, bool> m_kLuaRecycleWindow;
  private Action<int, bool> m_kLuaCloseWindow;
  private Action<LayerType, bool> m_SetLayerParentActive;
  private Action m_KLuaCloseAllWin;
  private Action m_KLuaUnloadLuaLoadedModule;
  private Action<int> m_KLuaCloseOtherUI;
  private Action<bool> m_KLuaSetBGState;
  private Action<int> m_KLuaShowWin;
  private Action<int, int> m_WindowOpenStepInvoke;
  private Action<int> m_KLuaHideWin;
  private Func<int, bool> m_KLuaWinIsOpen;
  private Func<int, bool> m_KLuaNewWinIsOpen;
  private Func<int, ItemType, Dictionary<string, int>> m_KLuaGetBagItem;
  private Func<int, int, Dictionary<int, string>> m_KLuaGetFrameColor;
  private Func<int, int, Dictionary<int, int>> m_KLuaGetFrameAccessory;
  private Func<int, int, Dictionary<int, int>> m_KLuaGetFrameAdvanceColor;
  private Func<CommonAccessoryType, int, int, int, Dictionary<int, string>> m_KLuaGetCommonAccColorMapInfo;
  private Func<CommonAccessoryType, int, int, int, Dictionary<int, int>> m_KLuaGetCommonAccAdvanceColorMapInfo;
  private Func<CommonAccessoryType, int, int, int> m_KLuaGetCommonAccShtID;
  private Func<int, List<int>> m_KLuaGeAlertBuffsInfo;
  private Func<int, List<int>> m_KLuaGeAlertModsInfo;
  private Func<Dictionary<string, int>> m_GetTagData;
  private Action m_EnterTraining;
  private TipShowDel tipDel;
  private ShowAwardItemTip showAwardItemTip;
  private TPS.Lua.ShowAwardItemTipsByDict showAwardItemTipsByDict;
  private GetItemDel ItemDataDel;
  private GetMilestoneInfoDel MilestoneInfoDel;
  private Func<Transform> m_GetLastUI;
  private Func<Transform> m_GetStackVisibleWindowExceptWin;
  private Func<bool> m_GetWindowCanInputShortcut;
  private Func<Transform> m_GetWindowCommonPanel;
  private Func<int> m_GetMRRank;
  private Func<int> m_GetRRRank;
  private Func<string, string> m_GetTipsFinalDes;
  private Func<bool> m_ExamAvailable;
  private Func<int, bool> m_GetQuestFinish;
  private Func<int, bool> m_GetQuestUnFinish;
  private Func<int, bool> m_GetLevelClear;
  private Func<int, Transform> m_GetWindowByID;
  private Func<string, string, GameObject> m_GetGuideTarget;
  private Func<ShadowWaySht, GameObject> m_GetGuideTarget_Obsolete;
  private Func<int, bool> m_Is2DWindowType;
  private Func<int, int> m_GetWindowLayerType;
  private Func<bool, string> m_GetUserName;
  private Func<Transform> m_GetCtrlCamera;
  private Func<Transform> m_GetUICamera;
  private Func<Transform> m_Get3DCamera;
  private Func<Transform> m_GetComicCamera;
  private Func<Transform> m_Get2DUICanvas;
  private Func<Transform> m_Get3DUICanvas;
  private Func<string, StatActionType, int> m_GetTagValue;
  private Func<int> m_GetBagItemCount;
  private Func<int, int> m_GetItemMaxReachLevel;
  private Func<int, bool> m_GetConnectNode;
  private Func<ItemType, List<ItemData>> m_GetItemsByItemType;
  private Func<int, int> m_GetInteractionWorkState;
  private Func<int, RepeatedField<int>> m_GetNodeInteractionIDs;
  private Func<Dictionary<int, long>> m_GetCraftWorkList;
  private Func<bool> m_LuaHasFullScreen;
  private Func<long> m_GetSlotMachineRefreshTimeStamp;
  private Func<int> m_GetSlotMachinePlayedTimes;
  private Func<int, int> m_GetBoostValue;
  private Func<int> m_GetPlayerLevel;
  private Func<int, bool> m_GetCityUnlock;
  private Func<int, bool> m_GetSystemBtnUnlock;
  private Func<int, int> m_GetTeamMemberIndex;
  private Func<bool> m_kLuaTryOpenBroadcastWindow;
  private Func<int> m_GetTeamMemberCount;
  private Func<int, string> m_GetFriendNote;
  private Func<Dictionary<int, ItemData>> m_GetAFKTowerTileData;
  private Func<int, float> m_GetNormalBuffVal;
  private Func<int, List<int>> m_GetTechTreeIDs;
  private Func<int, int, Dictionary<int, float>, string> m_GetRivenModName;
  private OpenPuzzleUIDel openPuzzleDel;
  private Func<int> m_GetPlayerTitleIconID;
  private Func<int, EventData> m_GetEventSvrDataById;
  private Func<int, Dictionary<int, TPS.Lua.StageEventInfo>> m_GetMultiStageEventInfo;
  private Func<int> m_GetBattlefieldAidSlot;
  private Action<int> m_OpenAfkTowerArrangementWindow;
  private XLua.LuaFunction getCurrentCharaIDByPosFun;
  private XLua.LuaFunction beAutoGuidFun;
  private XLua.LuaFunction openLevelWinFun;
  private XLua.LuaFunction getItemIDBySeqIDFun;
  private XLua.LuaFunction getBagItemCountFun;
  private XLua.LuaFunction getFrameSkillInfoFun;
  private XLua.LuaFunction getGeneralItemDataFun;
  private XLua.LuaFunction mailDataMaxTipFun;
  private Canvas _d3UICanvas;
  private RectTransform poolRoot;
  private Canvas _d2UICanvas;

  private void Update()
  {
    Action kLuaUpdate = this.m_kLuaUpdate;
    if (kLuaUpdate == null)
      return;
    kLuaUpdate();
  }

  public void Init()
  {
  }

  public void InitLua()
  {
    this.OpenEmyLua();
    this.EnterLuaGame(false);
  }

  public void OpenEmyLua()
  {
  }

  private void EnterLuaGame(bool useByte)
  {
    this.getCurrentCharaIDByPosFun?.Dispose();
    this.getCurrentCharaIDByPosFun = (XLua.LuaFunction) null;
    this.beAutoGuidFun?.Dispose();
    this.beAutoGuidFun = (XLua.LuaFunction) null;
    this.m_kLuaEnv = LuaEnvironment.LuaEnv;
    this.m_kScriptEnv = this.m_kLuaEnv.NewTable();
    LuaTable metaTable = this.m_kLuaEnv.NewTable();
    metaTable.Set<string, LuaTable>("__index", this.m_kLuaEnv.Global);
    this.m_kScriptEnv.SetMetaTable(metaTable);
    metaTable.Dispose();
    this.AddCustomLoader(useByte);
    LuaEnvironment.LuaEnv.DoString("require('Lua.Framework.Main')", "MainApp", this.m_kScriptEnv);
    this.BindLuaFun();
    this.LuaStart();
    this.LoadHotFix();
    this.TryOpenLuaMultiplayerCode();
  }

  private void TryOpenLuaMultiplayerCode()
  {
    LuaEnvironment.LuaEnv.DoString("_G_BOOL_TEST_MULTIPLAYER = true");
  }

  private void LoadHotFix()
  {
  }

  private void OnDestroy() => this.LuaOnDestroy();

  private void LuaOnDestroy()
  {
    try
    {
      this.DisposeLuaFun();
      this.DisposeLua();
    }
    catch (Exception ex)
    {
    }
  }

  private void DisposeLua()
  {
    LuaEnvironment.LuaEnv.DoString("local util=require('xlua.util');util.print_func_ref_by_csharp()");
    LuaFileWatcher.Dispose();
    LuaEnvironment.Dispose();
  }

  private void SafeDoString(string scriptContent)
  {
    if (this.m_kLuaEnv == null)
      return;
    try
    {
      this.m_kLuaEnv.DoString(scriptContent);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"xLua exception : {ex.Message}\n {ex.StackTrace}", (UnityEngine.Object) null);
    }
  }

  private void AddCustomLoader(bool useByte)
  {
    if (useByte)
    {
      RijndaelCryptograph rijndaelCryptograph = (RijndaelCryptograph) null;
      TextAsset textAsset = ResourceManager.Load<TextAsset>("Config/LuaCryptograph");
      if ((UnityEngine.Object) textAsset != (UnityEngine.Object) null)
      {
        LuaSecurityData luaSecurityData = JsonUtility.FromJson<LuaSecurityData>(textAsset.text);
        if (luaSecurityData != null)
          rijndaelCryptograph = luaSecurityData.GetRijCryptograph();
      }
      LuaEnvironment.LuaEnv.AddLoader((LuaEnv.CustomLoader) (LoaderBase) new DecodableLoader((IDecryptor) rijndaelCryptograph));
    }
    else
      LuaEnvironment.LuaEnv.AddLoader((LuaEnv.CustomLoader) (LoaderBase) new FileLoader());
  }

  public void BindLuaFun()
  {
    this.getCurrentCharaIDByPosFun?.Dispose();
    this.getCurrentCharaIDByPosFun = (XLua.LuaFunction) null;
    this.beAutoGuidFun?.Dispose();
    this.beAutoGuidFun = (XLua.LuaFunction) null;
    this.openLevelWinFun?.Dispose();
    this.openLevelWinFun = (XLua.LuaFunction) null;
    this.getItemIDBySeqIDFun?.Dispose();
    this.getItemIDBySeqIDFun = (XLua.LuaFunction) null;
    this.getBagItemCountFun?.Dispose();
    this.getBagItemCountFun = (XLua.LuaFunction) null;
    this.getFrameSkillInfoFun?.Dispose();
    this.getFrameSkillInfoFun = (XLua.LuaFunction) null;
    this.getGeneralItemDataFun?.Dispose();
    this.getGeneralItemDataFun = (XLua.LuaFunction) null;
    this.mailDataMaxTipFun?.Dispose();
    this.mailDataMaxTipFun = (XLua.LuaFunction) null;
    this.m_kScriptEnv.Get<string, Action>("Start", out this.m_kLuaStart);
    this.m_kScriptEnv.Get<string, Action>("Update", out this.m_kLuaUpdate);
    this.m_kScriptEnv.Get<string, Action>("OnDestroy", out this.m_kLuaOnDestroy);
    this.m_kScriptEnv.Get<string, Action<int>>("OpenWindow", out this.m_kLuaOpenWindow);
    this.m_kScriptEnv.Get<string, Action<int, bool>>("RecycleWindow", out this.m_kLuaRecycleWindow);
    this.m_kScriptEnv.Get<string, Action<int, bool>>("CloseWindow", out this.m_kLuaCloseWindow);
    this.m_kScriptEnv.Get<string, Action<LayerType, bool>>("SetLayerParentActive", out this.m_SetLayerParentActive);
    this.m_kScriptEnv.Get<string, Action>("CloseAllWin", out this.m_KLuaCloseAllWin);
    this.m_kScriptEnv.Get<string, Action>("UnloadLuaLoadedModule", out this.m_KLuaUnloadLuaLoadedModule);
    this.m_kScriptEnv.Get<string, Action<int>>("CloseOtherUI", out this.m_KLuaCloseOtherUI);
    this.m_kScriptEnv.Get<string, Action<int>>("ShowWindow", out this.m_KLuaShowWin);
    this.m_kScriptEnv.Get<string, Action<int>>("HideWindow", out this.m_KLuaHideWin);
    this.m_kScriptEnv.Get<string, Action<int, int>>("WindowOpenStepInvoke", out this.m_WindowOpenStepInvoke);
    this.m_kScriptEnv.Get<string, Action>("EnterTraining", out this.m_EnterTraining);
    this.m_kScriptEnv.Get<string, Func<int, ItemType, Dictionary<string, int>>>("GetBagItem", out this.m_KLuaGetBagItem);
    this.m_kScriptEnv.Get<string, Func<int, List<int>>>("GetLevelAlertBuffs", out this.m_KLuaGeAlertBuffsInfo);
    this.m_kScriptEnv.Get<string, Func<int, List<int>>>("GetLevelAlertMods", out this.m_KLuaGeAlertModsInfo);
    this.m_kScriptEnv.Get<string, Func<int, int, Dictionary<int, string>>>("GetFrameColorMapInfo", out this.m_KLuaGetFrameColor);
    this.m_kScriptEnv.Get<string, Func<int, int, Dictionary<int, int>>>("GetFrameAdvanceColorMapInfo", out this.m_KLuaGetFrameAdvanceColor);
    this.m_kScriptEnv.Get<string, Func<int, int, Dictionary<int, int>>>("GetFrameAccessory", out this.m_KLuaGetFrameAccessory);
    this.m_kScriptEnv.Get<string, Func<CommonAccessoryType, int, int, int, Dictionary<int, string>>>("GetCommonAccessoryColorMapInfo", out this.m_KLuaGetCommonAccColorMapInfo);
    this.m_kScriptEnv.Get<string, Func<Dictionary<string, int>>>("GetTagData", out this.m_GetTagData);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("WindowIsOpen", out this.m_KLuaWinIsOpen);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("NewWindowIsOpen", out this.m_KLuaNewWinIsOpen);
    this.m_kScriptEnv.Get<string, Func<Transform>>("GetTopWindow", out this.m_GetLastUI);
    this.m_kScriptEnv.Get<string, Func<Transform>>("GetStackVisibleWindowExceptWin", out this.m_GetStackVisibleWindowExceptWin);
    this.m_kScriptEnv.Get<string, Func<bool>>("GetWindowCanInputShortcut", out this.m_GetWindowCanInputShortcut);
    this.m_kScriptEnv.Get<string, Func<Transform>>("GetWindowCommonPanel", out this.m_GetWindowCommonPanel);
    this.m_kScriptEnv.Get<string, Func<int>>("GetMRRank", out this.m_GetMRRank);
    this.m_kScriptEnv.Get<string, Func<int>>("GetRRRank", out this.m_GetRRRank);
    this.m_kScriptEnv.Get<string, Func<string, string>>("GetTipsFinalDes", out this.m_GetTipsFinalDes);
    this.m_kScriptEnv.Get<string, Func<bool>>("ExamAvailable", out this.m_ExamAvailable);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("GetQuestFinish", out this.m_GetQuestFinish);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("GetQuestUnFinish", out this.m_GetQuestUnFinish);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("GetLevelClear", out this.m_GetLevelClear);
    this.m_kScriptEnv.Get<string, Func<int, Transform>>("GetWindowByID", out this.m_GetWindowByID);
    this.m_kScriptEnv.Get<string, Func<string, string, GameObject>>("GetGuideTarget", out this.m_GetGuideTarget);
    this.m_kScriptEnv.Get<string, Func<ShadowWaySht, GameObject>>("GetGuideTarget_Obsolete", out this.m_GetGuideTarget_Obsolete);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("Is2DWindow", out this.m_Is2DWindowType);
    this.m_kScriptEnv.Get<string, Func<int, int>>("GetWindowLayerType", out this.m_GetWindowLayerType);
    this.m_kScriptEnv.Get<string, Func<bool, string>>("GetUserName", out this.m_GetUserName);
    this.m_kScriptEnv.Get<string, Func<Transform>>("GetCtrlCamera", out this.m_GetCtrlCamera);
    this.m_kScriptEnv.Get<string, Func<Transform>>("GetUICamera", out this.m_GetUICamera);
    this.m_kScriptEnv.Get<string, Func<Transform>>("Get3DCamera", out this.m_Get3DCamera);
    this.m_kScriptEnv.Get<string, Func<Transform>>("GetComicCamera", out this.m_GetComicCamera);
    this.m_kScriptEnv.Get<string, Func<Transform>>("Get2DUICanvas", out this.m_Get2DUICanvas);
    this.m_kScriptEnv.Get<string, Func<Transform>>("Get3DUICanvas", out this.m_Get3DUICanvas);
    this.m_kScriptEnv.Get<string, Action<bool>>("SetBGState", out this.m_KLuaSetBGState);
    this.m_kScriptEnv.Get<string, Func<string, StatActionType, int>>("GetTagValue", out this.m_GetTagValue);
    this.m_kScriptEnv.Get<string, Func<int>>("GetBagItemCount", out this.m_GetBagItemCount);
    this.m_kScriptEnv.Get<string, Func<int, int>>("GetItemMaxReachLevel", out this.m_GetItemMaxReachLevel);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("GetConnectNode", out this.m_GetConnectNode);
    this.m_kScriptEnv.Get<string, Func<ItemType, List<ItemData>>>("GetItemsByItemType", out this.m_GetItemsByItemType);
    this.m_kScriptEnv.Get<string, Func<int, int>>("GetInteractionWorkState", out this.m_GetInteractionWorkState);
    this.m_kScriptEnv.Get<string, Func<int, RepeatedField<int>>>("GetNodeInteractionIDs", out this.m_GetNodeInteractionIDs);
    this.m_kScriptEnv.Get<string, Func<Dictionary<int, long>>>("GetCraftWorkList", out this.m_GetCraftWorkList);
    this.m_kScriptEnv.Get<string, Func<bool>>("HasFullScreenWin", out this.m_LuaHasFullScreen);
    this.m_kScriptEnv.Get<string, Func<long>>("GetSlotMachineRefreshTimeStamp", out this.m_GetSlotMachineRefreshTimeStamp);
    this.m_kScriptEnv.Get<string, Func<int>>("GetSlotMachinePlayedTimes", out this.m_GetSlotMachinePlayedTimes);
    this.m_kScriptEnv.Get<string, Func<int, int>>("GetActiveBoostValue", out this.m_GetBoostValue);
    this.m_kScriptEnv.Get<string, Func<int>>("GetPlayerLevel", out this.m_GetPlayerLevel);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("GetCityUnlock", out this.m_GetCityUnlock);
    this.m_kScriptEnv.Get<string, Func<int, bool>>("GetSystemBtnUnlock", out this.m_GetSystemBtnUnlock);
    this.m_kScriptEnv.Get<string, Func<int, int>>("GetTeamMemberIndex", out this.m_GetTeamMemberIndex);
    this.m_kScriptEnv.Get<string, Func<bool>>("TryOpenBroadcastWindow", out this.m_kLuaTryOpenBroadcastWindow);
    this.m_kScriptEnv.Get<string, Func<int>>("GetTeamMemberCount", out this.m_GetTeamMemberCount);
    this.m_kScriptEnv.Get<string, Func<CommonAccessoryType, int, int, int, Dictionary<int, int>>>("GetCommonAccessoryAdvanceColorMapInfo", out this.m_KLuaGetCommonAccAdvanceColorMapInfo);
    this.m_kScriptEnv.Get<string, Func<CommonAccessoryType, int, int, int>>("GetCommonAccessoryShtIDByAccType", out this.m_KLuaGetCommonAccShtID);
    this.m_kScriptEnv.Get<string, Func<int, string>>("GetFriendNote", out this.m_GetFriendNote);
    this.m_kScriptEnv.Get<string, Func<int, float>>("GetNormalBuffVal", out this.m_GetNormalBuffVal);
    this.m_kScriptEnv.Get<string, Func<int, List<int>>>("GetTechTreeIDs", out this.m_GetTechTreeIDs);
    this.m_kScriptEnv.Get<string, Func<int, int, Dictionary<int, float>, string>>("GetRivenModName", out this.m_GetRivenModName);
    this.m_kScriptEnv.Get<string, Func<int>>("GetPlayerTitleIconID", out this.m_GetPlayerTitleIconID);
    this.m_kScriptEnv.Get<string, Func<int, EventData>>("GetEventSvrDataById", out this.m_GetEventSvrDataById);
    this.m_kScriptEnv.Get<string, Func<int, Dictionary<int, TPS.Lua.StageEventInfo>>>("GetMultiStageEventInfo", out this.m_GetMultiStageEventInfo);
    this.m_kScriptEnv.Get<string, Func<int>>("GetBattlefieldAidSlot", out this.m_GetBattlefieldAidSlot);
  }

  public void DisposeLuaFun()
  {
    if (this.m_kLuaOnDestroy != null)
      this.m_kLuaOnDestroy();
    this.m_kLuaEnv = (LuaEnv) null;
    this.m_kLuaUpdate = (Action) null;
    this.m_kLuaOnDestroy = (Action) null;
    this.m_kLuaOpenWindow = (Action<int>) null;
    this.m_kLuaCloseWindow = (Action<int, bool>) null;
    this.m_kLuaRecycleWindow = (Action<int, bool>) null;
    this.m_SetLayerParentActive = (Action<LayerType, bool>) null;
    this.m_KLuaCloseAllWin = (Action) null;
    this.m_KLuaUnloadLuaLoadedModule = (Action) null;
    this.m_KLuaCloseOtherUI = (Action<int>) null;
    this.m_KLuaShowWin = (Action<int>) null;
    this.m_KLuaWinIsOpen = (Func<int, bool>) null;
    this.m_KLuaNewWinIsOpen = (Func<int, bool>) null;
    this.m_KLuaHideWin = (Action<int>) null;
    this.m_WindowOpenStepInvoke = (Action<int, int>) null;
    this.m_EnterTraining = (Action) null;
    this.m_KLuaGetBagItem = (Func<int, ItemType, Dictionary<string, int>>) null;
    this.m_KLuaGeAlertBuffsInfo = (Func<int, List<int>>) null;
    this.m_KLuaGeAlertModsInfo = (Func<int, List<int>>) null;
    this.m_KLuaGetFrameColor = (Func<int, int, Dictionary<int, string>>) null;
    this.m_KLuaGetFrameAccessory = (Func<int, int, Dictionary<int, int>>) null;
    this.m_KLuaGetCommonAccShtID = (Func<CommonAccessoryType, int, int, int>) null;
    this.m_KLuaGetFrameAdvanceColor = (Func<int, int, Dictionary<int, int>>) null;
    this.m_GetTagData = (Func<Dictionary<string, int>>) null;
    this.m_GetLastUI = (Func<Transform>) null;
    this.m_GetStackVisibleWindowExceptWin = (Func<Transform>) null;
    this.m_GetWindowCanInputShortcut = (Func<bool>) null;
    this.m_GetWindowCommonPanel = (Func<Transform>) null;
    this.m_GetMRRank = (Func<int>) null;
    this.m_GetRRRank = (Func<int>) null;
    this.m_GetTipsFinalDes = (Func<string, string>) null;
    this.m_ExamAvailable = (Func<bool>) null;
    this.m_GetQuestFinish = (Func<int, bool>) null;
    this.m_GetQuestUnFinish = (Func<int, bool>) null;
    this.m_GetLevelClear = (Func<int, bool>) null;
    this.m_GetWindowByID = (Func<int, Transform>) null;
    this.m_GetGuideTarget = (Func<string, string, GameObject>) null;
    this.m_GetGuideTarget_Obsolete = (Func<ShadowWaySht, GameObject>) null;
    this.m_Is2DWindowType = (Func<int, bool>) null;
    this.m_GetWindowLayerType = (Func<int, int>) null;
    this.m_GetCtrlCamera = (Func<Transform>) null;
    this.m_GetUserName = (Func<bool, string>) null;
    this.m_GetUICamera = (Func<Transform>) null;
    this.m_Get3DCamera = (Func<Transform>) null;
    this.m_GetComicCamera = (Func<Transform>) null;
    this.m_Get2DUICanvas = (Func<Transform>) null;
    this.m_Get3DUICanvas = (Func<Transform>) null;
    this.m_KLuaSetBGState = (Action<bool>) null;
    this.m_GetTagValue = (Func<string, StatActionType, int>) null;
    this.m_GetBagItemCount = (Func<int>) null;
    this.m_GetItemMaxReachLevel = (Func<int, int>) null;
    this.m_GetConnectNode = (Func<int, bool>) null;
    this.m_GetItemsByItemType = (Func<ItemType, List<ItemData>>) null;
    this.m_GetInteractionWorkState = (Func<int, int>) null;
    this.m_GetNodeInteractionIDs = (Func<int, RepeatedField<int>>) null;
    this.m_GetCraftWorkList = (Func<Dictionary<int, long>>) null;
    this.m_LuaHasFullScreen = (Func<bool>) null;
    this.m_GetSlotMachineRefreshTimeStamp = (Func<long>) null;
    this.m_GetSlotMachinePlayedTimes = (Func<int>) null;
    this.m_GetBoostValue = (Func<int, int>) null;
    this.m_GetPlayerLevel = (Func<int>) null;
    this.m_GetCityUnlock = (Func<int, bool>) null;
    this.m_GetSystemBtnUnlock = (Func<int, bool>) null;
    this.m_GetTeamMemberIndex = (Func<int, int>) null;
    this.m_kLuaTryOpenBroadcastWindow = (Func<bool>) null;
    this.m_GetTeamMemberCount = (Func<int>) null;
    this.m_KLuaGetCommonAccColorMapInfo = (Func<CommonAccessoryType, int, int, int, Dictionary<int, string>>) null;
    this.m_KLuaGetCommonAccAdvanceColorMapInfo = (Func<CommonAccessoryType, int, int, int, Dictionary<int, int>>) null;
    this.m_GetFriendNote = (Func<int, string>) null;
    this.m_GetAFKTowerTileData = (Func<Dictionary<int, ItemData>>) null;
    this.m_GetNormalBuffVal = (Func<int, float>) null;
    this.m_GetTechTreeIDs = (Func<int, List<int>>) null;
    this.m_GetRivenModName = (Func<int, int, Dictionary<int, float>, string>) null;
    this.m_GetPlayerTitleIconID = (Func<int>) null;
    this.m_GetEventSvrDataById = (Func<int, EventData>) null;
    this.m_GetMultiStageEventInfo = (Func<int, Dictionary<int, TPS.Lua.StageEventInfo>>) null;
    this.m_OpenAfkTowerArrangementWindow = (Action<int>) null;
    this.m_GetBattlefieldAidSlot = (Func<int>) null;
    this.getCurrentCharaIDByPosFun?.Dispose();
    this.getCurrentCharaIDByPosFun = (XLua.LuaFunction) null;
    this.beAutoGuidFun?.Dispose();
    this.beAutoGuidFun = (XLua.LuaFunction) null;
    this.openLevelWinFun?.Dispose();
    this.openLevelWinFun = (XLua.LuaFunction) null;
    this.getItemIDBySeqIDFun?.Dispose();
    this.getItemIDBySeqIDFun = (XLua.LuaFunction) null;
    this.getFrameSkillInfoFun?.Dispose();
    this.getFrameSkillInfoFun = (XLua.LuaFunction) null;
    this.getGeneralItemDataFun?.Dispose();
    this.getGeneralItemDataFun = (XLua.LuaFunction) null;
    this.mailDataMaxTipFun?.Dispose();
    this.mailDataMaxTipFun = (XLua.LuaFunction) null;
    if (this.m_kScriptEnv == null)
      return;
    this.m_kScriptEnv.Dispose();
    this.m_kScriptEnv = (LuaTable) null;
  }

  public Canvas Get3DUICanvas()
  {
    if (!(bool) (UnityEngine.Object) this._d3UICanvas)
    {
      Func<Transform> get3DuiCanvas = this.m_Get3DUICanvas;
      Transform transform = get3DuiCanvas != null ? get3DuiCanvas() : (Transform) null;
      if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
        this._d3UICanvas = transform.GetComponent<Canvas>();
      if ((UnityEngine.Object) this._d3UICanvas == (UnityEngine.Object) null)
        LogManager.LogError("Dont Find Ui 3dCanvas");
    }
    return this._d3UICanvas;
  }

  public Canvas Get2DUICanvas() => this.d2UICanvas;

  public RectTransform GetUIPoolRoot()
  {
    if ((bool) (UnityEngine.Object) this.poolRoot)
      return this.poolRoot;
    GameObject gameObject = new GameObject("UIPool");
    gameObject.transform.SetParent(this.d2UICanvas.transform.parent);
    gameObject.gameObject.layer = LuaCSharpBridgeUtil.GetUIIgnoreLayer();
    gameObject.transform.localScale = Vector3.zero;
    gameObject.transform.localPosition = Vector3.zero;
    gameObject.SafeAddComponent<Canvas>();
    gameObject.SafeAddComponent<GraphicRaycaster>();
    this.poolRoot = gameObject.GetComponent<RectTransform>();
    return this.poolRoot;
  }

  private void LuaStart()
  {
    if (this.m_kLuaStart == null)
      return;
    this.m_kLuaStart();
  }

  public void ShowErrorCodeTips(
    string title,
    int errorCodeID,
    Action confirmAct = null,
    Action cancleAct = null,
    bool awakePos = false)
  {
    ErrorCodeSht errorCodeSht = Singleton<ExcelDataLoader>.GetInstance().Get<ErrorCodeSht>(errorCodeID);
    if (errorCodeSht == null || errorCodeSht.LanguageID <= 0)
    {
      LogManager.LogError($"@服务端@策划 错误码在ErrorCodeSht表中不存在 code={errorCodeID}");
    }
    else
    {
      string des;
      switch (errorCodeID)
      {
        case 105000002:
          des = LanguageManager.GetText(errorCodeSht.LanguageID) + title;
          break;
        case 105003004:
          long result;
          if (long.TryParse(title, out result))
          {
            DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(result).LocalDateTime;
            des = LanguageManager.GetText(errorCodeSht.LanguageID, localDateTime.ToString());
            break;
          }
          des = LanguageManager.GetText(errorCodeSht.LanguageID);
          break;
        case 105003045:
          des = LanguageManager.GetText(errorCodeSht.LanguageID, title);
          break;
        default:
          des = LanguageManager.GetText(errorCodeSht.LanguageID);
          break;
      }
      this.ShowTips(errorCodeSht.TipType, 0, des, confirmAct, cancleAct);
    }
  }

  public int GetTeamMemberIndex(int playerUID) => this.m_GetTeamMemberIndex(playerUID);

  public int GetBattlefieldAidSlot() => this.m_GetBattlefieldAidSlot();

  public void OpenUIWindow(int winID)
  {
    if (this.m_kLuaOpenWindow == null)
      return;
    this.m_kLuaOpenWindow(winID);
  }

  public void ShowWindow(int winID)
  {
    if (this.m_KLuaShowWin == null)
      return;
    this.m_KLuaShowWin(winID);
  }

  public void HideWindow(int winID)
  {
    if (this.m_KLuaHideWin == null)
      return;
    this.m_KLuaHideWin(winID);
  }

  public void WindowOpenStepTrigger(int winID, int step)
  {
    if (this.m_WindowOpenStepInvoke == null)
      return;
    this.m_WindowOpenStepInvoke(winID, step);
  }

  public void RecycleUIWindow(int winID, bool playAnim = true)
  {
    if (this.m_kLuaRecycleWindow == null)
      return;
    this.m_kLuaRecycleWindow(winID, playAnim);
  }

  public void CloseUIWindow(int winID, bool playAnim = true)
  {
    if (this.m_kLuaCloseWindow == null)
      return;
    this.m_kLuaCloseWindow(winID, playAnim);
  }

  public void SetLayerParentActive(LayerType type, bool active)
  {
    if (this.m_SetLayerParentActive == null)
      return;
    this.m_SetLayerParentActive(type, active);
  }

  public void CloseAllWindow()
  {
    if (this.m_KLuaCloseAllWin == null)
      return;
    this.m_KLuaCloseAllWin();
  }

  public void UnloadLuaLoadedModule()
  {
    if (this.m_KLuaUnloadLuaLoadedModule == null)
      return;
    this.m_KLuaUnloadLuaLoadedModule();
  }

  public void CloseOtherUI(int exceptWinID)
  {
    if (this.m_KLuaCloseOtherUI == null)
      return;
    this.m_KLuaCloseOtherUI(exceptWinID);
  }

  public void EnterTraining()
  {
    Action enterTraining = this.m_EnterTraining;
    if (enterTraining == null)
      return;
    enterTraining();
  }

  public bool WindowIsOpen(int winID)
  {
    Func<int, bool> kluaWinIsOpen = this.m_KLuaWinIsOpen;
    return kluaWinIsOpen != null && kluaWinIsOpen(winID);
  }

  public bool NewWindowIsOpen(int winID)
  {
    Func<int, bool> kluaNewWinIsOpen = this.m_KLuaNewWinIsOpen;
    return kluaNewWinIsOpen != null && kluaNewWinIsOpen(winID);
  }

  public Transform GetWindowCommonPanel()
  {
    Func<Transform> windowCommonPanel = this.m_GetWindowCommonPanel;
    return windowCommonPanel == null ? (Transform) null : windowCommonPanel();
  }

  public Transform GetTopWindow() => this.m_GetLastUI();

  public Transform GetStackVisibleWindowExceptWin() => this.m_GetStackVisibleWindowExceptWin();

  public bool GetWindowCanInputShortcut() => this.m_GetWindowCanInputShortcut();

  public int GetMRRank() => this.m_GetMRRank();

  public int GetRRRank() => this.m_GetRRRank();

  public string GetTipsFinalDes(string des) => this.m_GetTipsFinalDes(des);

  public bool GetExamAvailable() => this.m_ExamAvailable();

  public bool GetQuestFinish(int questID) => this.m_GetQuestFinish(questID);

  public bool GetQuestUnFinish(int questID) => this.m_GetQuestUnFinish(questID);

  public bool GetLevelClear(int levelID) => this.m_GetLevelClear(levelID);

  public Transform GetWindowByID(int windID)
  {
    if (windID > 0)
    {
      Func<int, Transform> getWindowById = this.m_GetWindowByID;
      return getWindowById == null ? (Transform) null : getWindowById(windID);
    }
    LogManager.LogError($"Window ID Is Wrong ID={windID}");
    return (Transform) null;
  }

  public GameObject GetGuideTarget(string path, string targetUI)
  {
    Func<string, string, GameObject> getGuideTarget = this.m_GetGuideTarget;
    return getGuideTarget == null ? (GameObject) null : getGuideTarget(path, targetUI);
  }

  public GameObject GetGuideTarget_Obsolete(ShadowWaySht sht)
  {
    Func<ShadowWaySht, GameObject> guideTargetObsolete = this.m_GetGuideTarget_Obsolete;
    return guideTargetObsolete == null ? (GameObject) null : guideTargetObsolete(sht);
  }

  public bool Is2DWindow(int windID)
  {
    Func<int, bool> is2DwindowType = this.m_Is2DWindowType;
    return is2DwindowType == null || is2DwindowType(windID);
  }

  public int GetWindowLayer(int windID)
  {
    Func<int, int> getWindowLayerType = this.m_GetWindowLayerType;
    return getWindowLayerType == null ? 0 : getWindowLayerType(windID);
  }

  public string GetUserName(bool isFull = false)
  {
    Func<bool, string> getUserName = this.m_GetUserName;
    return getUserName == null ? (string) null : getUserName(isFull);
  }

  public Dictionary<string, int> GetBagItem(int id, ItemType itemType)
  {
    return this.m_KLuaGetBagItem != null ? this.m_KLuaGetBagItem(id, itemType) : (Dictionary<string, int>) null;
  }

  public Dictionary<int, string> GetFrameMapColor(int id, int suitID)
  {
    return this.m_KLuaGetFrameColor != null ? this.m_KLuaGetFrameColor(id, suitID) : (Dictionary<int, string>) null;
  }

  public Dictionary<int, int> GetFrameAdvanceMapColor(int id, int suitID)
  {
    return this.m_KLuaGetFrameColor != null ? this.m_KLuaGetFrameAdvanceColor(id, suitID) : (Dictionary<int, int>) null;
  }

  public Dictionary<int, int> GetFrameMapAccessory(int id, int suitID)
  {
    return this.m_KLuaGetFrameAccessory != null ? this.m_KLuaGetFrameAccessory(id, suitID) : (Dictionary<int, int>) null;
  }

  public FrameCommonAccessorySht GetCommonAccessorySht(
    CommonAccessoryType commonAccessoryType,
    int id,
    int suitID)
  {
    if (this.m_KLuaGetCommonAccShtID == null)
      return (FrameCommonAccessorySht) null;
    int key = this.m_KLuaGetCommonAccShtID(commonAccessoryType, id, suitID);
    return key <= 0 ? (FrameCommonAccessorySht) null : Singleton<ExcelDataLoader>.GetInstance().Get<FrameCommonAccessorySht>(key);
  }

  public Dictionary<int, string> GetCommonAccColorMap(
    CommonAccessoryType commonAccessoryType,
    int id,
    int suitID,
    int frameCommonID)
  {
    return this.m_KLuaGetCommonAccColorMapInfo != null ? this.m_KLuaGetCommonAccColorMapInfo(commonAccessoryType, id, suitID, frameCommonID) : (Dictionary<int, string>) null;
  }

  public Dictionary<int, int> GetCommonAccAdvanceColorMap(
    CommonAccessoryType commonAccessoryType,
    int id,
    int suitID,
    int frameCommonID)
  {
    return this.m_KLuaGetCommonAccAdvanceColorMapInfo != null ? this.m_KLuaGetCommonAccAdvanceColorMapInfo(commonAccessoryType, id, suitID, frameCommonID) : (Dictionary<int, int>) null;
  }

  public Dictionary<string, int> GetTagData()
  {
    return this.m_GetTagData != null ? this.m_GetTagData() : (Dictionary<string, int>) null;
  }

  public int GetItemIDBySeqID(int seqID, ItemType itemType)
  {
    if (seqID <= 0 || itemType <= ItemType.Null || itemType >= ItemType.MaxCount)
      return 0;
    if (this.getItemIDBySeqIDFun == null)
      this.getItemIDBySeqIDFun = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>(nameof (GetItemIDBySeqID));
    if (this.getItemIDBySeqIDFun != null)
      return this.getItemIDBySeqIDFun.Func<int, ItemType, int>(seqID, itemType);
    LogManager.LuaLogError("GetItemIDBySeqID Error");
    return 0;
  }

  public ItemData GetBagItemData(int id, ItemType itemType)
  {
    if (this.ItemDataDel == null)
      this.ItemDataDel = this.m_kLuaEnv.Global.GetInPath<GetItemDel>("GetBagItem");
    return this.ItemDataDel != null ? this.ItemDataDel(id, itemType) : (ItemData) null;
  }

  public MilestoneInfo GetMilestoneInfo(int eventID, int mileType)
  {
    if (this.MilestoneInfoDel == null)
      this.MilestoneInfoDel = this.m_kLuaEnv.Global.GetInPath<GetMilestoneInfoDel>("GetMilestoneMap");
    return this.MilestoneInfoDel != null ? this.MilestoneInfoDel(eventID, mileType) : (MilestoneInfo) null;
  }

  public T GetGeneralItemData<T>(int id, ItemType itemType) where T : ItemData
  {
    if (this.getGeneralItemDataFun == null)
      this.getGeneralItemDataFun = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>("GetBagItem");
    if (this.getGeneralItemDataFun != null)
      return this.getGeneralItemDataFun.Func<int, ItemType, T>(id, itemType);
    LogManager.LuaLogError("GetGeneralItemDataFun Error");
    return default (T);
  }

  public void ShowTips(
    TipType tipType,
    int title,
    string des,
    Action confirmAct = null,
    Action cancleAct = null,
    bool awakePos = false)
  {
    if (this.tipDel == null)
      this.tipDel = this.m_kLuaEnv.Global.GetInPath<TipShowDel>(nameof (ShowTips));
    if (this.tipDel != null)
      this.tipDel(tipType, title, des, confirmAct, cancleAct, awakePos);
    else
      LogManager.LuaLogError("[LuaManager] tipDel==null");
  }

  public void ShowAwardItemTips(int itemID, int amount)
  {
    if (this.showAwardItemTip == null)
      this.showAwardItemTip = this.m_kLuaEnv.Global.GetInPath<ShowAwardItemTip>(nameof (ShowAwardItemTips));
    if (this.showAwardItemTip != null)
      this.showAwardItemTip(itemID, amount);
    else
      LogManager.LuaLogError("[LuaManager] showAwardItemTip==null");
  }

  public void ShowAwardItemTipsByDict(Dictionary<int, int> itemDict)
  {
    if (this.showAwardItemTipsByDict == null)
      this.showAwardItemTipsByDict = this.m_kLuaEnv.Global.GetInPath<TPS.Lua.ShowAwardItemTipsByDict>(nameof (ShowAwardItemTipsByDict));
    if (this.showAwardItemTipsByDict != null)
      this.showAwardItemTipsByDict(itemDict);
    else
      LogManager.LuaLogError("[LuaManager] ShowAwardItemTipsByDict==null");
  }

  public void SetBgState(bool isShow)
  {
    Action<bool> kluaSetBgState = this.m_KLuaSetBGState;
    if (kluaSetBgState == null)
      return;
    kluaSetBgState(isShow);
  }

  public int GetTagValue(string tag, StatActionType type) => this.m_GetTagValue(tag, type);

  private Canvas d2UICanvas
  {
    get
    {
      if (!(bool) (UnityEngine.Object) this._d2UICanvas)
      {
        Func<Transform> get2DuiCanvas = this.m_Get2DUICanvas;
        Transform transform = get2DuiCanvas != null ? get2DuiCanvas() : (Transform) null;
        if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
          this._d2UICanvas = transform.GetComponent<Canvas>();
        if ((UnityEngine.Object) this._d2UICanvas == (UnityEngine.Object) null)
          LogManager.LogError("Dont Find Ui 2dCanvas");
      }
      return this._d2UICanvas;
    }
  }

  public bool Set2DCanvasMode(RenderMode renderMode)
  {
    if (!(bool) (UnityEngine.Object) this.d2UICanvas)
      return false;
    if (this.d2UICanvas.renderMode != renderMode)
      this.d2UICanvas.renderMode = renderMode;
    if (renderMode == RenderMode.ScreenSpaceCamera)
      this.d2UICanvas.worldCamera = Singleton<UICameraManager>.instance.uiCamera;
    return true;
  }

  public UniversalAdditionalCameraData GetCtrlCamera()
  {
    Func<Transform> getCtrlCamera = this.m_GetCtrlCamera;
    Transform transform = getCtrlCamera != null ? getCtrlCamera() : (Transform) null;
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return (UniversalAdditionalCameraData) null;
    return !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? (UniversalAdditionalCameraData) null : transform.GetComponent<UniversalAdditionalCameraData>();
  }

  public Camera GetUICamera()
  {
    Func<Transform> getUiCamera = this.m_GetUICamera;
    Transform transform = getUiCamera != null ? getUiCamera() : (Transform) null;
    return !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? (Camera) null : transform.GetComponent<Camera>();
  }

  public Camera Get3DCamera()
  {
    Func<Transform> get3Dcamera = this.m_Get3DCamera;
    Transform transform = get3Dcamera != null ? get3Dcamera() : (Transform) null;
    return !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? (Camera) null : transform.GetComponent<Camera>();
  }

  public Camera GetComicCamera()
  {
    Func<Transform> getComicCamera = this.m_GetComicCamera;
    Transform transform = getComicCamera != null ? getComicCamera() : (Transform) null;
    return !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? (Camera) null : transform.GetComponent<Camera>();
  }

  public void QuestClear(SettleDataResponse resp)
  {
    if (resp == null)
      return;
    XLua.LuaFunction luaFunction = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>(nameof (QuestClear));
    if (luaFunction == null)
      LogManager.LogError("没有发现局外人物清理接口 Fun={QuestClear}");
    else
      luaFunction.Call((object) resp.QuestData);
  }

  public void OpenPuzzleUIWindow(int id, Action OnSuccess, Action OnFail)
  {
    if (this.openPuzzleDel == null)
      this.openPuzzleDel = this.m_kLuaEnv.Global.GetInPath<OpenPuzzleUIDel>("OpenPuzzleUI");
    if (this.openPuzzleDel != null)
      this.openPuzzleDel(id, OnSuccess, OnFail);
    else
      LogManager.LuaLogError("[LuaManager] openPuzzleUI==null");
  }

  public int GetSquadPosCharacter(int index)
  {
    if (this.getCurrentCharaIDByPosFun == null)
      this.getCurrentCharaIDByPosFun = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>("GetCurrentCharaIDByPos");
    if (this.getCurrentCharaIDByPosFun != null)
      return this.getCurrentCharaIDByPosFun.Func<int, int>(index);
    LogManager.LuaLogError("GetSquadPosCharacter Error");
    return 0;
  }

  public bool BeAutoGuid()
  {
    if (this.beAutoGuidFun == null)
      this.beAutoGuidFun = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>(nameof (BeAutoGuid));
    if (this.beAutoGuidFun != null)
      return this.beAutoGuidFun.Func<bool>();
    LogManager.LuaLogError("BeAutoGuid Error");
    return false;
  }

  public void OpenLevelWindowInBattle(int cityID, Action closeCBFun)
  {
    if (this.openLevelWinFun == null)
      this.openLevelWinFun = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>("OpenLevelWindow");
    this.openLevelWinFun?.Action<int, Action>(cityID, closeCBFun);
  }

  public int GetBagItemCount(int itemID)
  {
    if (this.getBagItemCountFun == null)
      this.getBagItemCountFun = LuaEnvironment.LuaEnv.Global.GetInPath<XLua.LuaFunction>(nameof (GetBagItemCount));
    if (this.getBagItemCountFun != null)
      return this.getBagItemCountFun.Func<int, int>(itemID);
    LogManager.LuaLogError("GetBagItemCount Error");
    return 0;
  }

  public int GetItemMaxReachLevel(int itemID) => this.m_GetItemMaxReachLevel(itemID);

  public bool GetConnectNode(int nodeID) => this.m_GetConnectNode(nodeID);

  public List<ItemData> GetItemsByItemType(ItemType type) => this.m_GetItemsByItemType(type);

  public int GetInteractionWorkState(int systemID) => this.m_GetInteractionWorkState(systemID);

  public RepeatedField<int> GetNodeInteractionIDs(int nodeID)
  {
    return this.m_GetNodeInteractionIDs(nodeID);
  }

  public Dictionary<int, long> GetCraftWorkList() => this.m_GetCraftWorkList();

  public long GetSlotMachineRefreshTimeStamp() => this.m_GetSlotMachineRefreshTimeStamp();

  public int GetSlotMachinePlayedTimes() => this.m_GetSlotMachinePlayedTimes();

  public int GetPlayerLevel() => this.m_GetPlayerLevel();

  public bool GetCityUnlock(int cityID) => this.m_GetCityUnlock(cityID);

  public bool GetSystemBtnUnlock(int systemBtnShtID) => this.m_GetSystemBtnUnlock(systemBtnShtID);

  public int GetActiveBoostValue(int itemType) => this.m_GetBoostValue(itemType);

  public bool HasFullScreenWin() => this.m_LuaHasFullScreen();

  public bool TryOpenBroadcastWindow() => this.m_kLuaTryOpenBroadcastWindow();

  public int GetTeamMemberCount() => this.m_GetTeamMemberCount();

  public string GetFriendNote(int uid) => this.m_GetFriendNote(uid);

  public float GetNormalBuffVal(TechTreeBuffType techTreeBuffType)
  {
    return this.m_GetNormalBuffVal((int) techTreeBuffType);
  }

  public List<int> GetTechTreeIDs(TechTreeBuffType techTreeBuffType)
  {
    return this.m_GetTechTreeIDs((int) techTreeBuffType);
  }

  public string GetRivenModName(int levelID, int rivenType, Dictionary<int, float> attributes)
  {
    return this.m_GetRivenModName(levelID, rivenType, attributes);
  }

  public int GetPlayerTitleIconID() => this.m_GetPlayerTitleIconID();

  public EventData GetEventSvrDataById(int eventID) => this.m_GetEventSvrDataById(eventID);

  public Dictionary<int, TPS.Lua.StageEventInfo> GetMultiStageEventInfo(int eventID)
  {
    return this.m_GetMultiStageEventInfo(eventID);
  }

  public void OpenAfkTowerArrangementWindow(int levelID)
  {
    Action<int> arrangementWindow = this.m_OpenAfkTowerArrangementWindow;
    if (arrangementWindow == null)
      return;
    arrangementWindow(levelID);
  }

  public Dictionary<int, ItemData> GetAFKTowerTileData() => this.m_GetAFKTowerTileData();

  public List<int> GetLevelAlertBuffs(int levelID)
  {
    Func<int, List<int>> geAlertBuffsInfo = this.m_KLuaGeAlertBuffsInfo;
    return geAlertBuffsInfo == null ? (List<int>) null : geAlertBuffsInfo(levelID);
  }

  public List<int> GetLevelAlertMods(int levelID)
  {
    Func<int, List<int>> kluaGeAlertModsInfo = this.m_KLuaGeAlertModsInfo;
    return kluaGeAlertModsInfo == null ? (List<int>) null : kluaGeAlertModsInfo(levelID);
  }

  public List<SkillTreeData> GetFrameSKillInfo(int frameSeqID)
  {
    if (this.getFrameSkillInfoFun == null)
      this.getFrameSkillInfoFun = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>("GetFrameSkillInfo");
    if (this.getFrameSkillInfoFun != null)
      return this.getFrameSkillInfoFun.Func<int, List<SkillTreeData>>(frameSeqID);
    LogManager.LuaLogError("GetFrameSkillInfo is null");
    return (List<SkillTreeData>) null;
  }

  public void CheckLostMailReachMaxTips(int count, Action callBack)
  {
    if (this.mailDataMaxTipFun == null)
      this.mailDataMaxTipFun = LuaEnvironment.LuaEnv.Global.Get<XLua.LuaFunction>("CheckMailReachMaxTips");
    this.mailDataMaxTipFun?.Action<int, Action>(count, callBack);
  }
}
