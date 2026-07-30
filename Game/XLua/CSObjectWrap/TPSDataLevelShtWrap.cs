// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataLevelShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataLevelShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (LevelSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 6, 116, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataLevelShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataLevelShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "GetShowSubNameLg", new lua_CSFunction(TPSDataLevelShtWrap._m_GetShowSubNameLg));
    Utils.RegisterFunc(L, -3, "GetLevelTip_TextLg", new lua_CSFunction(TPSDataLevelShtWrap._m_GetLevelTip_TextLg));
    Utils.RegisterFunc(L, -3, "GetUILevelModeLg", new lua_CSFunction(TPSDataLevelShtWrap._m_GetUILevelModeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataLevelShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataLevelShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "VersionControl", new lua_CSFunction(TPSDataLevelShtWrap._g_get_VersionControl));
    Utils.RegisterFunc(L, -2, "NodeType", new lua_CSFunction(TPSDataLevelShtWrap._g_get_NodeType));
    Utils.RegisterFunc(L, -2, "WinContinue", new lua_CSFunction(TPSDataLevelShtWrap._g_get_WinContinue));
    Utils.RegisterFunc(L, -2, "LoseContinue", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LoseContinue));
    Utils.RegisterFunc(L, -2, "NeedBackPosition", new lua_CSFunction(TPSDataLevelShtWrap._g_get_NeedBackPosition));
    Utils.RegisterFunc(L, -2, "LoadingType", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LoadingType));
    Utils.RegisterFunc(L, -2, "StalkerFlag", new lua_CSFunction(TPSDataLevelShtWrap._g_get_StalkerFlag));
    Utils.RegisterFunc(L, -2, "ActivityEnemyFlag", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ActivityEnemyFlag));
    Utils.RegisterFunc(L, -2, "Chestling", new lua_CSFunction(TPSDataLevelShtWrap._g_get_Chestling));
    Utils.RegisterFunc(L, -2, "ChestlingSpawnPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ChestlingSpawnPool));
    Utils.RegisterFunc(L, -2, "ChestlingSpawner", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ChestlingSpawner));
    Utils.RegisterFunc(L, -2, "LevelType", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelType));
    Utils.RegisterFunc(L, -2, "LinkNode", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LinkNode));
    Utils.RegisterFunc(L, -2, "CameraMove", new lua_CSFunction(TPSDataLevelShtWrap._g_get_CameraMove));
    Utils.RegisterFunc(L, -2, "LinkTimeline", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LinkTimeline));
    Utils.RegisterFunc(L, -2, "EnemyAppearTimeline", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EnemyAppearTimeline));
    Utils.RegisterFunc(L, -2, "EndCameraMove", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EndCameraMove));
    Utils.RegisterFunc(L, -2, "InitialCutscene", new lua_CSFunction(TPSDataLevelShtWrap._g_get_InitialCutscene));
    Utils.RegisterFunc(L, -2, "StartCutscene", new lua_CSFunction(TPSDataLevelShtWrap._g_get_StartCutscene));
    Utils.RegisterFunc(L, -2, "BattleCutscenes", new lua_CSFunction(TPSDataLevelShtWrap._g_get_BattleCutscenes));
    Utils.RegisterFunc(L, -2, "EndCutscene", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EndCutscene));
    Utils.RegisterFunc(L, -2, "IsBattleCutsceneContinueBGM", new lua_CSFunction(TPSDataLevelShtWrap._g_get_IsBattleCutsceneContinueBGM));
    Utils.RegisterFunc(L, -2, "IsEndCutsceneContinueBGM", new lua_CSFunction(TPSDataLevelShtWrap._g_get_IsEndCutsceneContinueBGM));
    Utils.RegisterFunc(L, -2, "ExtraCHRAnimation", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ExtraCHRAnimation));
    Utils.RegisterFunc(L, -2, "StartFunGus", new lua_CSFunction(TPSDataLevelShtWrap._g_get_StartFunGus));
    Utils.RegisterFunc(L, -2, "BattleFunGus", new lua_CSFunction(TPSDataLevelShtWrap._g_get_BattleFunGus));
    Utils.RegisterFunc(L, -2, "EndFunGus", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EndFunGus));
    Utils.RegisterFunc(L, -2, "Timer", new lua_CSFunction(TPSDataLevelShtWrap._g_get_Timer));
    Utils.RegisterFunc(L, -2, "BattlePoint", new lua_CSFunction(TPSDataLevelShtWrap._g_get_BattlePoint));
    Utils.RegisterFunc(L, -2, "PeacePoint", new lua_CSFunction(TPSDataLevelShtWrap._g_get_PeacePoint));
    Utils.RegisterFunc(L, -2, "RoomPoint", new lua_CSFunction(TPSDataLevelShtWrap._g_get_RoomPoint));
    Utils.RegisterFunc(L, -2, "BattleEventPoint", new lua_CSFunction(TPSDataLevelShtWrap._g_get_BattleEventPoint));
    Utils.RegisterFunc(L, -2, "TrapPoint", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TrapPoint));
    Utils.RegisterFunc(L, -2, "TrashPoint", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TrashPoint));
    Utils.RegisterFunc(L, -2, "EventPoint", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EventPoint));
    Utils.RegisterFunc(L, -2, "LevelBaseCredit", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelBaseCredit));
    Utils.RegisterFunc(L, -2, "DialogueBubblePool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_DialogueBubblePool));
    Utils.RegisterFunc(L, -2, "SpecialLevelBuff", new lua_CSFunction(TPSDataLevelShtWrap._g_get_SpecialLevelBuff));
    Utils.RegisterFunc(L, -2, "RelicPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_RelicPool));
    Utils.RegisterFunc(L, -2, "OuterQuestPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_OuterQuestPool));
    Utils.RegisterFunc(L, -2, "OuterQuest", new lua_CSFunction(TPSDataLevelShtWrap._g_get_OuterQuest));
    Utils.RegisterFunc(L, -2, "JunctionQuest", new lua_CSFunction(TPSDataLevelShtWrap._g_get_JunctionQuest));
    Utils.RegisterFunc(L, -2, "Task", new lua_CSFunction(TPSDataLevelShtWrap._g_get_Task));
    Utils.RegisterFunc(L, -2, "ExtraTask", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ExtraTask));
    Utils.RegisterFunc(L, -2, "AchieveTask", new lua_CSFunction(TPSDataLevelShtWrap._g_get_AchieveTask));
    Utils.RegisterFunc(L, -2, "BattleEventPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_BattleEventPool));
    Utils.RegisterFunc(L, -2, "PeaceEventPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_PeaceEventPool));
    Utils.RegisterFunc(L, -2, "PuzzleLevel", new lua_CSFunction(TPSDataLevelShtWrap._g_get_PuzzleLevel));
    Utils.RegisterFunc(L, -2, "UseServerRoomRes", new lua_CSFunction(TPSDataLevelShtWrap._g_get_UseServerRoomRes));
    Utils.RegisterFunc(L, -2, "FixedRoom", new lua_CSFunction(TPSDataLevelShtWrap._g_get_FixedRoom));
    Utils.RegisterFunc(L, -2, "StartRoom", new lua_CSFunction(TPSDataLevelShtWrap._g_get_StartRoom));
    Utils.RegisterFunc(L, -2, "BattleRoomPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_BattleRoomPool));
    Utils.RegisterFunc(L, -2, "PeaceRoomPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_PeaceRoomPool));
    Utils.RegisterFunc(L, -2, "LevelEnmRelicRate", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelEnmRelicRate));
    Utils.RegisterFunc(L, -2, "LevelBossRelicRate", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelBossRelicRate));
    Utils.RegisterFunc(L, -2, "EnmRelicMax", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EnmRelicMax));
    Utils.RegisterFunc(L, -2, "BossRelicMax", new lua_CSFunction(TPSDataLevelShtWrap._g_get_BossRelicMax));
    Utils.RegisterFunc(L, -2, "EnmConsumablesRate", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EnmConsumablesRate));
    Utils.RegisterFunc(L, -2, "HitOffset", new lua_CSFunction(TPSDataLevelShtWrap._g_get_HitOffset));
    Utils.RegisterFunc(L, -2, "EnergyFix", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EnergyFix));
    Utils.RegisterFunc(L, -2, "MutationRate", new lua_CSFunction(TPSDataLevelShtWrap._g_get_MutationRate));
    Utils.RegisterFunc(L, -2, "MutationTimesMax", new lua_CSFunction(TPSDataLevelShtWrap._g_get_MutationTimesMax));
    Utils.RegisterFunc(L, -2, "MutationPool", new lua_CSFunction(TPSDataLevelShtWrap._g_get_MutationPool));
    Utils.RegisterFunc(L, -2, "ExtraReward", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ExtraReward));
    Utils.RegisterFunc(L, -2, "EnemyDrop", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EnemyDrop));
    Utils.RegisterFunc(L, -2, "EnemyLoot", new lua_CSFunction(TPSDataLevelShtWrap._g_get_EnemyLoot));
    Utils.RegisterFunc(L, -2, "InteractionLoot", new lua_CSFunction(TPSDataLevelShtWrap._g_get_InteractionLoot));
    Utils.RegisterFunc(L, -2, "InteractionLootNumber", new lua_CSFunction(TPSDataLevelShtWrap._g_get_InteractionLootNumber));
    Utils.RegisterFunc(L, -2, "LevelDrop", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelDrop));
    Utils.RegisterFunc(L, -2, "ExpRate", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ExpRate));
    Utils.RegisterFunc(L, -2, "TokenNumber", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TokenNumber));
    Utils.RegisterFunc(L, -2, "TokenCD", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TokenCD));
    Utils.RegisterFunc(L, -2, "WeakToken", new lua_CSFunction(TPSDataLevelShtWrap._g_get_WeakToken));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataLevelShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "DetailIcon", new lua_CSFunction(TPSDataLevelShtWrap._g_get_DetailIcon));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataLevelShtWrap._g_get_Describe));
    Utils.RegisterFunc(L, -2, "ShowSubName", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ShowSubName));
    Utils.RegisterFunc(L, -2, "InteractionHealthFix", new lua_CSFunction(TPSDataLevelShtWrap._g_get_InteractionHealthFix));
    Utils.RegisterFunc(L, -2, "InteractionAttackFix", new lua_CSFunction(TPSDataLevelShtWrap._g_get_InteractionAttackFix));
    Utils.RegisterFunc(L, -2, "StoryNumber", new lua_CSFunction(TPSDataLevelShtWrap._g_get_StoryNumber));
    Utils.RegisterFunc(L, -2, "InteractionShieldFix", new lua_CSFunction(TPSDataLevelShtWrap._g_get_InteractionShieldFix));
    Utils.RegisterFunc(L, -2, "LinkChapter", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LinkChapter));
    Utils.RegisterFunc(L, -2, "AlliedPreload", new lua_CSFunction(TPSDataLevelShtWrap._g_get_AlliedPreload));
    Utils.RegisterFunc(L, -2, "TemporaryCharacter", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TemporaryCharacter));
    Utils.RegisterFunc(L, -2, "SpecialCharacter", new lua_CSFunction(TPSDataLevelShtWrap._g_get_SpecialCharacter));
    Utils.RegisterFunc(L, -2, "TemporaryMecha", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TemporaryMecha));
    Utils.RegisterFunc(L, -2, "TemporaryServant", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TemporaryServant));
    Utils.RegisterFunc(L, -2, "TemporaryTower", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TemporaryTower));
    Utils.RegisterFunc(L, -2, "TemporaryTransformation", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TemporaryTransformation));
    Utils.RegisterFunc(L, -2, "RequireMecha", new lua_CSFunction(TPSDataLevelShtWrap._g_get_RequireMecha));
    Utils.RegisterFunc(L, -2, "RequireTower", new lua_CSFunction(TPSDataLevelShtWrap._g_get_RequireTower));
    Utils.RegisterFunc(L, -2, "StartTimeLevelFix", new lua_CSFunction(TPSDataLevelShtWrap._g_get_StartTimeLevelFix));
    Utils.RegisterFunc(L, -2, "LinkExplorationTask", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LinkExplorationTask));
    Utils.RegisterFunc(L, -2, "LinkResourceSht", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LinkResourceSht));
    Utils.RegisterFunc(L, -2, "LevelArchiveIcon", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelArchiveIcon));
    Utils.RegisterFunc(L, -2, "InitialGold", new lua_CSFunction(TPSDataLevelShtWrap._g_get_InitialGold));
    Utils.RegisterFunc(L, -2, "LevelTip_Node", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelTip_Node));
    Utils.RegisterFunc(L, -2, "LevelTip_Icon", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelTip_Icon));
    Utils.RegisterFunc(L, -2, "LevelTip_Text", new lua_CSFunction(TPSDataLevelShtWrap._g_get_LevelTip_Text));
    Utils.RegisterFunc(L, -2, "StartLevelRes", new lua_CSFunction(TPSDataLevelShtWrap._g_get_StartLevelRes));
    Utils.RegisterFunc(L, -2, "UILevelMode", new lua_CSFunction(TPSDataLevelShtWrap._g_get_UILevelMode));
    Utils.RegisterFunc(L, -2, "UILevelMode2", new lua_CSFunction(TPSDataLevelShtWrap._g_get_UILevelMode2));
    Utils.RegisterFunc(L, -2, "ActivityScoreRequired", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ActivityScoreRequired));
    Utils.RegisterFunc(L, -2, "ActivityRewards", new lua_CSFunction(TPSDataLevelShtWrap._g_get_ActivityRewards));
    Utils.RegisterFunc(L, -2, "PushpinList", new lua_CSFunction(TPSDataLevelShtWrap._g_get_PushpinList));
    Utils.RegisterFunc(L, -2, "TowerNumber", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TowerNumber));
    Utils.RegisterFunc(L, -2, "RoundType", new lua_CSFunction(TPSDataLevelShtWrap._g_get_RoundType));
    Utils.RegisterFunc(L, -2, "RoundRewardShow", new lua_CSFunction(TPSDataLevelShtWrap._g_get_RoundRewardShow));
    Utils.RegisterFunc(L, -2, "IsAsynchronousEvacuation", new lua_CSFunction(TPSDataLevelShtWrap._g_get_IsAsynchronousEvacuation));
    Utils.RegisterFunc(L, -2, "IsAFK", new lua_CSFunction(TPSDataLevelShtWrap._g_get_IsAFK));
    Utils.RegisterFunc(L, -2, "MapAsset", new lua_CSFunction(TPSDataLevelShtWrap._g_get_MapAsset));
    Utils.RegisterFunc(L, -2, "RogueMap", new lua_CSFunction(TPSDataLevelShtWrap._g_get_RogueMap));
    Utils.RegisterFunc(L, -2, "TownInteractionData", new lua_CSFunction(TPSDataLevelShtWrap._g_get_TownInteractionData));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataLevelShtWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        LevelSht o = new LevelSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.LevelSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((LevelSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((LevelSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowSubNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showSubNameLg = ((LevelSht) objectTranslator.FastGetCSObj(L, 1)).GetShowSubNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showSubNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetLevelTip_TextLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string levelTipTextLg = ((LevelSht) objectTranslator.FastGetCSObj(L, 1)).GetLevelTip_TextLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, levelTipTextLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetUILevelModeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string uiLevelModeLg = ((LevelSht) objectTranslator.FastGetCSObj(L, 1)).GetUILevelModeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, uiLevelModeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_VersionControl(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.VersionControl);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NodeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataNodeType(L, csObj.NodeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WinContinue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataLevelContinue(L, csObj.WinContinue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LoseContinue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataLevelContinue(L, csObj.LoseContinue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NeedBackPosition(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.NeedBackPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LoadingType(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LoadingType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StalkerFlag(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StalkerFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActivityEnemyFlag(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ActivityEnemyFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Chestling(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Chestling);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChestlingSpawnPool(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChestlingSpawnPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChestlingSpawner(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChestlingSpawner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataLevelType(L, csObj.LevelType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkNode(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkNode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CameraMove(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CameraMove);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkTimeline(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LinkTimeline);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyAppearTimeline(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnemyAppearTimeline);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EndCameraMove(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EndCameraMove);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InitialCutscene(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.InitialCutscene);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartCutscene(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StartCutscene);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleCutscenes(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BattleCutscenes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EndCutscene(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EndCutscene);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsBattleCutsceneContinueBGM(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.IsBattleCutsceneContinueBGM);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsEndCutsceneContinueBGM(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.IsEndCutsceneContinueBGM);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraCHRAnimation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ExtraCHRAnimation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartFunGus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StartFunGus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleFunGus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BattleFunGus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EndFunGus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EndFunGus);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Timer(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Timer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattlePoint(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BattlePoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PeacePoint(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.PeacePoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoomPoint(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RoomPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleEventPoint(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BattleEventPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TrapPoint(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TrapPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TrashPoint(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TrashPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EventPoint(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EventPoint);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelBaseCredit(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LevelBaseCredit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DialogueBubblePool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DialogueBubblePool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialLevelBuff(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpecialLevelBuff);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RelicPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RelicPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OuterQuestPool(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OuterQuestPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OuterQuest(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OuterQuest);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_JunctionQuest(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.JunctionQuest);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Task(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Task);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraTask(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ExtraTask);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AchieveTask(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AchieveTask);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleEventPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BattleEventPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PeaceEventPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PeaceEventPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PuzzleLevel(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PuzzleLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UseServerRoomRes(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UseServerRoomRes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FixedRoom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FixedRoom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartRoom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StartRoom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleRoomPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BattleRoomPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PeaceRoomPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PeaceRoomPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelEnmRelicRate(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LevelEnmRelicRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelBossRelicRate(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.LevelBossRelicRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnmRelicMax(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EnmRelicMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BossRelicMax(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.BossRelicMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnmConsumablesRate(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.EnmConsumablesRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HitOffset(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HitOffset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnergyFix(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.EnergyFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MutationRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MutationRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MutationTimesMax(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MutationTimesMax);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MutationPool(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.MutationPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExtraReward(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ExtraReward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyDrop(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EnemyDrop);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyLoot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EnemyLoot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionLoot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.InteractionLoot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionLootNumber(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.InteractionLootNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelDrop(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.LevelDrop);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ExpRate(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.ExpRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TokenNumber(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TokenNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TokenCD(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TokenCD);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeakToken(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeakToken);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DetailIcon(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DetailIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Describe(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowSubName(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowSubName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionHealthFix(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.InteractionHealthFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionAttackFix(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.InteractionAttackFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StoryNumber(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StoryNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractionShieldFix(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.InteractionShieldFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkChapter(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkChapter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AlliedPreload(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AlliedPreload);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TemporaryCharacter(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TemporaryCharacter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SpecialCharacter(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SpecialCharacter);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TemporaryMecha(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TemporaryMecha);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TemporaryServant(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TemporaryServant);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TemporaryTower(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TemporaryTower);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TemporaryTransformation(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TemporaryTransformation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RequireMecha(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RequireMecha);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RequireTower(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RequireTower);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartTimeLevelFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StartTimeLevelFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkExplorationTask(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkExplorationTask);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkResourceSht(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkResourceSht);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelArchiveIcon(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LevelArchiveIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InitialGold(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.InitialGold);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelTip_Node(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LevelTip_Node);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelTip_Icon(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LevelTip_Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelTip_Text(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.LevelTip_Text);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StartLevelRes(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.StartLevelRes);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UILevelMode(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.UILevelMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UILevelMode2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataUILevelMode(L, csObj.UILevelMode2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActivityScoreRequired(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ActivityScoreRequired);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ActivityRewards(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ActivityRewards);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PushpinList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.PushpinList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TowerNumber(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TowerNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoundType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataRoundType(L, csObj.RoundType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RoundRewardShow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      LevelSht csObj = (LevelSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RoundRewardShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsAsynchronousEvacuation(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsAsynchronousEvacuation);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsAFK(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsAFK);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MapAsset(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MapAsset);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RogueMap(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RogueMap);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TownInteractionData(IntPtr L)
  {
    try
    {
      LevelSht csObj = (LevelSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TownInteractionData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
