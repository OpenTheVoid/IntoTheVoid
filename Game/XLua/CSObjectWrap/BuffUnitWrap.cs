// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.BuffUnitWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.RunTime.Skill;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class BuffUnitWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (BuffUnit);
    Utils.BeginObjectRegister(type, L, translator, 0, 85, 23, 11);
    Utils.RegisterFunc(L, -3, "AddAttrFlag", new lua_CSFunction(BuffUnitWrap._m_AddAttrFlag));
    Utils.RegisterFunc(L, -3, "HasAttrFlag", new lua_CSFunction(BuffUnitWrap._m_HasAttrFlag));
    Utils.RegisterFunc(L, -3, "RemoveAttrFlag", new lua_CSFunction(BuffUnitWrap._m_RemoveAttrFlag));
    Utils.RegisterFunc(L, -3, "ResetIntervalTimer", new lua_CSFunction(BuffUnitWrap._m_ResetIntervalTimer));
    Utils.RegisterFunc(L, -3, "OnInit", new lua_CSFunction(BuffUnitWrap._m_OnInit));
    Utils.RegisterFunc(L, -3, "OnCreate", new lua_CSFunction(BuffUnitWrap._m_OnCreate));
    Utils.RegisterFunc(L, -3, "OnBuffCreate", new lua_CSFunction(BuffUnitWrap._m_OnBuffCreate));
    Utils.RegisterFunc(L, -3, "OnBuffStart", new lua_CSFunction(BuffUnitWrap._m_OnBuffStart));
    Utils.RegisterFunc(L, -3, "OnBuffRefresh", new lua_CSFunction(BuffUnitWrap._m_OnBuffRefresh));
    Utils.RegisterFunc(L, -3, "OnDestroy", new lua_CSFunction(BuffUnitWrap._m_OnDestroy));
    Utils.RegisterFunc(L, -3, "IsInStatus", new lua_CSFunction(BuffUnitWrap._m_IsInStatus));
    Utils.RegisterFunc(L, -3, "AddStatus", new lua_CSFunction(BuffUnitWrap._m_AddStatus));
    Utils.RegisterFunc(L, -3, "RemoveStatus", new lua_CSFunction(BuffUnitWrap._m_RemoveStatus));
    Utils.RegisterFunc(L, -3, "UpdatePhysicFlag", new lua_CSFunction(BuffUnitWrap._m_UpdatePhysicFlag));
    Utils.RegisterFunc(L, -3, "SetUpdateFlag", new lua_CSFunction(BuffUnitWrap._m_SetUpdateFlag));
    Utils.RegisterFunc(L, -3, "OnRecycle", new lua_CSFunction(BuffUnitWrap._m_OnRecycle));
    Utils.RegisterFunc(L, -3, "ChangeBuffAttrConfig", new lua_CSFunction(BuffUnitWrap._m_ChangeBuffAttrConfig));
    Utils.RegisterFunc(L, -3, "RefreshAttrToTarget", new lua_CSFunction(BuffUnitWrap._m_RefreshAttrToTarget));
    Utils.RegisterFunc(L, -3, "Update", new lua_CSFunction(BuffUnitWrap._m_Update));
    Utils.RegisterFunc(L, -3, "ResetDelayRemoveTimer", new lua_CSFunction(BuffUnitWrap._m_ResetDelayRemoveTimer));
    Utils.RegisterFunc(L, -3, "OnBuffRemove", new lua_CSFunction(BuffUnitWrap._m_OnBuffRemove));
    Utils.RegisterFunc(L, -3, "OnBuffDestroy", new lua_CSFunction(BuffUnitWrap._m_OnBuffDestroy));
    Utils.RegisterFunc(L, -3, "OnBuffDeadTime", new lua_CSFunction(BuffUnitWrap._m_OnBuffDeadTime));
    Utils.RegisterFunc(L, -3, "OnBuffBeRemoved", new lua_CSFunction(BuffUnitWrap._m_OnBuffBeRemoved));
    Utils.RegisterFunc(L, -3, "TriggerEventListen", new lua_CSFunction(BuffUnitWrap._m_TriggerEventListen));
    Utils.RegisterFunc(L, -3, "RegisterEvents", new lua_CSFunction(BuffUnitWrap._m_RegisterEvents));
    Utils.RegisterFunc(L, -3, "RegisterGlobalEvent", new lua_CSFunction(BuffUnitWrap._m_RegisterGlobalEvent));
    Utils.RegisterFunc(L, -3, "UnregisterEventsOnDead", new lua_CSFunction(BuffUnitWrap._m_UnregisterEventsOnDead));
    Utils.RegisterFunc(L, -3, "OnHitOtherEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnHitOtherEventFunc));
    Utils.RegisterFunc(L, -3, "OnHitOtherAfterEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnHitOtherAfterEventFunc));
    Utils.RegisterFunc(L, -3, "OnHitOtherBeforeEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnHitOtherBeforeEventFunc));
    Utils.RegisterFunc(L, -3, "OnHitEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnHitEventFunc));
    Utils.RegisterFunc(L, -3, "OnHitAfterEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnHitAfterEventFunc));
    Utils.RegisterFunc(L, -3, "CalculateDamageBeforeEventFunc", new lua_CSFunction(BuffUnitWrap._m_CalculateDamageBeforeEventFunc));
    Utils.RegisterFunc(L, -3, "CalculateBeDamageBeforeEventFunc", new lua_CSFunction(BuffUnitWrap._m_CalculateBeDamageBeforeEventFunc));
    Utils.RegisterFunc(L, -3, "CalculateDamageAfterEventFunc", new lua_CSFunction(BuffUnitWrap._m_CalculateDamageAfterEventFunc));
    Utils.RegisterFunc(L, -3, "CalculateBeDamageAfterEventFunc", new lua_CSFunction(BuffUnitWrap._m_CalculateBeDamageAfterEventFunc));
    Utils.RegisterFunc(L, -3, "OnKillOtherEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnKillOtherEventFunc));
    Utils.RegisterFunc(L, -3, "OnKillOtherBeforeEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnKillOtherBeforeEventFunc));
    Utils.RegisterFunc(L, -3, "OnInteractEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnInteractEventFunc));
    Utils.RegisterFunc(L, -3, "OnInteractEndEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnInteractEndEventFunc));
    Utils.RegisterFunc(L, -3, "OnSkillStartFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillStartFunc));
    Utils.RegisterFunc(L, -3, "OnSkillCreateEntityBeforeFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillCreateEntityBeforeFunc));
    Utils.RegisterFunc(L, -3, "OnSkillCreateEntityAfterFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillCreateEntityAfterFunc));
    Utils.RegisterFunc(L, -3, "OnSkillStartCoolDownFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillStartCoolDownFunc));
    Utils.RegisterFunc(L, -3, "OnSkillEndCoolDownFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillEndCoolDownFunc));
    Utils.RegisterFunc(L, -3, "OnSkillCompleteFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillCompleteFunc));
    Utils.RegisterFunc(L, -3, "OnSkillEnergyCost", new lua_CSFunction(BuffUnitWrap._m_OnSkillEnergyCost));
    Utils.RegisterFunc(L, -3, "OnCharacterEnterRoomFunc", new lua_CSFunction(BuffUnitWrap._m_OnCharacterEnterRoomFunc));
    Utils.RegisterFunc(L, -3, "AfterAddBuffFunc", new lua_CSFunction(BuffUnitWrap._m_AfterAddBuffFunc));
    Utils.RegisterFunc(L, -3, "OnRemoveBuffFunc", new lua_CSFunction(BuffUnitWrap._m_OnRemoveBuffFunc));
    Utils.RegisterFunc(L, -3, "AfterRemoveBuffFunc", new lua_CSFunction(BuffUnitWrap._m_AfterRemoveBuffFunc));
    Utils.RegisterFunc(L, -3, "AfterAddBuffOtherFunc", new lua_CSFunction(BuffUnitWrap._m_AfterAddBuffOtherFunc));
    Utils.RegisterFunc(L, -3, "OnBeforeCreateEntitiesFunc", new lua_CSFunction(BuffUnitWrap._m_OnBeforeCreateEntitiesFunc));
    Utils.RegisterFunc(L, -3, "OnDestroyEntityFunc", new lua_CSFunction(BuffUnitWrap._m_OnDestroyEntityFunc));
    Utils.RegisterFunc(L, -3, "OnEntityInvalidFunc", new lua_CSFunction(BuffUnitWrap._m_OnEntityInvalidFunc));
    Utils.RegisterFunc(L, -3, "OnBreakAttachPointFunc", new lua_CSFunction(BuffUnitWrap._m_OnBreakAttachPointFunc));
    Utils.RegisterFunc(L, -3, "OnBreakOtherAttachPointFunc", new lua_CSFunction(BuffUnitWrap._m_OnBreakOtherAttachPointFunc));
    Utils.RegisterFunc(L, -3, "OnShowOrHideWeaknessEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnShowOrHideWeaknessEventFunc));
    Utils.RegisterFunc(L, -3, "OnBeginReloadFunc", new lua_CSFunction(BuffUnitWrap._m_OnBeginReloadFunc));
    Utils.RegisterFunc(L, -3, "OnReloadingFunc", new lua_CSFunction(BuffUnitWrap._m_OnReloadingFunc));
    Utils.RegisterFunc(L, -3, "OnReloadCompleteFunc", new lua_CSFunction(BuffUnitWrap._m_OnReloadCompleteFunc));
    Utils.RegisterFunc(L, -3, "OnAddDotBuffFunc", new lua_CSFunction(BuffUnitWrap._m_OnAddDotBuffFunc));
    Utils.RegisterFunc(L, -3, "OnCharacterLoginBattleImmediately", new lua_CSFunction(BuffUnitWrap._m_OnCharacterLoginBattleImmediately));
    Utils.RegisterFunc(L, -3, "OnCharacterExitBattleImmediately", new lua_CSFunction(BuffUnitWrap._m_OnCharacterExitBattleImmediately));
    Utils.RegisterFunc(L, -3, "OnSkillN2StartFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillN2StartFunc));
    Utils.RegisterFunc(L, -3, "OnSkillN2UpdateFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillN2UpdateFunc));
    Utils.RegisterFunc(L, -3, "OnSkillN2StopFunc", new lua_CSFunction(BuffUnitWrap._m_OnSkillN2StopFunc));
    Utils.RegisterFunc(L, -3, "OnHitWeaknessesEventFunc", new lua_CSFunction(BuffUnitWrap._m_OnHitWeaknessesEventFunc));
    Utils.RegisterFunc(L, -3, "OnCrushOtherShiele", new lua_CSFunction(BuffUnitWrap._m_OnCrushOtherShiele));
    Utils.RegisterFunc(L, -3, "OnShieldBeHitFunc", new lua_CSFunction(BuffUnitWrap._m_OnShieldBeHitFunc));
    Utils.RegisterFunc(L, -3, "OnShieldBeCrushFunc", new lua_CSFunction(BuffUnitWrap._m_OnShieldBeCrushFunc));
    Utils.RegisterFunc(L, -3, "OnAllShieldBeHitFunc", new lua_CSFunction(BuffUnitWrap._m_OnAllShieldBeHitFunc));
    Utils.RegisterFunc(L, -3, "OnSelfShieldBeCrushFunc", new lua_CSFunction(BuffUnitWrap._m_OnSelfShieldBeCrushFunc));
    Utils.RegisterFunc(L, -3, "OnShieldBeRmvFunc", new lua_CSFunction(BuffUnitWrap._m_OnShieldBeRmvFunc));
    Utils.RegisterFunc(L, -3, "EnterOrExitFightFunc", new lua_CSFunction(BuffUnitWrap._m_EnterOrExitFightFunc));
    Utils.RegisterFunc(L, -3, "OnAttrValueChange", new lua_CSFunction(BuffUnitWrap._m_OnAttrValueChange));
    Utils.RegisterFunc(L, -3, "OnAnimationEvent", new lua_CSFunction(BuffUnitWrap._m_OnAnimationEvent));
    Utils.RegisterFunc(L, -3, "OnResurrect", new lua_CSFunction(BuffUnitWrap._m_OnResurrect));
    Utils.RegisterFunc(L, -3, "OnAlliedUnitCreate", new lua_CSFunction(BuffUnitWrap._m_OnAlliedUnitCreate));
    Utils.RegisterFunc(L, -3, "OnGameGlobalTimeScale", new lua_CSFunction(BuffUnitWrap._m_OnGameGlobalTimeScale));
    Utils.RegisterFunc(L, -3, "OnGameStateChange", new lua_CSFunction(BuffUnitWrap._m_OnGameStateChange));
    Utils.RegisterFunc(L, -3, "SaveTpsData", new lua_CSFunction(BuffUnitWrap._m_SaveTpsData));
    Utils.RegisterFunc(L, -3, "ShowLuaBuffUI", new lua_CSFunction(BuffUnitWrap._m_ShowLuaBuffUI));
    Utils.RegisterFunc(L, -3, "ShowBuffUI", new lua_CSFunction(BuffUnitWrap._m_ShowBuffUI));
    Utils.RegisterFunc(L, -2, "BuffSht", new lua_CSFunction(BuffUnitWrap._g_get_BuffSht));
    Utils.RegisterFunc(L, -2, "Target", new lua_CSFunction(BuffUnitWrap._g_get_Target));
    Utils.RegisterFunc(L, -2, "buffLayer", new lua_CSFunction(BuffUnitWrap._g_get_buffLayer));
    Utils.RegisterFunc(L, -2, "BuffType", new lua_CSFunction(BuffUnitWrap._g_get_BuffType));
    Utils.RegisterFunc(L, -2, "SharedDestParamsArray", new lua_CSFunction(BuffUnitWrap._g_get_SharedDestParamsArray));
    Utils.RegisterFunc(L, -2, "BuffFlag", new lua_CSFunction(BuffUnitWrap._g_get_BuffFlag));
    Utils.RegisterFunc(L, -2, "BuffImmuneFlag", new lua_CSFunction(BuffUnitWrap._g_get_BuffImmuneFlag));
    Utils.RegisterFunc(L, -2, "BuffRemoveFlag", new lua_CSFunction(BuffUnitWrap._g_get_BuffRemoveFlag));
    Utils.RegisterFunc(L, -2, "BuffTag", new lua_CSFunction(BuffUnitWrap._g_get_BuffTag));
    Utils.RegisterFunc(L, -2, "BuffImmuneTag", new lua_CSFunction(BuffUnitWrap._g_get_BuffImmuneTag));
    Utils.RegisterFunc(L, -2, "IntervalTimer", new lua_CSFunction(BuffUnitWrap._g_get_IntervalTimer));
    Utils.RegisterFunc(L, -2, "TotalDurationTime", new lua_CSFunction(BuffUnitWrap._g_get_TotalDurationTime));
    Utils.RegisterFunc(L, -2, "RemainDurationTime", new lua_CSFunction(BuffUnitWrap._g_get_RemainDurationTime));
    Utils.RegisterFunc(L, -2, "TagLevel", new lua_CSFunction(BuffUnitWrap._g_get_TagLevel));
    Utils.RegisterFunc(L, -2, "BuffState", new lua_CSFunction(BuffUnitWrap._g_get_BuffState));
    Utils.RegisterFunc(L, -2, "MaxStack", new lua_CSFunction(BuffUnitWrap._g_get_MaxStack));
    Utils.RegisterFunc(L, -2, "CanStack", new lua_CSFunction(BuffUnitWrap._g_get_CanStack));
    Utils.RegisterFunc(L, -2, "SnapShot", new lua_CSFunction(BuffUnitWrap._g_get_SnapShot));
    Utils.RegisterFunc(L, -2, "GetOwner", new lua_CSFunction(BuffUnitWrap._g_get_GetOwner));
    Utils.RegisterFunc(L, -2, "GetExcelID", new lua_CSFunction(BuffUnitWrap._g_get_GetExcelID));
    Utils.RegisterFunc(L, -2, "SaveData", new lua_CSFunction(BuffUnitWrap._g_get_SaveData));
    Utils.RegisterFunc(L, -2, "AttrDirty", new lua_CSFunction(BuffUnitWrap._g_get_AttrDirty));
    Utils.RegisterFunc(L, -2, "EffectNumber", new lua_CSFunction(BuffUnitWrap._g_get_EffectNumber));
    Utils.RegisterFunc(L, -1, "BuffSht", new lua_CSFunction(BuffUnitWrap._s_set_BuffSht));
    Utils.RegisterFunc(L, -1, "Target", new lua_CSFunction(BuffUnitWrap._s_set_Target));
    Utils.RegisterFunc(L, -1, "buffLayer", new lua_CSFunction(BuffUnitWrap._s_set_buffLayer));
    Utils.RegisterFunc(L, -1, "SharedDestParamsArray", new lua_CSFunction(BuffUnitWrap._s_set_SharedDestParamsArray));
    Utils.RegisterFunc(L, -1, "IntervalTimer", new lua_CSFunction(BuffUnitWrap._s_set_IntervalTimer));
    Utils.RegisterFunc(L, -1, "TotalDurationTime", new lua_CSFunction(BuffUnitWrap._s_set_TotalDurationTime));
    Utils.RegisterFunc(L, -1, "MaxStack", new lua_CSFunction(BuffUnitWrap._s_set_MaxStack));
    Utils.RegisterFunc(L, -1, "SnapShot", new lua_CSFunction(BuffUnitWrap._s_set_SnapShot));
    Utils.RegisterFunc(L, -1, "SaveData", new lua_CSFunction(BuffUnitWrap._s_set_SaveData));
    Utils.RegisterFunc(L, -1, "AttrDirty", new lua_CSFunction(BuffUnitWrap._s_set_AttrDirty));
    Utils.RegisterFunc(L, -1, "EffectNumber", new lua_CSFunction(BuffUnitWrap._s_set_EffectNumber));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(BuffUnitWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "OnGlobalGameStart", new lua_CSFunction(BuffUnitWrap._m_OnGlobalGameStart_xlua_st_));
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
        BuffUnit o = new BuffUnit();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BuffUnit constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddAttrFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffUnit.BuffRefreshFlag v;
      objectTranslator.Get<BuffUnit.BuffRefreshFlag>(L, 2, out v);
      csObj.AddAttrFlag(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_HasAttrFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffUnit.BuffRefreshFlag v;
      objectTranslator.Get<BuffUnit.BuffRefreshFlag>(L, 2, out v);
      bool stackPos = csObj.HasAttrFlag(v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAttrFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffUnit.BuffRefreshFlag v;
      objectTranslator.Get<BuffUnit.BuffRefreshFlag>(L, 2, out v);
      csObj.RemoveAttrFlag(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetIntervalTimer(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetIntervalTimer();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnInit(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnInit();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCreate(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCreate();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBuffCreate(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBuffCreate();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBuffStart(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBuffStart();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBuffRefresh(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBuffRefresh();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDestroy(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDestroy();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInStatus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffStatus v;
      objectTranslator.Get<BuffStatus>(L, 2, out v);
      bool stackPos = csObj.IsInStatus(v);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddStatus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffStatus v;
      objectTranslator.Get<BuffStatus>(L, 2, out v);
      csObj.AddStatus(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveStatus(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffStatus v;
      objectTranslator.Get<BuffStatus>(L, 2, out v);
      csObj.RemoveStatus(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UpdatePhysicFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).UpdatePhysicFlag((BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUpdateFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).SetUpdateFlag((BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit)), XLua.LuaDLL.Lua.xlua_tointeger(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnRecycle(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRecycle();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ChangeBuffAttrConfig(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      AttributeType val;
      objectTranslator.Get(L, 2, out val);
      BuffUnit.BuffAddAttrType v;
      objectTranslator.Get<BuffUnit.BuffAddAttrType>(L, 3, out v);
      float num = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      csObj.ChangeBuffAttrConfig(val, v, num);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RefreshAttrToTarget(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        bool force = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        bool reverse = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        csObj.RefreshAttrToTarget(force, reverse);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool force = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.RefreshAttrToTarget(force);
        return 0;
      }
      if (num == 1)
      {
        csObj.RefreshAttrToTarget();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BuffUnit.RefreshAttrToTarget!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Update(IntPtr L)
  {
    try
    {
      ((BaseUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update((float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ResetDelayRemoveTimer(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool resetElapsedTime = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        csObj.ResetDelayRemoveTimer(resetElapsedTime);
        return 0;
      }
      if (num == 1)
      {
        csObj.ResetDelayRemoveTimer();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BuffUnit.ResetDelayRemoveTimer!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBuffRemove(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBuffRemove();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBuffDestroy(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBuffDestroy();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBuffDeadTime(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBuffDeadTime();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBuffBeRemoved(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBuffBeRemoved();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TriggerEventListen(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TriggerEventListen(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterEvents(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterEvents();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RegisterGlobalEvent(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffTriggerEventType v;
      objectTranslator.Get<BuffTriggerEventType>(L, 2, out v);
      csObj.RegisterGlobalEvent(v);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnGlobalGameStart_xlua_st_(IntPtr L)
  {
    try
    {
      BuffUnit.OnGlobalGameStart();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UnregisterEventsOnDead(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregisterEventsOnDead();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnHitOtherEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnHitOtherEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnHitOtherAfterEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnHitOtherAfterEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnHitOtherBeforeEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnHitOtherBeforeEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnHitEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnHitEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnHitAfterEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnHitAfterEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateDamageBeforeEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).CalculateDamageBeforeEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateBeDamageBeforeEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).CalculateBeDamageBeforeEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateDamageAfterEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).CalculateDamageAfterEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateBeDamageAfterEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).CalculateBeDamageAfterEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnKillOtherEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnKillOtherEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnKillOtherBeforeEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnKillOtherBeforeEventFunc((DamageProcessInfo) objectTranslator.GetObject(L, 2, typeof (DamageProcessInfo)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnInteractEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnInteractEventFunc((EntityUnit) objectTranslator.GetObject(L, 2, typeof (EntityUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnInteractEndEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnInteractEndEventFunc((EntityUnit) objectTranslator.GetObject(L, 2, typeof (EntityUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillStartFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillStartFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillCreateEntityBeforeFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillCreateEntityBeforeFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillCreateEntityAfterFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillCreateEntityAfterFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillStartCoolDownFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillStartCoolDownFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillEndCoolDownFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillEndCoolDownFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillCompleteFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillCompleteFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillEnergyCost(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillEnergyCost((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCharacterEnterRoomFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCharacterEnterRoomFunc(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AfterAddBuffFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).AfterAddBuffFunc((BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnRemoveBuffFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnRemoveBuffFunc((BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AfterRemoveBuffFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).AfterRemoveBuffFunc((BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AfterAddBuffOtherFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).AfterAddBuffOtherFunc((BuffUnit) objectTranslator.GetObject(L, 2, typeof (BuffUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeforeCreateEntitiesFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnBeforeCreateEntitiesFunc((EntityMetaInfo) objectTranslator.GetObject(L, 2, typeof (EntityMetaInfo)), (EntityComposer) objectTranslator.GetObject(L, 3, typeof (EntityComposer)), (EntityUnit[]) objectTranslator.GetObject(L, 4, typeof (EntityUnit[])));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnDestroyEntityFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnDestroyEntityFunc((EntityUnit) objectTranslator.GetObject(L, 2, typeof (EntityUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnEntityInvalidFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnEntityInvalidFunc((EntityUnit) objectTranslator.GetObject(L, 2, typeof (EntityUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBreakAttachPointFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnBreakAttachPointFunc((BeAttachPointUnit) objectTranslator.GetObject(L, 2, typeof (BeAttachPointUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBreakOtherAttachPointFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnBreakOtherAttachPointFunc((BeAttachPointUnit) objectTranslator.GetObject(L, 2, typeof (BeAttachPointUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnShowOrHideWeaknessEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnShowOrHideWeaknessEventFunc((BeAttachPointUnit) objectTranslator.GetObject(L, 2, typeof (BeAttachPointUnit)), XLua.LuaDLL.Lua.lua_toboolean(L, 3));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnBeginReloadFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnBeginReloadFunc(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnReloadingFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReloadingFunc(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnReloadCompleteFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReloadCompleteFunc(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAddDotBuffFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      DotInfo curCount = (DotInfo) objectTranslator.GetObject(L, 2, typeof (DotInfo));
      ElementFlag val;
      objectTranslator.Get(L, 3, out val);
      csObj.OnAddDotBuffFunc(curCount, val);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCharacterLoginBattleImmediately(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnCharacterLoginBattleImmediately((CharacterUnit) objectTranslator.GetObject(L, 2, typeof (CharacterUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCharacterExitBattleImmediately(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnCharacterExitBattleImmediately((CharacterUnit) objectTranslator.GetObject(L, 2, typeof (CharacterUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillN2StartFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillN2StartFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillN2UpdateFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillN2UpdateFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSkillN2StopFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnSkillN2StopFunc((SkillUnitBase) objectTranslator.GetObject(L, 2, typeof (SkillUnitBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnHitWeaknessesEventFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnHitWeaknessesEventFunc((BeAttachPointUnit) objectTranslator.GetObject(L, 2, typeof (BeAttachPointUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnCrushOtherShiele(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnCrushOtherShiele((BeUnit) objectTranslator.GetObject(L, 2, typeof (BeUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnShieldBeHitFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnShieldBeHitFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnShieldBeCrushFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnShieldBeCrushFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAllShieldBeHitFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAllShieldBeHitFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnSelfShieldBeCrushFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnSelfShieldBeCrushFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnShieldBeRmvFunc(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnShieldBeRmvFunc();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_EnterOrExitFightFunc(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).EnterOrExitFightFunc((RoomBase) objectTranslator.GetObject(L, 2, typeof (RoomBase)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAttrValueChange(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
      int attr = num1;
      double finaleValue = (double) num2;
      double changedValue = (double) num3;
      csObj.OnAttrValueChange(attr, (float) finaleValue, (float) changedValue);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAnimationEvent(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int animationType = num1;
      int eventIndex = num2;
      csObj.OnAnimationEvent(animationType, eventIndex);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnResurrect(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnResurrect();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAlliedUnitCreate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).OnAlliedUnitCreate((AlliedUnit) objectTranslator.GetObject(L, 2, typeof (AlliedUnit)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnGameGlobalTimeScale(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGameGlobalTimeScale();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnGameStateChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.OnGameStateChange();
          return 0;
        case 2:
          if (objectTranslator.Assignable<GameState>(L, 2))
          {
            GameState v;
            objectTranslator.Get<GameState>(L, 2, out v);
            csObj.OnGameStateChange(v);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to BuffUnit.OnGameStateChange!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SaveTpsData(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SaveTpsData();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowLuaBuffUI(IntPtr L)
  {
    try
    {
      bool stackPos = ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowLuaBuffUI();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ShowBuffUI(IntPtr L)
  {
    try
    {
      bool stackPos = ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShowBuffUI();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffSht(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuffSht);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Target(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, (object) csObj.Target);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_buffLayer(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.buffLayer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataBuffType(L, csObj.BuffType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SharedDestParamsArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SharedDestParamsArray);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuffFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffImmuneFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuffImmuneFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffRemoveFlag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuffRemoveFlag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuffTag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffImmuneTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuffImmuneTag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IntervalTimer(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IntervalTimer);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TotalDurationTime(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TotalDurationTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RemainDurationTime(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.RemainDurationTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TagLevel(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.TagLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuffState(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataStateType(L, csObj.BuffState);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxStack(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxStack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CanStack(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.CanStack);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SnapShot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SnapShot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GetOwner(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GetOwner);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GetExcelID(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.GetExcelID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SaveData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SaveData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttrDirty(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AttrDirty);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EffectNumber(IntPtr L)
  {
    try
    {
      BuffUnit csObj = (BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EffectNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BuffSht(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).BuffSht = (BuffSht) objectTranslator.GetObject(L, 2, typeof (BuffSht));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Target(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).Target = (IBuffTarget) objectTranslator.GetObject(L, 2, typeof (IBuffTarget));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_buffLayer(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).buffLayer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SharedDestParamsArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).SharedDestParamsArray = (SharedParamsArray) objectTranslator.GetObject(L, 2, typeof (SharedParamsArray));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_IntervalTimer(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IntervalTimer = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_TotalDurationTime(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TotalDurationTime = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_MaxStack(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MaxStack = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SnapShot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).SnapShot = (BeUnitSnapShot) objectTranslator.GetObject(L, 2, typeof (BeUnitSnapShot));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SaveData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((BuffUnit) objectTranslator.FastGetCSObj(L, 1)).SaveData = (SharedParams[]) objectTranslator.GetObject(L, 2, typeof (SharedParams[]));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_AttrDirty(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffUnit csObj = (BuffUnit) objectTranslator.FastGetCSObj(L, 1);
      BuffUnit.BuffRefreshFlag v;
      objectTranslator.Get<BuffUnit.BuffRefreshFlag>(L, 2, out v);
      csObj.AttrDirty = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EffectNumber(IntPtr L)
  {
    try
    {
      ((BuffUnit) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EffectNumber = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
