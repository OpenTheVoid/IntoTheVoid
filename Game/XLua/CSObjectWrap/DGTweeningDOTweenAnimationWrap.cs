// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningDOTweenAnimationWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningDOTweenAnimationWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (DOTweenAnimation);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 25, 35, 35);
    XLua.Utils.RegisterFunc(L, -3, "CreateTween", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_CreateTween));
    XLua.Utils.RegisterFunc(L, -3, "DOPlay", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlay));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayBackwards", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayBackwards));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayForward", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayForward));
    XLua.Utils.RegisterFunc(L, -3, "DOPause", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPause));
    XLua.Utils.RegisterFunc(L, -3, "DOTogglePause", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOTogglePause));
    XLua.Utils.RegisterFunc(L, -3, "DORewind", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DORewind));
    XLua.Utils.RegisterFunc(L, -3, "DORestart", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DORestart));
    XLua.Utils.RegisterFunc(L, -3, "DOComplete", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOComplete));
    XLua.Utils.RegisterFunc(L, -3, "DOKill", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOKill));
    XLua.Utils.RegisterFunc(L, -3, "GetTweenExist", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_GetTweenExist));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayById));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayAllById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayAllById));
    XLua.Utils.RegisterFunc(L, -3, "DOPauseAllById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPauseAllById));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayBackwardsById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayBackwardsById));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayBackwardsAllById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayBackwardsAllById));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayForwardById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayForwardById));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayForwardAllById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayForwardAllById));
    XLua.Utils.RegisterFunc(L, -3, "DOPlayNext", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DOPlayNext));
    XLua.Utils.RegisterFunc(L, -3, "DORewindAndPlayNext", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DORewindAndPlayNext));
    XLua.Utils.RegisterFunc(L, -3, "DORewindAllById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DORewindAllById));
    XLua.Utils.RegisterFunc(L, -3, "DORestartById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DORestartById));
    XLua.Utils.RegisterFunc(L, -3, "DORestartAllById", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_DORestartAllById));
    XLua.Utils.RegisterFunc(L, -3, "GetTweens", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_GetTweens));
    XLua.Utils.RegisterFunc(L, -3, "CreateEditorPreview", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_CreateEditorPreview));
    XLua.Utils.RegisterFunc(L, -2, "targetIsSelf", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_targetIsSelf));
    XLua.Utils.RegisterFunc(L, -2, "targetGO", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_targetGO));
    XLua.Utils.RegisterFunc(L, -2, "tweenTargetIsTargetGO", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_tweenTargetIsTargetGO));
    XLua.Utils.RegisterFunc(L, -2, "delay", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_delay));
    XLua.Utils.RegisterFunc(L, -2, "duration", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_duration));
    XLua.Utils.RegisterFunc(L, -2, "easeType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_easeType));
    XLua.Utils.RegisterFunc(L, -2, "easeCurve", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_easeCurve));
    XLua.Utils.RegisterFunc(L, -2, "loopType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_loopType));
    XLua.Utils.RegisterFunc(L, -2, "loops", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_loops));
    XLua.Utils.RegisterFunc(L, -2, "id", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_id));
    XLua.Utils.RegisterFunc(L, -2, "isRelative", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_isRelative));
    XLua.Utils.RegisterFunc(L, -2, "isFrom", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_isFrom));
    XLua.Utils.RegisterFunc(L, -2, "isIndependentUpdate", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_isIndependentUpdate));
    XLua.Utils.RegisterFunc(L, -2, "autoKill", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_autoKill));
    XLua.Utils.RegisterFunc(L, -2, "isActive", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_isActive));
    XLua.Utils.RegisterFunc(L, -2, "isValid", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_isValid));
    XLua.Utils.RegisterFunc(L, -2, "target", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_target));
    XLua.Utils.RegisterFunc(L, -2, "animationType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_animationType));
    XLua.Utils.RegisterFunc(L, -2, "targetType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_targetType));
    XLua.Utils.RegisterFunc(L, -2, "forcedTargetType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_forcedTargetType));
    XLua.Utils.RegisterFunc(L, -2, "autoPlay", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_autoPlay));
    XLua.Utils.RegisterFunc(L, -2, "useTargetAsV3", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_useTargetAsV3));
    XLua.Utils.RegisterFunc(L, -2, "endValueFloat", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_endValueFloat));
    XLua.Utils.RegisterFunc(L, -2, "endValueV3", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_endValueV3));
    XLua.Utils.RegisterFunc(L, -2, "endValueV2", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_endValueV2));
    XLua.Utils.RegisterFunc(L, -2, "endValueColor", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_endValueColor));
    XLua.Utils.RegisterFunc(L, -2, "endValueString", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_endValueString));
    XLua.Utils.RegisterFunc(L, -2, "endValueRect", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_endValueRect));
    XLua.Utils.RegisterFunc(L, -2, "endValueTransform", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_endValueTransform));
    XLua.Utils.RegisterFunc(L, -2, "optionalBool0", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_optionalBool0));
    XLua.Utils.RegisterFunc(L, -2, "optionalFloat0", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_optionalFloat0));
    XLua.Utils.RegisterFunc(L, -2, "optionalInt0", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_optionalInt0));
    XLua.Utils.RegisterFunc(L, -2, "optionalRotationMode", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_optionalRotationMode));
    XLua.Utils.RegisterFunc(L, -2, "optionalScrambleMode", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_optionalScrambleMode));
    XLua.Utils.RegisterFunc(L, -2, "optionalString", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._g_get_optionalString));
    XLua.Utils.RegisterFunc(L, -1, "targetIsSelf", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_targetIsSelf));
    XLua.Utils.RegisterFunc(L, -1, "targetGO", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_targetGO));
    XLua.Utils.RegisterFunc(L, -1, "tweenTargetIsTargetGO", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_tweenTargetIsTargetGO));
    XLua.Utils.RegisterFunc(L, -1, "delay", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_delay));
    XLua.Utils.RegisterFunc(L, -1, "duration", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_duration));
    XLua.Utils.RegisterFunc(L, -1, "easeType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_easeType));
    XLua.Utils.RegisterFunc(L, -1, "easeCurve", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_easeCurve));
    XLua.Utils.RegisterFunc(L, -1, "loopType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_loopType));
    XLua.Utils.RegisterFunc(L, -1, "loops", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_loops));
    XLua.Utils.RegisterFunc(L, -1, "id", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_id));
    XLua.Utils.RegisterFunc(L, -1, "isRelative", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_isRelative));
    XLua.Utils.RegisterFunc(L, -1, "isFrom", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_isFrom));
    XLua.Utils.RegisterFunc(L, -1, "isIndependentUpdate", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_isIndependentUpdate));
    XLua.Utils.RegisterFunc(L, -1, "autoKill", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_autoKill));
    XLua.Utils.RegisterFunc(L, -1, "isActive", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_isActive));
    XLua.Utils.RegisterFunc(L, -1, "isValid", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_isValid));
    XLua.Utils.RegisterFunc(L, -1, "target", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_target));
    XLua.Utils.RegisterFunc(L, -1, "animationType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_animationType));
    XLua.Utils.RegisterFunc(L, -1, "targetType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_targetType));
    XLua.Utils.RegisterFunc(L, -1, "forcedTargetType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_forcedTargetType));
    XLua.Utils.RegisterFunc(L, -1, "autoPlay", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_autoPlay));
    XLua.Utils.RegisterFunc(L, -1, "useTargetAsV3", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_useTargetAsV3));
    XLua.Utils.RegisterFunc(L, -1, "endValueFloat", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_endValueFloat));
    XLua.Utils.RegisterFunc(L, -1, "endValueV3", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_endValueV3));
    XLua.Utils.RegisterFunc(L, -1, "endValueV2", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_endValueV2));
    XLua.Utils.RegisterFunc(L, -1, "endValueColor", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_endValueColor));
    XLua.Utils.RegisterFunc(L, -1, "endValueString", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_endValueString));
    XLua.Utils.RegisterFunc(L, -1, "endValueRect", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_endValueRect));
    XLua.Utils.RegisterFunc(L, -1, "endValueTransform", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_endValueTransform));
    XLua.Utils.RegisterFunc(L, -1, "optionalBool0", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_optionalBool0));
    XLua.Utils.RegisterFunc(L, -1, "optionalFloat0", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_optionalFloat0));
    XLua.Utils.RegisterFunc(L, -1, "optionalInt0", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_optionalInt0));
    XLua.Utils.RegisterFunc(L, -1, "optionalRotationMode", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_optionalRotationMode));
    XLua.Utils.RegisterFunc(L, -1, "optionalScrambleMode", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_optionalScrambleMode));
    XLua.Utils.RegisterFunc(L, -1, "optionalString", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._s_set_optionalString));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(DGTweeningDOTweenAnimationWrap.__CreateInstance), 3, 0, 0);
    XLua.Utils.RegisterFunc(L, -4, "TypeToDOTargetType", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._m_TypeToDOTargetType_xlua_st_));
    XLua.Utils.RegisterFunc(L, -4, "OnReset", new lua_CSFunction(DGTweeningDOTweenAnimationWrap._e_OnReset));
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
        DOTweenAnimation o = new DOTweenAnimation();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTweenAnimation constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreateTween(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreateTween();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlay(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlay();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayBackwards(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayBackwards();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayForward(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayForward();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPause(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPause();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOTogglePause(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOTogglePause();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORewind(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DORewind();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORestart(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          ((ABSAnimationComponent) csObj).DORestart();
          return 0;
        case 2:
          if (LuaTypes.LUA_TBOOLEAN == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
            ((ABSAnimationComponent) csObj).DORestart(flag);
            return 0;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTweenAnimation.DORestart!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOComplete(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOComplete();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOKill(IntPtr L)
  {
    try
    {
      ((ABSAnimationComponent) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOKill();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTweenExist(IntPtr L)
  {
    try
    {
      bool tweenExist = ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTweenExist();
      XLua.LuaDLL.Lua.lua_pushboolean(L, tweenExist);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayAllById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayAllById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPauseAllById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPauseAllById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayBackwardsById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayBackwardsById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayBackwardsAllById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayBackwardsAllById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayForwardById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayForwardById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayForwardAllById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayForwardAllById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOPlayNext(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DOPlayNext();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORewindAndPlayNext(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DORewindAndPlayNext();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORewindAllById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DORewindAllById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORestartById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DORestartById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DORestartAllById(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DORestartAllById(XLua.LuaDLL.Lua.lua_tostring(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetTweens(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<Tween> tweens = ((DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1)).GetTweens();
      objectTranslator.Push(L, (object) tweens);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TypeToDOTargetType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation.TargetType doTargetType = DOTweenAnimation.TypeToDOTargetType((System.Type) objectTranslator.GetObject(L, 1, typeof (System.Type)));
      objectTranslator.Push(L, (object) doTargetType);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CreateEditorPreview(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Tween editorPreview = ((DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1)).CreateEditorPreview();
      objectTranslator.Push(L, (object) editorPreview);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_targetIsSelf(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.targetIsSelf);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_targetGO(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.targetGO);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_tweenTargetIsTargetGO(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.tweenTargetIsTargetGO);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_delay(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.delay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_duration(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.duration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_easeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushDGTweeningEase(L, csObj.easeType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_easeCurve(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.easeCurve);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_loopType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushDGTweeningLoopType(L, csObj.loopType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_loops(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.loops);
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
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.id);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isRelative(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isRelative);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isFrom(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isFrom);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isIndependentUpdate(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isIndependentUpdate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_autoKill(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.autoKill);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isActive(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isActive);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_isValid(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.isValid);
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
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.target);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_animationType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.animationType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_targetType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.targetType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_forcedTargetType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.forcedTargetType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_autoPlay(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.autoPlay);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_useTargetAsV3(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.useTargetAsV3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValueFloat(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.endValueFloat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValueV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector3(L, csObj.endValueV3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValueV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineVector2(L, csObj.endValueV2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValueColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushUnityEngineColor(L, csObj.endValueColor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValueString(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.endValueString);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValueRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.endValueRect);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_endValueTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.endValueTransform);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_optionalBool0(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.optionalBool0);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_optionalFloat0(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.optionalFloat0);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_optionalInt0(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.optionalInt0);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_optionalRotationMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushDGTweeningRotateMode(L, csObj.optionalRotationMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_optionalScrambleMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushDGTweeningScrambleMode(L, csObj.optionalScrambleMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_optionalString(IntPtr L)
  {
    try
    {
      DOTweenAnimation csObj = (DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.optionalString);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_targetIsSelf(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetIsSelf = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_targetGO(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1)).targetGO = (GameObject) objectTranslator.GetObject(L, 2, typeof (GameObject));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_tweenTargetIsTargetGO(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tweenTargetIsTargetGO = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_delay(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).delay = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_duration(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).duration = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_easeType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      Ease val;
      objectTranslator.Get(L, 2, out val);
      csObj.easeType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_easeCurve(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1)).easeCurve = (AnimationCurve) objectTranslator.GetObject(L, 2, typeof (AnimationCurve));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_loopType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      LoopType val;
      objectTranslator.Get(L, 2, out val);
      csObj.loopType = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_loops(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).loops = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).id = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isRelative(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isRelative = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isFrom(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isFrom = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isIndependentUpdate(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isIndependentUpdate = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_autoKill(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoKill = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isActive(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isActive = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_isValid(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isValid = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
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
      ((DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1)).target = (Component) objectTranslator.GetObject(L, 2, typeof (Component));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_animationType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      DOTweenAnimation.AnimationType v;
      objectTranslator.Get<DOTweenAnimation.AnimationType>(L, 2, out v);
      csObj.animationType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_targetType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      DOTweenAnimation.TargetType v;
      objectTranslator.Get<DOTweenAnimation.TargetType>(L, 2, out v);
      csObj.targetType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_forcedTargetType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      DOTweenAnimation.TargetType v;
      objectTranslator.Get<DOTweenAnimation.TargetType>(L, 2, out v);
      csObj.forcedTargetType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_autoPlay(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoPlay = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_useTargetAsV3(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useTargetAsV3 = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValueFloat(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).endValueFloat = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValueV3(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      Vector3 val;
      objectTranslator.Get(L, 2, out val);
      csObj.endValueV3 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValueV2(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      csObj.endValueV2 = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValueColor(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      Color val;
      objectTranslator.Get(L, 2, out val);
      csObj.endValueColor = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValueString(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).endValueString = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValueRect(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      Rect v;
      objectTranslator.Get<Rect>(L, 2, out v);
      csObj.endValueRect = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_endValueTransform(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1)).endValueTransform = (Transform) objectTranslator.GetObject(L, 2, typeof (Transform));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_optionalBool0(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).optionalBool0 = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_optionalFloat0(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).optionalFloat0 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_optionalInt0(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).optionalInt0 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_optionalRotationMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      RotateMode val;
      objectTranslator.Get(L, 2, out val);
      csObj.optionalRotationMode = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_optionalScrambleMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      DOTweenAnimation csObj = (DOTweenAnimation) objectTranslator.FastGetCSObj(L, 1);
      ScrambleMode val;
      objectTranslator.Get(L, 2, out val);
      csObj.optionalScrambleMode = val;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_optionalString(IntPtr L)
  {
    try
    {
      ((DOTweenAnimation) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).optionalString = XLua.LuaDLL.Lua.lua_tostring(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _e_OnReset(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      IntPtr L1 = L;
      Action<DOTweenAnimation> action = objectTranslator.GetDelegate<Action<DOTweenAnimation>>(L1, 2);
      if (action == null)
        return XLua.LuaDLL.Lua.luaL_error(L, "#2 need System.Action<DG.Tweening.DOTweenAnimation>!");
      if (num == 2 && XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "+"))
      {
        DOTweenAnimation.OnReset += action;
        return 0;
      }
      if (num == 2)
      {
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "-"))
        {
          DOTweenAnimation.OnReset -= action;
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to DG.Tweening.DOTweenAnimation.OnReset!");
  }
}
