// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningDOTweenWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningDOTweenWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (DOTween);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningDOTweenWrap.__CreateInstance), 45, 21, 21);
    XLua.Utils.RegisterFunc(L, -4, "Init", new lua_CSFunction(DGTweeningDOTweenWrap._m_Init_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "SetTweensCapacity", new lua_CSFunction(DGTweeningDOTweenWrap._m_SetTweensCapacity_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Clear", new lua_CSFunction(DGTweeningDOTweenWrap._m_Clear_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "ClearCachedTweens", new lua_CSFunction(DGTweeningDOTweenWrap._m_ClearCachedTweens_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Validate", new lua_CSFunction(DGTweeningDOTweenWrap._m_Validate_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "ManualUpdate", new lua_CSFunction(DGTweeningDOTweenWrap._m_ManualUpdate_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "To", new lua_CSFunction(DGTweeningDOTweenWrap._m_To_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "ToAxis", new lua_CSFunction(DGTweeningDOTweenWrap._m_ToAxis_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "ToAlpha", new lua_CSFunction(DGTweeningDOTweenWrap._m_ToAlpha_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Punch", new lua_CSFunction(DGTweeningDOTweenWrap._m_Punch_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Shake", new lua_CSFunction(DGTweeningDOTweenWrap._m_Shake_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "ToArray", new lua_CSFunction(DGTweeningDOTweenWrap._m_ToArray_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Sequence", new lua_CSFunction(DGTweeningDOTweenWrap._m_Sequence_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "CompleteAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_CompleteAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Complete", new lua_CSFunction(DGTweeningDOTweenWrap._m_Complete_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "FlipAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_FlipAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Flip", new lua_CSFunction(DGTweeningDOTweenWrap._m_Flip_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "GotoAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_GotoAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Goto", new lua_CSFunction(DGTweeningDOTweenWrap._m_Goto_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "KillAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_KillAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Kill", new lua_CSFunction(DGTweeningDOTweenWrap._m_Kill_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PauseAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_PauseAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Pause", new lua_CSFunction(DGTweeningDOTweenWrap._m_Pause_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PlayAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_PlayAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Play", new lua_CSFunction(DGTweeningDOTweenWrap._m_Play_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PlayBackwardsAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_PlayBackwardsAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PlayBackwards", new lua_CSFunction(DGTweeningDOTweenWrap._m_PlayBackwards_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PlayForwardAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_PlayForwardAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PlayForward", new lua_CSFunction(DGTweeningDOTweenWrap._m_PlayForward_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "RestartAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_RestartAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Restart", new lua_CSFunction(DGTweeningDOTweenWrap._m_Restart_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "RewindAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_RewindAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "Rewind", new lua_CSFunction(DGTweeningDOTweenWrap._m_Rewind_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "SmoothRewindAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_SmoothRewindAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "SmoothRewind", new lua_CSFunction(DGTweeningDOTweenWrap._m_SmoothRewind_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "TogglePauseAll", new lua_CSFunction(DGTweeningDOTweenWrap._m_TogglePauseAll_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "TogglePause", new lua_CSFunction(DGTweeningDOTweenWrap._m_TogglePause_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "IsTweening", new lua_CSFunction(DGTweeningDOTweenWrap._m_IsTweening_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "TotalPlayingTweens", new lua_CSFunction(DGTweeningDOTweenWrap._m_TotalPlayingTweens_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PlayingTweens", new lua_CSFunction(DGTweeningDOTweenWrap._m_PlayingTweens_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "PausedTweens", new lua_CSFunction(DGTweeningDOTweenWrap._m_PausedTweens_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "TweensById", new lua_CSFunction(DGTweeningDOTweenWrap._m_TweensById_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "TweensByTarget", new lua_CSFunction(DGTweeningDOTweenWrap._m_TweensByTarget_xlua_st_));
    XLua.Utils.RegisterObject(L, translator, -4, "Version", (object) DOTween.Version);
    XLua.Utils.RegisterFunc(L, -2, "logBehaviour", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_logBehaviour));
    XLua.Utils.RegisterFunc(L, -2, "debugStoreTargetId", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_debugStoreTargetId));
    XLua.Utils.RegisterFunc(L, -2, "useSafeMode", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_useSafeMode));
    XLua.Utils.RegisterFunc(L, -2, "nestedTweenFailureBehaviour", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_nestedTweenFailureBehaviour));
    XLua.Utils.RegisterFunc(L, -2, "showUnityEditorReport", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_showUnityEditorReport));
    XLua.Utils.RegisterFunc(L, -2, "timeScale", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_timeScale));
    XLua.Utils.RegisterFunc(L, -2, "useSmoothDeltaTime", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_useSmoothDeltaTime));
    XLua.Utils.RegisterFunc(L, -2, "maxSmoothUnscaledTime", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_maxSmoothUnscaledTime));
    XLua.Utils.RegisterFunc(L, -2, "onWillLog", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_onWillLog));
    XLua.Utils.RegisterFunc(L, -2, "drawGizmos", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_drawGizmos));
    XLua.Utils.RegisterFunc(L, -2, "debugMode", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_debugMode));
    XLua.Utils.RegisterFunc(L, -2, "defaultUpdateType", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultUpdateType));
    XLua.Utils.RegisterFunc(L, -2, "defaultTimeScaleIndependent", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultTimeScaleIndependent));
    XLua.Utils.RegisterFunc(L, -2, "defaultAutoPlay", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultAutoPlay));
    XLua.Utils.RegisterFunc(L, -2, "defaultAutoKill", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultAutoKill));
    XLua.Utils.RegisterFunc(L, -2, "defaultLoopType", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultLoopType));
    XLua.Utils.RegisterFunc(L, -2, "defaultRecyclable", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultRecyclable));
    XLua.Utils.RegisterFunc(L, -2, "defaultEaseType", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultEaseType));
    XLua.Utils.RegisterFunc(L, -2, "defaultEaseOvershootOrAmplitude", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultEaseOvershootOrAmplitude));
    XLua.Utils.RegisterFunc(L, -2, "defaultEasePeriod", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_defaultEasePeriod));
    XLua.Utils.RegisterFunc(L, -2, "instance", new lua_CSFunction(DGTweeningDOTweenWrap._g_get_instance));
    XLua.Utils.RegisterFunc(L, -1, "logBehaviour", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_logBehaviour));
    XLua.Utils.RegisterFunc(L, -1, "debugStoreTargetId", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_debugStoreTargetId));
    XLua.Utils.RegisterFunc(L, -1, "useSafeMode", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_useSafeMode));
    XLua.Utils.RegisterFunc(L, -1, "nestedTweenFailureBehaviour", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_nestedTweenFailureBehaviour));
    XLua.Utils.RegisterFunc(L, -1, "showUnityEditorReport", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_showUnityEditorReport));
    XLua.Utils.RegisterFunc(L, -1, "timeScale", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_timeScale));
    XLua.Utils.RegisterFunc(L, -1, "useSmoothDeltaTime", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_useSmoothDeltaTime));
    XLua.Utils.RegisterFunc(L, -1, "maxSmoothUnscaledTime", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_maxSmoothUnscaledTime));
    XLua.Utils.RegisterFunc(L, -1, "onWillLog", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_onWillLog));
    XLua.Utils.RegisterFunc(L, -1, "drawGizmos", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_drawGizmos));
    XLua.Utils.RegisterFunc(L, -1, "debugMode", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_debugMode));
    XLua.Utils.RegisterFunc(L, -1, "defaultUpdateType", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultUpdateType));
    XLua.Utils.RegisterFunc(L, -1, "defaultTimeScaleIndependent", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultTimeScaleIndependent));
    XLua.Utils.RegisterFunc(L, -1, "defaultAutoPlay", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultAutoPlay));
    XLua.Utils.RegisterFunc(L, -1, "defaultAutoKill", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultAutoKill));
    XLua.Utils.RegisterFunc(L, -1, "defaultLoopType", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultLoopType));
    XLua.Utils.RegisterFunc(L, -1, "defaultRecyclable", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultRecyclable));
    XLua.Utils.RegisterFunc(L, -1, "defaultEaseType", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultEaseType));
    XLua.Utils.RegisterFunc(L, -1, "defaultEaseOvershootOrAmplitude", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultEaseOvershootOrAmplitude));
    XLua.Utils.RegisterFunc(L, -1, "defaultEasePeriod", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_defaultEasePeriod));
    XLua.Utils.RegisterFunc(L, -1, "instance", new lua_CSFunction(DGTweeningDOTweenWrap._s_set_instance));
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        DOTween o = new DOTween();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Init_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && objectTranslator.Assignable<bool?>(L, 1) && objectTranslator.Assignable<bool?>(L, 2) && objectTranslator.Assignable<LogBehaviour?>(L, 3))
      {
        bool? v1;
        objectTranslator.Get<bool?>(L, 1, out v1);
        bool? v2;
        objectTranslator.Get<bool?>(L, 2, out v2);
        LogBehaviour? v3;
        objectTranslator.Get<LogBehaviour?>(L, 3, out v3);
        IDOTweenInit o = DOTween.Init(v1, v2, v3);
        objectTranslator.PushAny(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<bool?>(L, 1) && objectTranslator.Assignable<bool?>(L, 2))
      {
        bool? v4;
        objectTranslator.Get<bool?>(L, 1, out v4);
        bool? v5;
        objectTranslator.Get<bool?>(L, 2, out v5);
        IDOTweenInit o = DOTween.Init(v4, v5);
        objectTranslator.PushAny(L, (object) o);
        return 1;
      }
      if (num == 1 && objectTranslator.Assignable<bool?>(L, 1))
      {
        bool? v;
        objectTranslator.Get<bool?>(L, 1, out v);
        IDOTweenInit o = DOTween.Init(v);
        objectTranslator.PushAny(L, (object) o);
        return 1;
      }
      if (num == 0)
      {
        IDOTweenInit o = DOTween.Init();
        objectTranslator.PushAny(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Init!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTweensCapacity_xlua_st_(IntPtr L)
  {
    try
    {
      DOTween.SetTweensCapacity(XLua.LuaDLL.Lua.xlua_tointeger(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear_xlua_st_(IntPtr L)
  {
    try
    {
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        DOTween.Clear(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        return 0;
      }
      if (num == 0)
      {
        DOTween.Clear();
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Clear!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ClearCachedTweens_xlua_st_(IntPtr L)
  {
    try
    {
      DOTween.ClearCachedTweens();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Validate_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.Validate();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ManualUpdate_xlua_st_(IntPtr L)
  {
    try
    {
      DOTween.ManualUpdate((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_To_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 4 && objectTranslator.Assignable<DOSetter<float>>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOSetter<float> setter = objectTranslator.GetDelegate<DOSetter<float>>(L, 1);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        double startValue = (double) num2;
        double endValue = (double) num3;
        double duration = (double) num4;
        Tweener o = DOTween.To(setter, (float) startValue, (float) endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<float>>(L, 1) && objectTranslator.Assignable<DOSetter<float>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<float> getter = objectTranslator.GetDelegate<DOGetter<float>>(L, 1);
        DOSetter<float> doSetter = objectTranslator.GetDelegate<DOSetter<float>>(L, 2);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<float> setter = doSetter;
        double endValue = (double) num5;
        double duration = (double) num6;
        TweenerCore<float, float, FloatOptions> o = DOTween.To(getter, setter, (float) endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<double>>(L, 1) && objectTranslator.Assignable<DOSetter<double>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<double> getter = objectTranslator.GetDelegate<DOGetter<double>>(L, 1);
        DOSetter<double> doSetter = objectTranslator.GetDelegate<DOSetter<double>>(L, 2);
        double num7 = XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<double> setter = doSetter;
        double endValue = num7;
        double duration = (double) num8;
        TweenerCore<double, double, NoOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<int>>(L, 1) && objectTranslator.Assignable<DOSetter<int>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<int> getter = objectTranslator.GetDelegate<DOGetter<int>>(L, 1);
        DOSetter<int> doSetter = objectTranslator.GetDelegate<DOSetter<int>>(L, 2);
        int num9 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        float num10 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<int> setter = doSetter;
        int endValue = num9;
        double duration = (double) num10;
        TweenerCore<int, int, NoOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<uint>>(L, 1) && objectTranslator.Assignable<DOSetter<uint>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<uint> getter = objectTranslator.GetDelegate<DOGetter<uint>>(L, 1);
        DOSetter<uint> doSetter = objectTranslator.GetDelegate<DOSetter<uint>>(L, 2);
        uint num11 = XLua.LuaDLL.Lua.xlua_touint(L, 3);
        float num12 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<uint> setter = doSetter;
        int endValue = (int) num11;
        double duration = (double) num12;
        TweenerCore<uint, uint, UintOptions> o = DOTween.To(getter, setter, (uint) endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<long>>(L, 1) && objectTranslator.Assignable<DOSetter<long>>(L, 2) && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) || XLua.LuaDLL.Lua.lua_isint64(L, 3)) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<long> getter = objectTranslator.GetDelegate<DOGetter<long>>(L, 1);
        DOSetter<long> doSetter = objectTranslator.GetDelegate<DOSetter<long>>(L, 2);
        long num13 = XLua.LuaDLL.Lua.lua_toint64(L, 3);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<long> setter = doSetter;
        long endValue = num13;
        double duration = (double) num14;
        TweenerCore<long, long, NoOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<ulong>>(L, 1) && objectTranslator.Assignable<DOSetter<ulong>>(L, 2) && (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) || XLua.LuaDLL.Lua.lua_isuint64(L, 3)) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<ulong> getter = objectTranslator.GetDelegate<DOGetter<ulong>>(L, 1);
        DOSetter<ulong> doSetter = objectTranslator.GetDelegate<DOSetter<ulong>>(L, 2);
        ulong num15 = XLua.LuaDLL.Lua.lua_touint64(L, 3);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<ulong> setter = doSetter;
        long endValue = (long) num15;
        double duration = (double) num16;
        TweenerCore<ulong, ulong, NoOptions> o = DOTween.To(getter, setter, (ulong) endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<string>>(L, 1) && objectTranslator.Assignable<DOSetter<string>>(L, 2) && (XLua.LuaDLL.Lua.lua_isnil(L, 3) || XLua.LuaDLL.Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<string> getter = objectTranslator.GetDelegate<DOGetter<string>>(L, 1);
        DOSetter<string> doSetter = objectTranslator.GetDelegate<DOSetter<string>>(L, 2);
        string str = XLua.LuaDLL.Lua.lua_tostring(L, 3);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<string> setter = doSetter;
        string endValue = str;
        double duration = (double) num17;
        TweenerCore<string, string, StringOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<Vector2>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector2>>(L, 2) && objectTranslator.Assignable<Vector2>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<Vector2> getter = objectTranslator.GetDelegate<DOGetter<Vector2>>(L, 1);
        DOSetter<Vector2> doSetter = objectTranslator.GetDelegate<DOSetter<Vector2>>(L, 2);
        Vector2 val;
        objectTranslator.Get(L, 3, out val);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<Vector2> setter = doSetter;
        Vector2 endValue = val;
        double duration = (double) num18;
        TweenerCore<Vector2, Vector2, VectorOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num19 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<Vector3> setter = doSetter;
        Vector3 endValue = val;
        double duration = (double) num19;
        TweenerCore<Vector3, Vector3, VectorOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<Vector4>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector4>>(L, 2) && objectTranslator.Assignable<Vector4>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<Vector4> getter = objectTranslator.GetDelegate<DOGetter<Vector4>>(L, 1);
        DOSetter<Vector4> doSetter = objectTranslator.GetDelegate<DOSetter<Vector4>>(L, 2);
        Vector4 val;
        objectTranslator.Get(L, 3, out val);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<Vector4> setter = doSetter;
        Vector4 endValue = val;
        double duration = (double) num20;
        TweenerCore<Vector4, Vector4, VectorOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<Quaternion>>(L, 1) && objectTranslator.Assignable<DOSetter<Quaternion>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<Quaternion> getter = objectTranslator.GetDelegate<DOGetter<Quaternion>>(L, 1);
        DOSetter<Quaternion> doSetter = objectTranslator.GetDelegate<DOSetter<Quaternion>>(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<Quaternion> setter = doSetter;
        Vector3 endValue = val;
        double duration = (double) num21;
        TweenerCore<Quaternion, Vector3, QuaternionOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<Color>>(L, 1) && objectTranslator.Assignable<DOSetter<Color>>(L, 2) && objectTranslator.Assignable<Color>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<Color> getter = objectTranslator.GetDelegate<DOGetter<Color>>(L, 1);
        DOSetter<Color> doSetter = objectTranslator.GetDelegate<DOSetter<Color>>(L, 2);
        Color val;
        objectTranslator.Get(L, 3, out val);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<Color> setter = doSetter;
        Color endValue = val;
        double duration = (double) num22;
        TweenerCore<Color, Color, ColorOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<Rect>>(L, 1) && objectTranslator.Assignable<DOSetter<Rect>>(L, 2) && objectTranslator.Assignable<Rect>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<Rect> getter = objectTranslator.GetDelegate<DOGetter<Rect>>(L, 1);
        DOSetter<Rect> doSetter = objectTranslator.GetDelegate<DOSetter<Rect>>(L, 2);
        Rect v;
        objectTranslator.Get<Rect>(L, 3, out v);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<Rect> setter = doSetter;
        Rect endValue = v;
        double duration = (double) num23;
        TweenerCore<Rect, Rect, RectOptions> o = DOTween.To(getter, setter, endValue, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<DOGetter<RectOffset>>(L, 1))
        {
          if (objectTranslator.Assignable<DOSetter<RectOffset>>(L, 2))
          {
            if (objectTranslator.Assignable<RectOffset>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                DOGetter<RectOffset> getter = objectTranslator.GetDelegate<DOGetter<RectOffset>>(L, 1);
                DOSetter<RectOffset> doSetter = objectTranslator.GetDelegate<DOSetter<RectOffset>>(L, 2);
                RectOffset rectOffset = (RectOffset) objectTranslator.GetObject(L, 3, typeof (RectOffset));
                float num24 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                DOSetter<RectOffset> setter = doSetter;
                RectOffset endValue = rectOffset;
                double duration = (double) num24;
                Tweener o = DOTween.To(getter, setter, endValue, (float) duration);
                objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.To!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToAxis_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 5 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && objectTranslator.Assignable<AxisConstraint>(L, 5))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        AxisConstraint val;
        objectTranslator.Get(L, 5, out val);
        DOSetter<Vector3> setter = doSetter;
        double endValue = (double) num2;
        double duration = (double) num3;
        int num4 = (int) val;
        TweenerCore<Vector3, Vector3, VectorOptions> axis = DOTween.ToAxis(getter, setter, (float) endValue, (float) duration, (AxisConstraint) num4);
        objectTranslator.Push(L, (object) axis);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<DOGetter<Vector3>>(L, 1))
        {
          if (objectTranslator.Assignable<DOSetter<Vector3>>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
                DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
                float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                float num6 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                DOSetter<Vector3> setter = doSetter;
                double endValue = (double) num5;
                double duration = (double) num6;
                TweenerCore<Vector3, Vector3, VectorOptions> axis = DOTween.ToAxis(getter, setter, (float) endValue, (float) duration);
                objectTranslator.Push(L, (object) axis);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.ToAxis!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToAlpha_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Color, Color, ColorOptions> alpha = DOTween.ToAlpha(objectTranslator.GetDelegate<DOGetter<Color>>(L, 1), objectTranslator.GetDelegate<DOSetter<Color>>(L, 2), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4));
      objectTranslator.Push(L, (object) alpha);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Punch_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 6 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        int num3 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        float num4 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        DOSetter<Vector3> setter = doSetter;
        Vector3 direction = val;
        double duration = (double) num2;
        int vibrato = num3;
        double elasticity = (double) num4;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Punch(getter, setter, direction, (float) duration, vibrato, (float) elasticity);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        Vector3 val;
        objectTranslator.Get(L, 3, out val);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        DOSetter<Vector3> setter = doSetter;
        Vector3 direction = val;
        double duration = (double) num5;
        int vibrato = num6;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Punch(getter, setter, direction, (float) duration, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<DOGetter<Vector3>>(L, 1))
        {
          if (objectTranslator.Assignable<DOSetter<Vector3>>(L, 2))
          {
            if (objectTranslator.Assignable<Vector3>(L, 3))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
              {
                DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
                DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
                Vector3 val;
                objectTranslator.Get(L, 3, out val);
                float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
                DOSetter<Vector3> setter = doSetter;
                Vector3 direction = val;
                double duration = (double) num7;
                TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Punch(getter, setter, direction, (float) duration);
                objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Punch!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Shake_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 8 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 8))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num3 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        float num5 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        bool flag1 = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        bool flag2 = XLua.LuaDLL.Lua.lua_toboolean(L, 8);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num2;
        double strength = (double) num3;
        int vibrato = num4;
        double randomness = (double) num5;
        int num6 = flag1 ? 1 : 0;
        int num7 = flag2 ? 1 : 0;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, (float) strength, vibrato, (float) randomness, num6 != 0, num7 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num8 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num9 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        int num10 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        float num11 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num8;
        double strength = (double) num9;
        int vibrato = num10;
        double randomness = (double) num11;
        int num12 = flag ? 1 : 0;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, (float) strength, vibrato, (float) randomness, num12 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num13 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num14 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        int num15 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        float num16 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num13;
        double strength = (double) num14;
        int vibrato = num15;
        double randomness = (double) num16;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, (float) strength, vibrato, (float) randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num17 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num18 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        int num19 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num17;
        double strength = (double) num18;
        int vibrato = num19;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, (float) strength, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num20 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        float num21 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num20;
        double strength = (double) num21;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, (float) strength);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num22 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num22;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 7 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 7))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num23 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Vector3 val;
        objectTranslator.Get(L, 4, out val);
        int num24 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        float num25 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 7);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num23;
        Vector3 strength = val;
        int vibrato = num24;
        double randomness = (double) num25;
        int num26 = flag ? 1 : 0;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, strength, vibrato, (float) randomness, num26 != 0);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 6 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 6))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num27 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Vector3 val;
        objectTranslator.Get(L, 4, out val);
        int num28 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        float num29 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 6);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num27;
        Vector3 strength = val;
        int vibrato = num28;
        double randomness = (double) num29;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, strength, vibrato, (float) randomness);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 5 && objectTranslator.Assignable<DOGetter<Vector3>>(L, 1) && objectTranslator.Assignable<DOSetter<Vector3>>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3) && objectTranslator.Assignable<Vector3>(L, 4) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
      {
        DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
        DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
        float num30 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Vector3 val;
        objectTranslator.Get(L, 4, out val);
        int num31 = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
        DOSetter<Vector3> setter = doSetter;
        double duration = (double) num30;
        Vector3 strength = val;
        int vibrato = num31;
        TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, strength, vibrato);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 4)
      {
        if (objectTranslator.Assignable<DOGetter<Vector3>>(L, 1))
        {
          if (objectTranslator.Assignable<DOSetter<Vector3>>(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              if (objectTranslator.Assignable<Vector3>(L, 4))
              {
                DOGetter<Vector3> getter = objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1);
                DOSetter<Vector3> doSetter = objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2);
                float num32 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
                Vector3 val;
                objectTranslator.Get(L, 4, out val);
                DOSetter<Vector3> setter = doSetter;
                double duration = (double) num32;
                Vector3 strength = val;
                TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> o = DOTween.Shake(getter, setter, (float) duration, strength);
                objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Shake!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToArray_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> array = DOTween.ToArray(objectTranslator.GetDelegate<DOGetter<Vector3>>(L, 1), objectTranslator.GetDelegate<DOSetter<Vector3>>(L, 2), (Vector3[]) objectTranslator.GetObject(L, 3, typeof (Vector3[])), (float[]) objectTranslator.GetObject(L, 4, typeof (float[])));
      objectTranslator.Push(L, (object) array);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Sequence_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Sequence sequence = DOTween.Sequence();
      IntPtr L1 = L;
      Sequence o = sequence;
      objectTranslator.Push(L1, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CompleteAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int num2 = DOTween.CompleteAll(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 0)
      {
        int num3 = DOTween.CompleteAll();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.CompleteAll!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Complete_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = DOTween.Complete(objectTranslator.GetObject(L, 1, typeof (object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          int num3 = DOTween.Complete(objectTranslator.GetObject(L, 1, typeof (object)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Complete!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FlipAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.FlipAll();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Flip_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.Flip(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GotoAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = DOTween.GotoAll((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          int num3 = DOTween.GotoAll((float) XLua.LuaDLL.Lua.lua_tonumber(L, 1));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.GotoAll!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Goto_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object targetOrId = objectTranslator.GetObject(L, 1, typeof (object));
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        double to = (double) num2;
        int num3 = flag ? 1 : 0;
        int num4 = DOTween.Goto(targetOrId, (float) to, num3 != 0);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            int num5 = DOTween.Goto(objectTranslator.GetObject(L, 1, typeof (object)), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
            XLua.LuaDLL.Lua.xlua_pushinteger(L, num5);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Goto!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_KillAll_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int num2 = DOTween.KillAll(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 0)
      {
        int num3 = DOTween.KillAll();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 >= 1)
      {
        if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
        {
          if (LuaTypes.LUA_TNONE != XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (!objectTranslator.Assignable<object>(L, 2))
              goto label_10;
          }
          int num4 = DOTween.KillAll(XLua.LuaDLL.Lua.lua_toboolean(L, 1), objectTranslator.GetParams<object>(L, 2));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_10:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.KillAll!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Kill_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = DOTween.Kill(objectTranslator.GetObject(L, 1, typeof (object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          int num3 = DOTween.Kill(objectTranslator.GetObject(L, 1, typeof (object)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Kill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PauseAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.PauseAll();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Pause_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.Pause(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.PlayAll();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        int num2 = DOTween.Play(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<object>(L, 2))
          {
            int num3 = DOTween.Play(objectTranslator.GetObject(L, 1, typeof (object)), objectTranslator.GetObject(L, 2, typeof (object)));
            XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Play!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayBackwardsAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.PlayBackwardsAll();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayBackwards_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        int num2 = DOTween.PlayBackwards(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<object>(L, 2))
          {
            int num3 = DOTween.PlayBackwards(objectTranslator.GetObject(L, 1, typeof (object)), objectTranslator.GetObject(L, 2, typeof (object)));
            XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.PlayBackwards!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayForwardAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.PlayForwardAll();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayForward_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        int num2 = DOTween.PlayForward(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<object>(L, 2))
          {
            int num3 = DOTween.PlayForward(objectTranslator.GetObject(L, 1, typeof (object)), objectTranslator.GetObject(L, 2, typeof (object)));
            XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.PlayForward!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RestartAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int num2 = DOTween.RestartAll(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 0)
      {
        int num3 = DOTween.RestartAll();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.RestartAll!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Restart_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object targetOrId = objectTranslator.GetObject(L, 1, typeof (object));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        int num3 = flag ? 1 : 0;
        double changeDelayTo = (double) num2;
        int num4 = DOTween.Restart(targetOrId, num3 != 0, (float) changeDelayTo);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num4);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num5 = DOTween.Restart(objectTranslator.GetObject(L, 1, typeof (object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num5);
        return 1;
      }
      if (num1 == 1 && objectTranslator.Assignable<object>(L, 1))
      {
        int num6 = DOTween.Restart(objectTranslator.GetObject(L, 1, typeof (object)));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num6);
        return 1;
      }
      if (num1 == 4 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
      {
        object target = objectTranslator.GetObject(L, 1, typeof (object));
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        float num7 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
        object id = obj;
        int num8 = flag ? 1 : 0;
        double changeDelayTo = (double) num7;
        int num9 = DOTween.Restart(target, id, num8 != 0, (float) changeDelayTo);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num9);
        return 1;
      }
      if (num1 == 3 && objectTranslator.Assignable<object>(L, 1) && objectTranslator.Assignable<object>(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        object target = objectTranslator.GetObject(L, 1, typeof (object));
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        object id = obj;
        int num10 = flag ? 1 : 0;
        int num11 = DOTween.Restart(target, id, num10 != 0);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num11);
        return 1;
      }
      if (num1 == 2)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          if (objectTranslator.Assignable<object>(L, 2))
          {
            int num12 = DOTween.Restart(objectTranslator.GetObject(L, 1, typeof (object)), objectTranslator.GetObject(L, 2, typeof (object)));
            XLua.LuaDLL.Lua.xlua_pushinteger(L, num12);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Restart!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RewindAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 1 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 1))
      {
        int num2 = DOTween.RewindAll(XLua.LuaDLL.Lua.lua_toboolean(L, 1));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 0)
      {
        int num3 = DOTween.RewindAll();
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.RewindAll!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rewind_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = DOTween.Rewind(objectTranslator.GetObject(L, 1, typeof (object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num2);
        return 1;
      }
      if (num1 == 1)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          int num3 = DOTween.Rewind(objectTranslator.GetObject(L, 1, typeof (object)));
          XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.Rewind!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothRewindAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.SmoothRewindAll();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothRewind_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.SmoothRewind(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TogglePauseAll_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.TogglePauseAll();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TogglePause_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.TogglePause(ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (object)));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsTweening_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool stackPos = DOTween.IsTweening(objectTranslator.GetObject(L, 1, typeof (object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 1)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          bool stackPos = DOTween.IsTweening(objectTranslator.GetObject(L, 1, typeof (object)));
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.IsTweening!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TotalPlayingTweens_xlua_st_(IntPtr L)
  {
    try
    {
      int num = DOTween.TotalPlayingTweens();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayingTweens_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<List<Tween>>(L, 1))
      {
        List<Tween> o = DOTween.PlayingTweens((List<Tween>) objectTranslator.GetObject(L, 1, typeof (List<Tween>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 0)
      {
        List<Tween> o = DOTween.PlayingTweens();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.PlayingTweens!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PausedTweens_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1 && objectTranslator.Assignable<List<Tween>>(L, 1))
      {
        List<Tween> o = DOTween.PausedTweens((List<Tween>) objectTranslator.GetObject(L, 1, typeof (List<Tween>)));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 0)
      {
        List<Tween> o = DOTween.PausedTweens();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.PausedTweens!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TweensById_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Tween>>(L, 3))
      {
        object id = objectTranslator.GetObject(L, 1, typeof (object));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        List<Tween> tweenList = (List<Tween>) objectTranslator.GetObject(L, 3, typeof (List<Tween>));
        int num2 = flag ? 1 : 0;
        List<Tween> fillableList = tweenList;
        List<Tween> o = DOTween.TweensById(id, num2 != 0, fillableList);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        List<Tween> o = DOTween.TweensById(objectTranslator.GetObject(L, 1, typeof (object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 1)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          List<Tween> o = DOTween.TweensById(objectTranslator.GetObject(L, 1, typeof (object)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.TweensById!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TweensByTarget_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 3 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<List<Tween>>(L, 3))
      {
        object target = objectTranslator.GetObject(L, 1, typeof (object));
        bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        List<Tween> tweenList = (List<Tween>) objectTranslator.GetObject(L, 3, typeof (List<Tween>));
        int num2 = flag ? 1 : 0;
        List<Tween> fillableList = tweenList;
        List<Tween> o = DOTween.TweensByTarget(target, num2 != 0, fillableList);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 2 && objectTranslator.Assignable<object>(L, 1) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        List<Tween> o = DOTween.TweensByTarget(objectTranslator.GetObject(L, 1, typeof (object)), XLua.LuaDLL.Lua.lua_toboolean(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num1 == 1)
      {
        if (objectTranslator.Assignable<object>(L, 1))
        {
          List<Tween> o = DOTween.TweensByTarget(objectTranslator.GetObject(L, 1, typeof (object)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTween.TweensByTarget!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_logBehaviour(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushDGTweeningLogBehaviour(L, DOTween.logBehaviour);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_debugStoreTargetId(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.debugStoreTargetId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useSafeMode(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.useSafeMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_nestedTweenFailureBehaviour(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) DOTween.nestedTweenFailureBehaviour);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_showUnityEditorReport(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.showUnityEditorReport);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_timeScale(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) DOTween.timeScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useSmoothDeltaTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.useSmoothDeltaTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_maxSmoothUnscaledTime(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) DOTween.maxSmoothUnscaledTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onWillLog(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) DOTween.onWillLog);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_drawGizmos(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.drawGizmos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_debugMode(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.debugMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultUpdateType(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushDGTweeningUpdateType(L, DOTween.defaultUpdateType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultTimeScaleIndependent(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.defaultTimeScaleIndependent);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultAutoPlay(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushDGTweeningAutoPlay(L, DOTween.defaultAutoPlay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultAutoKill(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.defaultAutoKill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultLoopType(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushDGTweeningLoopType(L, DOTween.defaultLoopType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultRecyclable(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushboolean(L, DOTween.defaultRecyclable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultEaseType(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).PushDGTweeningEase(L, DOTween.defaultEaseType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultEaseOvershootOrAmplitude(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) DOTween.defaultEaseOvershootOrAmplitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_defaultEasePeriod(IntPtr L)
  {
    try
    {
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) DOTween.defaultEasePeriod);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_instance(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) DOTween.instance);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_logBehaviour(IntPtr L)
  {
    try
    {
      LogBehaviour val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      DOTween.logBehaviour = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_debugStoreTargetId(IntPtr L)
  {
    try
    {
      DOTween.debugStoreTargetId = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useSafeMode(IntPtr L)
  {
    try
    {
      DOTween.useSafeMode = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_nestedTweenFailureBehaviour(IntPtr L)
  {
    try
    {
      NestedTweenFailureBehaviour v;
      ObjectTranslatorPool.Instance.Find(L).Get<NestedTweenFailureBehaviour>(L, 1, out v);
      DOTween.nestedTweenFailureBehaviour = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_showUnityEditorReport(IntPtr L)
  {
    try
    {
      DOTween.showUnityEditorReport = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_timeScale(IntPtr L)
  {
    try
    {
      DOTween.timeScale = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useSmoothDeltaTime(IntPtr L)
  {
    try
    {
      DOTween.useSmoothDeltaTime = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_maxSmoothUnscaledTime(IntPtr L)
  {
    try
    {
      DOTween.maxSmoothUnscaledTime = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onWillLog(IntPtr L)
  {
    try
    {
      DOTween.onWillLog = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Func<LogType, object, bool>>(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_drawGizmos(IntPtr L)
  {
    try
    {
      DOTween.drawGizmos = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_debugMode(IntPtr L)
  {
    try
    {
      DOTween.debugMode = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultUpdateType(IntPtr L)
  {
    try
    {
      UpdateType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      DOTween.defaultUpdateType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultTimeScaleIndependent(IntPtr L)
  {
    try
    {
      DOTween.defaultTimeScaleIndependent = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultAutoPlay(IntPtr L)
  {
    try
    {
      AutoPlay val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      DOTween.defaultAutoPlay = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultAutoKill(IntPtr L)
  {
    try
    {
      DOTween.defaultAutoKill = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultLoopType(IntPtr L)
  {
    try
    {
      LoopType val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      DOTween.defaultLoopType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultRecyclable(IntPtr L)
  {
    try
    {
      DOTween.defaultRecyclable = XLua.LuaDLL.Lua.lua_toboolean(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultEaseType(IntPtr L)
  {
    try
    {
      Ease val;
      ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out val);
      DOTween.defaultEaseType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultEaseOvershootOrAmplitude(IntPtr L)
  {
    try
    {
      DOTween.defaultEaseOvershootOrAmplitude = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_defaultEasePeriod(IntPtr L)
  {
    try
    {
      DOTween.defaultEasePeriod = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_instance(IntPtr L)
  {
    try
    {
      DOTween.instance = (DOTweenComponent) ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof (DOTweenComponent));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
