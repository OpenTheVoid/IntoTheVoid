// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UnityEngineUIAspectRatioFitterWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.UI;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UnityEngineUIAspectRatioFitterWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    System.Type type = typeof (AspectRatioFitter);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 2, 2);
    Utils.RegisterFunc(L, -3, "SetLayoutHorizontal", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._m_SetLayoutHorizontal));
    Utils.RegisterFunc(L, -3, "SetLayoutVertical", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._m_SetLayoutVertical));
    Utils.RegisterFunc(L, -3, "IsComponentValidOnObject", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._m_IsComponentValidOnObject));
    Utils.RegisterFunc(L, -3, "IsAspectModeValid", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._m_IsAspectModeValid));
    Utils.RegisterFunc(L, -2, "aspectMode", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._g_get_aspectMode));
    Utils.RegisterFunc(L, -2, "aspectRatio", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._g_get_aspectRatio));
    Utils.RegisterFunc(L, -1, "aspectMode", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._s_set_aspectMode));
    Utils.RegisterFunc(L, -1, "aspectRatio", new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap._s_set_aspectRatio));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (System.Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UnityEngineUIAspectRatioFitterWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UnityEngine.UI.AspectRatioFitter does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutHorizontal(IntPtr L)
  {
    try
    {
      ((AspectRatioFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutHorizontal();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SetLayoutVertical(IntPtr L)
  {
    try
    {
      ((AspectRatioFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetLayoutVertical();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsComponentValidOnObject(IntPtr L)
  {
    try
    {
      bool stackPos = ((AspectRatioFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsComponentValidOnObject();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IsAspectModeValid(IntPtr L)
  {
    try
    {
      bool stackPos = ((AspectRatioFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsAspectModeValid();
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_aspectMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AspectRatioFitter csObj = (AspectRatioFitter) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.aspectMode);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_aspectRatio(IntPtr L)
  {
    try
    {
      AspectRatioFitter csObj = (AspectRatioFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.aspectRatio);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_aspectMode(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AspectRatioFitter csObj = (AspectRatioFitter) objectTranslator.FastGetCSObj(L, 1);
      AspectRatioFitter.AspectMode v;
      objectTranslator.Get<AspectRatioFitter.AspectMode>(L, 2, out v);
      csObj.aspectMode = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_aspectRatio(IntPtr L)
  {
    try
    {
      ((AspectRatioFitter) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).aspectRatio = (float) XLua.LuaDLL.Lua.lua_tonumber(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
