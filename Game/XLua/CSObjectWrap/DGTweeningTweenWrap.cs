// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningTweenWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningTweenWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (Tween);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 57, 22, 18);
    XLua.Utils.RegisterFunc(L, -3, "Complete", new lua_CSFunction(DGTweeningTweenWrap._m_Complete));
    XLua.Utils.RegisterFunc(L, -3, "Flip", new lua_CSFunction(DGTweeningTweenWrap._m_Flip));
    XLua.Utils.RegisterFunc(L, -3, "ForceInit", new lua_CSFunction(DGTweeningTweenWrap._m_ForceInit));
    XLua.Utils.RegisterFunc(L, -3, "Goto", new lua_CSFunction(DGTweeningTweenWrap._m_Goto));
    XLua.Utils.RegisterFunc(L, -3, "Kill", new lua_CSFunction(DGTweeningTweenWrap._m_Kill));
    XLua.Utils.RegisterFunc(L, -3, "Pause", new lua_CSFunction(DGTweeningTweenWrap._m_Pause));
    XLua.Utils.RegisterFunc(L, -3, "Play", new lua_CSFunction(DGTweeningTweenWrap._m_Play));
    XLua.Utils.RegisterFunc(L, -3, "PlayBackwards", new lua_CSFunction(DGTweeningTweenWrap._m_PlayBackwards));
    XLua.Utils.RegisterFunc(L, -3, "PlayForward", new lua_CSFunction(DGTweeningTweenWrap._m_PlayForward));
    XLua.Utils.RegisterFunc(L, -3, "Restart", new lua_CSFunction(DGTweeningTweenWrap._m_Restart));
    XLua.Utils.RegisterFunc(L, -3, "Rewind", new lua_CSFunction(DGTweeningTweenWrap._m_Rewind));
    XLua.Utils.RegisterFunc(L, -3, "SmoothRewind", new lua_CSFunction(DGTweeningTweenWrap._m_SmoothRewind));
    XLua.Utils.RegisterFunc(L, -3, "TogglePause", new lua_CSFunction(DGTweeningTweenWrap._m_TogglePause));
    XLua.Utils.RegisterFunc(L, -3, "GotoWaypoint", new lua_CSFunction(DGTweeningTweenWrap._m_GotoWaypoint));
    XLua.Utils.RegisterFunc(L, -3, "WaitForCompletion", new lua_CSFunction(DGTweeningTweenWrap._m_WaitForCompletion));
    XLua.Utils.RegisterFunc(L, -3, "WaitForRewind", new lua_CSFunction(DGTweeningTweenWrap._m_WaitForRewind));
    XLua.Utils.RegisterFunc(L, -3, "WaitForKill", new lua_CSFunction(DGTweeningTweenWrap._m_WaitForKill));
    XLua.Utils.RegisterFunc(L, -3, "WaitForElapsedLoops", new lua_CSFunction(DGTweeningTweenWrap._m_WaitForElapsedLoops));
    XLua.Utils.RegisterFunc(L, -3, "WaitForPosition", new lua_CSFunction(DGTweeningTweenWrap._m_WaitForPosition));
    XLua.Utils.RegisterFunc(L, -3, "WaitForStart", new lua_CSFunction(DGTweeningTweenWrap._m_WaitForStart));
    XLua.Utils.RegisterFunc(L, -3, "CompletedLoops", new lua_CSFunction(DGTweeningTweenWrap._m_CompletedLoops));
    XLua.Utils.RegisterFunc(L, -3, "Delay", new lua_CSFunction(DGTweeningTweenWrap._m_Delay));
    XLua.Utils.RegisterFunc(L, -3, "Duration", new lua_CSFunction(DGTweeningTweenWrap._m_Duration));
    XLua.Utils.RegisterFunc(L, -3, "Elapsed", new lua_CSFunction(DGTweeningTweenWrap._m_Elapsed));
    XLua.Utils.RegisterFunc(L, -3, "ElapsedPercentage", new lua_CSFunction(DGTweeningTweenWrap._m_ElapsedPercentage));
    XLua.Utils.RegisterFunc(L, -3, "ElapsedDirectionalPercentage", new lua_CSFunction(DGTweeningTweenWrap._m_ElapsedDirectionalPercentage));
    XLua.Utils.RegisterFunc(L, -3, "IsActive", new lua_CSFunction(DGTweeningTweenWrap._m_IsActive));
    XLua.Utils.RegisterFunc(L, -3, "IsBackwards", new lua_CSFunction(DGTweeningTweenWrap._m_IsBackwards));
    XLua.Utils.RegisterFunc(L, -3, "IsComplete", new lua_CSFunction(DGTweeningTweenWrap._m_IsComplete));
    XLua.Utils.RegisterFunc(L, -3, "IsInitialized", new lua_CSFunction(DGTweeningTweenWrap._m_IsInitialized));
    XLua.Utils.RegisterFunc(L, -3, "IsPlaying", new lua_CSFunction(DGTweeningTweenWrap._m_IsPlaying));
    XLua.Utils.RegisterFunc(L, -3, "Loops", new lua_CSFunction(DGTweeningTweenWrap._m_Loops));
    XLua.Utils.RegisterFunc(L, -3, "PathGetPoint", new lua_CSFunction(DGTweeningTweenWrap._m_PathGetPoint));
    XLua.Utils.RegisterFunc(L, -3, "PathGetDrawPoints", new lua_CSFunction(DGTweeningTweenWrap._m_PathGetDrawPoints));
    XLua.Utils.RegisterFunc(L, -3, "PathLength", new lua_CSFunction(DGTweeningTweenWrap._m_PathLength));
    XLua.Utils.RegisterFunc(L, -3, "SetAutoKill", new lua_CSFunction(DGTweeningTweenWrap._m_SetAutoKill));
    XLua.Utils.RegisterFunc(L, -3, "SetId", new lua_CSFunction(DGTweeningTweenWrap._m_SetId));
    XLua.Utils.RegisterFunc(L, -3, "SetLink", new lua_CSFunction(DGTweeningTweenWrap._m_SetLink));
    XLua.Utils.RegisterFunc(L, -3, "SetTarget", new lua_CSFunction(DGTweeningTweenWrap._m_SetTarget));
    XLua.Utils.RegisterFunc(L, -3, "SetLoops", new lua_CSFunction(DGTweeningTweenWrap._m_SetLoops));
    XLua.Utils.RegisterFunc(L, -3, "SetEase", new lua_CSFunction(DGTweeningTweenWrap._m_SetEase));
    XLua.Utils.RegisterFunc(L, -3, "SetRecyclable", new lua_CSFunction(DGTweeningTweenWrap._m_SetRecyclable));
    XLua.Utils.RegisterFunc(L, -3, "SetUpdate", new lua_CSFunction(DGTweeningTweenWrap._m_SetUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStart", new lua_CSFunction(DGTweeningTweenWrap._m_OnStart));
    XLua.Utils.RegisterFunc(L, -3, "OnPlay", new lua_CSFunction(DGTweeningTweenWrap._m_OnPlay));
    XLua.Utils.RegisterFunc(L, -3, "OnPause", new lua_CSFunction(DGTweeningTweenWrap._m_OnPause));
    XLua.Utils.RegisterFunc(L, -3, "OnRewind", new lua_CSFunction(DGTweeningTweenWrap._m_OnRewind));
    XLua.Utils.RegisterFunc(L, -3, "OnUpdate", new lua_CSFunction(DGTweeningTweenWrap._m_OnUpdate));
    XLua.Utils.RegisterFunc(L, -3, "OnStepComplete", new lua_CSFunction(DGTweeningTweenWrap._m_OnStepComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnComplete", new lua_CSFunction(DGTweeningTweenWrap._m_OnComplete));
    XLua.Utils.RegisterFunc(L, -3, "OnKill", new lua_CSFunction(DGTweeningTweenWrap._m_OnKill));
    XLua.Utils.RegisterFunc(L, -3, "OnWaypointChange", new lua_CSFunction(DGTweeningTweenWrap._m_OnWaypointChange));
    XLua.Utils.RegisterFunc(L, -3, "SetAs", new lua_CSFunction(DGTweeningTweenWrap._m_SetAs));
    XLua.Utils.RegisterFunc(L, -3, "SetDelay", new lua_CSFunction(DGTweeningTweenWrap._m_SetDelay));
    XLua.Utils.RegisterFunc(L, -3, "SetRelative", new lua_CSFunction(DGTweeningTweenWrap._m_SetRelative));
    XLua.Utils.RegisterFunc(L, -3, "SetSpeedBased", new lua_CSFunction(DGTweeningTweenWrap._m_SetSpeedBased));
    XLua.Utils.RegisterFunc(L, -3, "DOTimeScale", new lua_CSFunction(DGTweeningTweenWrap._m_DOTimeScale));
    XLua.Utils.RegisterFunc(L, -2, "isRelative", new lua_CSFunction(DGTweeningTweenWrap._g_get_isRelative));
    XLua.Utils.RegisterFunc(L, -2, "active", new lua_CSFunction(DGTweeningTweenWrap._g_get_active));
    XLua.Utils.RegisterFunc(L, -2, "fullPosition", new lua_CSFunction(DGTweeningTweenWrap._g_get_fullPosition));
    XLua.Utils.RegisterFunc(L, -2, "playedOnce", new lua_CSFunction(DGTweeningTweenWrap._g_get_playedOnce));
    XLua.Utils.RegisterFunc(L, -2, "position", new lua_CSFunction(DGTweeningTweenWrap._g_get_position));
    XLua.Utils.RegisterFunc(L, -2, "timeScale", new lua_CSFunction(DGTweeningTweenWrap._g_get_timeScale));
    XLua.Utils.RegisterFunc(L, -2, "isBackwards", new lua_CSFunction(DGTweeningTweenWrap._g_get_isBackwards));
    XLua.Utils.RegisterFunc(L, -2, "id", new lua_CSFunction(DGTweeningTweenWrap._g_get_id));
    XLua.Utils.RegisterFunc(L, -2, "stringId", new lua_CSFunction(DGTweeningTweenWrap._g_get_stringId));
    XLua.Utils.RegisterFunc(L, -2, "intId", new lua_CSFunction(DGTweeningTweenWrap._g_get_intId));
    XLua.Utils.RegisterFunc(L, -2, "target", new lua_CSFunction(DGTweeningTweenWrap._g_get_target));
    XLua.Utils.RegisterFunc(L, -2, "onPlay", new lua_CSFunction(DGTweeningTweenWrap._g_get_onPlay));
    XLua.Utils.RegisterFunc(L, -2, "onPause", new lua_CSFunction(DGTweeningTweenWrap._g_get_onPause));
    XLua.Utils.RegisterFunc(L, -2, "onRewind", new lua_CSFunction(DGTweeningTweenWrap._g_get_onRewind));
    XLua.Utils.RegisterFunc(L, -2, "onUpdate", new lua_CSFunction(DGTweeningTweenWrap._g_get_onUpdate));
    XLua.Utils.RegisterFunc(L, -2, "onStepComplete", new lua_CSFunction(DGTweeningTweenWrap._g_get_onStepComplete));
    XLua.Utils.RegisterFunc(L, -2, "onComplete", new lua_CSFunction(DGTweeningTweenWrap._g_get_onComplete));
    XLua.Utils.RegisterFunc(L, -2, "onKill", new lua_CSFunction(DGTweeningTweenWrap._g_get_onKill));
    XLua.Utils.RegisterFunc(L, -2, "onWaypointChange", new lua_CSFunction(DGTweeningTweenWrap._g_get_onWaypointChange));
    XLua.Utils.RegisterFunc(L, -2, "easeOvershootOrAmplitude", new lua_CSFunction(DGTweeningTweenWrap._g_get_easeOvershootOrAmplitude));
    XLua.Utils.RegisterFunc(L, -2, "easePeriod", new lua_CSFunction(DGTweeningTweenWrap._g_get_easePeriod));
    XLua.Utils.RegisterFunc(L, -2, "debugTargetId", new lua_CSFunction(DGTweeningTweenWrap._g_get_debugTargetId));
    XLua.Utils.RegisterFunc(L, -1, "fullPosition", new lua_CSFunction(DGTweeningTweenWrap._s_set_fullPosition));
    XLua.Utils.RegisterFunc(L, -1, "timeScale", new lua_CSFunction(DGTweeningTweenWrap._s_set_timeScale));
    XLua.Utils.RegisterFunc(L, -1, "isBackwards", new lua_CSFunction(DGTweeningTweenWrap._s_set_isBackwards));
    XLua.Utils.RegisterFunc(L, -1, "id", new lua_CSFunction(DGTweeningTweenWrap._s_set_id));
    XLua.Utils.RegisterFunc(L, -1, "stringId", new lua_CSFunction(DGTweeningTweenWrap._s_set_stringId));
    XLua.Utils.RegisterFunc(L, -1, "intId", new lua_CSFunction(DGTweeningTweenWrap._s_set_intId));
    XLua.Utils.RegisterFunc(L, -1, "target", new lua_CSFunction(DGTweeningTweenWrap._s_set_target));
    XLua.Utils.RegisterFunc(L, -1, "onPlay", new lua_CSFunction(DGTweeningTweenWrap._s_set_onPlay));
    XLua.Utils.RegisterFunc(L, -1, "onPause", new lua_CSFunction(DGTweeningTweenWrap._s_set_onPause));
    XLua.Utils.RegisterFunc(L, -1, "onRewind", new lua_CSFunction(DGTweeningTweenWrap._s_set_onRewind));
    XLua.Utils.RegisterFunc(L, -1, "onUpdate", new lua_CSFunction(DGTweeningTweenWrap._s_set_onUpdate));
    XLua.Utils.RegisterFunc(L, -1, "onStepComplete", new lua_CSFunction(DGTweeningTweenWrap._s_set_onStepComplete));
    XLua.Utils.RegisterFunc(L, -1, "onComplete", new lua_CSFunction(DGTweeningTweenWrap._s_set_onComplete));
    XLua.Utils.RegisterFunc(L, -1, "onKill", new lua_CSFunction(DGTweeningTweenWrap._s_set_onKill));
    XLua.Utils.RegisterFunc(L, -1, "onWaypointChange", new lua_CSFunction(DGTweeningTweenWrap._s_set_onWaypointChange));
    XLua.Utils.RegisterFunc(L, -1, "easeOvershootOrAmplitude", new lua_CSFunction(DGTweeningTweenWrap._s_set_easeOvershootOrAmplitude));
    XLua.Utils.RegisterFunc(L, -1, "easePeriod", new lua_CSFunction(DGTweeningTweenWrap._s_set_easePeriod));
    XLua.Utils.RegisterFunc(L, -1, "debugTargetId", new lua_CSFunction(DGTweeningTweenWrap._s_set_debugTargetId));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningTweenWrap.__CreateInstance), 1, 0, 0);
    XLua.Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "DG.Tweening.Tween does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Complete(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          TweenExtensions.Complete(csObj);
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool withCallbacks = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            TweenExtensions.Complete(csObj, withCallbacks);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.Complete!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Flip(IntPtr L)
  {
    try
    {
      TweenExtensions.Flip((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForceInit(IntPtr L)
  {
    try
    {
      TweenExtensions.ForceInit((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Goto(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
        bool andPlay = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        TweenExtensions.Goto(csObj, to, andPlay);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          float to = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
          TweenExtensions.Goto(csObj, to);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.Goto!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Kill(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool complete = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenExtensions.Kill(csObj, complete);
        return 0;
      }
      if (num == 1)
      {
        TweenExtensions.Kill(csObj);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.Kill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Pause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenExtensions.Pause<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Play(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenExtensions.Play<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayBackwards(IntPtr L)
  {
    try
    {
      TweenExtensions.PlayBackwards((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PlayForward(IntPtr L)
  {
    try
    {
      TweenExtensions.PlayForward((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Restart(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        bool includeDelay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        float changeDelayTo = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        TweenExtensions.Restart(csObj, includeDelay, changeDelayTo);
        return 0;
      }
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeDelay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenExtensions.Restart(csObj, includeDelay);
        return 0;
      }
      if (num == 1)
      {
        TweenExtensions.Restart(csObj);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.Restart!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Rewind(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeDelay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        TweenExtensions.Rewind(csObj, includeDelay);
        return 0;
      }
      if (num == 1)
      {
        TweenExtensions.Rewind(csObj);
        return 0;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.Rewind!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SmoothRewind(IntPtr L)
  {
    try
    {
      TweenExtensions.SmoothRewind((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TogglePause(IntPtr L)
  {
    try
    {
      TweenExtensions.TogglePause((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GotoWaypoint(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int waypointIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        bool andPlay = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
        TweenExtensions.GotoWaypoint(csObj, waypointIndex, andPlay);
        return 0;
      }
      if (num == 2)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          int waypointIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          TweenExtensions.GotoWaypoint(csObj, waypointIndex);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.GotoWaypoint!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForCompletion(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      YieldInstruction o = TweenExtensions.WaitForCompletion((Tween) objectTranslator.FastGetCSObj(L, 1));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForRewind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      YieldInstruction o = TweenExtensions.WaitForRewind((Tween) objectTranslator.FastGetCSObj(L, 1));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForKill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      YieldInstruction o = TweenExtensions.WaitForKill((Tween) objectTranslator.FastGetCSObj(L, 1));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForElapsedLoops(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      YieldInstruction o = TweenExtensions.WaitForElapsedLoops((Tween) objectTranslator.FastGetCSObj(L, 1), XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForPosition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      YieldInstruction o = TweenExtensions.WaitForPosition((Tween) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WaitForStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Coroutine o = TweenExtensions.WaitForStart((Tween) objectTranslator.FastGetCSObj(L, 1));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CompletedLoops(IntPtr L)
  {
    try
    {
      int num = TweenExtensions.CompletedLoops((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Delay(IntPtr L)
  {
    try
    {
      float stackPos = TweenExtensions.Delay((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Duration(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeLoops = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        float stackPos = TweenExtensions.Duration(csObj, includeLoops);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 1)
      {
        float stackPos = TweenExtensions.Duration(csObj);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.Duration!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Elapsed(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeLoops = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        float stackPos = TweenExtensions.Elapsed(csObj, includeLoops);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 1)
      {
        float stackPos = TweenExtensions.Elapsed(csObj);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.Elapsed!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ElapsedPercentage(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool includeLoops = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        float stackPos = TweenExtensions.ElapsedPercentage(csObj, includeLoops);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
      if (num == 1)
      {
        float stackPos = TweenExtensions.ElapsedPercentage(csObj);
        XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.ElapsedPercentage!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ElapsedDirectionalPercentage(IntPtr L)
  {
    try
    {
      float stackPos = TweenExtensions.ElapsedDirectionalPercentage((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsActive(IntPtr L)
  {
    try
    {
      bool stackPos = TweenExtensions.IsActive((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsBackwards(IntPtr L)
  {
    try
    {
      bool stackPos = TweenExtensions.IsBackwards((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsComplete(IntPtr L)
  {
    try
    {
      bool stackPos = TweenExtensions.IsComplete((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsInitialized(IntPtr L)
  {
    try
    {
      bool stackPos = TweenExtensions.IsInitialized((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsPlaying(IntPtr L)
  {
    try
    {
      bool stackPos = TweenExtensions.IsPlaying((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Loops(IntPtr L)
  {
    try
    {
      int num = TweenExtensions.Loops((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PathGetPoint(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Vector3 point = TweenExtensions.PathGetPoint((Tween) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      objectTranslator.PushUnityEngineVector3(L, point);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PathGetDrawPoints(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int subdivisionsXSegment = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Vector3[] drawPoints = TweenExtensions.PathGetDrawPoints(csObj, subdivisionsXSegment);
        objectTranslator.Push(L, (object) drawPoints);
        return 1;
      }
      if (num == 1)
      {
        Vector3[] drawPoints = TweenExtensions.PathGetDrawPoints(csObj);
        objectTranslator.Push(L, (object) drawPoints);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.PathGetDrawPoints!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_PathLength(IntPtr L)
  {
    try
    {
      float stackPos = TweenExtensions.PathLength((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1));
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAutoKill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tween o1 = TweenSettingsExtensions.SetAutoKill<Tween>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool autoKillOnCompletion = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tween o2 = TweenSettingsExtensions.SetAutoKill<Tween>(csObj, autoKillOnCompletion);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetAutoKill!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetId(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int intId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Tween o = TweenSettingsExtensions.SetId<Tween>(csObj, intId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object objectId = objectTranslator.GetObject(L, 2, typeof (object));
        Tween o = TweenSettingsExtensions.SetId<Tween>(csObj, objectId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (!XLua.LuaDLL.Lua.lua_isnil(L, 2))
        {
          if (XLua.LuaDLL.Lua.lua_type(L, 2) != LuaTypes.LUA_TSTRING)
            goto label_9;
        }
        string stringId = XLua.LuaDLL.Lua.lua_tostring(L, 2);
        Tween o = TweenSettingsExtensions.SetId<Tween>(csObj, stringId);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
label_9:
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetId!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLink(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
      {
        GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
        Tween o = TweenSettingsExtensions.SetLink<Tween>(csObj, gameObject);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<GameObject>(L, 2))
        {
          if (objectTranslator.Assignable<LinkBehaviour>(L, 3))
          {
            GameObject gameObject = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
            LinkBehaviour v;
            objectTranslator.Get<LinkBehaviour>(L, 3, out v);
            Tween o = TweenSettingsExtensions.SetLink<Tween>(csObj, gameObject, v);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetLink!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetTarget(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.SetTarget<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetObject(L, 2, typeof (object)));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLoops(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Tween o = TweenSettingsExtensions.SetLoops<Tween>(csObj, loops);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<LoopType>(L, 3))
          {
            int loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
            LoopType val;
            objectTranslator.Get(L, 3, out val);
            Tween o = TweenSettingsExtensions.SetLoops<Tween>(csObj, loops, val);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetLoops!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetEase(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Ease>(L, 2))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        Tween o = TweenSettingsExtensions.SetEase<Tween>(csObj, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<AnimationCurve>(L, 2))
      {
        AnimationCurve animCurve = (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve));
        Tween o = TweenSettingsExtensions.SetEase<Tween>(csObj, animCurve);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<EaseFunction>(L, 2))
      {
        EaseFunction customEase = objectTranslator.GetDelegate<EaseFunction>(L, 2);
        Tween o = TweenSettingsExtensions.SetEase<Tween>(csObj, customEase);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3 && objectTranslator.Assignable<Ease>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        Ease val;
        objectTranslator.Get(L, 2, out val);
        float overshoot = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
        Tween o = TweenSettingsExtensions.SetEase<Tween>(csObj, val, overshoot);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 4)
      {
        if (objectTranslator.Assignable<Ease>(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              Ease val;
              objectTranslator.Get(L, 2, out val);
              float amplitude = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
              float period = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 4);
              Tween o = TweenSettingsExtensions.SetEase<Tween>(csObj, val, amplitude, period);
              objectTranslator.Push(L, (object) o);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetEase!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRecyclable(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tween o1 = TweenSettingsExtensions.SetRecyclable<Tween>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool recyclable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tween o2 = TweenSettingsExtensions.SetRecyclable<Tween>(csObj, recyclable);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetRecyclable!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
        Tween o = TweenSettingsExtensions.SetUpdate<Tween>(csObj, isIndependentUpdate);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2 && objectTranslator.Assignable<UpdateType>(L, 2))
      {
        UpdateType val;
        objectTranslator.Get(L, 2, out val);
        Tween o = TweenSettingsExtensions.SetUpdate<Tween>(csObj, val);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 3)
      {
        if (objectTranslator.Assignable<UpdateType>(L, 2))
        {
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            UpdateType val;
            objectTranslator.Get(L, 2, out val);
            bool isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 3);
            Tween o = TweenSettingsExtensions.SetUpdate<Tween>(csObj, val, isIndependentUpdate);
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetUpdate!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStart(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnStart<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPlay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnPlay<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnPause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnPause<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnRewind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnRewind<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnUpdate<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnStepComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnStepComplete<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnComplete<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnKill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnKill<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnWaypointChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.OnWaypointChange<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), objectTranslator.GetDelegate<TweenCallback<int>>(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetAs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Tween>(L, 2))
      {
        Tween asTween = (Tween) objectTranslator.GetObject(L, 2, typeof (Tween));
        Tween o = TweenSettingsExtensions.SetAs<Tween>(csObj, asTween);
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<TweenParams>(L, 2))
        {
          TweenParams tweenParams = (TweenParams) objectTranslator.GetObject(L, 2, typeof (TweenParams));
          Tween o = TweenSettingsExtensions.SetAs<Tween>(csObj, tweenParams);
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetAs!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetDelay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween o = TweenSettingsExtensions.SetDelay<Tween>((Tween) objectTranslator.FastGetCSObj(L, 1), (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2));
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetRelative(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tween o1 = TweenSettingsExtensions.SetRelative<Tween>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tween o2 = TweenSettingsExtensions.SetRelative<Tween>(csObj, isRelative);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetRelative!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetSpeedBased(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          Tween o1 = TweenSettingsExtensions.SetSpeedBased<Tween>(csObj);
          objectTranslator.Push(L, (object) o1);
          return 1;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool isSpeedBased = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            Tween o2 = TweenSettingsExtensions.SetSpeedBased<Tween>(csObj, isSpeedBased);
            objectTranslator.Push(L, (object) o2);
            return 1;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.Tween.SetSpeedBased!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOTimeScale(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<float, float, FloatOptions> o = ShortcutExtensions.DOTimeScale(csObj, (float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isRelative(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isRelative);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_active(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.active);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_fullPosition(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.fullPosition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_playedOnce(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.playedOnce);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_position(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.position);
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
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.timeScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isBackwards(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isBackwards);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_id(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, csObj.id);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_stringId(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.stringId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_intId(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.intId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_target(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushAny(L, csObj.target);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onPlay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onPlay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onPause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onPause);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onRewind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onRewind);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onUpdate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onStepComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onStepComplete);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onComplete);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onKill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onKill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_onWaypointChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween csObj = (Tween) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.onWaypointChange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_easeOvershootOrAmplitude(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.easeOvershootOrAmplitude);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_easePeriod(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.easePeriod);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_debugTargetId(IntPtr L)
  {
    try
    {
      Tween csObj = (Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.debugTargetId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_fullPosition(IntPtr L)
  {
    try
    {
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fullPosition = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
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
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).timeScale = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isBackwards(IntPtr L)
  {
    try
    {
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isBackwards = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_id(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).id = objectTranslator.GetObject(L, 2, typeof (object));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_stringId(IntPtr L)
  {
    try
    {
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stringId = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_intId(IntPtr L)
  {
    try
    {
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).intId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_target(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).target = objectTranslator.GetObject(L, 2, typeof (object));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onPlay(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onPlay = objectTranslator.GetDelegate<TweenCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onPause(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onPause = objectTranslator.GetDelegate<TweenCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onRewind(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onRewind = objectTranslator.GetDelegate<TweenCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onUpdate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onUpdate = objectTranslator.GetDelegate<TweenCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onStepComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onStepComplete = objectTranslator.GetDelegate<TweenCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onComplete(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onComplete = objectTranslator.GetDelegate<TweenCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onKill(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onKill = objectTranslator.GetDelegate<TweenCallback>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_onWaypointChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((Tween) objectTranslator.FastGetCSObj(L, 1)).onWaypointChange = objectTranslator.GetDelegate<TweenCallback<int>>(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_easeOvershootOrAmplitude(IntPtr L)
  {
    try
    {
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).easeOvershootOrAmplitude = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_easePeriod(IntPtr L)
  {
    try
    {
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).easePeriod = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_debugTargetId(IntPtr L)
  {
    try
    {
      ((Tween) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).debugTargetId = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
