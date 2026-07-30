// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineCanvasGroupWrap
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

public class UnityEngineCanvasGroupWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (CanvasGroup);
    XLua.Utils.BeginObjectRegister(type, L, translator, 0, 2, 4, 4);
    XLua.Utils.RegisterFunc(L, -3, "IsRaycastLocationValid", new lua_CSFunction(UnityEngineCanvasGroupWrap._m_IsRaycastLocationValid));
    XLua.Utils.RegisterFunc(L, -3, "DOFade", new lua_CSFunction(UnityEngineCanvasGroupWrap._m_DOFade));
    XLua.Utils.RegisterFunc(L, -2, "alpha", new lua_CSFunction(UnityEngineCanvasGroupWrap._g_get_alpha));
    XLua.Utils.RegisterFunc(L, -2, "interactable", new lua_CSFunction(UnityEngineCanvasGroupWrap._g_get_interactable));
    XLua.Utils.RegisterFunc(L, -2, "blocksRaycasts", new lua_CSFunction(UnityEngineCanvasGroupWrap._g_get_blocksRaycasts));
    XLua.Utils.RegisterFunc(L, -2, "ignoreParentGroups", new lua_CSFunction(UnityEngineCanvasGroupWrap._g_get_ignoreParentGroups));
    XLua.Utils.RegisterFunc(L, -1, "alpha", new lua_CSFunction(UnityEngineCanvasGroupWrap._s_set_alpha));
    XLua.Utils.RegisterFunc(L, -1, "interactable", new lua_CSFunction(UnityEngineCanvasGroupWrap._s_set_interactable));
    XLua.Utils.RegisterFunc(L, -1, "blocksRaycasts", new lua_CSFunction(UnityEngineCanvasGroupWrap._s_set_blocksRaycasts));
    XLua.Utils.RegisterFunc(L, -1, "ignoreParentGroups", new lua_CSFunction(UnityEngineCanvasGroupWrap._s_set_ignoreParentGroups));
    XLua.Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineCanvasGroupWrap.__CreateInstance), 1, 0, 0);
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
        CanvasGroup o = new CanvasGroup();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to UnityEngine.CanvasGroup constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsRaycastLocationValid(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CanvasGroup csObj = (CanvasGroup) objectTranslator.FastGetCSObj(L, 1);
      Vector2 val;
      objectTranslator.Get(L, 2, out val);
      Camera eventCamera = (Camera) objectTranslator.GetObject(L, 3, typeof (Camera));
      bool stackPos = csObj.IsRaycastLocationValid(val, eventCamera);
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_DOFade(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CanvasGroup csObj = (CanvasGroup) objectTranslator.FastGetCSObj(L, 1);
      float num1 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
      float num2 = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 3);
      double endValue = (double) num1;
      double duration = (double) num2;
      TweenerCore<float, float, FloatOptions> o = csObj.DOFade((float) endValue, (float) duration);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_alpha(IntPtr L)
  {
    try
    {
      CanvasGroup csObj = (CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.alpha);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_interactable(IntPtr L)
  {
    try
    {
      CanvasGroup csObj = (CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.interactable);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_blocksRaycasts(IntPtr L)
  {
    try
    {
      CanvasGroup csObj = (CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.blocksRaycasts);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ignoreParentGroups(IntPtr L)
  {
    try
    {
      CanvasGroup csObj = (CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ignoreParentGroups);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_alpha(IntPtr L)
  {
    try
    {
      ((CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).alpha = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_interactable(IntPtr L)
  {
    try
    {
      ((CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).interactable = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_blocksRaycasts(IntPtr L)
  {
    try
    {
      ((CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).blocksRaycasts = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ignoreParentGroups(IntPtr L)
  {
    try
    {
      ((CanvasGroup) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreParentGroups = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
